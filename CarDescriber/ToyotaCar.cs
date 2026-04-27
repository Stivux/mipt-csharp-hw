namespace CarDescriber;

public class ToyotaCar() : ACar("Toyota", 5, "Toyota Touch"), IMechanical, IGas
{
    public string FuelType => "бензин";
}