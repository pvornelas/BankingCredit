using BankingCredit.Application.Common.Results;
using FluentAssertions;

namespace BankingCredit.Tests.Application.Common.Results;

public class ResultTests
{
    [Fact]
    public void Success_deve_criar_resultado_de_sucesso_sem_erros()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_deve_criar_resultado_de_falha_com_um_erro()
    {
        var error = new Error("Empresa.NaoEncontrada", "Empresa não foi encontrada.");

        var result = Result.Failure(error);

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

        var result = Result.Failure(errors);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void Failure_deve_lancar_excecao_quando_erros_estao_vazios()
    {
        var act = () => Result.Failure([]);

        act.Should().Throw<ArgumentException>();
    }
}
