abstract class Loan
{
    protected Loan(string reader, int days)
    {
        Reader = reader;
        Days = days;
    }

    public string Reader { get; }
    public int Days { get; }

    public abstract decimal Fine();

    public string Contract()
    {
        return $"{Reader}: {Days} дн., штраф {Fine():F2} ₽";
    }
}

class ShortLoan : Loan
{
    public ShortLoan(string reader, int days) : base(reader, days)
    {
    }

    public override decimal Fine() => Days > 14 ? (Days - 14) * 10m : 0m;
}

class LongLoan : Loan
{
    public LongLoan(string reader, int days) : base(reader, days)
    {
    }

    public override decimal Fine() => Days > 30 ? (Days - 30) * 5m : 0m;
}

static class AbstractDemo
{
    public static void Run()
    {
        Loan[] loans = { new ShortLoan("Анна", 20), new LongLoan("Борис", 45) };
        foreach (Loan loan in loans)
        {
            Console.WriteLine(loan.Contract());
        }
    }
}
