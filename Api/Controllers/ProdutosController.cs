using Microsoft.AspNetCore.Mvc;
using ProdutoService.Core.UseCases;
using ProdutoService.Core.Entity;
using ProdutoService.Api.DTOs;
using Compartilhado.Enums;
using Compartilhado.Events;
using MassTransit;

namespace ProdutoService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoUseCases _produtoUseCases;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<ProdutosController> _logger;

    public ProdutosController(
        ProdutoUseCases produtoUseCases,
        IPublishEndpoint publishEndpoint,
        ILogger<ProdutosController> logger)
    {
        _produtoUseCases = produtoUseCases;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoResponse>> CriarProduto(
        [FromBody] CriarProdutoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var produto = await _produtoUseCases.CriarProdutoAsync(
                request.Nome,
                request.Descricao,
                request.Preco,
                request.Categoria,
                request.ImagemUrl,
                cancellationToken);

            _logger.LogInformation("Produto {ProdutoId} criado com sucesso", produto.Id);

            return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, MapearParaResponse(produto));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Erro de validação ao criar produto");
            return BadRequest(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar produto");
            return StatusCode(500, new { erro = "Erro interno ao criar produto" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ProdutoResponse>>> ObterTodos(
        [FromQuery] bool incluirInativos = false,
        CancellationToken cancellationToken = default)
    {
        var produtos = await _produtoUseCases.ObterTodosProdutosAsync(incluirInativos, cancellationToken);
        return Ok(produtos.Select(MapearParaResponse));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var produto = await _produtoUseCases.ObterProdutoPorIdAsync(id, cancellationToken);
        if (produto == null)
            return NotFound(new { erro = "Produto não encontrado" });

        return Ok(MapearParaResponse(produto));
    }

    [HttpGet("categoria/{categoria}")]
    public async Task<ActionResult<List<ProdutoResponse>>> ObterPorCategoria(
        ECategoriaProduto categoria,
        CancellationToken cancellationToken)
    {
        var produtos = await _produtoUseCases.ObterProdutosPorCategoriaAsync(categoria, cancellationToken);
        return Ok(produtos.Select(MapearParaResponse));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProdutoResponse>> AtualizarProduto(
        Guid id,
        [FromBody] AtualizarProdutoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var produto = await _produtoUseCases.AtualizarProdutoAsync(
                id,
                request.Nome,
                request.Descricao,
                request.Preco,
                request.Categoria,
                request.ImagemUrl,
                cancellationToken);

            // Publicar evento de produto atualizado
            await _publishEndpoint.Publish(new ProdutoAtualizadoEvent(
                produto.Id,
                produto.Nome,
                0, // preço antigo (seria necessário buscar)
                produto.Preco,
                DateTime.UtcNow
            ), cancellationToken);

            _logger.LogInformation("Produto {ProdutoId} atualizado com sucesso", produto.Id);

            return Ok(MapearParaResponse(produto));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar produto {ProdutoId}", id);
            return StatusCode(500, new { erro = "Erro interno ao atualizar produto" });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeletarProduto(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _produtoUseCases.DeletarProdutoAsync(id, cancellationToken);
            _logger.LogInformation("Produto {ProdutoId} desativado com sucesso", id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar produto {ProdutoId}", id);
            return StatusCode(500, new { erro = "Erro interno ao deletar produto" });
        }
    }

    [HttpPost("{id:guid}/ativar")]
    public async Task<ActionResult<ProdutoResponse>> AtivarProduto(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var produto = await _produtoUseCases.AtivarProdutoAsync(id, cancellationToken);
            _logger.LogInformation("Produto {ProdutoId} ativado com sucesso", id);
            return Ok(MapearParaResponse(produto));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao ativar produto {ProdutoId}", id);
            return StatusCode(500, new { erro = "Erro interno ao ativar produto" });
        }
    }

    private static ProdutoResponse MapearParaResponse(Produto produto)
    {
        return new ProdutoResponse(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.Preco,
            produto.Categoria,
            produto.ImagemUrl,
            produto.IsAtivo,
            produto.DataCriacao,
            produto.DataAtualizacao
        );
    }
}
