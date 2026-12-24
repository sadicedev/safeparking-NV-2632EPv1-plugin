using System;

namespace SafeParking.Hardware.Contracts.Barrier;

public sealed class BarrierStatus
{
    public string ControllerId { get; init; } = "";
    public string Channel { get; init; } = "";

    public BarrierState State { get; init; } = BarrierState.Unknown;

    // Thời điểm nhận phản hồi; null khi chưa có phản hồi.
    public DateTimeOffset? ObservedAt { get; init; }

    public string? ErrorCode { get; init; }
    public string? Message { get; init; }
}
