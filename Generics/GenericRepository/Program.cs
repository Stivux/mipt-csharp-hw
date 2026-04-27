namespace GenericRepository;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = [];

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item, nameof(item));

        if (!_items.TryAdd(item.Id, item))
            throw new InvalidOperationException($"Item with Id {item.Id} already exists.");

    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        return _items.TryGetValue(id, out var item) ? item : default;
    }

    public IReadOnlyList<T> GetAll()
    {
        return _items.Values.ToList();
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate, nameof(predicate));

        return _items.Values.Where(item => predicate(item)).ToList();
    }
}

public record Product(int Id, string Name, decimal Price) : IEntity;
public record User(int Id, string Name, string Role) : IEntity;

public static class Program
{
    public static void Main()
    {
        var productRepo = new Repository<Product>();
        var userRepo = new Repository<User>();

        productRepo.Add(new Product(1, "Laptop", 1500));
        productRepo.Add(new Product(2, "Keyboard", 80));
        productRepo.Add(new Product(3, "Monitor", 1200));

        userRepo.Add(new User(1, "Alice", "Admin"));
        userRepo.Add(new User(2, "Bob", "Customer"));

        Console.WriteLine($"Products count: {productRepo.Count}");
        Console.WriteLine($"Users count: {userRepo.Count}");

        var product = productRepo.GetById(1);
        Console.WriteLine(product is not null
            ? $"Found product: {product.Name} (Id={product.Id}, Price={product.Price})"
            : "Product not found");

        var missingProduct = productRepo.GetById(99);
        Console.WriteLine(missingProduct is null ? "Product 99 not found" : "Product 99 found");

        var expensiveProducts = productRepo.Find(p => p.Price > 1000);
        Console.WriteLine("Expensive products (>1000):");
        foreach (var expensiveProduct in expensiveProducts)
        {
            Console.WriteLine($"- {expensiveProduct.Name} (Id={expensiveProduct.Id}, Price={expensiveProduct.Price})");
        }

        Console.WriteLine("Trying to add duplicate product with Id 1...");

        try
        {
            productRepo.Add(new Product(1, "Duplicate Laptop", 1600));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Caught expected exception: {ex.Message}");
        }

        Console.WriteLine("Removing product with Id 2...");
        if (productRepo.Remove(2))
        {
            Console.WriteLine("Product removed.");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }

        Console.WriteLine($"Products count after remove: {productRepo.Count}");

        Console.WriteLine("All users:");
        foreach (var user in userRepo.GetAll())
        {
            Console.WriteLine($"- {user.Name} (Id={user.Id}, Role={user.Role})");
        }
    }
}
