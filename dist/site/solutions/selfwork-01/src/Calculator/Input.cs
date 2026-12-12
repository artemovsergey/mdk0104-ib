using System.Globalization;

namespace Calculator;

public static class Input
{
    public static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            if (text is null)
            {
                return 0;
            }

            string normalized = text.Trim().Replace(',', '.');
            if (double.TryParse(
                    normalized,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double value))
            {
                return value;
            }

            Console.WriteLine("Это не число. Пример: 12,5 или -3");
        }
    }

    public static int ReadMenuChoice(int min, int max)
    {
        while (true)
        {
            Console.Write("Выберите пункт: ");
            string? text = Console.ReadLine();
            if (text is null)
            {
                return min;
            }

            if (int.TryParse(text, out int choice) &&
                choice >= min && choice <= max)
            {
                return choice;
            }

            Console.WriteLine($"Введите число от {min} до {max}.");
        }
    }
}
