using System.Diagnostics.CodeAnalysis;

namespace Compartilhado.Events;

[ExcludeFromCodeCoverage]
public record PagamentoConfirmadoEvent(
    Guid PagamentoId,
    Guid PedidoId,
    decimal Valor,
    DateTime DataConfirmacao
);
