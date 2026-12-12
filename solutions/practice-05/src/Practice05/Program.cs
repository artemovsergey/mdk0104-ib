using Practice05;

List<ISecurityCheck> checks =
[
    new PortScanCheck("22,80,443", 21, 23),
    new PasswordPolicyCheck("qwerty123"),
    new FilePermissionCheck("rwxr-xrwx"),
];

foreach (ISecurityCheck check in checks)
{
    Console.WriteLine($"{check.Describe()} -> {check.Run()}");
}

Console.WriteLine();

foreach (ISecurityCheck check in checks)
{
    if (check is IReportable reportable)
    {
        Console.WriteLine(reportable.Describe());
    }

    if (check is IDeepScan deep)
    {
        Console.WriteLine(deep.Summary());
    }
}
