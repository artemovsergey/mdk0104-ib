string mode = args.Length > 0 ? args[0] : "all";

switch (mode)
{
    case "class":
        BookDemo.Run();
        break;
    case "encapsulation":
        EncapsulationDemo.Run();
        break;
    case "inheritance":
        InheritanceDemo.Run();
        break;
    case "polymorphism":
        PolymorphismDemo.Run();
        break;
    case "abstract":
        AbstractDemo.Run();
        break;
    case "interface":
        InterfaceDemo.Run();
        break;
    case "composition":
        CompositionDemo.Run();
        break;
    default:
        BookDemo.Run();
        EncapsulationDemo.Run();
        InheritanceDemo.Run();
        PolymorphismDemo.Run();
        AbstractDemo.Run();
        InterfaceDemo.Run();
        CompositionDemo.Run();
        break;
}
