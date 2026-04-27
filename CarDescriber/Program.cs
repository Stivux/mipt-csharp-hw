using CarDescriber;

class Program
{
    static void Main(string[] args)
    {
        var names = string.Join(", ", Enum.GetNames<CarType>());
        while (true)
        {
            Console.Write($"Введите марку автомобиля ({names}) или done для остановки ввода: ");
            var input = Console.ReadLine();
            if (input?.ToLower() == "done") break;
            
            if (Enum.TryParse(input, true, out CarType type) && !int.TryParse(input, out _))
            {
                try
                {
                    var car = CarFactory.CreateCar(type);
                    Console.WriteLine(car.GetDescription());
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Такая марка пока не поддерживается. Возможные варианты: {names}");
            }
        }
    }
}