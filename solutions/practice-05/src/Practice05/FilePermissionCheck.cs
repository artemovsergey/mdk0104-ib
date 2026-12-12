namespace Practice05;

public class FilePermissionCheck : SecurityControl, IReportable
{
    public FilePermissionCheck(string target)
        : base("Права на файлы", target)
    {
    }

    public override int Weight => 3;

    public override bool Run()
    {
        if (Target.Length != 9)
        {
            throw new ArgumentException("нужны 9 символов прав", nameof(Target));
        }

        return Target[7] != 'w';
    }

    string IReportable.Describe() =>
        $"{Name}: {(Run() ? "безопасно" : "опасно")}";
}
