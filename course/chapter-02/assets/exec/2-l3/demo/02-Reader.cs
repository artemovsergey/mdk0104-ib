class Reader
{
    private decimal lateFee;

    public Reader(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public decimal LateFee
    {
        get => lateFee;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            lateFee = value;
        }
    }

    public void Charge(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }
        LateFee += amount;
    }

    public void Pay(decimal amount) => LateFee -= amount;
}

static class EncapsulationDemo
{
    public static void Run()
    {
        Reader reader = new Reader("Анна");
        reader.Charge(120);
        reader.Charge(80);
        Console.WriteLine($"{reader.Name}: долг {reader.LateFee}");

        reader.Pay(50);
        Console.WriteLine($"{reader.Name}: долг {reader.LateFee}");

        try
        {
            reader.Charge(-10);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Charge(-10): исключение");
        }
    }
}
