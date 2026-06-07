using BankingCredit.Domain.Enums;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.Enums;

public class FinalidadeCreditoTests
{
    [Fact]
    public void Should_define_explicit_values()
    {
        ((int)FinalidadeCredito.CapitalDeGiro).Should().Be(1);
        ((int)FinalidadeCredito.Investimento).Should().Be(2);
        ((int)FinalidadeCredito.Expansao).Should().Be(3);
        ((int)FinalidadeCredito.Renegociacao).Should().Be(4);
        ((int)FinalidadeCredito.CompraDeEquipamentos).Should().Be(5);
        ((int)FinalidadeCredito.Outros).Should().Be(99);
    }
}
