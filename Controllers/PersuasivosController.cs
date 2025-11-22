using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PersuasivosController : ControllerBase
{
    private readonly PersuasivosServices _persuasivosServices;

    public PersuasivosController(PersuasivosServices p)
    {
        _persuasivosServices = p;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var persuasivos = await _persuasivosServices.GetAll();
            return Ok(persuasivos);
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, $"Error interno del servidor: {ex.Message}");
        }
    }
}