using System;
using System.Threading;
using System.Threading.Tasks;

namespace SafeParking.Hardware.Contracts.Barrier;

public interface IBarrierController : IAsyncDisposable
{
    string Id { get; }

    BarrierControllerConfig Config { get; }

    bool IsConnected { get; }

    // Chỉ phát khi có phản hồi trạng thái từ thiết bị.
    event EventHandler<BarrierStatusChangedEventArgs>? StatusChanged;

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync();

    BarrierCapabilities GetCapabilities(string channel);

    // channel là địa chỉ/kênh phần cứng, không phải ID nghiệp vụ barrier.
    // Lệnh không được hỗ trợ phải ném NotSupportedException.
    // Kết quả gửi lệnh không xác nhận vị trí thực tế của thanh chắn.
    Task<BarrierCommandResult> OpenAsync(
        string channel,
        CancellationToken cancellationToken = default);

    Task<BarrierCommandResult> CloseAsync(
        string channel,
        CancellationToken cancellationToken = default);

    Task<BarrierCommandResult> StopAsync(
        string channel,
        CancellationToken cancellationToken = default);

    // Không hỗ trợ truy vấn: ném NotSupportedException.
    // Không xác định được trạng thái: trả State = Unknown.
    Task<BarrierStatus> GetStatusAsync(
        string channel,
        CancellationToken cancellationToken = default);
}
