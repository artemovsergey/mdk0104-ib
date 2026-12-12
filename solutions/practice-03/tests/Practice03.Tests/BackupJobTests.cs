namespace Practice03.Tests;

public class BackupJobTests
{
    [Fact]
    public void Constructor_ZapominaetImya()
    {
        BackupJob job = new("Копия журнала");

        Assert.Equal("Копия журнала", job.Name);
    }

    [Fact]
    public void Constructor_BezDlitelnosti_StavitTridtsat()
    {
        BackupJob job = new("Копия журнала");

        Assert.Equal(30, job.DurationMinutes);
    }

    [Fact]
    public void Constructor_SDlitelnostyu_ZapominaetZnachenie()
    {
        BackupJob job = new("Копия базы", 90);

        Assert.Equal(90, job.DurationMinutes);
    }
}

public class BackupJobValidationTests
{
    [Fact]
    public void Constructor_OtritsatelnayaDlitelnostBrosaetIsklyuchenie()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BackupJob("Ошибка", -1));
    }
}

public class BackupJobMethodsTests
{
    [Fact]
    public void Extend_UvelichivaetDlitelnost()
    {
        BackupJob job = new("Копия", 20);

        job.Extend(25);

        Assert.Equal(45, job.DurationMinutes);
    }

    [Fact]
    public void Extend_NulevoeIliOtritsatelnoeZnachenieBrosaetIsklyuchenie()
    {
        BackupJob job = new("Копия", 20);

        Assert.Throws<ArgumentOutOfRangeException>(() => job.Extend(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => job.Extend(-5));
        Assert.Equal(20, job.DurationMinutes);
    }

    [Theory]
    [InlineData(59, false)]
    [InlineData(60, true)]
    [InlineData(61, true)]
    public void IsLong_TrueNagranitseShestidesyat(int minutes, bool expected)
    {
        BackupJob job = new("Копия", minutes);

        Assert.Equal(expected, job.IsLong);
    }
}

public class BackupJobStaticTests
{
    [Fact]
    public void Created_UvelichivaetsyaNaKazhdyiObekt()
    {
        int before = BackupJob.Created;

        _ = new BackupJob("Первая");
        _ = new BackupJob("Вторая", 10);

        Assert.Equal(before + 2, BackupJob.Created);
    }

    [Fact]
    public void CreateQuick_VozvrashchaetKorotkoeZadanie()
    {
        BackupJob job = BackupJob.CreateQuick("Срочная");

        Assert.Equal("Срочная", job.Name);
        Assert.Equal(5, job.DurationMinutes);
        Assert.False(job.IsLong);
    }
}

public class BackupJobInitializerTests
{
    [Fact]
    public void Initializer_ZadaetTselPosleKonstruktora()
    {
        BackupJob job = new("Копия") { Target = "сеть" };

        Assert.Equal("сеть", job.Target);
    }
}

public class BackupJobToStringTests
{
    [Fact]
    public void ToString_PokazyvaetImyaDlitelnostITsel()
    {
        BackupJob job = new("Копия базы", 90) { Target = "сеть" };

        Assert.Equal("Копия базы: 90 мин, цель сеть", job.ToString());
    }
}

public class BackupJobEqualityTests
{
    [Fact]
    public void Equals_SravnivaetZnacheniyaPoljei()
    {
        BackupJob left = new("Копия", 30) { Target = "сеть" };
        BackupJob right = new("Копия", 30) { Target = "сеть" };
        BackupJob other = new("Копия", 31) { Target = "сеть" };

        Assert.True(left.Equals(right));
        Assert.False(left.Equals(other));
        Assert.False(left.Equals(null));
    }

    [Fact]
    public void Equals_RazlichnayaTselDaetFalse()
    {
        BackupJob local = new("Копия", 30) { Target = "local" };
        BackupJob network = new("Копия", 30) { Target = "сеть" };

        Assert.NotEqual(local, network);
    }

    [Fact]
    public void Equals_ObjectRabotaetCherezTip()
    {
        BackupJob left = new("Копия", 30);
        object right = new BackupJob("Копия", 30);

        Assert.True(left.Equals(right));
    }

    [Fact]
    public void GetHashCode_SovpadaetDlyaRavnyhObektov()
    {
        BackupJob left = new("Копия", 30) { Target = "сеть" };
        BackupJob right = new("Копия", 30) { Target = "сеть" };

        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Operator_RavnoSravnivaetSsylki()
    {
        BackupJob left = new("Копия", 30);
        BackupJob right = new("Копия", 30);

        Assert.False(left == right);
        Assert.True(ReferenceEquals(left, left));
    }
}
