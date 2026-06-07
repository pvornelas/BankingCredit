using BankingCredit.Application.Common.Results;
using FluentAssertions;

namespace BankingCredit.Tests.Application.Common.Results;

public class ResultOfTTests
{
    [Fact]
    public void Success_deve_criar_resultado_de_sucesso_com_valor()
    {
        var result = Result<string>.Success("criado");

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Errors.Should().BeEmpty();
        result.Value.Should().Be("criado");
    }

    [Fact]
    public void Failure_deve_criar_resultado_de_falha_com_um_erro()
    {
        var error = new Error("Proposta.StatusInvalido", "Status da proposta é inválido.");

        var result = Result<string>.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle().Which.Should().Be(error);
    }

    [Fact]
    public void Failure_deve_criar_resultado_de_falha_com_multiplos_erros()
    {
        var errors = new[]
        {
            new Error("Requisicao.Invalida", "Requisição inválida."),
            new Error("Requisicao.CampoObrigatorio", "Um campo obrigatório não foi informado.")
        };

        var result = Result<int>.Failure(errors);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void Failure_deve_lancar_excecao_quando_erros_estao_vazios()
    {
        var act = () => Result<int>.Failure([]);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Value_deve_lancar_excecao_quando_resultado_e_falha()
    {
        var result = Result<string>.Failure(new Error("Autenticacao.CredenciaisInvalidas", "Credenciais inválidas."));

        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>();
    }
}
