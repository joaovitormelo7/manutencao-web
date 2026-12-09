using ManutencaoWeb.Application.Services;
using ManutencaoWeb.Domain.Exceptions;
using ManutencaoWeb.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManutencaoWeb.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class OrdensServicoController(OrdemServicoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdemServicoOutput>>> Get() =>
        Ok((await service.ListarAsync()).Select(OrdemServicoOutput.From));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrdemServicoOutput>> GetById(int id)
    {
        try { return Ok(OrdemServicoOutput.From(await service.BuscarAsync(id))); }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
    }
    [HttpPost]
    public async Task<ActionResult<OrdemServicoOutput>> Post(OrdemServicoInput input)
    {
        try
        {
            var ordem = await service.CriarAsync(input.ToEntity());
            return CreatedAtAction(nameof(GetById), new { id = ordem.Id }, OrdemServicoOutput.From(ordem));
        }
        catch (BusinessException ex) { return BadRequest(new { mensagem = ex.Message }); }
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, OrdemServicoInput input)
    {
        try
        {
            await service.AtualizarAsync(id, input.ToEntity());
            return Ok(OrdemServicoOutput.From(await service.BuscarAsync(id)));
        }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
        catch (BusinessException ex) { return BadRequest(new { mensagem = ex.Message }); }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.ExcluirAsync(id); return NoContent(); }
        catch (NotFoundException ex) { return NotFound(new { mensagem = ex.Message }); }
    }
}
