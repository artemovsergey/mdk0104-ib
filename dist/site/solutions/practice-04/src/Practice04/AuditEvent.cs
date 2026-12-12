namespace Practice04;

public abstract class AuditEvent
{
    protected AuditEvent(string source, int severity)
    {
        Source = source;
        Severity = severity;
    }

    public string Source { get; }

    public int Severity { get; }

    protected string Level => Severity >= 8 ? "высокая" : "обычная";

    public virtual string Describe() => $"{Source}: важность {Severity}";

    public abstract int RiskScore();

    public override string ToString() => Describe();
}
