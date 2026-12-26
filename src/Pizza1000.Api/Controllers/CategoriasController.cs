using Microsoft.AspNetCore.Mvc;
using Pizza1000.Api.Dtos;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Validations;

namespace Pizza1000.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaRepository _categorias;

    public CategoriasController(ICategoriaRepository categorias)
    {
        _categorias = categorias;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoriaResponse>>> Listar()
    {
        var categorias = await _categorias.ListarAsync();
        return Ok(categorias.Select(c => new CategoriaResponse(c.Id, c.Nome)).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponse>> BuscarPorId(int id)
    {
        var categoria = await _categorias.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException(ErrorMessage.CategoriaNaoEncontrada);

        return Ok(new CategoriaResponse(categoria.Id, categoria.Nome));
    }
}
