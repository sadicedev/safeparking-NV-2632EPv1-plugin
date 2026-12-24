namespace SafeParking.Hardware.Contracts.Barrier;

public interface IBarrierPlugin
{
    string Id { get; }

    string Name { get; }

    string Manufacturer { get; }

    IBarrierController CreateController(BarrierControllerConfig config);
}
