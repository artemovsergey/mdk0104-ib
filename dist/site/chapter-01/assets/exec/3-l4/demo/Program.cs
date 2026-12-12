string mode = args.Length > 0 ? args[0] : "all";

switch (mode)
{
    case "thread":
        ProcessAndThreadDemo.Run();
        break;
    case "states":
        ThreadStatesDemo.Run();
        break;
    case "race":
        RaceDemo.Run();
        break;
    case "sync":
        SyncDemo.Run();
        break;
    case "tasks":
        TaskPoolDemo.Run();
        break;
    case "async":
        await AsyncDemo.Run();
        break;
    case "cancel":
        await CancellationDemo.Run();
        break;
    default:
        ProcessAndThreadDemo.Run();
        ThreadStatesDemo.Run();
        RaceDemo.Run();
        SyncDemo.Run();
        TaskPoolDemo.Run();
        await AsyncDemo.Run();
        await CancellationDemo.Run();
        break;
}
