namespace Practice05;

public interface ISecurityCheck
{
    string Name { get; }

    string Target { get; }

    bool Run();

    string Describe();
}
