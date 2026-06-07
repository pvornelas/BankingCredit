using BankingCredit.Domain.Enums;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.Enums;

public class StatusPropostaCreditoTests
{
    [Fact]
    public void Should_define_explicit_values()
    {
        ((int)StatusPropostaCredito.Rascunho).Should().Be(1);
        ((int)StatusPropostaCredito.EmAnalise).Should().Be(2);
        ((int)StatusPropostaCredito.PendenteAprovacaoGerente).Should().Be(3);
        ((int)StatusPropostaCredito.Aprovada).Should().Be(4);
        ((int)StatusPropostaCredito.Reprovada).Should().Be(5);
        ((int)StatusPropostaCredito.Cancelada).Should().Be(6);
    }
}
