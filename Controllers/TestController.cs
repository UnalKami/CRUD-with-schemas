using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace adonet.Controller;


[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{
    ITestConnectionService testConnectionService;

    public TestController(ITestConnectionService test){
        testConnectionService = test;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(testConnectionService.TestConnection());
    }
}
