using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CasosController : ControllerBase
{
    private readonly ICasosService<CajicaCasos> _cajicaCasosService;
    private readonly ICasosService<TocancipaCasos> _tocancipaCasosService;
    private readonly ICasosService<ZipaquiraCasos> _zipaquiraCasosService;

    public CasosController(ICasosService<CajicaCasos> cajica, ICasosService<TocancipaCasos> tocancipa, ICasosService<ZipaquiraCasos> zipaquira)
    {
        _cajicaCasosService = cajica;
        _tocancipaCasosService = tocancipa;
        _zipaquiraCasosService = zipaquira;
    }

    [HttpGet("cajica")]
    public async Task<IActionResult> GetCajica()
    {
        var casos = await _cajicaCasosService.GetAll();
        return Ok(casos);
    }

    [HttpPost("cajica")]
    public async Task<IActionResult> CreateCajica([FromBody] CajicaCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        await _cajicaCasosService.Add(caso);
        return Ok();
    }

    [HttpDelete("cajica/{id}")]
    public async Task<IActionResult> DeleteCajica(int id)
    {
        int filasAfectadas = await _cajicaCasosService.DeleteById(id);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro un caso con el ID: {id} en cajica.");
        }
        return Ok("Se elimino el caso en cajica de manera satisfactoria.");
    }

    [HttpPut("cajica/{id}")]
    public async Task<IActionResult> UpdateCajica(int id, [FromBody] CajicaCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var filasAfectadas = await _cajicaCasosService.UpdateById(id, caso);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro el caso {id} en cajica.");
        }
        return Ok($"Se actualizo de manera correcta el caso {id} en cajica");
    }

    [HttpGet("tocancipa")]
    public async Task<IActionResult> GetTocancipa()
    {
        var casos = await _tocancipaCasosService.GetAll();
        return Ok(casos);
    }

  
    [HttpPost("tocancipa")]
    public async Task<IActionResult> CreateTocancipa([FromBody] TocancipaCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        await _tocancipaCasosService.Add(caso);
        return Ok();
    }

    [HttpDelete("tocancipa/{id}")]
    public async Task<IActionResult> DeleteTocancipa(int id)
    {
        int filasAfectadas = await _tocancipaCasosService.DeleteById(id);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro un caso con el ID: {id} en tocancipa.");
        }
        return Ok("Se elimino el caso en tocancipa de manera satisfactoria.");
    }

    [HttpPut("tocancipa/{id}")]
    public async Task<IActionResult> UpdateTocancipa(int id, [FromBody] TocancipaCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var filasAfectadas = await _tocancipaCasosService.UpdateById(id, caso);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro el caso {id} en tocancipa.");
        }
        return Ok($"Se actualizo de manera correcta el caso {id} en tocancipa");
    }

    [HttpGet("zipaquira")]
    public async Task<IActionResult> GetZipaquira()
    {
        var casos = await _zipaquiraCasosService.GetAll();
        return Ok(casos);
    }

    [HttpPost("zipaquira")]
    public async Task<IActionResult> CreateZipaquira([FromBody] ZipaquiraCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        await _zipaquiraCasosService.Add(caso);
        return Ok();
    }

    [HttpDelete("zipaquira/{id}")]
    public async Task<IActionResult> DeleteZipaquira(int id)
    {
        int filasAfectadas = await _zipaquiraCasosService.DeleteById(id);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro un caso con el ID: {id} en zipaquira.");
        }
        return Ok("Se elimino el caso en zipaquira de manera satisfactoria.");
    }


    [HttpPut("zipaquira/{id}")]
    public async Task<IActionResult> UpdateZipaquira(int id, [FromBody] ZipaquiraCasos caso)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var filasAfectadas = await _zipaquiraCasosService.UpdateById(id, caso);

        if (filasAfectadas == 0)
        {
            return NotFound($"No se encontro el caso {id} en zipaquira.");
        }
        return Ok($"Se actualizo de manera correcta el caso {id} en zipaquira");
    }
}