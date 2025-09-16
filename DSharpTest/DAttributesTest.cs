using DSharp;
using DSharp.Utils;

namespace DSharpTest;


public class DAttributesTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestGetString()
    {
        var attrs = new DAttributes();
        attrs.Add("src", "http://localhost/something.js");
        Assert.That(attrs.GetString("src"), Is.EqualTo("http://localhost/something.js"));
    }
    
    [Test]
    public void TestGetStringDefault()
    {
        var attrs = new DAttributes();
        Assert.That(attrs.GetString("src", "default"), Is.EqualTo("default"));
    }
    
    [Test]
    public void TestGetInt()
    {
        var attrs = new DAttributes();
        attrs.Add("int", 1);
        Assert.That(attrs.GetInt("int"), Is.EqualTo(1));
    }
    
    [Test]
    public void TestGetIntDefault()
    {
        var attrs = new DAttributes();
        attrs.Add("int", "not-an-int");
        Assert.That(attrs.GetInt("int", -1), Is.EqualTo(-1));
    }
    
    [Test]
    public void TestGetFloat()
    {
        var attrs = new DAttributes();
        attrs.Add("float", 1.5f);
        Assert.That(attrs.GetFloat("float"), Is.EqualTo(1.5f));
    }
    
    [Test]
    public void TestGetFloatDefault()
    {
        var attrs = new DAttributes();
        attrs.Add("float", "not-a-float");
        Assert.That(attrs.GetFloat("float", -1.5f), Is.EqualTo(-1.5f));
    }
    
    [Test]
    public void TestGetDouble()
    {
        var attrs = new DAttributes();
        attrs.Add("double", 1.5);
        Assert.That(attrs.GetDouble("double"), Is.EqualTo(1.5));
    }
    
    [Test]
    public void TestGetDoubleDefault()
    {
        var attrs = new DAttributes();
        attrs.Add("double", "not-a-double");
        Assert.That(attrs.GetDouble("double", -1.5), Is.EqualTo(-1.5));
    }
    
    [Test]
    public void TestGetBool()
    {
        var attrs = new DAttributes();
        attrs.Add("bool", "false");
        Assert.That(attrs.GetBool("bool", true), Is.EqualTo(false));
    }
    
    [Test]
    public void TestGetBoolDefault()
    {
        var attrs = new DAttributes();
        attrs.Add("bool", "invalid");
        Assert.That(attrs.GetBool("bool", true), Is.EqualTo(true));
    }    

    [Test]
    public void TestGetDateTime()
    {
        var dateToMatch = new DateTime(2000, 2, 2, 22, 22, 2, 0, DateTimeKind.Utc);
        var attrs = new DAttributes();
        attrs.Add("datetime", "2000-02-02T22:22:02.000Z");
        Assert.That(attrs.GetDateTime("datetime"), Is.EqualTo(dateToMatch));
    }
    
    [Test]
    public void TestGetDateTimeDefault()
    {
        var defaultValue = new DateTime(20);
        var attrs = new DAttributes();
        attrs.Add("datetime", "2000-32-02T22:22:02.000Z"); // invalid format
        Assert.That(attrs.GetDateTime("datetime", defaultValue), Is.EqualTo(defaultValue));
    }

    [Test]
    public void TestSetByObject()
    {
        var dateToMatch = new DateTime(2000, 2, 2, 22, 22, 2, 0, DateTimeKind.Utc);
        var attrs = new DAttributes(new
        {
            DateTimeValue = dateToMatch,
            IntValue = 1,
            FloatValue = 0.5f,
            DoubleValue = 0.7,
            StringValue = "string",
            BoolValue = true
        });
        Assert.Multiple(() =>
        {
            Assert.That(attrs.GetDateTime("date-time-value"), Is.EqualTo(dateToMatch));
            Assert.That(attrs.GetInt("int-value"), Is.EqualTo(1));
            Assert.That(attrs.GetFloat("float-value"), Is.EqualTo(0.5f));
            Assert.That(attrs.GetDouble("double-value"), Is.EqualTo(0.7));
            Assert.That(attrs.GetString("string-value"), Is.EqualTo("string"));
            Assert.That(attrs.GetBool("bool-value"), Is.EqualTo(true));
        });
    }

    [Test]
    public void TestToString()
    {
        var dateTime = new DateTime(2000, 2, 2, 22, 22, 2, 0, DateTimeKind.Utc);
        var attrs = new DAttributes(new
        {
            DateTimeValue = dateTime,
            IntValue = 1,
            FloatValue = 0.5f,
            DoubleValue = 0.7,
            StringValue = "String",
            BoolValue = true,
            TrueFlagTest = true, 
            FalseFlagTest = false 
        });
        attrs.Flags.Add("true-flag-test");
        attrs.Flags.Add("false-flag-test");
        var result = attrs.ToString();
        Assert.Multiple(() =>
        {
            Assert.That(result, Does.Contain(" date-time-value=\"2000-02-02T22:22:02.000Z\""));
            Assert.That(result, Does.Contain(" int-value=\"1\""));
            Assert.That(result, Does.Contain(" float-value=\"0.5\""));
            Assert.That(result, Does.Contain(" double-value=\"0.7\""));
            Assert.That(result, Does.Contain(" string-value=\"String\""));
            Assert.That(result, Does.Contain(" bool-value=\"true\""));
            Assert.That(result, Does.Not.Contain("true-flag-test=\"true\"")); // `"true"` should not be in the output
            Assert.That(result, Does.Not.Contain("false-flag-test")); // `false-flag-test` should not be in the output
        });
    }

    [Test]
    public void TestToScriptString()
    {
        var date = new DateTime(2000, 2, 2, 22, 22, 2, 0, DateTimeKind.Utc);
        var attrs = new DAttributes(new
        {
            DateTimeValue = date,
            IntValue = 1,
            FloatValue = 0.5f,
            DoubleValue = 0.7,
            StringValue = "String",
            BoolValue = true
        });
        Assert.Multiple(() =>
        {
            var result = attrs.ToScriptString();
            Assert.That(result, Does.Contain("\"date-time-value\":\"2000-02-02T22:22:02Z\""));
            Assert.That(result, Does.Contain("\"int-value\":1"));
            Assert.That(result, Does.Contain("\"float-value\":0.5"));
            Assert.That(result, Does.Contain("\"double-value\":0.7"));
            Assert.That(result, Does.Contain("\"string-value\":\"String\""));
            Assert.That(result, Does.Contain("\"bool-value\":true"));
        });
    }
}
