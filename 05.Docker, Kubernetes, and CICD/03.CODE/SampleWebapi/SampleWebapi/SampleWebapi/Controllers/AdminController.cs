using BAL;
using Microsoft.AspNetCore.Mvc;

namespace SampleWebapi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminController> _logger;
    private readonly IBusinessLogic _businessLogic;

    /// <summary>
    /// Initializes a new instance of <see cref="AdminController"/>.
    /// </summary>
    public AdminController(
        IConfiguration configuration,
        ILogger<AdminController> logger,
        IBusinessLogic businessLogic)
    {
        _configuration = configuration;
        _logger = logger;
        _businessLogic = businessLogic;
    }

    /// <summary>
    /// Returns the welcome message, active environment configuration, connection string, and DB connection test result.
    /// </summary>
    [HttpGet]
    public IActionResult GetAdminInfo()
    {
        _logger.LogInformation("DateTime: {DateTime} | Message: Method call start", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        var connectionString = _configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        var isDbConnected = _businessLogic.TestConnection(connectionString);

        var result = new Dictionary<string, object?>
        {
            ["Message"] = "Welcome to Admin",
            ["Application Environment"] = _configuration["Environment"],
            ["Application URL"] = _configuration["website"],
            ["Application Auth Key"] = _configuration["authkey"],
            ["Connection String"] = connectionString,
            ["DB Connection"] = isDbConnected
        };

        return Ok(result);
    }
}

