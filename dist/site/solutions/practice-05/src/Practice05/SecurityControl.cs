namespace Practice05;

public abstract class SecurityControl : ISecurityCheck
{
    protected SecurityControl(string name, string target)
    {
        Name = name;
        Target = target;
    }

    public string Name { get; }

    public string Target { get; }

    public abstract int Weight { get; }

    public abstract bool Run();

    public string Describe() => $"{Name}: вес {Weight}";

    public string Verdict() => Run() ? "OK" : "ALERT";
}
