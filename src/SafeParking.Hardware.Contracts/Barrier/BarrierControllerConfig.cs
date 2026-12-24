namespace SafeParking.Hardware.Contracts.Barrier;

public sealed class BarrierControllerConfig
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string PluginId { get; set; } = "";

    // Plugin sử dụng nhóm thông số phù hợp với thiết bị của nó.
    // Không mở đồng thời cả Serial và mạng chỉ vì các trường có giá trị.
    public string PortName { get; set; } = "";
    public int BaudRate { get; set; } // Cấu hình theo thiết bị khi dùng Serial.
    public int DataBits { get; set; } = 8;

    public string IpAddress { get; set; } = "";
    public int Port { get; set; }

    public int TimeoutMs { get; set; } = 5000;
    public bool AutoConnect { get; set; }
}
