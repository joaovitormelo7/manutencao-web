using ManutencaoWeb.Application.Services;
using ManutencaoWeb.Domain.Exceptions;
using ManutencaoWeb.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManutencaoWeb.Web.Controllers;

public class OrdensController(OrdemServicoService service, EquipamentoService equipamentos) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CarregarEquipamentos();
        return View(new OrdemServicoInput());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdemServicoInput input)
    {
        if (ModelState.IsValid)
        {
            try { await service.CriarAsync(input.ToEntity()); TempData["Sucesso"] = "Cadastro realizado."; return RedirectToAction(nameof(Index)); }
            catch (BusinessException ex) { ModelState.AddModelError("", ex.Message); }
        }
        await CarregarEquipamentos();
        return View(input);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var entidade = await service.BuscarAsync(id);
            ViewBag.Id = id;
            await CarregarEquipamentos();
            return View(OrdemServicoInput.From(entidade));
        }
        catch (NotFoundException) { return NotFound(); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdemServicoInput input)
    {
        if (ModelState.IsValid)
        {
            try { await service.AtualizarAsync(id, input.ToEntity()); TempData["Sucesso"] = "Cadastro atualizado."; return RedirectToAction(nameof(Index)); }
            catch (NotFoundException) { return NotFound(); }
            catch (BusinessException ex) { ModelState.AddModelError("", ex.Message); }
        }
        ViewBag.Id = id;
        await CarregarEquipamentos();
        return View(input);
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try { return View(await service.BuscarAsync(id)); }
        catch (NotFoundException) { return NotFound(); }
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try { await service.ExcluirAsync(id); TempData["Sucesso"] = "Registro excluído."; }
        catch (NotFoundException) { return NotFound(); }
        catch (BusinessException ex) { TempData["Erro"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    private async Task CarregarEquipamentos()
    {
        ViewBag.Equipamentos = new SelectList(await equipamentos.ListarAsync(), "Id", "Nome");
    }
}
