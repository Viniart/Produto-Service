using Microsoft.EntityFrameworkCore;
using ProdutoService.Core.Entity;
using ProdutoService.Core.Interfaces;
using Compartilhado.Enums;
using System.Diagnostics.CodeAnalysis;

namespace ProdutoService.Infrastructure.Persistence;

[ExcludeFromCodeCoverage]
public class ProdutoRepository : IProdutoRepository
{
    private readonly ProdutoDbContext _context;

    public ProdutoRepository(ProdutoDbContext context)
    {
        _context = context;
    }

    public async Task<Produto> CriarAsync(Produto produto, CancellationToken cancellationToken = default)
    {
        await _context.Produtos.AddAsync(produto, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return produto;
    }

    public async Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Produtos
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Produto>> ObterTodosAsync(bool incluirInativos = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Produtos.AsQueryable();

        if (!incluirInativos)
        {
            query = query.Where(p => p.IsAtivo);
        }

        return await query
            .OrderBy(p => p.Categoria)
            .ThenBy(p => p.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Produto>> ObterPorCategoriaAsync(ECategoriaProduto categoria, CancellationToken cancellationToken = default)
    {
        return await _context.Produtos
            .Where(p => p.Categoria == categoria && p.IsAtivo)
            .OrderBy(p => p.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Produto?> AtualizarAsync(Produto produto, CancellationToken cancellationToken = default)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync(cancellationToken);
        return produto;
    }

    public async Task<bool> DeletarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await ObterPorIdAsync(id, cancellationToken);
        if (produto == null)
            return false;

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
