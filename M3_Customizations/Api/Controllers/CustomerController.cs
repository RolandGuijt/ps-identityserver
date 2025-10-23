using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CustomerController(IAuthorizationService authorizationService) : ControllerBase
{
    // GET: api/<CustomerController>
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return new string[] { "value1", "value2" };
    }

    // GET api/<CustomerController>/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var authZResult = await authorizationService.AuthorizeAsync(User, id, "customer");
        if (!authZResult.Succeeded)
        {
            return Forbid();
        }

        return Content($"Customer {id}");
    }

    private static HttpClient api2Client = new();

    // POST api/<CustomerController>
    [HttpPost]
    public async Task Post([FromBody] string value)
    {
        // We want to call api2 to actually save the data. We want to forward the incoming
        // access token in the outbound call.

        // Should probably have some error handling here.
        var incomingAccessToken = Request.Headers.Authorization.Single()!.Split(' ')[1];

        HttpRequestMessage api2Request = new()
        {
            Method = HttpMethod.Post,
            RequestUri = new("https://api2.example.com/Customer"),
        };

        api2Request.Headers.Authorization = new("Bearer", incomingAccessToken);

        var result = await api2Client.SendAsync(api2Request);
    }

    // PUT api/<CustomerController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<CustomerController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
