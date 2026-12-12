string mode = args.Length > 0 ? args[0] : "all";

switch (mode)
{
    case "branch":
        Branch();
        break;
    case "switch":
        SwitchDemo();
        break;
    case "loops":
        Loops();
        break;
    case "foreach":
        ForEachDemo();
        break;
    case "jump":
        Jump();
        break;
    case "arrays":
        ArraysAndLists();
        break;
    case "dictionary":
        Dictionaries();
        break;
    case "choose":
        Choose();
        break;
    default:
        Branch();
        SwitchDemo();
        Loops();
        ForEachDemo();
        Jump();
        ArraysAndLists();
        Dictionaries();
        Choose();
        break;
}

void Branch()
{
    int score = 78;
    if (score >= 90)
    {
        Console.WriteLine("оценка: отлично");
    }
    else if (score >= 70)
    {
        Console.WriteLine("оценка: хорошо");
    }
    else
    {
        Console.WriteLine("оценка: надо повторить");
    }

    string verdict = score >= 60 ? "зачёт" : "незачёт";
    Console.WriteLine($"вердикт: {verdict}");
}

void SwitchDemo()
{
    int day = 3;
    switch (day)
    {
        case 1:
        case 2:
        case 3:
        case 4:
        case 5:
            Console.WriteLine("рабочий день");
            break;
        case 6:
        case 7:
            Console.WriteLine("выходной");
            break;
        default:
            Console.WriteLine("неизвестный день");
            break;
    }

    string kind = day switch
    {
        1 or 2 or 3 or 4 or 5 => "рабочий день",
        6 or 7 => "выходной",
        _ => "неизвестный день",
    };
    Console.WriteLine($"switch-выражение: {kind}");
}

void Loops()
{
    int sum = 0;
    for (int i = 1; i <= 5; i++)
    {
        sum += i;
    }
    Console.WriteLine($"for: 1+2+3+4+5 = {sum}");

    int n = 3;
    int factorial = 1;
    while (n > 1)
    {
        factorial *= n;
        n--;
    }
    Console.WriteLine($"while: 3! = {factorial}");

    int attempts = 0;
    do
    {
        attempts++;
    } while (attempts < 3);
    Console.WriteLine($"do-while: попыток {attempts}");
}

void ForEachDemo()
{
    string[] names = { "Анна", "Борис", "Вера" };
    foreach (string name in names)
    {
        Console.WriteLine($"привет, {name}");
    }

    int[] numbers = { 4, 8, 15, 16, 23, 42 };
    int evenCount = 0;
    foreach (int number in numbers)
    {
        if (number % 2 == 0)
        {
            evenCount++;
        }
    }
    Console.WriteLine($"чётных: {evenCount}");
}

void Jump()
{
    for (int i = 1; i <= 10; i++)
    {
        if (i == 3)
        {
            continue;
        }
        if (i == 6)
        {
            break;
        }
        Console.Write($"{i} ");
    }
    Console.WriteLine();

    for (int row = 1; row <= 3; row++)
    {
        for (int col = 1; col <= 3; col++)
        {
            if (col == 2)
            {
                break;
            }
            Console.WriteLine($"row {row}, col {col}");
        }
    }
}

void ArraysAndLists()
{
    int[] scores = new int[3];
    scores[0] = 90;
    scores[1] = 75;
    scores[2] = 88;
    Console.WriteLine($"массив: длина {scores.Length}, сумма {scores.Sum()}");

    try
    {
        scores[3] = 100;
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine("IndexOutOfRangeException: индексы 0..2");
    }

    List<string> todo = new List<string>();
    todo.Add("прочитать лекцию");
    todo.Add("сделать практику");
    todo.Insert(0, "повторить типы");
    todo.Remove("сделать практику");
    Console.WriteLine($"список: {todo.Count} элемента");
    foreach (string item in todo)
    {
        Console.WriteLine($"- {item}");
    }
}

void Dictionaries()
{
    Dictionary<string, int> visits = new Dictionary<string, int>();
    visits["Анна"] = 3;
    visits["Борис"] = 1;
    visits["Анна"] = visits["Анна"] + 1;
    Console.WriteLine($"Анна: {visits["Анна"]}, пар: {visits.Count}");

    if (visits.TryGetValue("Вера", out int veraVisits))
    {
        Console.WriteLine($"Вера: {veraVisits}");
    }
    else
    {
        Console.WriteLine("Веры в словаре нет: TryGetValue = false");
    }

    try
    {
        visits.Add("Анна", 10);
    }
    catch (ArgumentException)
    {
        Console.WriteLine("ArgumentException: ключ уже есть");
    }

    foreach (string key in visits.Keys.OrderBy(key => key))
    {
        Console.WriteLine($"{key}: {visits[key]}");
    }
}

void Choose()
{
    string text = "кот собака кот кот";
    Dictionary<string, int> frequency = new Dictionary<string, int>();
    foreach (string word in text.Split(' '))
    {
        frequency[word] = frequency.TryGetValue(word, out int count)
            ? count + 1
            : 1;
    }

    foreach (KeyValuePair<string, int> pair in
        frequency.OrderByDescending(item => item.Value))
    {
        Console.WriteLine($"{pair.Key}: {pair.Value}");
    }

    List<string> unique = new List<string>();
    foreach (string word in text.Split(' '))
    {
        if (!unique.Contains(word))
        {
            unique.Add(word);
        }
    }
    Console.WriteLine($"уникальных через List: {unique.Count}");
}
