using Compartilhado.Enums;

namespace ProdutoService.Core.Entity;

public class Produto
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public ECategoriaProduto Categoria { get; private set; }
    public string? ImagemUrl { get; private set; }
    public bool IsAtivo { get; private set; } = true;
    public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; private set; } = DateTime.UtcNow;

    // Construtor para EF Core
    protected Produto() { }

    public Produto(string nome, string descricao, decimal preco, ECategoriaProduto categoria, string? imagemUrl)
    {
        Validar(nome, descricao, preco, categoria);

        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        Categoria = categoria;
        ImagemUrl = imagemUrl;
        IsAtivo = true;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Atualizar(string nome, string descricao, decimal preco, ECategoriaProduto categoria, string? imagemUrl)
    {
        Validar(nome, descricao, preco, categoria);

        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        Categoria = categoria;
        ImagemUrl = imagemUrl;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Ativar()
    {
        IsAtivo = true;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Desativar()
    {
        IsAtivo = false;
        DataAtualizacao = DateTime.UtcNow;
    }

    private void Validar(string nome, string descricao, decimal preco, ECategoriaProduto categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do produto é obrigatório.");

        if (nome.Length > 100)
            throw new ArgumentException("Nome do produto deve ter no máximo 100 caracteres.");

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição do produto é obrigatória.");

        if (descricao.Length > 500)
            throw new ArgumentException("Descrição deve ter no máximo 500 caracteres.");

        if (preco <= 0)
            throw new ArgumentException("Preço deve ser maior que zero.");

        if (!Enum.IsDefined(typeof(ECategoriaProduto), categoria))
            throw new ArgumentException("Categoria inválida.");
    }
}
