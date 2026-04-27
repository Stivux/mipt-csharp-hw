namespace CarDescriber;

public class TeslaCar() : ACar("Tesla", 5, "Model S OS"), IElectric, IAutomatic
{
    public int BatteryCapacity => 75;
}