string? input;

if (args.Length > 0)
{
    input = string.Join(",", args);
}
else
{
    Console.WriteLine("Bitte eine komma-separierte Liste von Zahlen eingeben:");
    input = Console.ReadLine();
}

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Keine Eingabe erhalten.");
    return;
}

var numbers = new List<int>();
foreach (var part in input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
{
    if (int.TryParse(part, out var value))
    {
        numbers.Add(value);
    }
    else
    {
        Console.WriteLine($"Ungueltige Zahl: '{part}'");
        return;
    }
}

if (numbers.Count == 0)
{
    Console.WriteLine("Keine gueltigen Zahlen gefunden.");
    return;
}

var array = numbers.ToArray();
Process(array, 0, array.Length - 1);

Console.WriteLine("Ergebnis: " + string.Join(", ", array));

static void Process(int[] arr, int left, int right)
{
    if (left >= right)
    {
        return;
    }

    var index = Arrange(arr, left, right);
    Process(arr, left, index - 1);
    Process(arr, index + 1, right);
}

static int Arrange(int[] arr, int left, int right)
{
    var reference = arr[right];
    var i = left - 1;

    for (var j = left; j < right; j++)
    {
        if (arr[j] <= reference)
        {
            i++;
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }

    (arr[i + 1], arr[right]) = (arr[right], arr[i + 1]);
    return i + 1;
}
