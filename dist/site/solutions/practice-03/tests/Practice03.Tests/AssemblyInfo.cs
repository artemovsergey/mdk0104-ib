using Xunit;

// Статический счётчик BackupJob.Created общий для всего процесса: при
// параллельном выполнении тестовых классов проверка «стало на 2 больше»
// гоняется с другими тестами и падает недетерминированно (как в CI).
[assembly: CollectionBehavior(DisableTestParallelization = true)]
