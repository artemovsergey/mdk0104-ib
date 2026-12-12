namespace Practice04;

public class LoginEvent : AuditEvent
{
    public LoginEvent(string source, int severity, string user)
        : base(source, severity)
    {
        User = user;
    }

    public string User { get; }

    public override string Describe()
        => $"{base.Describe()}, вход {User} ({Level})";

    public override int RiskScore() => Severity * 2;
}
