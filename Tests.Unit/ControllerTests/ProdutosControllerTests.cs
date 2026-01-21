using Compartilhado.Enums;
using Compartilhado.Events;
using FluentAssertions;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ProdutoService.Api.Controllers;
using ProdutoService.Api.DTOs;
using ProdutoService.Core.Entity;
using ProdutoService.Core.Interfaces;
using ProdutoService.Core.UseCases;

namespace ProdutoService.Tests.Unit.ControllerTests;

public class ProdutosControllerTests
{
    private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly Mock<ILogger<ProdutosController>> _loggerMock;
    private readonly ProdutoUseCases _produtoUseCases;
    private readonly ProdutosController _controller;

    public ProdutosControllerTests()
    {
        _produtoRepositoryMock = new Mock<IProdutoRepository>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _loggerMock = new Mock<ILogger<ProdutosController>>();
        _produtoUseCases = new ProdutoUseCases(_produtoRepositoryMock.Object);
        _controller = new ProdutosController(
            _produtoUseCases,
            _publishEndpointMock.Object,
            _loggerMock.Object);
    }

    #region CriarProduto

    [Fact]
    public async Task CriarProduto_DeveRetornarCreated_QuandoDadosValidos()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "Hambúrguer Artesanal",
            "Hambúrguer de carne angus com queijo cheddar",
            35.90m,
            ECategoriaProduto.Lanche,
            "https://exemplo.com/hamburguer.jpg"
        );

        _produtoRepositoryMock
            .Setup(x => x.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(201);
        var response = createdResult.Value.Should().BeOfType<ProdutoResponse>().Subject;
        response.Nome.Should().Be(request.Nome);
        response.Descricao.Should().Be(request.Descricao);
        response.Preco.Should().Be(request.Preco);
        response.Categoria.Should().Be(request.Categoria);
    }

    [Fact]
    public async Task CriarProduto_DeveRetornarCreated_QuandoSemImagemUrl()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "Refrigerante",
            "Refrigerante gelado 350ml",
            8.00m,
            ECategoriaProduto.Bebida,
            null
        );

        _produtoRepositoryMock
            .Setup(x => x.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(201);
        var response = createdResult.Value.Should().BeOfType<ProdutoResponse>().Subject;
        response.ImagemUrl.Should().BeNull();
    }

    [Fact]
    public async Task CriarProduto_DeveRetornarBadRequest_QuandoNomeVazio()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "",
            "Descrição do produto",
            10.00m,
            ECategoriaProduto.Lanche,
            null
        );

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CriarProduto_DeveRetornarBadRequest_QuandoDescricaoVazia()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "Produto Válido",
            "",
            10.00m,
            ECategoriaProduto.Lanche,
            null
        );

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CriarProduto_DeveRetornarBadRequest_QuandoPrecoInvalido()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "Produto Válido",
            "Descrição válida",
            0m,
            ECategoriaProduto.Lanche,
            null
        );

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CriarProduto_DeveRetornarInternalServerError_QuandoErroInesperado()
    {
        // Arrange
        var request = new CriarProdutoRequest(
            "Hambúrguer",
            "Descrição válida",
            25.90m,
            ECategoriaProduto.Lanche,
            null
        );

        _produtoRepositoryMock
            .Setup(x => x.CriarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erro de banco"));

        // Act
        var result = await _controller.CriarProduto(request, CancellationToken.None);

        // Assert
        var statusCodeResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
    }

    #endregion

    #region ObterTodos

    [Fact]
    public async Task ObterTodos_DeveRetornarOk_QuandoProdutosExistem()
    {
        // Arrange
        var produtos = new List<Produto>
        {
            CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche),
            CriarProdutoValido("Refrigerante", ECategoriaProduto.Bebida)
        };

        _produtoRepositoryMock
            .Setup(x => x.ObterTodosAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var result = await _controller.ObterTodos(false, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ObterTodos_DeveRetornarOkComListaVazia_QuandoNaoHaProdutos()
    {
        // Arrange
        _produtoRepositoryMock
            .Setup(x => x.ObterTodosAsync(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Produto>());

        // Act
        var result = await _controller.ObterTodos(false, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ObterTodos_DeveIncluirInativos_QuandoParametroTrue()
    {
        // Arrange
        var produtos = new List<Produto>
        {
            CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche),
            CriarProdutoValido("Produto Inativo", ECategoriaProduto.Bebida)
        };

        _produtoRepositoryMock
            .Setup(x => x.ObterTodosAsync(true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var result = await _controller.ObterTodos(true, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);

        _produtoRepositoryMock.Verify(
            x => x.ObterTodosAsync(true, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region ObterPorId

    [Fact]
    public async Task ObterPorId_DeveRetornarOk_QuandoProdutoEncontrado()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);
        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        // Act
        var result = await _controller.ObterPorId(produto.Id, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        var response = okResult.Value.Should().BeOfType<ProdutoResponse>().Subject;
        response.Id.Should().Be(produto.Id);
        response.Nome.Should().Be(produto.Nome);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarNotFound_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        var result = await _controller.ObterPorId(produtoId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(404);
    }

    #endregion

    #region ObterPorCategoria

    [Fact]
    public async Task ObterPorCategoria_DeveRetornarOk_QuandoProdutosExistem()
    {
        // Arrange
        var categoria = ECategoriaProduto.Lanche;
        var produtos = new List<Produto>
        {
            CriarProdutoValido("Hambúrguer", categoria),
            CriarProdutoValido("X-Bacon", categoria)
        };

        _produtoRepositoryMock
            .Setup(x => x.ObterPorCategoriaAsync(categoria, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produtos);

        // Act
        var result = await _controller.ObterPorCategoria(categoria, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ObterPorCategoria_DeveRetornarOkComListaVazia_QuandoNaoHaProdutosNaCategoria()
    {
        // Arrange
        var categoria = ECategoriaProduto.Sobremesa;

        _produtoRepositoryMock
            .Setup(x => x.ObterPorCategoriaAsync(categoria, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Produto>());

        // Act
        var result = await _controller.ObterPorCategoria(categoria, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    #endregion

    #region AtualizarProduto

    [Fact]
    public async Task AtualizarProduto_DeveRetornarOk_QuandoAtualizadoComSucesso()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);
        var request = new AtualizarProdutoRequest(
            "Hambúrguer Premium",
            "Nova descrição do hambúrguer",
            45.90m,
            ECategoriaProduto.Lanche,
            "https://exemplo.com/hamburguer-premium.jpg"
        );

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _produtoRepositoryMock
            .Setup(x => x.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);
        _publishEndpointMock
            .Setup(x => x.Publish(It.IsAny<ProdutoAtualizadoEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.AtualizarProduto(produto.Id, request, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        var response = okResult.Value.Should().BeOfType<ProdutoResponse>().Subject;
        response.Nome.Should().Be(request.Nome);
        response.Descricao.Should().Be(request.Descricao);
        response.Preco.Should().Be(request.Preco);

        _publishEndpointMock.Verify(
            x => x.Publish(It.IsAny<ProdutoAtualizadoEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AtualizarProduto_DeveRetornarNotFound_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var request = new AtualizarProdutoRequest(
            "Hambúrguer",
            "Descrição",
            25.90m,
            ECategoriaProduto.Lanche,
            null
        );

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        var result = await _controller.AtualizarProduto(produtoId, request, CancellationToken.None);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task AtualizarProduto_DeveRetornarBadRequest_QuandoDadosInvalidos()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);
        var request = new AtualizarProdutoRequest(
            "",
            "Descrição válida",
            25.90m,
            ECategoriaProduto.Lanche,
            null
        );

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);

        // Act
        var result = await _controller.AtualizarProduto(produto.Id, request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task AtualizarProduto_DeveRetornarInternalServerError_QuandoErroInesperado()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);
        var request = new AtualizarProdutoRequest(
            "Hambúrguer Premium",
            "Nova descrição",
            45.90m,
            ECategoriaProduto.Lanche,
            null
        );

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _produtoRepositoryMock
            .Setup(x => x.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erro de banco"));

        // Act
        var result = await _controller.AtualizarProduto(produto.Id, request, CancellationToken.None);

        // Assert
        var statusCodeResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
    }

    #endregion

    #region DeletarProduto

    [Fact]
    public async Task DeletarProduto_DeveRetornarNoContent_QuandoDeletadoComSucesso()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _produtoRepositoryMock
            .Setup(x => x.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        // Act
        var result = await _controller.DeletarProduto(produto.Id, CancellationToken.None);

        // Assert
        var noContentResult = result.Should().BeOfType<NoContentResult>().Subject;
        noContentResult.StatusCode.Should().Be(204);
    }

    [Fact]
    public async Task DeletarProduto_DeveRetornarNotFound_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        var result = await _controller.DeletarProduto(produtoId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task DeletarProduto_DeveRetornarInternalServerError_QuandoErroInesperado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erro de banco"));

        // Act
        var result = await _controller.DeletarProduto(produtoId, CancellationToken.None);

        // Assert
        var statusCodeResult = result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
    }

    #endregion

    #region AtivarProduto

    [Fact]
    public async Task AtivarProduto_DeveRetornarOk_QuandoAtivadoComSucesso()
    {
        // Arrange
        var produto = CriarProdutoValido("Hambúrguer", ECategoriaProduto.Lanche);
        produto.Desativar();

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _produtoRepositoryMock
            .Setup(x => x.AtualizarAsync(It.IsAny<Produto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto p, CancellationToken _) => p);

        // Act
        var result = await _controller.AtivarProduto(produto.Id, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        var response = okResult.Value.Should().BeOfType<ProdutoResponse>().Subject;
        response.IsAtivo.Should().BeTrue();
    }

    [Fact]
    public async Task AtivarProduto_DeveRetornarNotFound_QuandoProdutoNaoEncontrado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        // Act
        var result = await _controller.AtivarProduto(produtoId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task AtivarProduto_DeveRetornarInternalServerError_QuandoErroInesperado()
    {
        // Arrange
        var produtoId = Guid.NewGuid();

        _produtoRepositoryMock
            .Setup(x => x.ObterPorIdAsync(produtoId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Erro de banco"));

        // Act
        var result = await _controller.AtivarProduto(produtoId, CancellationToken.None);

        // Assert
        var statusCodeResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
    }

    #endregion

    #region Helpers

    private static Produto CriarProdutoValido(string nome, ECategoriaProduto categoria)
    {
        return new Produto(
            nome,
            $"Descrição do {nome}",
            25.90m,
            categoria,
            $"https://exemplo.com/{nome.ToLower().Replace(" ", "-")}.jpg"
        );
    }

    #endregion
}
