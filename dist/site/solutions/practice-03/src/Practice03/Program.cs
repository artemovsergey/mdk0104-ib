using Practice03;

Console.WriteLine("Задания резервного копирования");

BackupJob nightly = new("Ночная копия базы", 90);
BackupJob quick = new("Быстрая копия журнала");
BackupJob web = new("Копия веб-сервера") { Target = "сеть" };

Console.WriteLine(nightly);
Console.WriteLine(quick);
Console.WriteLine(web);

nightly.Extend(30);
Console.WriteLine($"после продления: {nightly}");
Console.WriteLine($"создано заданий: {BackupJob.Created}");
Console.WriteLine($"nightly долгое: {nightly.IsLong}");
Console.WriteLine(
    $"быстрое задание: {BackupJob.CreateQuick("Срочная копия")}");

BackupJob twin = new("Ночная копия базы", 120) { Target = "local" };
Console.WriteLine($"Equals: {nightly.Equals(twin)}");
Console.WriteLine($"==: {nightly == twin}");
Console.WriteLine($"ReferenceEquals: {ReferenceEquals(nightly, twin)}");
