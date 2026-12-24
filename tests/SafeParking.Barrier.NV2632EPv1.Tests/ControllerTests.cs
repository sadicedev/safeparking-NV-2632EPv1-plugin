using System.Text;
using SafeParking.Barrier.NV2632EPv1;
using SafeParking.Hardware.Contracts.Barrier;
using Xunit;

namespace SafeParking.Barrier.NV2632EPv1.Tests;

public class ControllerTests
{
    [Fact] public void Command_is_OPEN_n_newline() { Assert.Equal("OPEN1\n", Encoding.ASCII.GetString(NV2632EPv1Controller.BuildCommand(1))); Assert.Equal("OPEN2\n", Encoding.ASCII.GetString(NV2632EPv1Controller.BuildCommand(2))); }

    private static bool Scan(int n, string text) { var s = new NV2632EPv1Controller.AckScanner(n); foreach (var c in text) if (s.Feed(c)) return true; return false; }
    [Theory]
    [InlineData(1, "OK1\n", true)]
    [InlineData(2, "OK2\r\n", true)]
    [InlineData(1, "OK2\n", false)]           // OK của kênh khác
    [InlineData(1, "OK1", false)]             // chưa xuống dòng
    [InlineData(1, "xOK1\n", false)]
    [InlineData(1, "OK10\n", false)]
    [InlineData(1, "ets Jun  8 2016 00:22:57\nrst:0x1 (POWERON_RESET)\nOK1\n", true)]   // chữ khởi động rồi mới tới OK
    public void Ack_scanner(int n, string text, bool expected) => Assert.Equal(expected, Scan(n, text));

    [Fact] public void Describe_raw_bytes() { Assert.Equal("0 byte", NV2632EPv1Controller.Describe(new byte[0])); Assert.Equal("4 byte \"OK1\\x0A\"", NV2632EPv1Controller.Describe(new byte[] { 0x4F, 0x4B, 0x31, 0x0A })); }

    private static NV2632EPv1Controller Make(int baud = 0) => new(new BarrierControllerConfig { Id = "c", PortName = "COM_TEST", BaudRate = baud });
    [Fact] public void Default_baud_115200_and_capabilities_open_only() { var c = Make(); Assert.Equal(115200, c.Config.BaudRate); Assert.Equal(BarrierCapabilities.Open, c.GetCapabilities("1")); Assert.Equal(9600, Make(9600).Config.BaudRate); }
    [Theory] [InlineData("0")] [InlineData("3")] [InlineData("a")] [InlineData("")] public void Bad_channel_rejected(string ch) => Assert.Throws<ArgumentException>(() => Make().GetCapabilities(ch));
    [Fact] public async Task Close_stop_status_not_supported() { var c = Make(); await Assert.ThrowsAsync<NotSupportedException>(() => c.CloseAsync("1")); await Assert.ThrowsAsync<NotSupportedException>(() => c.StopAsync("1")); await Assert.ThrowsAsync<NotSupportedException>(() => c.GetStatusAsync("1")); }
    [Fact] public async Task Open_on_missing_port_returns_serial_error_not_exception() { var r = await Make().OpenAsync("1"); Assert.Equal(BarrierCommandStatus.Unknown, r.Status); Assert.Equal("SERIAL_ERROR", r.ErrorCode); }
    [Fact] public void Plugin_identity() { var p = new NV2632EPv1Plugin(); Assert.Equal("NV2632EPV1", p.Id); Assert.IsType<NV2632EPv1Controller>(p.CreateController(new BarrierControllerConfig { Id = "x", PortName = "COM1" })); }
}
