using Compartilhado.Enums;
using FluentAssertions;
using ProdutoService.Core.Entity;

namespace ProdutoService.Tests.Unit.EntityTests;

public class ProdutoTests
{
    [Fact]
    public void Construtor_DeveCriarProdutoValido_QuandoDadosValidos()
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer com queijo";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;
        var imagemUrl = "https://exemplo.com/imagem.jpg";

        // Act
        var produto = new Produto(nome, descricao, preco, categoria, imagemUrl);

        // Assert
        produto.Should().NotBeNull();
        produto.Id.Should().NotBeEmpty();
        produto.Nome.Should().Be(nome);
        produto.Descricao.Should().Be(descricao);
        produto.Preco.Should().Be(preco);
        produto.Categoria.Should().Be(categoria);
        produto.ImagemUrl.Should().Be(imagemUrl);
        produto.IsAtivo.Should().BeTrue();
        produto.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        produto.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Construtor_DeveCriarProdutoSemImagem_QuandoImagemNula()
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer com queijo";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        var produto = new Produto(nome, descricao, preco, categoria, null);

        // Assert
        produto.ImagemUrl.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_DeveLancarExcecao_QuandoNomeVazio(string nomeInvalido)
    {
        // Arrange
        var descricao = "Delicioso hambúrguer";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nomeInvalido, descricao, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto é obrigatório.");
    }

