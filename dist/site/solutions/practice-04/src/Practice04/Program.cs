using Practice04;

List<AuditEvent> events =
[
    new LoginEvent("server-01", 4, "ivanov"),
    new FileAccessEvent("files-02", 7, "/etc/passwd"),
    new CriticalLoginEvent("server-01", 9, "admin"),
];

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore(),3} | {item}");
}

Console.WriteLine();

events.Sort((left, right) =>
    left.RiskScore().CompareTo(right.RiskScore()));

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore(),3} | {item.Describe()}");
}
