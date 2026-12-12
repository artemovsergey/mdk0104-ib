namespace Practice05.Tests;

public class PortScanCheckTests
{
    [Fact]
    public void Constructor_ZapominaetImyaITsel()
    {
        PortScanCheck check = new("22,80,443", 21, 23);

        Assert.Equal("Сканирование портов", check.Name);
        Assert.Equal("22,80,443", check.Target);
    }

    [Fact]
    public void Run_BezZapreshchennyhPortov_Prohodit()
    {
        PortScanCheck check = new("22,80,443", 21, 23);

        Assert.True(check.Run());
    }

    [Fact]
    public void Run_SZapreshchennymPortom_NeProhodit()
    {
        PortScanCheck check = new("21,80,443", 21, 23);

        Assert.False(check.Run());
    }
}

public class PasswordPolicyCheckTests
{
    [Fact]
    public void YavlyaetsyaDvumyaKontraktami()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.IsAssignableFrom<ISecurityCheck>(check);
        Assert.IsAssignableFrom<IReportable>(check);
    }

    [Fact]
    public void Run_KorotkiyParol_NeProhodit()
    {
        PasswordPolicyCheck check = new("qwerty");

        Assert.False(check.Run());
    }

    [Fact]
    public void Run_DlinnyySParolem_Prohodit()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.True(check.Run());
    }

    [Fact]
    public void Describe_ChezISecurityCheck_DaetPravilo()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.Equal("Политика паролей: минимум 8 символов и цифра", check.Describe());
    }
}

public class ExplicitInterfaceTests
{
    [Fact]
    public void Opisanie_CherezRaznyeInterfeysy_Raznoe()
    {
        PasswordPolicyCheck check = new("qwerty");
        check.Run();

        Assert.Equal(
            "Политика паролей: минимум 8 символов и цифра", check.Describe());
        Assert.Equal(
            "Политика паролей: нарушение", ((IReportable)check).Describe());
    }

    [Fact]
    public void Otchet_DoZapuska_GovoritChtoProverkiNeBylo()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.Equal(
            "Политика паролей: проверка не запускалась",
            ((IReportable)check).Describe());

        check.Run();

        Assert.Equal(
            "Политика паролей: пройдена", ((IReportable)check).Describe());
    }
}

public class FilePermissionCheckTests
{
    [Fact]
    public void YavlyaetsyaSecurityControl()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.IsAssignableFrom<SecurityControl>(check);
    }

    [Fact]
    public void Weight_RavenTreM()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.Equal(3, check.Weight);
    }

    [Fact]
    public void Run_BezZapisiDlyaOstalnyh_Prohodit()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.True(check.Run());
    }

    [Fact]
    public void Run_SZapisyuDlyaOstalnyh_NeProhodit()
    {
        FilePermissionCheck check = new("rwxr-xrwx");

        Assert.False(check.Run());
    }

    [Fact]
    public void Verdict_VyzyvaetRun()
    {
        FilePermissionCheck bad = new("rwxr-xrwx");
        FilePermissionCheck good = new("rwxr-xr-x");

        Assert.Equal("ALERT", bad.Verdict());
        Assert.Equal("OK", good.Verdict());
    }
}

public class TypeShapeTests
{
    [Fact]
    public void InterfeysIAbstractnyyKlass_RaznyeFormyTipa()
    {
        Assert.True(typeof(ISecurityCheck).IsInterface);
        Assert.True(typeof(SecurityControl).IsAbstract);
        Assert.True(typeof(SecurityControl).IsClass);
    }

    [Fact]
    public void FilePermissionCheck_NasleduetOdnomuKlassuINeskolkimInterfeysam()
    {
        Assert.Equal(typeof(SecurityControl), typeof(FilePermissionCheck).BaseType);
        Assert.Contains(typeof(ISecurityCheck), typeof(FilePermissionCheck).GetInterfaces());
        Assert.Contains(typeof(IReportable), typeof(FilePermissionCheck).GetInterfaces());
    }
}

public class PolymorphismTests
{
    [Fact]
    public void SpisokISecurityCheck_VyzyvaetRunKazhdogo()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22,80,443", 21, 23),
            new PasswordPolicyCheck("qwerty"),
            new FilePermissionCheck("rwxr-xrwx"),
        ];

        bool[] results = checks.Select(check => check.Run()).ToArray();

        Assert.Equal(new[] { true, false, false }, results);
    }

    [Fact]
    public void SpisokISecurityCheck_OpisaniyaRaznyhTipov()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
            new FilePermissionCheck("rwxr-xr-x"),
        ];

        string[] descriptions = checks.Select(check => check.Describe()).ToArray();

        Assert.Equal(3, descriptions.Distinct().Count());
        Assert.Contains(descriptions, text => text.StartsWith("Права на файлы"));
    }
}

public class DeepScanTests
{
    [Fact]
    public void IDeepScan_YavlyaetsyaISecurityCheck()
    {
        IDeepScan deep = new PortScanCheck("22", 21);

        Assert.IsAssignableFrom<ISecurityCheck>(deep);
    }

    [Fact]
    public void PortScanCheck_Summary_BerezMetodPoUmolchaniyu()
    {
        IDeepScan deep = new PortScanCheck("22", 21);

        Assert.Equal("Сканирование портов: глубина 2", deep.Summary());
    }

    [Fact]
    public void PasswordPolicyCheck_Summary_PerezopredelenYavno()
    {
        IDeepScan deep = new PasswordPolicyCheck("qwerty123");

        Assert.Equal("Политика паролей: глубина 1, свой отчёт", deep.Summary());
    }
}

public class FinalReportTests
{
    [Fact]
    public void Otchet_SobiraetTolkoIReportable()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
            new FilePermissionCheck("rwxr-xr-x"),
        ];

        List<string> reports = checks
            .OfType<IReportable>()
            .Select(reportable => reportable.Describe())
            .ToList();

        Assert.Equal(2, reports.Count);
        Assert.Contains("Права на файлы: безопасно", reports);
    }

    [Fact]
    public void Summary_ChezIDeepScan_RaznyyDlyaPortaIParolya()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
        ];

        string[] summaries = checks
            .OfType<IDeepScan>()
            .Select(deep => deep.Summary())
            .ToArray();

        Assert.Equal(
            new[]
            {
                "Сканирование портов: глубина 2",
                "Политика паролей: глубина 1, свой отчёт",
            },
            summaries);
    }
}
