namespace Practice04.Tests;

public class AuditEventTests
{
    [Fact]
    public void Constructor_ZapominaetIstochnikIVazhnost()
    {
        LoginEvent item = new("server-01", 5, "ivanov");

        Assert.Equal("server-01", item.Source);
        Assert.Equal(5, item.Severity);
    }

    [Fact]
    public void Describe_SoderzhitIstochnikIVazhnost()
    {
        LoginEvent item = new("server-01", 5, "ivanov");

        Assert.Contains("server-01", item.Describe());
        Assert.Contains("5", item.Describe());
    }
}

public class LoginEventTests
{
    [Fact]
    public void Constructor_CherezBaseZapolnyaetBazovyePolya()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal("auth-02", item.Source);
        Assert.Equal(6, item.Severity);
    }

    [Fact]
    public void Constructor_ZapominaetPolzovatelya()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal("petrova", item.User);
    }

    [Fact]
    public void Describe_DobavlyaetPolzovatelyaKBazovoiStroko()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        string text = item.Describe();

        Assert.StartsWith("auth-02: важность 6", text);
        Assert.Contains("petrova", text);
    }

    [Fact]
    public void RiskScore_UdvaivaetVazhnost()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal(12, item.RiskScore());
    }
}

public class FileAccessEventTests
{
    [Fact]
    public void RiskScore_DobavlyaetTri()
    {
        FileAccessEvent item = new("files-02", 7, "/etc/passwd");

        Assert.Equal(10, item.RiskScore());
    }

    [Fact]
    public void Describe_CherezBazovuyuSsylkuVybiraetSvoiMetod()
    {
        AuditEvent item = new FileAccessEvent("files-02", 7, "/etc/passwd");

        Assert.Contains("файл /etc/passwd", item.Describe());
        Assert.IsType<FileAccessEvent>(item);
    }

    [Fact]
    public void Describe_DostupaetsyaKProtectedUrovnyu()
    {
        FileAccessEvent item = new("files-02", 9, "/etc/shadow");

        Assert.Contains("(высокая)", item.Describe());
    }
}

public class CriticalLoginEventTests
{
    [Fact]
    public void Describe_NachinaetSMarkeraIKonchaetUrovnem()
    {
        CriticalLoginEvent item = new("server-01", 9, "admin");

        string text = item.Describe();

        Assert.StartsWith("[КРИТИЧНО]", text);
        Assert.Contains("admin", text);
        Assert.EndsWith("(высокая)", text);
    }

    [Fact]
    public void RiskScore_DobavlyaetDesyat()
    {
        CriticalLoginEvent item = new("server-01", 9, "admin");

        Assert.Equal(28, item.RiskScore());
    }
}

public class ToStringTests
{
    [Fact]
    public void ToString_SovpadaetSDescribe()
    {
        AuditEvent item = new LoginEvent("server-01", 4, "ivanov");

        Assert.Equal(item.Describe(), item.ToString());
    }

    [Fact]
    public void ToString_CherezObjectVyzyvaetSamyiProizvodnyiMetod()
    {
        AuditEvent item = new CriticalLoginEvent("server-01", 9, "admin");

        Assert.StartsWith("[КРИТИЧНО]", ((object)item).ToString());
    }
}

public class ReportTests
{
    [Fact]
    public void Sort_UporyadochivaetPoRiskScore()
    {
        List<AuditEvent> events =
        [
            new CriticalLoginEvent("server-01", 9, "admin"),
            new FileAccessEvent("files-02", 7, "/etc/passwd"),
            new LoginEvent("server-01", 4, "ivanov"),
        ];

        events.Sort((left, right) =>
            left.RiskScore().CompareTo(right.RiskScore()));

        int[] risks = events.Select(item => item.RiskScore()).ToArray();

        Assert.Equal(new[] { 8, 10, 28 }, risks);
    }
}
