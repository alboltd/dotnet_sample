using Xunit;

namespace VulnerableApp.Web.Tests;

public class SmokeTests
{
    [Fact]
    public void NewtonsoftJson_AssemblyLoads()
    {
        var assembly = typeof(Newtonsoft.Json.JsonConvert).Assembly;
        Assert.NotNull(assembly);
    }

    [Fact]
    public void Log4Net_AssemblyLoads()
    {
        var assembly = typeof(log4net.LogManager).Assembly;
        Assert.NotNull(assembly);
    }
}
