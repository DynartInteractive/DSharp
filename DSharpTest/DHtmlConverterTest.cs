using DSharp.Render;

namespace DSharpTest;

public class DHtmlConverterTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestSomething()
    {
        var result = DHtmlConverter.ConvertToScript("<html>\n" +
            "{% jsCode() %}\n" +
            "{{ 'text' + var }}\n" +
            "{{{ 'attribute' + var }}}\n" +
            "</html>");
        Assert.That(result, Is.EqualTo(
            "ds.Print('<html>\\n')\n" +
            " jsCode() \n" +
            "ds.PrintSafe( 'text' + var + '\\n')\n" +
            "ds.PrintSafeAttribute( 'attribute' + var + '\\n')\n" +
            "ds.Print('</html>')\n")
        );
    }
}