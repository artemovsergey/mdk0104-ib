namespace Practice04;

public class FileAccessEvent : AuditEvent
{
    public FileAccessEvent(string source, int severity, string path)
        : base(source, severity)
    {
        Path = path;
    }

    public string Path { get; }

    public override string Describe()
        => $"{base.Describe()}, файл {Path} ({Level})";

    public override int RiskScore() => Severity + 3;
}
