using ProdutoService.Core.Entity;
using ProdutoService.Core.Interfaces;
using Compartilhado.Enums;

namespace ProdutoService.Core.UseCases;

public class ProdutoUseCases
{
    private readonly IProdutoRepository _repository;

    public ProdutoUseCases(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Produto> CriarProdutoAsync(
        string nome,
        string descricao,
        decimal preco,
        ECategoriaProduto categoria,
        string? imagemUrl,
        CancellationToken cancellationToken = default)
    {
        var produto = new Produto(nome, descricao, preco, categoria, imagemUrl);
        return await _repository.CriarAsync(produto, cancellationToken);
    }

    public async Task<List<Produto>> ObterTodosProdutosAsync(
        bool incluirInativos = false,
        CancellationToken cancellationToken = default)
    {
        return await _repository.ObterTodosAsync(incluirInativos, cancellationToken);
    }

    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _repository.ObterPorIdAsync(id, cancellationToken);
    }

    public async Task<List<Produto>> ObterProdutosPorCategoriaAsync(
        ECategoriaProduto categoria,
        CancellationToken cancellationToken = default)
    {
        return await _repository.ObterPorCategoriaAsync(categoria, cancellationToken);
    }

    public async Task<Produto> AtualizarProdutoAsync(
        Guid id,
        string nome,
        string descricao,
        decimal preco,
        ECategoriaProduto categoria,
        string? imagemUrl,
        CancellationToken cancellationToken = default)
    {
        var produto = await _repository.ObterPorIdAsync(id, cancellationToken);
        if (produto == null)
            throw new InvalidOperationException("Produto não encontrado.");

        produto.Atualizar(nome, descricao, preco, categoria, imagemUrl);
        await _repository.AtualizarAsync(produto, cancellationToken);

        return produto;
    }

    public async Task<bool> DeletarProdutoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _repository.ObterPorIdAsync(id, cancellationToken);
        if (produto == null)
            throw new InvalidOperationException("Produto não encontrado.");

        produto.Desativar();
        await _repository.AtualizarAsync(produto, cancellationToken);

        return true;
    }

    public async Task<Produto> AtivarProdutoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _repository.ObterPorIdAsync(id, cancellationToken);
        if (produto == null)
            throw new InvalidOperationException("Produto não encontrado.");

        produto.Ativar();
        await _repository.AtualizarAsync(produto, cancellationToken);

        return produto;
    }
}
