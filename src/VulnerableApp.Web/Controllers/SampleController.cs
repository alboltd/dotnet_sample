using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using log4net;
using RestSharp;

namespace VulnerableApp.Web.Controllers;

/// <summary>
/// Sample controller that exercises several of the pinned vulnerable
/// libraries so SAST/SCA tools see real call sites.
///
/// EVERY ENDPOINT IS INTENTIONALLY INSECURE. Do not expose on a real network.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SampleController));

    /// <summary>
    /// Deserializes arbitrary JSON using Newtonsoft.Json with TypeNameHandling.All.
    /// Intentionally vulnerable - classic .NET deserialization sink.
    /// </summary>
    [HttpPost("deserialize")]
    public IActionResult Deserialize([FromBody] string payload)
    {
        var settings = new JsonSerializerSettings
        {
            // INTENTIONAL: TypeNameHandling.All is the canonical .NET
            // deserialization-RCE pattern. SAST tools should flag this.
            TypeNameHandling = TypeNameHandling.All
        };

        var result = JsonConvert.DeserializeObject<object>(payload, settings);
        Log.Info($"Deserialized payload of length {payload?.Length}");
        return Ok(result);
    }

    /// <summary>
    /// Issues an outbound HTTP GET via RestSharp. Intentionally accepts a
    /// user-supplied URL (SSRF candidate).
    /// </summary>
    [HttpGet("fetch")]
    public async Task<IActionResult> Fetch([FromQuery] string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return BadRequest("url is required");

        var client = new RestClient(url);
        var request = new RestRequest("", Method.Get);
        var response = await client.ExecuteAsync(request);
        return Ok(new
        {
            statusCode = (int)response.StatusCode,
            length = response.Content?.Length ?? 0
        });
    }

    /// <summary>
    /// Trivial echo - referenced so the controller has a safe endpoint too.
    /// </summary>
    [HttpGet("echo")]
    public IActionResult Echo([FromQuery] string message = "hello")
        => Ok(new { message });
}
