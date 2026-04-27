namespace CollectionUtils;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Distinct<int>:");
        var ints = new List<int> { 2, 2, 1, 3, 1, 4 };
        var distinctInts = CollectionUtils.Distinct(ints);
        Console.WriteLine(string.Join(", ", distinctInts));

        Console.WriteLine("\nDistinct<string>:");
        var words = new List<string> { "apple", "banana", "apple", "pear", "banana", "kiwi" };
        var distinctWords = CollectionUtils.Distinct(words);
        Console.WriteLine(string.Join(", ", distinctWords));

        Console.WriteLine("\nGroupBy word length:");
        var grouped = CollectionUtils.GroupBy(words, word => word.Length);
        foreach (var kvp in grouped)
        {
            Console.WriteLine($"Length {kvp.Key}: {string.Join(", ", kvp.Value)}");
        }

        Console.WriteLine("\nMerge dictionaries with sum resolver:");
        var firstCounts = new Dictionary<string, int>
        {
            ["apple"] = 2,
            ["banana"] = 3,
            ["orange"] = 1
        };
        var secondCounts = new Dictionary<string, int>
        {
            ["banana"] = 1,
            ["kiwi"] = 4,
            ["apple"] = 5
        };
        var mergedCounts = CollectionUtils.Merge(firstCounts, secondCounts, (left, right) => left + right);
        foreach (var kvp in mergedCounts)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine("\nMaxBy product price:");
        var products = new List<Product>
        {
            new("Laptop", 1500m),
            new("Mouse", 25m),
            new("Monitor", 300m),
            new("Keyboard", 80m)
        };
        var mostExpensive = CollectionUtils.MaxBy(products, product => product.Price);
        Console.WriteLine(mostExpensive);
    }
}
