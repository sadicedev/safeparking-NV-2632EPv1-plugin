namespace SafeParking.Hardware.Contracts.Barrier;

public sealed class BarrierConfig
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public string ControllerId { get; set; } = "";

    // Định dạng và phạm vi địa chỉ/kênh do plugin xác định.
    public string Channel { get; set; } = "";
}
