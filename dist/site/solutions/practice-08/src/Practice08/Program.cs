using Practice08;

Console.WriteLine("== async и await ==");
string report = await ReportBuilder.BuildAsync([" первая ", "", "вторая"]);
Console.WriteLine($"отчёт: {report}");

Console.WriteLine("== Task.Run и Thread ==");
PoolReport pool = await PoolCompare.RunAsync();
Console.WriteLine($"Task.Run в пуле: {pool.TaskRunInPool}");
Console.WriteLine($"новый Thread в пуле: {pool.NewThreadInPool}");

Console.WriteLine("== WhenAll и WhenAny ==");
BatchReport batch = await BatchRunner.RunControlledAsync();
Console.WriteLine($"WhenAny вернул: {batch.Winner}");
Console.WriteLine($"WhenAll собрал: {string.Join(", ", batch.All)}");

Console.WriteLine("== Отмена ==");
using CancellationTokenSource cts = new();
cts.Cancel();
try
{
    await CancellableWork.CountAsync(1000, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("работа отменена");
}

Console.WriteLine("== Исключения ==");
Console.WriteLine($"await: {await FailureLab.CatchWithAwaitAsync()}");
Console.WriteLine($"Wait: {FailureLab.CatchWithWait()}");

Console.WriteLine("== async void ==");
CapturingContext context = new();
SynchronizationContext.SetSynchronizationContext(context);
FireAndForget.StartBroken();
SynchronizationContext.SetSynchronizationContext(null);
Console.WriteLine($"async void потерял: {context.Error?.Message}");

Console.WriteLine("== .Result и ConfigureAwait ==");
DeadlockReport blocked = DeadlockLab.RunBlocked();
Console.WriteLine(
    $"до прокачки контекста завершился: {blocked.FinishedBeforePump}");
Console.WriteLine(
    $"после прокачки: {blocked.WorkerFinished}, итог {blocked.Result}");
DeadlockReport noContext = DeadlockLab.RunNoContext();
Console.WriteLine(
    $"ConfigureAwait(false): {noContext.WorkerFinished}, " +
    $"итог {noContext.Result}");

Console.WriteLine("== Итог ==");
ToolReport tools = await ToolCompare.RunAsync();
Console.WriteLine(
    $"Thread: {tools.ThreadValue}, Task.Run: {tools.TaskRunValue}, " +
    $"async: {tools.AsyncValue}");
Console.WriteLine(
    $"WhenAll сумма: {tools.OrderedTotal}, отмена: {tools.Canceled}, " +
    $"сбой: {tools.FailureType}");
