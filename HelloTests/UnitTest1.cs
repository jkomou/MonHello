using HelloWpf;

namespace HelloTests;

public class GreetingTests
{
    [Fact]
    public void Le_code_C_salue_le_nom()
    {
        var service = new NativeGreetingService();           // préparer

        string result = service.Greet("Alice");              // agir

        Assert.Equal("Hello, Alice!", result);               // vérifier
    }
}
