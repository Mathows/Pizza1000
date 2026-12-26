using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizza1000.Api.Dtos;
using Pizza1000.Api.Fotos;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Validations;

namespace Pizza1000.Api.Controllers;

[ApiController]
[Route("api/pizzas")]
public class PizzasController : ControllerBase
{
    private readonly IPizzaRepository _pizzas;
    private readonly ICategoriaRepository _categorias;
    private readonly ArmazenamentoDeFotos _fotos;

    public PizzasController(IPizzaRepository pizzas, ICategoriaRepository categorias, ArmazenamentoDeFotos fotos)
    {
        _pizzas = pizzas;
        _categorias = categorias;
        _fotos = fotos;
    }

    [HttpGet]
    public async Task<ActionResult<List<PizzaResponse>>> Listar(string? pesquisar)
    {
        var pizzas = await _pizzas.ListarAsync(pesquisar);
        return Ok(pizzas.Select(PizzaResponse.De).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PizzaResponse>> BuscarPorId(int id)
    {
        return Ok(PizzaResponse.De(await BuscarOuFalharAsync(id)));
    }

    [HttpPost]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PizzaResponse>> Criar([FromForm] PizzaRequest dados, IFormFile? foto)
    {
        var categoria = await _categorias.BuscarPorNomeAsync(dados.Categoria);
        var capa = await _fotos.SalvarAsync(foto);

        try
        {
            var pizza = new Pizza(dados.Sabor, dados.Preco ?? 0, dados.Descricao, categoria, dados.Ingredientes, capa);
            await _pizzas.AdicionarAsync(pizza);
            return CreatedAtAction(nameof(BuscarPorId), new { id = pizza.Id }, PizzaResponse.De(pizza));
        }
        catch
        {
            _fotos.Remover(capa);
            throw;
        }
    }

    // Sem foto nova, o painel envia JSON e a foto atual é mantida
    [HttpPut("{id:int}")]
    [Authorize]
    [Consumes("application/json")]
    public async Task<ActionResult<PizzaResponse>> Editar(int id, [FromBody] PizzaRequest dados)
    {
        var pizza = await BuscarOuFalharAsync(id);
        await AtualizarAsync(pizza, dados, pizza.Capa);
        return Ok(PizzaResponse.De(pizza));
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PizzaResponse>> EditarComFoto(int id, [FromForm] PizzaRequest dados, IFormFile? foto)
    {
        var pizza = await BuscarOuFalharAsync(id);
        var capaAntiga = pizza.Capa;
        var capaNova = await _fotos.SalvarAsync(foto);

        try
        {
            await AtualizarAsync(pizza, dados, capaNova);
        }
        catch
        {
            _fotos.Remover(capaNova);
            throw;
        }

        _fotos.Remover(capaAntiga);
        return Ok(PizzaResponse.De(pizza));
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Remover(int id)
    {
        var pizza = await BuscarOuFalharAsync(id);
        await _pizzas.RemoverAsync(pizza);
        _fotos.Remover(pizza.Capa);
        return NoContent();
    }

    private async Task<Pizza> BuscarOuFalharAsync(int id)
    {
        return await _pizzas.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException(ErrorMessage.PizzaNaoEncontrada);
    }

    private async Task AtualizarAsync(Pizza pizza, PizzaRequest dados, string capa)
    {
        var categoria = await _categorias.BuscarPorNomeAsync(dados.Categoria);
        pizza.Atualizar(dados.Sabor, dados.Preco ?? 0, dados.Descricao, categoria, dados.Ingredientes, capa);
        await _pizzas.SalvarAsync();
    }
}
