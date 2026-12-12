interface INotifier
{
    string Channel { get; }
    void Send(string text);
}

class EmailNotifier : INotifier
{
    public string Channel => "email";

    public void Send(string text)
        => Console.WriteLine($"[email] {text}");
}

class SmsNotifier : INotifier
{
    public string Channel => "sms";

    public void Send(string text)
        => Console.WriteLine($"[sms] {text}");
}

static class InterfaceDemo
{
    public static void Run()
    {
        INotifier[] notifiers = { new EmailNotifier(), new SmsNotifier() };
        foreach (INotifier notifier in notifiers)
        {
            notifier.Send($"книга доступна ({notifier.Channel})");
        }
    }
}
