using System.Diagnostics.CodeAnalysis;

namespace Compartilhado.Events;

[ExcludeFromCodeCoverage]
public record ProdutoAtualizadoEvent(
    Guid ProdutoId,
    string Nome,
    decimal PrecoAntigo,
    decimal PrecoNovo,
    DateTime DataAtualizacao
);
