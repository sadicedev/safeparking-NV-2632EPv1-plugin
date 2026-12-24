namespace SafeParking.Hardware.Contracts.Barrier;

public enum BarrierState
{
    Unknown = 0,
    Closed = 1,
    Opening = 2,
    Open = 3,
    Closing = 4,
    Stopped = 5,
    Fault = 6
}
