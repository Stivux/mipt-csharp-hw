namespace CarDescriber;

public class CarFactory
{
    public static ICar CreateCar(CarType type)
    {
        return type switch
        {
            CarType.Tesla => new TeslaCar(),
            CarType.Audi => new AudiCar(),
            CarType.Toyota => new ToyotaCar(),
            _ => throw new ArgumentException("Неизвестный тип автомобиля")
        };
    }
}