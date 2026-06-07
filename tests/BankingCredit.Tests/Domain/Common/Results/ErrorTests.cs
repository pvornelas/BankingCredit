using BankingCredit.Domain.Common.Results;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.Common.Results;

public class ErrorTests
{
    [Fact]
    public void Deve_armazenar_codigo_e_mensagem()
    {
        var error = new Error("Proposta.NaoEncontrada", "Proposta não foi encontrada.");

        error.Code.Should().Be("Proposta.NaoEncontrada");
        error.Message.Should().Be("Proposta não foi encontrada.");
    }
}
