using SafeParking.Hardware.Contracts.Barrier;

namespace SafeParking.Barrier.NV2632EPv1;

/// <summary>Bo NV-2632EPv1 (ESP32, 2 relay): mở barrier bằng lệnh văn bản "OPEN&lt;số&gt;\n" qua cổng COM.</summary>
public sealed class NV2632EPv1Plugin : IBarrierPlugin
{
    public string Id => "NV2632EPV1";
    public string Name => "NV-2632EPv1 (OPEN<số barrier>)";
    public string Manufacturer => "Nhân Vũ";
    public IBarrierController CreateController(BarrierControllerConfig config) => new NV2632EPv1Controller(config);
}
