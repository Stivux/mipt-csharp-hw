namespace CarDescriber;

public abstract class ACar(string brand, int seats, string onBoardSystem) : ICar
{
    private string Brand { get; } = brand;
    private int Seats { get; } = seats;
    private string OnBoardSystem { get; } = onBoardSystem;

    private string GetCarKindDescription()
    {
        return this switch
        {
            IElectric electric => $"электрокар c аккумулятором {electric.BatteryCapacity} кВт*ч",
            IGas car => $"обычный автомобиль, использущий {car.FuelType}",
            _ => "автомобиль"
        };
    }

    private string GetTransmissionDescription()
    {
        return this switch
        {
            IAutomatic => "автоматической коробкой передач",
            IMechanical => "механической коробкой передач",
            _ => "неизвестной коробкой передач"
        };
    }

    public virtual string GetDescription()
    {
        return
            $"{Brand}: {GetCarKindDescription()}, с {GetTransmissionDescription()}, {Seats} местами, {OnBoardSystem} на борту";
    }
}