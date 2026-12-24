using System;

namespace SafeParking.Hardware.Contracts.Barrier;

public sealed class BarrierStatusChangedEventArgs : EventArgs
{
    public BarrierStatus Status { get; }

    public BarrierStatusChangedEventArgs(BarrierStatus status)
    {
        Status = status ?? throw new ArgumentNullException(nameof(status));
    }
}
