string group = "ИБ-243";
Console.WriteLine($"Группа {group}");

string a = "hello";
string b = "h";
b += "ello";
Console.WriteLine(a == b);
Console.WriteLine(object.ReferenceEquals(a, b));

string text = "кот";
string upper = text.ToUpperInvariant();
Console.WriteLine(text);
Console.WriteLine(upper);

char letter = 'Я';
Console.WriteLine($"{(int)letter} {char.IsLetter(letter)}");
