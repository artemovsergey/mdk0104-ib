using Practice02;

Console.WriteLine("Оценки");
foreach (int score in new[] { 95, 80, 61, 12 })
{
    Console.WriteLine($"{score,3} -> {FlowControl.Verdict(score)}");
}

Console.WriteLine();
Console.WriteLine("Уровни события");
foreach (string level in new[] { "INFO", "WARN", "ERROR", "DEBUG" })
{
    Console.WriteLine(
        $"{level,-5}: {FlowControl.Severity(level)}, " +
        $"{FlowControl.SeverityExpression(level)}");
}

string[] levels = { "INFO", "WARN", "ERROR", "ERROR", "INFO" };

Console.WriteLine();
Console.WriteLine(
    $"ERROR в журнале: {FlowControl.CountLevel(levels, "ERROR")}");

string[] entries =
{
    "INFO старт",
    "WARN диск",
    "ERROR сеть",
    "FAIL вход",
    "INFO повтор",
};

Console.WriteLine(
    $"первый FAIL: индекс {FlowControl.FindFirstFailed(entries)}");
Console.WriteLine($"попыток до успеха: {FlowControl.RetryCount(5, 3)}");
Console.WriteLine($"ERROR-записей: {FlowControl.OnlyErrors(entries).Count}");

string[,] grid =
{
    { "web-01", "db-01" },
    { "app-01", "ERROR" },
    { "ERROR", "cache-01" },
};

Console.WriteLine();
(int row, int column) = FlowControl.FindHost(grid, "ERROR");
Console.WriteLine($"первый ERROR: строка {row}, столбец {column}");
Console.WriteLine($"строк с ошибкой: {FlowControl.CountRowsWithErrors(grid)}");
