namespace CarDescriber;

public class AudiCar() : ACar("Audi", 5, "MMI"), IGas, IAutomatic
{
    public string FuelType => "дизель";
}