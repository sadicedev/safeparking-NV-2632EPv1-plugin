using System.IO.Ports;
using System.Text;
using SafeParking.Hardware.Contracts.Barrier;

namespace SafeParking.Barrier.NV2632EPv1;

/// <summary>
/// Giao thức với firmware ESP32 (chủ dự án duyệt):
///   Máy tính → bo:  "OPEN1\n" hoặc "OPEN2\n"  → bo kích relay tương ứng mức cao 0,3 giây (đặt trong firmware).
///   Bo → máy tính:  "OK1\n" / "OK2\n" khi nhận lệnh hợp lệ.
/// Cổng COM 8N1, mặc định 115200 (đặt BaudRate trong cấu hình làn để đổi). Không bật DTR/RTS (tránh reset bo qua mạch tự reset của CH340/CP2102 — CHƯA kiểm chứng trên bo thật).
/// Bo chỉ có lệnh MỞ: đóng/dừng/hỏi trạng thái ném NotSupportedException theo contract. Nhận được OKn → Acknowledged; không nhận trong TimeoutMs → Unknown (NO_ACK).
/// Một bo dùng chung cho nhiều làn: đặt cùng ControllerId, mỗi làn một kênh ("1" hoặc "2").
/// </summary>
public sealed class NV2632EPv1Controller : IBarrierController
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _portName;
    private readonly int _baud, _timeoutMs;
    private SerialPort? _port;
    private bool _disposed;

    public string Id { get; }
    public BarrierControllerConfig Config { get; }
    public bool IsConnected => _port is { IsOpen: true };
    public event EventHandler<BarrierStatusChangedEventArgs>? StatusChanged { add { } remove { } }   // bo không báo trạng thái barrier

    public NV2632EPv1Controller(BarrierControllerConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentException.ThrowIfNullOrWhiteSpace(config.Id);
        if (string.IsNullOrWhiteSpace(config.PortName)) throw new ArgumentException("NV-2632EPv1: chưa chọn cổng COM.");
        Id = config.Id;
        _portName = config.PortName.Trim();
        _baud = config.BaudRate > 0 ? config.BaudRate : 115200;
        _timeoutMs = config.TimeoutMs > 0 ? config.TimeoutMs : 2000;
        Config = new BarrierControllerConfig { Id = config.Id, Name = config.Name, PluginId = config.PluginId, PortName = _portName, BaudRate = _baud, DataBits = 8, TimeoutMs = _timeoutMs, AutoConnect = config.AutoConnect };
    }

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try { ObjectDisposedException.ThrowIf(_disposed, this); await Task.Run(OpenPort, cancellationToken).ConfigureAwait(false); }
        finally { _gate.Release(); }
    }

    private void OpenPort()
    {
        if (_port is { IsOpen: true }) return;
        try { _port?.Dispose(); } catch { }
        var p = new SerialPort(_portName, _baud, Parity.None, 8, StopBits.One)
        {
            Handshake = Handshake.None, DtrEnable = false, RtsEnable = false,
            DiscardNull = false, WriteTimeout = _timeoutMs, ReadTimeout = _timeoutMs
        };
        p.Open();
        _port = p;
    }

    public async Task DisconnectAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try { ClosePort(); } finally { _gate.Release(); }
    }

    private void ClosePort() { var p = _port; _port = null; try { if (p is { IsOpen: true }) p.Close(); } catch { } try { p?.Dispose(); } catch { } }

    public BarrierCapabilities GetCapabilities(string channel) { ParseChannel(channel); return BarrierCapabilities.Open; }

    public async Task<BarrierCommandResult> OpenAsync(string channel, CancellationToken cancellationToken = default)
    {
        int n = ParseChannel(channel);
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            try
            {
                string seen = "";
                bool acked = await Task.Run(() =>
                {
                    OpenPort();   // cổng bị rút/đóng thì mở lại một lần trước khi gửi
                    var frame = BuildCommand(n);
                    _port!.DiscardInBuffer();   // bỏ dữ liệu cũ (ví dụ chữ khởi động của bo)
                    _port.DiscardOutBuffer();
                    _port.Write(frame, 0, frame.Length);
                    return WaitAck(_port, n, _timeoutMs, out seen);
                }, cancellationToken).ConfigureAwait(false);
                return acked
                    ? new BarrierCommandResult { Status = BarrierCommandStatus.Acknowledged, Message = $"Bo {_portName} đã nhận lệnh mở barrier {n}." }
                    : new BarrierCommandResult { Status = BarrierCommandStatus.Unknown, ErrorCode = "NO_ACK", Message = $"Đã gửi lệnh mở barrier {n} tới {_portName} nhưng bo không trả lời OK{n} trong {_timeoutMs} ms. Nhận được: {seen}" };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or TimeoutException)
            {
                ClosePort();   // lần sau thử mở lại cổng
                return new BarrierCommandResult { Status = BarrierCommandStatus.Unknown, ErrorCode = "SERIAL_ERROR", Message = $"Không gửi được lệnh qua {_portName}: {ex.Message}" };
            }
        }
        finally { _gate.Release(); }
    }

    /// <summary>"OPEN&lt;n&gt;\n" (ASCII)</summary>
    internal static byte[] BuildCommand(int number) => Encoding.ASCII.GetBytes($"OPEN{number}\n");

    /// <summary>Gom từng byte thành dòng; true khi gặp đúng dòng "OK&lt;n&gt;". Dòng khác (chữ khởi động, OK của kênh khác) bị bỏ qua.</summary>
    internal sealed class AckScanner
    {
        private readonly string _expected;
        private readonly StringBuilder _line = new();
        public AckScanner(int number) { _expected = $"OK{number}"; }
        public bool Feed(char c)
        {
            if (c is '\n' or '\r')
            {
                bool hit = _line.Length > 0 && _line.ToString() == _expected;
                _line.Clear();
                return hit;
            }
            if (_line.Length < 64) _line.Append(c);   // dòng dài bất thường: cắt, không tràn
            return false;
        }
    }

    /// <summary>Mô tả ngắn dữ liệu thô đã nhận (để chẩn đoán khi không có OK): số byte và tối đa 40 ký tự đầu, ký tự không in được hiện dạng \xNN.</summary>
    internal static string Describe(IReadOnlyList<byte> data)
    {
        if (data.Count == 0) return "0 byte";
        var sb = new StringBuilder();
        for (int i = 0; i < data.Count && i < 40; i++) { byte b = data[i]; if (b >= 0x20 && b < 0x7F) sb.Append((char)b); else sb.Append($"\\x{b:X2}"); }
        return $"{data.Count} byte \"{sb}\"{(data.Count > 40 ? "…" : "")}";
    }

    private static bool WaitAck(SerialPort port, int number, int timeoutMs, out string seen)
    {
        var raw = new List<byte>();
        seen = "0 byte";
        var scan = new AckScanner(number);
        long deadline = Environment.TickCount64 + timeoutMs;
        while (true)
        {
            long left = deadline - Environment.TickCount64;
            if (left <= 0) { seen = Describe(raw); return false; }
            port.ReadTimeout = (int)Math.Min(left, int.MaxValue);
            int b;
            try { b = port.ReadByte(); } catch (TimeoutException) { seen = Describe(raw); return false; }
            if (b < 0) { seen = Describe(raw); return false; }
            if (raw.Count < 256) raw.Add((byte)b);
            if (scan.Feed((char)b)) { seen = Describe(raw); return true; }
        }
    }

    private static int ParseChannel(string channel)
    {
        if (!int.TryParse(channel, out int n) || n < 1 || n > 2) throw new ArgumentException("NV-2632EPv1 có 2 relay: kênh barrier là 1 hoặc 2.", nameof(channel));
        return n;
    }

    public Task<BarrierCommandResult> CloseAsync(string channel, CancellationToken cancellationToken = default) => throw new NotSupportedException("NV-2632EPv1 không có lệnh đóng barrier (barrier tự đóng theo bộ điều khiển barrier).");
    public Task<BarrierCommandResult> StopAsync(string channel, CancellationToken cancellationToken = default) => throw new NotSupportedException("NV-2632EPv1 không có lệnh dừng barrier.");
    public Task<BarrierStatus> GetStatusAsync(string channel, CancellationToken cancellationToken = default) => throw new NotSupportedException("NV-2632EPv1 không báo trạng thái barrier.");

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try { if (_disposed) return; _disposed = true; ClosePort(); } finally { _gate.Release(); }
    }
}
