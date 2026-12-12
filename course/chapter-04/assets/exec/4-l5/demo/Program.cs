string mode = args.Length > 0 ? args[0] : "all";

switch (mode)
{
    case "orm":
        RawDemo.Run();
        break;
    case "context":
        ContextDemo.Run();
        break;
    case "model":
        ModelDemo.Run();
        break;
    case "schema":
        SchemaDemo.Run();
        break;
    case "linq":
        LinqDemo.Run();
        break;
    case "tracking":
        TrackingDemo.Run();
        break;
    case "relations":
        RelationsDemo.Run();
        break;
    case "async":
        await AsyncDemo.Run();
        break;
    default:
        RawDemo.Run();
        ContextDemo.Run();
        ModelDemo.Run();
        SchemaDemo.Run();
        LinqDemo.Run();
        TrackingDemo.Run();
        RelationsDemo.Run();
        await AsyncDemo.Run();
        break;
}
