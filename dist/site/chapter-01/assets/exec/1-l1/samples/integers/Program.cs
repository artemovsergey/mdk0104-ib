Console.WriteLine($"int: {sizeof(int)} байта");
Console.WriteLine($"{int.MinValue}..{int.MaxValue}");
Console.WriteLine($"long: {sizeof(long)} байт");
Console.WriteLine($"{long.MinValue}..{long.MaxValue}");
string range = $"{byte.MinValue}..{byte.MaxValue}";
Console.WriteLine($"byte: {sizeof(byte)} байт, {range}");

int items = 7;
Console.WriteLine(items / 2);
Console.WriteLine(items % 2);
Console.WriteLine(items / 2.0);

int max = int.MaxValue;
Console.WriteLine(max + 1);

try
{
    Console.WriteLine(checked(max + 1));
}
catch (OverflowException)
{
    Console.WriteLine("OverflowException");
}
