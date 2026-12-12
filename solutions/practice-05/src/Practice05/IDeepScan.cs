namespace Practice05;

public interface IDeepScan : ISecurityCheck
{
    int Depth { get; }

    string Summary() => $"{Name}: глубина {Depth}";
}
