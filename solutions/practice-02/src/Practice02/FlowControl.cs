namespace Practice02;

public static class FlowControl
{
    public static string Verdict(int score)
    {
        if (score >= 90)
        {
            return "отлично";
        }
        else if (score >= 75)
        {
            return "хорошо";
        }
        else if (score >= 60)
        {
            return "удовлетворительно";
        }

        return "неудовлетворительно";
    }

    public static string Severity(string level)
    {
        switch (level)
        {
            case "INFO":
                return "информация";
            case "WARN":
                return "предупреждение";
            case "ERROR":
                return "ошибка";
            default:
                return "неизвестный уровень";
        }
    }

    public static string SeverityExpression(string level) =>
        level switch
        {
            "INFO" => "информация",
            "WARN" => "предупреждение",
            "ERROR" => "ошибка",
            _ => "неизвестный уровень",
        };

    public static int CountLevel(IReadOnlyList<string> levels, string target)
    {
        int count = 0;
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i] == target)
            {
                count++;
            }
        }

        return count;
    }

    public static int FindFirstFailed(IReadOnlyList<string> entries)
    {
        int index = 0;
        int found = -1;
        while (index < entries.Count)
        {
            if (entries[index].Contains("FAIL", StringComparison.Ordinal))
            {
                found = index;
                break;
            }

            index++;
        }

        return found;
    }

    public static int RetryCount(int maxAttempts, int successAt)
    {
        int attempt = 0;
        do
        {
            attempt++;
        }
        while (attempt < successAt && attempt < maxAttempts);

        return attempt;
    }

    public static List<string> OnlyErrors(IReadOnlyList<string> entries)
    {
        List<string> result = new();
        foreach (string entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry))
            {
                continue;
            }

            if (!entry.StartsWith("ERROR", StringComparison.Ordinal))
            {
                continue;
            }

            result.Add(entry);
        }

        return result;
    }

    public static (int Row, int Column) FindHost(string[,] grid, string target)
    {
        for (int row = 0; row < grid.GetLength(0); row++)
        {
            for (int column = 0; column < grid.GetLength(1); column++)
            {
                if (grid[row, column] == target)
                {
                    return (row, column);
                }
            }
        }

        return (-1, -1);
    }

    public static int CountRowsWithErrors(string[,] grid)
    {
        int rows = 0;
        for (int row = 0; row < grid.GetLength(0); row++)
        {
            bool hasError = false;
            for (int column = 0; column < grid.GetLength(1); column++)
            {
                if (grid[row, column] == "ERROR")
                {
                    hasError = true;
                    break;
                }
            }

            if (hasError)
            {
                rows++;
            }
        }

        return rows;
    }
}
