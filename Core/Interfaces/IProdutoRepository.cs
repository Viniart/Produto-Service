using ProdutoService.Core.Entity;
using Compartilhado.Enums;

namespace ProdutoService.Core.Interfaces;

public interface IProdutoRepository
{
    Task<Produto> CriarAsync(Produto produto, CancellationToken cancellationToken = default);
    Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Produto>> ObterTodosAsync(bool incluirInativos = false, CancellationToken cancellationToken = default);
    Task<List<Produto>> ObterPorCategoriaAsync(ECategoriaProduto categoria, CancellationToken cancellationToken = default);
    Task<Produto?> AtualizarAsync(Produto produto, CancellationToken cancellationToken = default);
    Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default);
}
