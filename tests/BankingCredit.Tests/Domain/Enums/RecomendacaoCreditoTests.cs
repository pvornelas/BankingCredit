using BankingCredit.Domain.Enums;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.Enums;

public class RecomendacaoCreditoTests
{
    [Fact]
    public void Should_define_explicit_values()
    {
        ((int)RecomendacaoCredito.NaoAvaliada).Should().Be(1);
        ((int)RecomendacaoCredito.Favoravel).Should().Be(2);
        ((int)RecomendacaoCredito.Atencao).Should().Be(3);
        ((int)RecomendacaoCredito.Desfavoravel).Should().Be(4);
    }
}
