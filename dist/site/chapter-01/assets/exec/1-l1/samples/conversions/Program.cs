int count = 5;
long wide = count;
Console.WriteLine(wide);

double d = 3.9;
int truncated = (int)d;
Console.WriteLine(truncated);

Console.WriteLine(Convert.ToInt32(2.5));
Console.WriteLine(Convert.ToInt32(3.5));

int parsed = int.Parse("42");
Console.WriteLine(parsed + 1);

bool ok = int.TryParse("сорок", out int bad);
Console.WriteLine($"{ok} {bad}");

int big = 300;
byte small = unchecked((byte)big);
Console.WriteLine(small);

try
{
    byte strict = checked((byte)big);
    Console.WriteLine(strict);
}
catch (OverflowException)
{
    Console.WriteLine("OverflowException");
}
