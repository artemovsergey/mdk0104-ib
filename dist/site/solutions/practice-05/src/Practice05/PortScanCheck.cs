namespace Practice05;

public class PortScanCheck : ISecurityCheck, IDeepScan
{
    private readonly int[] forbiddenPorts;

    public PortScanCheck(string target, params int[] forbiddenPorts)
    {
        Target = target;
        this.forbiddenPorts = forbiddenPorts;
    }

    public string Name => "Сканирование портов";

    public string Target { get; }

    public int Depth => 2;

    public bool Run()
    {
        string[] parts = Target.Split(
            ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (string part in parts)
        {
            if (int.TryParse(part, out int port) && forbiddenPorts.Contains(port))
            {
                return false;
            }
        }

        return true;
    }

    public string Describe() => $"{Name}: {Target}";
}
