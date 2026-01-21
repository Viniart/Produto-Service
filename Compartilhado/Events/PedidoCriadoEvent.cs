using System.Diagnostics.CodeAnalysis;

namespace Compartilhado.Events;

[ExcludeFromCodeCoverage]
public record PedidoCriadoEvent(
    Guid PedidoId,
    Guid ClienteId,
    decimal ValorTotal,
    DateTime DataCriacao
);
