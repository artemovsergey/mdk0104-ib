namespace Practice04;

public class CriticalLoginEvent : LoginEvent
{
    public CriticalLoginEvent(string source, int severity, string user)
        : base(source, severity, user)
    {
    }

    public sealed override string Describe()
        => $"[КРИТИЧНО] {base.Describe()}";

    public sealed override int RiskScore() => base.RiskScore() + 10;
}
