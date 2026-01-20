using Compartilhado.Enums;

namespace ProdutoService.Api.DTOs;

public record CriarProdutoRequest(
    string Nome,
    string Descricao,
    decimal Preco,
    ECategoriaProduto Categoria,
    string? ImagemUrl
);

public record AtualizarProdutoRequest(
    string Nome,
    string Descricao,
    decimal Preco,
    ECategoriaProduto Categoria,
    string? ImagemUrl
);
