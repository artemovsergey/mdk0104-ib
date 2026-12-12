using System.Globalization;
using Calculator;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

List<string> history = new List<string>();

while (true)
{
    PrintMenu();
    int choice = Input.ReadMenuChoice(0, 8);

    if (choice == 0)
    {
        Console.WriteLine("До встречи!");
        break;
    }

    if (choice == 8)
    {
        PrintHistory(history);
        continue;
    }

    if (choice == 5)
    {
        double value = Input.ReadNumber("Число: ");
        string rootLine = Operations.TrySquareRoot(value, out double root)
            ? $"√{value} = {root}"
            : "Ошибка: корень из отрицательного числа";
        Console.WriteLine(rootLine);
        history.Add(rootLine);
        continue;
    }

    double left = Input.ReadNumber("Первое число: ");
    double right = Input.ReadNumber("Второе число: ");

    string line = choice switch
    {
        1 => Format(left, "+", right, Operations.Add(left, right)),
        2 => Format(left, "-", right, Operations.Subtract(left, right)),
        3 => Format(left, "*", right, Operations.Multiply(left, right)),
        4 => Operations.TryDivide(left, right, out double quotient)
            ? Format(left, "/", right, quotient)
            : "Ошибка: деление на ноль невозможно",
        _ => "Неизвестная операция",
    };

    Console.WriteLine(line);
    history.Add(line);
}

static string Format(double left, string op, double right, double result) =>
    $"{left} {op} {right} = {result}";

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Консольный калькулятор ===");
    Console.WriteLine("1. Сложение");
    Console.WriteLine("2. Вычитание");
    Console.WriteLine("3. Умножение");
    Console.WriteLine("4. Деление");
    Console.WriteLine("5. Корень");
    Console.WriteLine("8. История");
    Console.WriteLine("0. Выход");
}

static void PrintHistory(List<string> history)
{
    if (history.Count == 0)
    {
        Console.WriteLine("История пуста.");
        return;
    }

    Console.WriteLine("Последние операции:");
    int start = Math.Max(0, history.Count - 5);
    for (int i = start; i < history.Count; i++)
    {
        Console.WriteLine($"  {history[i]}");
    }
}
