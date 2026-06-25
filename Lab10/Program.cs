
static (HashSet<int>, int) to_set(object input)
{
    HashSet<int> set;

    if (input is string str)
    {
        var numbers = str
            .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse);
        set = new HashSet<int>(numbers);
    }
    else if (input is List<int> list)
    {
        set = new HashSet<int>(list);
    }
    else if (input is int[] arr)
    {
        set = new HashSet<int>(arr);
    }
    else
    {
        throw new ArgumentException("Поддерживаются только string, List<int> или int[]");
    }

    return (set, set.Count);
}

Console.WriteLine("=== Задание 1: to_set() ===");
Console.WriteLine();

// Тест со строкой
Console.Write("Введите числа через пробел или запятую: ");
string str = Console.ReadLine()!;
var (set1, power1) = to_set(str);
Console.WriteLine($"Множество: {{{string.Join(", ", set1.OrderBy(x => x))}}}");
Console.WriteLine($"Мощность: {power1}");
Console.WriteLine();

// Тест со списком
List<int> list = new List<int> { 1, 2, 2, 3, 3, 3, 4, 5, 5 };
Console.WriteLine($"Исходный список: {string.Join(", ", list)}");
var (set2, power2) = to_set(list);
Console.WriteLine($"Множество: {{{string.Join(", ", set2.OrderBy(x => x))}}}");
Console.WriteLine($"Мощность: {power2}");



Console.WriteLine("=== Задание 2: База продаж ===");
Console.WriteLine();

Console.Write("Введите количество записей: ");
int n = int.Parse(Console.ReadLine()!);

// Словарь: Покупатель -> (Товар -> Количество)
Dictionary<string, Dictionary<string, int>> sales = new Dictionary<string, Dictionary<string, int>>();

Console.WriteLine("Введите записи в формате: Покупатель товар количество");
for (int i = 0; i < n; i++)
{
    string s = Console.ReadLine()!;
    string[] parts = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    string buyer = parts[0];
    string product = parts[1];
    int quantity = int.Parse(parts[2]);

    // Если покупателя ещё нет — добавляем
    if (!sales.ContainsKey(buyer))
    {
        sales[buyer] = new Dictionary<string, int>();
    }

    // Если товара ещё нет у этого покупателя — добавляем, иначе суммируем
    if (!sales[buyer].ContainsKey(product))
    {
        sales[buyer][product] = quantity;
    }
    else
    {
        sales[buyer][product] += quantity;
    }
}

Console.WriteLine();
Console.WriteLine("=== Результат ===");

// Сортируем покупателей лексикографически
foreach (var buyer in sales.Keys.OrderBy(k => k))
{
    Console.WriteLine(buyer + ":");

    // Сортируем товары лексикографически
    foreach (var product in sales[buyer].Keys.OrderBy(k => k))
    {
        Console.WriteLine($"  {product} {sales[buyer][product]}");
    }
}