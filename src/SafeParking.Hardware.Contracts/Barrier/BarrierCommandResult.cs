namespace SafeParking.Hardware.Contracts.Barrier;

public enum BarrierCommandStatus
{
    // Không xác định được kết quả, ví dụ timeout sau khi đã gửi.
    Unknown = 0,

    // Đã gửi, chưa có xác nhận từ bộ điều khiển.
    Sent = 1,

    // Bộ điều khiển xác nhận nhận/chấp nhận lệnh; chưa xác nhận đã di chuyển xong.
    Acknowledged = 2,

    // Bộ điều khiển phản hồi từ chối lệnh.
    Rejected = 3
}

public sealed class BarrierCommandResult
{
    public BarrierCommandStatus Status { get; init; } =
        BarrierCommandStatus.Unknown;

    public string? ErrorCode { get; init; }
    public string? Message { get; init; }
}
