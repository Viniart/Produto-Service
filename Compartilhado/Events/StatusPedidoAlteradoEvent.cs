using System.Diagnostics.CodeAnalysis;

namespace Compartilhado.Events;

[ExcludeFromCodeCoverage]
public record StatusPedidoAlteradoEvent(
    Guid PedidoId,
    string StatusAnterior,
    string NovoStatus,
    DateTime DataAlteracao
);
