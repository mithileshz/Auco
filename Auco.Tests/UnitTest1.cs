namespace Auco.Tests;

public class Tests
{
    [Test]
    public void ClassFoo_HasValueForBar()
    {
        var foo = new Foo();

        foo.WithBar("Hello World");

        Assert.That(foo.Bar, Is.EqualTo("Hello World"));
    }
}
