namespace Practice03;

public class BackupJob : IEquatable<BackupJob>
{
    private static int created;
    private int durationMinutes;

    public BackupJob(string name)
        : this(name, 30)
    {
    }

    public BackupJob(string name, int durationMinutes)
    {
        Name = name;
        DurationMinutes = durationMinutes;
        Target = "local";
        created++;
    }

    public string Name { get; }

    public string Target { get; init; }

    public int DurationMinutes
    {
        get => durationMinutes;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            durationMinutes = value;
        }
    }

    public static int Created => created;

    public bool IsLong => DurationMinutes >= 60;

    public void Extend(int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes));
        }

        DurationMinutes += minutes;
    }

    public static BackupJob CreateQuick(string name) => new(name, 5);

    public override string ToString() =>
        $"{Name}: {DurationMinutes} мин, цель {Target}";

    public bool Equals(BackupJob? other)
    {
        if (other is null)
        {
            return false;
        }

        return Name == other.Name
            && DurationMinutes == other.DurationMinutes
            && Target == other.Target;
    }

    public override bool Equals(object? obj) => Equals(obj as BackupJob);

    public override int GetHashCode() =>
        HashCode.Combine(Name, DurationMinutes, Target);
}
