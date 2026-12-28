namespace HelloWpf;

public interface IGreetingService
{
    string Greet(string name);
}

public sealed class NativeGreetingService : IGreetingService
{
    public string Greet(string name)
    {
        using SafeGreetingHandle greeting = NativeMethods.Hello(name);

        if (greeting.IsInvalid)
            throw new InsufficientMemoryException("hello() a renvoyé NULL.");

        return greeting.Read();
    }
}