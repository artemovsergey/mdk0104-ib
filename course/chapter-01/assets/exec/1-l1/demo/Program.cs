using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

string mode = args.Length > 0 ? args[0] : "all";

switch (mode)
{
    case "runtime":
        Runtime();
        break;
    case "hello":
        Hello();
        break;
    case "value-ref":
        ValueAndReference();
        break;
    case "types":
        Types();
        break;
    case "conversions":
        Conversions();
        break;
    case "strings":
        Strings();
        break;
    case "null":
        Nulls();
        break;
    default:
        Runtime();
        Hello();
        ValueAndReference();
        Types();
        Conversions();
        Strings();
        Nulls();
        break;
}

void Runtime()
{
    Console.WriteLine("Привет от .NET!");
    Console.WriteLine(RuntimeInformation.FrameworkDescription);
    Console.WriteLine($"Версия среды: {Environment.Version}");
}

void Hello()
{
    Console.WriteLine("Привет, мир!");
    int answer = 6 * 7;
    Console.WriteLine($"6 × 7 = {answer}");
}

void ValueAndReference()
{
    int a = 10;
    int b = a;
    b = 20;
    Console.WriteLine($"a = {a}, b = {b}");

    int[] first = { 1, 2, 3 };
    int[] second = first;
    second[0] = 99;
    Console.WriteLine($"first[0] = {first[0]}, second[0] = {second[0]}");

    object boxed = a;
    int unboxed = (int)boxed;
    Console.WriteLine($"boxed = {boxed}, unboxed = {unboxed}");
}

void Types()
{
    Console.WriteLine($"int:     {int.MinValue}..{int.MaxValue}");
    Console.WriteLine($"long:    {long.MinValue}..{long.MaxValue}");
    string maxDouble = double.MaxValue
        .ToString("E1", CultureInfo.InvariantCulture);
    Console.WriteLine($"double:  {maxDouble}");
    string maxDecimal = decimal.MaxValue
        .ToString(CultureInfo.InvariantCulture);
    Console.WriteLine($"decimal: {maxDecimal}");
    Console.WriteLine($"char:    0..{(int)char.MaxValue}");
    Console.WriteLine($"bool:    {true} или {false}");
    Console.WriteLine($"sizeof:  int={sizeof(int)}, long={sizeof(long)}");
    Console.WriteLine($"sizeof:  decimal={sizeof(decimal)}");

    double tenth = 0.1;
    double sum = tenth + 0.2;
    Console.WriteLine($"0.1 + 0.2 == 0.3: {sum == 0.3}");
    string sumText = sum.ToString("R", CultureInfo.InvariantCulture);
    Console.WriteLine($"0.1 + 0.2 = {sumText}");

    decimal tenthM = 0.1m;
    decimal sumM = tenthM + 0.2m;
    Console.WriteLine($"0.1m + 0.2m == 0.3m: {sumM == 0.3m}");
}

void Conversions()
{
    int count = 42;
    long widened = count;
    double average = 19.75;
    int truncated = (int)average;
    Console.WriteLine($"widened = {widened}, truncated = {truncated}");

    int max = int.MaxValue;
    Console.WriteLine($"max + 1 = {max + 1}");

    try
    {
        Console.WriteLine(checked(max + 1));
    }
    catch (OverflowException)
    {
        Console.WriteLine("checked: OverflowException");
    }

    int parsed = int.Parse("123");
    bool ok = int.TryParse("12x", out int bad);
    Console.WriteLine($"parsed = {parsed}, ok = {ok}, bad = {bad}");

    try
    {
        int.Parse("12x");
    }
    catch (FormatException)
    {
        Console.WriteLine("int.Parse(\"12x\"): FormatException");
    }
}

void Strings()
{
    string s = "C#";
    s += " и .NET";
    Console.WriteLine(s);

    string greeting = "Привет";
    Console.WriteLine($"Длина «{greeting}»: {greeting.Length}");

    var builder = new StringBuilder();
    for (int n = 1; n <= 3; n++)
    {
        builder.Append(n).Append(' ');
    }
    Console.WriteLine(builder.ToString().TrimEnd());

    double pi = Math.PI;
    Console.WriteLine(pi.ToString("F2", CultureInfo.InvariantCulture));
    Console.WriteLine(pi.ToString("F2", CultureInfo.GetCultureInfo("ru-RU")));

    double ruPi = double.Parse("3,14", CultureInfo.GetCultureInfo("ru-RU"));
    bool invariantOk = double.TryParse(
        "3,14", CultureInfo.InvariantCulture, out double invariantValue);
    Console.WriteLine(
        $"ru: {ruPi}, invariant: {invariantOk} -> {invariantValue}");

    string path = @"C:\temp\file.txt";
    Console.WriteLine(path);
}

void Nulls()
{
    int? maybe = null;
    string maybeText = maybe.HasValue
        ? maybe.Value.ToString()
        : "нет значения";
    Console.WriteLine(maybeText);
    maybe = 42;
    Console.WriteLine(maybe ?? -1);

    string? text = null;
    Console.WriteLine(text?.Length ?? 0);

    int zero = default;
    bool flag = default;
    Console.WriteLine($"default: int={zero}, bool={flag}");

    string? name = null;
    try
    {
        Console.WriteLine(name!.Length);
    }
    catch (NullReferenceException)
    {
        Console.WriteLine("NullReferenceException на name!.Length");
    }
}
