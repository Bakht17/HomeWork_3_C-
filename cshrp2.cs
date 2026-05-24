using System;
using System.Collections.Generic;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();

    public int Count
    {
        get { return _items.Count; }
    }

    public void Add(T item)
    {
        if (_items.ContainsKey(item.Id))
        {
            throw new InvalidOperationException($"Элемент с Id = {item.Id} уже существует.");
        }

        _items.Add(item.Id, item);
    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_items.TryGetValue(id, out T? item))
        {
            return item;
        }

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        List<T> result = new List<T>();

        foreach (KeyValuePair<int, T> pair in _items)
        {
            result.Add(pair.Value);
        }

        return result;
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        List<T> result = new List<T>();

        foreach (KeyValuePair<int, T> pair in _items)
        {
            if (predicate(pair.Value))
            {
                result.Add(pair.Value);
            }
        }

        return result;
    }
}

public class Product : IEntity
{
    public int Id { get; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Product: Id={Id}, Name={Name}, Price={Price}";
    }
}

public class User : IEntity
{
    public int Id { get; }
    public string Name { get; set; }
    public int Age { get; set; }

    public User(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"User: Id={Id}, Name={Name}, Age={Age}";
    }
}

public static class CollectionUtils
{
    // 1. Вернуть новый список без дубликатов, сохраняя порядок первых вхождений.
    public static List<T> Distinct<T>(List<T> source)
    {
        List<T> result = new List<T>();
        HashSet<T> seen = new HashSet<T>();

        foreach (T item in source)
        {
            if (!seen.Contains(item))
            {
                seen.Add(item);
                result.Add(item);
            }
        }

        return result;
    }

    // 2. Сгруппировать элементы по ключу, возвращаемому селектором.
    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        Dictionary<TKey, List<TValue>> result = new Dictionary<TKey, List<TValue>>();

        foreach (TValue item in source)
        {
            TKey key = keySelector(item);

            if (!result.ContainsKey(key))
            {
                result[key] = new List<TValue>();
            }

            result[key].Add(item);
        }

        return result;
    }

    // 3. Объединить два словаря. При конфликте ключей применить resolver.
    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        Dictionary<TKey, TValue> result = new Dictionary<TKey, TValue>();

        foreach (KeyValuePair<TKey, TValue> pair in first)
        {
            result[pair.Key] = pair.Value;
        }

        foreach (KeyValuePair<TKey, TValue> pair in second)
        {
            if (result.ContainsKey(pair.Key))
            {
                result[pair.Key] = conflictResolver(result[pair.Key], pair.Value);
            }
            else
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    // 4. Найти элемент с максимальным значением селектора.
    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source.Count == 0)
        {
            throw new InvalidOperationException("Коллекция пуста.");
        }

        T maxItem = source[0];
        TKey maxKey = selector(maxItem);

        for (int i = 1; i < source.Count; i++)
        {
            T currentItem = source[i];
            TKey currentKey = selector(currentItem);

            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxItem = currentItem;
                maxKey = currentKey;
            }
        }

        return maxItem;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("========== Задача 1. Repository<T> ==========");
        TestRepository();

        Console.WriteLine();
        Console.WriteLine("========== Задача 2. CollectionUtils ==========");
        TestCollectionUtils();
    }

    private static void TestRepository()
    {
        Repository<Product> productRepository = new Repository<Product>();

        productRepository.Add(new Product(1, "Laptop", 120000));
        productRepository.Add(new Product(2, "Mouse", 900));
        productRepository.Add(new Product(3, "Keyboard", 3500));

        Console.WriteLine("Все продукты:");
        PrintList(productRepository.GetAll());

        Console.WriteLine($"Количество продуктов: {productRepository.Count}");

        Product? product = productRepository.GetById(1);
        Console.WriteLine("Поиск продукта по Id = 1:");
        Console.WriteLine(product == null ? "Не найден" : product.ToString());

        Console.WriteLine("Продукты дороже 1000:");
        IReadOnlyList<Product> expensiveProducts = productRepository.Find(p => p.Price > 1000);
        PrintList(expensiveProducts);

        Console.WriteLine("Попытка добавить дубликат Id = 1:");
        try
        {
            productRepository.Add(new Product(1, "Duplicate Laptop", 100000));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка обработана: {ex.Message}");
        }

        bool removed = productRepository.Remove(2);
        Console.WriteLine($"Удаление продукта с Id = 2: {removed}");

        Console.WriteLine("Продукты после удаления:");
        PrintList(productRepository.GetAll());

        Repository<User> userRepository = new Repository<User>();

        userRepository.Add(new User(1, "Ivan", 20));
        userRepository.Add(new User(2, "Anna", 25));
        userRepository.Add(new User(3, "Petr", 17));

        Console.WriteLine("\nВсе пользователи:");
        PrintList(userRepository.GetAll());

        Console.WriteLine("Пользователи старше 18:");
        IReadOnlyList<User> adultUsers = userRepository.Find(u => u.Age >= 18);
        PrintList(adultUsers);
    }

    private static void TestCollectionUtils()
    {
        List<int> numbers = new List<int> { 1, 2, 2, 3, 1, 4, 5, 4 };
        List<int> distinctNumbers = CollectionUtils.Distinct(numbers);

        Console.WriteLine("Distinct для int:");
        PrintList(distinctNumbers);

        List<string> names = new List<string> { "Bob", "Alice", "Bob", "Tom", "Alice" };
        List<string> distinctNames = CollectionUtils.Distinct(names);

        Console.WriteLine("Distinct для string:");
        PrintList(distinctNames);

        List<string> words = new List<string> { "cat", "dog", "apple", "car", "table", "sun" };
        Dictionary<int, List<string>> groupedWords = CollectionUtils.GroupBy(words, word => word.Length);

        Console.WriteLine("GroupBy: слова по длине:");
        PrintDictionaryOfLists(groupedWords);

        Dictionary<string, int> firstCounters = new Dictionary<string, int>
        {
            { "apple", 2 },
            { "banana", 1 },
            { "orange", 3 }
        };

        Dictionary<string, int> secondCounters = new Dictionary<string, int>
        {
            { "apple", 4 },
            { "kiwi", 5 },
            { "orange", 1 }
        };

        Dictionary<string, int> mergedCounters = CollectionUtils.Merge(
            firstCounters,
            secondCounters,
            (firstValue, secondValue) => firstValue + secondValue);

        Console.WriteLine("Merge: объединение словарей счётчиков:");
        PrintDictionary(mergedCounters);

        List<Product> products = new List<Product>
        {
            new Product(1, "Phone", 70000),
            new Product(2, "Monitor", 25000),
            new Product(3, "PC", 150000)
        };

        Product maxProduct = CollectionUtils.MaxBy(products, product => product.Price);
        Console.WriteLine("Самый дорогой продукт:");
        Console.WriteLine(maxProduct);
    }

    private static void PrintList<T>(IEnumerable<T> items)
    {
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }

    private static void PrintDictionary<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        foreach (KeyValuePair<TKey, TValue> pair in dictionary)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }

    private static void PrintDictionaryOfLists<TKey, TValue>(Dictionary<TKey, List<TValue>> dictionary) where TKey : notnull
    {
        foreach (KeyValuePair<TKey, List<TValue>> pair in dictionary)
        {
            Console.Write($"{pair.Key}: ");

            for (int i = 0; i < pair.Value.Count; i++)
            {
                Console.Write(pair.Value[i]);

                if (i < pair.Value.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
        }
    }
}
