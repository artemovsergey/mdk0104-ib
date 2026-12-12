class LoanService
{
    private readonly INotifier notifier;

    public LoanService(INotifier notifier)
    {
        this.notifier = notifier;
    }

    public void Issue(string reader, string bookTitle)
    {
        notifier.Send($"{reader}: выдана «{bookTitle}»");
    }
}

class LoudNotifier : INotifier
{
    public string Channel => "test";

    public void Send(string text) => Console.WriteLine($"!!! {text}");
}

static class CompositionDemo
{
    public static void Run()
    {
        LoanService email = new LoanService(new EmailNotifier());
        email.Issue("Анна", "CLR via C#");

        LoanService sms = new LoanService(new SmsNotifier());
        sms.Issue("Борис", "C# in Depth");

        LoanService test = new LoanService(new LoudNotifier());
        test.Issue("Вера", "Каталог");
    }
}
