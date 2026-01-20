using Compartilhado.Enums;

namespace ProdutoService.Api.DTOs;

public record ProdutoResponse(
    Guid Id,
    string Nome,
    string Descricao,
    decimal Preco,
    ECategoriaProduto Categoria,
    string? ImagemUrl,
    bool IsAtivo,
    DateTime DataCriacao,
    DateTime DataAtualizacao
);
