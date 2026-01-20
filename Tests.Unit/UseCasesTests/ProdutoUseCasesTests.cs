using Compartilhado.Enums;
using FluentAssertions;
using Moq;
using ProdutoService.Core.Entity;
using ProdutoService.Core.Interfaces;
using ProdutoService.Core.UseCases;

namespace ProdutoService.Tests.Unit.UseCasesTests;

public class ProdutoUseCasesTests
{
    private readonly Mock<IProdutoRepository> _repositoryMock;
    private readonly ProdutoUseCases _produtoUseCases;

    public ProdutoUseCasesTests()
    {
        _repositoryMock = new Mock<IProdutoRepository>();
        _produtoUseCases = new ProdutoUseCases(_repositoryMock.Object);
    }

    [Fact]
    public async Task CriarProdutoAsync_DeveCriarProduto_QuandoDadosValidos()
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;
        var imagemUrl = "https://exemplo.com/imagem.jpg";

        _repositoryMock
            .Setup(r => r.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken ct) => p);

        // Act
        var resultado = await _produtoUseCases.CriarProdutoAsync(nome, descricao, preco, categoria, imagemUrl);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be(nome);
        resultado.Descricao.Should().Be(descricao);
        resultado.Preco.Should().Be(preco);
        resultado.Categoria.Should().Be(categoria);
        resultado.ImagemUrl.Should().Be(imagemUrl);

        _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CriarProdutoAsync_DeveLancarExcecao_QuandoNomeVazio(string nomeInvalido)
    {
        // Arrange
        var descricao = "Delicioso hambúrguer";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Func<Task> act = async () => await _produtoUseCases.CriarProdutoAsync(nomeInvalido, descricao, preco, categoria, null);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Nome do produto é obrigatório.");

        _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CriarProdutoAsync_DeveLancarExcecao_QuandoPrecoInvalido(decimal precoInvalido)
    {
        // Arrange
        var nome = "X-Burger";
        var descricao = "Delicioso hambúrguer";
        var categoria = ECategoriaProduto.Lanche;

        // Act
        Func<Task> act = async () => await _produtoUseCases.CriarProdutoAsync(nome, descricao, precoInvalido, categoria, null);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Preço deve ser maior que zero.");

        _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ObterTodosProdutosAsync_DeveRetornarApenasAtivos_QuandoIncluirInativosFalse()
    {
        // Arrange
        var produtos = new List<Produto>
        {
            new Produto("X-Burger", "Descrição", 25.50m, ECategoriaProduto.Lanche, null),
            new Produto("Coca-Cola", "Descrição", 5.00m, ECategoriaProduto.Bebida, null)
        };

        _repositoryMock
            .Setup(r => r.ObterTodosAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var resultado = await _produtoUseCases.ObterTodosProdutosAsync(incluirInativos: false);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(2);

        _repositoryMock.Verify(r => r.ObterTodosAsync(false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObterTodosProdutosAsync_DeveRetornarTodos_QuandoIncluirInativosTrue()
    {
        // Arrange
        var produtos = new List<Produto>
        {
            new Produto("X-Burger", "Descrição", 25.50m, ECategoriaProduto.Lanche, null),
            new Produto("Coca-Cola", "Descrição", 5.00m, ECategoriaProduto.Bebida, null)
        };
        produtos[1].Desativar();

        _repositoryMock
            .Setup(r => r.ObterTodosAsync(true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var resultado = await _produtoUseCases.ObterTodosProdutosAsync(incluirInativos: true);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(2);

        _repositoryMock.Verify(r => r.ObterTodosAsync(true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObterProdutoPorIdAsync_DeveRetornarProduto_QuandoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();
        var produto = new Produto("X-Burger", "Descrição", 25.50m, ECategoriaProduto.Lanche, null);

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        // Act
        var resultado = await _produtoUseCases.ObterProdutoPorIdAsync(id);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().Be(produto);

        _repositoryMock.Verify(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObterProdutoPorIdAsync_DeveRetornarNull_QuandoNaoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        var resultado = await _produtoUseCases.ObterProdutoPorIdAsync(id);

        // Assert
        resultado.Should().BeNull();
    }

    [Fact]
    public async Task ObterProdutosPorCategoriaAsync_DeveRetornarProdutosDaCategoria()
    {
        // Arrange
        var categoria = ECategoriaProduto.Lanche;
        var produtos = new List<Produto>
        {
            new Produto("X-Burger", "Descrição", 25.50m, categoria, null),
            new Produto("X-Salada", "Descrição", 28.00m, categoria, null)
        };

        _repositoryMock
            .Setup(r => r.ObterPorCategoriaAsync(categoria, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var resultado = await _produtoUseCases.ObterProdutosPorCategoriaAsync(categoria);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(2);
        resultado.Should().AllSatisfy(p => p.Categoria.Should().Be(categoria));

        _repositoryMock.Verify(r => r.ObterPorCategoriaAsync(categoria, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarProdutoAsync_DeveAtualizarProduto_QuandoProdutoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();
        var produto = new Produto("X-Burger", "Descrição antiga", 20.00m, ECategoriaProduto.Lanche, null);
        var novoNome = "X-Burger Especial";
        var novaDescricao = "Nova descrição";
        var novoPreco = 30.00m;
        var novaCategoria = ECategoriaProduto.PratoPrincipal;
        var novaImagem = "https://exemplo.com/nova.jpg";

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        _repositoryMock
            .Setup(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken ct) => p);

        // Act
        var resultado = await _produtoUseCases.AtualizarProdutoAsync(id, novoNome, novaDescricao, novoPreco, novaCategoria, novaImagem);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be(novoNome);
        resultado.Descricao.Should().Be(novaDescricao);
        resultado.Preco.Should().Be(novoPreco);
        resultado.Categoria.Should().Be(novaCategoria);
        resultado.ImagemUrl.Should().Be(novaImagem);

        _repositoryMock.Verify(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarProdutoAsync_DeveLancarExcecao_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();
        var nome = "X-Burger";
        var descricao = "Descrição";
        var preco = 25.50m;
        var categoria = ECategoriaProduto.Lanche;

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        Func<Task> act = async () => await _produtoUseCases.AtualizarProdutoAsync(id, nome, descricao, preco, categoria, null);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Produto não encontrado.");

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeletarProdutoAsync_DeveDesativarProduto_QuandoProdutoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();
        var produto = new Produto("X-Burger", "Descrição", 25.50m, ECategoriaProduto.Lanche, null);

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        _repositoryMock
            .Setup(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken ct) => p);

        // Act
        var resultado = await _produtoUseCases.DeletarProdutoAsync(id);

        // Assert
        resultado.Should().BeTrue();
        produto.IsAtivo.Should().BeFalse();

        _repositoryMock.Verify(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeletarProdutoAsync_DeveLancarExcecao_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        Func<Task> act = async () => await _produtoUseCases.DeletarProdutoAsync(id);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Produto não encontrado.");

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AtivarProdutoAsync_DeveAtivarProduto_QuandoProdutoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();
        var produto = new Produto("X-Burger", "Descrição", 25.50m, ECategoriaProduto.Lanche, null);
        produto.Desativar();

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        _repositoryMock
            .Setup(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken ct) => p);

        // Act
        var resultado = await _produtoUseCases.AtivarProdutoAsync(id);

        // Assert
        resultado.Should().NotBeNull();
        resultado.IsAtivo.Should().BeTrue();

        _repositoryMock.Verify(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtivarProdutoAsync_DeveLancarExcecao_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        Func<Task> act = async () => await _produtoUseCases.AtivarProdutoAsync(id);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Produto não encontrado.");

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
