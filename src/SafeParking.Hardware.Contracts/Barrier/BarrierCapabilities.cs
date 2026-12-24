using System;

namespace SafeParking.Hardware.Contracts.Barrier;

[Flags]
public enum BarrierCapabilities
{
    None = 0,
    Open = 1,
    Close = 2,
    Stop = 4,
    ReadStatus = 8,
    StatusEvents = 16
}
