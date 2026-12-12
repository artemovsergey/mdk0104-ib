namespace Practice05;

public class PasswordPolicyCheck : ISecurityCheck, IReportable, IDeepScan
{
    private bool? lastResult;

    public PasswordPolicyCheck(string target) => Target = target;

    public string Name => "Политика паролей";

    public string Target { get; }

    public int Depth => 1;

    public bool Run()
    {
        lastResult = Target.Length >= 8 && Target.Any(char.IsDigit);
        return lastResult.Value;
    }

    public string Describe() => $"{Name}: минимум 8 символов и цифра";

    string IDeepScan.Summary() => $"{Name}: глубина {Depth}, свой отчёт";

    string IReportable.Describe() =>
        lastResult is null
            ? $"{Name}: проверка не запускалась"
            : $"{Name}: {(lastResult.Value ? "пройдена" : "нарушение")}";
}
