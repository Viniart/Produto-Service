using System.Diagnostics.CodeAnalysis;

namespace Compartilhado.Events;

[ExcludeFromCodeCoverage]
public record PagamentoFalhouEvent(
    Guid PagamentoId,
    Guid PedidoId,
    string Motivo,
    DateTime DataFalha
);