    [Fact]
    public void Construtor_DeveLancarExcecao_QuandoNomeMaiorQue100Caracteres()
    {
        // Arrange
        var nomeGrande = new string('a', 101);
        var descricao = "Delicioso hambúrguer";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nomeGrande, descricao, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto deve ter no máximo 100 caracteres.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_DeveLancarExcecao_QuandoDescricaoVazia(string descricaoInvalida)
    {
        // Arrange
        var nome = "X-Burger";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nome, descricaoInvalida, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição do produto é obrigatória.");
    }

    [Fact]
    public void Construtor_DeveLancarExcecao_QuandoDescricaoMaiorQue500Caracteres()
    {
        // Arrange
        var nome = "X-Burger";
        var descricaoGrande = new string('a', 501);
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nome, descricaoGrande, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição deve ter no máximo 500 caracteres.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-25.50)]
    public void Construtor_DeveLancarExcecao_QuandoPrecoInvalido(decimal precoInvalido)
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer";
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nome, descricao, precoInvalido, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Preço deve ser maior que zero.");
    }

    [Fact]
    public void Construtor_DeveLancarExcecao_QuandoCategoriaInvalida()
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer";
        var preco = 25.50m;
        var categoriaInvalida = (ECategoriaProduto)999;

        // Act
        Action act = () => new Produto(nome, descricao, preco, categoriaInvalida, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Categoria inválida.");
    }

    [Fact]
    public void Atualizar_DeveAtualizarProduto_QuandoDadosValidos()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição antiga", 20.00m, ECategoriaProduto.Lanche, null);
        var novoNome = "X-Burger Especial";
        var novaDescricao = "Nova descrição especial";
        var novoPreco = 30.00m;
        var novaCategoria = ECategoriaProduto.PratoPrincipal;
        var novaImagem = "https://exemplo.com/nova-imagem.jpg";

        // Act
        produto.Atualizar(novoNome, novaDescricao, novoPreco, novaCategoria, novaImagem);

        // Assert
        produto.Nome.Should().Be(novoNome);
        produto.Descricao.Should().Be(novaDescricao);
        produto.Preco.Should().Be(novoPreco);
        produto.Categoria.Should().Be(novaCategoria);
        produto.ImagemUrl.Should().Be(novaImagem);
        produto.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Atualizar_DeveLancarExcecao_QuandoNomeVazio(string nomeInvalido)
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        Action act = () => produto.Atualizar(nomeInvalido, "Nova descrição", 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto é obrigatório.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Atualizar_DeveLancarExcecao_QuandoDescricaoVazia(string descricaoInvalida)
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        Action act = () => produto.Atualizar("X-Burger", descricaoInvalida, 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição do produto é obrigatória.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Atualizar_DeveLancarExcecao_QuandoPrecoInvalido(decimal precoInvalido)
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        Action act = () => produto.Atualizar("X-Burger", "Descrição", precoInvalido, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Preço deve ser maior que zero.");
    }

    [Fact]
    public void Atualizar_DeveLancarExcecao_QuandoCategoriaInvalida()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var categoriaInvalida = (ECategoriaProduto)999;

        // Act
        Action act = () => produto.Atualizar("X-Burger", "Descrição", 25.00m, categoriaInvalida, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Categoria inválida.");
    }

    [Fact]
    public void Ativar_DeveAtivarProduto()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        produto.Desativar();

        // Act
        produto.Ativar();

        // Assert
        produto.IsAtivo.Should().BeTrue();
        produto.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Desativar_DeveDesativarProduto()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        produto.Desativar();

        // Assert
        produto.IsAtivo.Should().BeFalse();
        produto.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Construtor_DeveAceitarNomeComExatamente100Caracteres()
    {
        // Arrange
        var nomeExato = new string('a', 100);
        var descricao = "Descrição válida";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        var produto = new Produto(nomeExato, descricao, preco, categoria, null);

        // Assert
        produto.Nome.Should().Be(nomeExato);
        produto.Nome.Length.Should().Be(100);
    }

    [Fact]
    public void Construtor_DeveAceitarDescricaoComExatamente500Caracteres()
    {
        // Arrange
        var nome = "X-Burger";
        var descricaoExata = new string('a', 500);
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        var produto = new Produto(nome, descricaoExata, preco, categoria, null);

        // Assert
        produto.Descricao.Should().Be(descricaoExata);
        produto.Descricao.Length.Should().Be(500);
    }

    [Fact]
    public void Construtor_DeveLancarExcecao_QuandoNomeNulo()
    {
        // Arrange
        var descricao = "Descrição válida";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(null!, descricao, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto é obrigatório.");
    }

    [Fact]
    public void Construtor_DeveLancarExcecao_QuandoDescricaoNula()
    {
        // Arrange
        var nome = "X-Burger";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Action act = () => new Produto(nome, null!, preco, categoria, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição do produto é obrigatória.");
    }

    [Fact]
    public void Atualizar_DeveLancarExcecao_QuandoNomeNulo()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        Action act = () => produto.Atualizar(null!, "Nova descrição", 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto é obrigatório.");
    }

    [Fact]
    public void Atualizar_DeveLancarExcecao_QuandoDescricaoNula()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        Action act = () => produto.Atualizar("X-Burger", null!, 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição do produto é obrigatória.");
    }

    [Fact]
    public void Atualizar_DeveLancarExcecao_QuandoNomeMaiorQue100Caracteres()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var nomeGrande = new string('a', 101);

        // Act
        Action act = () => produto.Atualizar(nomeGrande, "Descrição", 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Nome do produto deve ter no máximo 100 caracteres.");
    }

    [Fact]
    public void Atualizar_DeveLancarExcecao_QuandoDescricaoMaiorQue500Caracteres()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var descricaoGrande = new string('a', 501);

        // Act
        Action act = () => produto.Atualizar("X-Burger", descricaoGrande, 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Descrição deve ter no máximo 500 caracteres.");
    }

    [Fact]
    public void Atualizar_DeveAceitarNomeComExatamente100Caracteres()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var nomeExato = new string('a', 100);

        // Act
        produto.Atualizar(nomeExato, "Descrição", 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        produto.Nome.Should().Be(nomeExato);
        produto.Nome.Length.Should().Be(100);
    }

    [Fact]
    public void Atualizar_DeveAceitarDescricaoComExatamente500Caracteres()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var descricaoExata = new string('a', 500);

        // Act
        produto.Atualizar("X-Burger", descricaoExata, 25.00m, ECategoriaProduto.Lanche, null);

        // Assert
        produto.Descricao.Should().Be(descricaoExata);
        produto.Descricao.Length.Should().Be(500);
    }

    [Fact]
    public void Ativar_DeveManterProdutoAtivo_QuandoJaAtivo()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var dataAntes = produto.DataAtualizacao;

        // Act
        produto.Ativar();

        // Assert
        produto.IsAtivo.Should().BeTrue();
        produto.DataAtualizacao.Should().BeOnOrAfter(dataAntes);
    }

    [Fact]
    public void Desativar_DeveManterProdutoInativo_QuandoJaInativo()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        produto.Desativar();
        var dataAntes = produto.DataAtualizacao;

        // Act
        produto.Desativar();

        // Assert
        produto.IsAtivo.Should().BeFalse();
        produto.DataAtualizacao.Should().BeOnOrAfter(dataAntes);
    }

    [Theory]
    [InlineData(ECategoriaProduto.Lanche)]
    [InlineData(ECategoriaProduto.Bebida)]
    [InlineData(ECategoriaProduto.Sobremesa)]
    [InlineData(ECategoriaProduto.PratoPrincipal)]
    public void Construtor_DeveAceitarTodasCategoriasValidas(ECategoriaProduto categoria)
    {
        // Arrange
        var nome = "Produto Teste";
        var descricao = "Descrição do produto";
        var preco = 10.00m;

        // Act
        var produto = new Produto(nome, descricao, preco, categoria, null);

        // Assert
        produto.Categoria.Should().Be(categoria);
    }

    [Theory]
    [InlineData(ECategoriaProduto.Lanche)]
    [InlineData(ECategoriaProduto.Bebida)]
    [InlineData(ECategoriaProduto.Sobremesa)]
    [InlineData(ECategoriaProduto.PratoPrincipal)]
    public void Atualizar_DeveAceitarTodasCategoriasValidas(ECategoriaProduto novaCategoria)
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Act
        produto.Atualizar("X-Burger", "Descrição", 25.00m, novaCategoria, null);

        // Assert
        produto.Categoria.Should().Be(novaCategoria);
    }

    [Fact]
    public void Atualizar_DeveAtualizarImagemUrl()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, "https://old.com/img.jpg");

        // Act
        produto.Atualizar("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, "https://new.com/img.jpg");

        // Assert
        produto.ImagemUrl.Should().Be("https://new.com/img.jpg");
    }

    [Fact]
    public void Atualizar_DeveRemoverImagemUrl_QuandoNovaImagemNula()
    {
        // Arrange
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, "https://old.com/img.jpg");

        // Act
        produto.Atualizar("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Assert
        produto.ImagemUrl.Should().BeNull();
    }

    [Fact]
    public void Construtor_DeveCriarProdutoComPrecoDecimalPreciso()
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Descrição";
        var preco = 25.99m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        var produto = new Produto(nome, descricao, preco, categoria, null);

        // Assert
        produto.Preco.Should().Be(25.99m);
    }

    [Fact]
    public void Construtor_DeveDefinirDataCriacaoEAtualizacao()
    {
        // Act
        var produto = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Assert
        produto.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        produto.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Construtor_DeveGerarIdUnico()
    {
        // Act
        var produto1 = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);
        var produto2 = new Produto("X-Burger", "Descrição", 20.00m, ECategoriaProduto.Lanche, null);

        // Assert
        produto1.Id.Should().NotBe(produto2.Id);
    }
}
