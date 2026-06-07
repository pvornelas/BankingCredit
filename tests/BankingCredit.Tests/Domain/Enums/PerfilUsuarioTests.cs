using BankingCredit.Domain.Enums;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.Enums;

public class PerfilUsuarioTests
{
    [Fact]
    public void Should_define_explicit_values()
    {
        ((int)PerfilUsuario.RepresentanteEmpresa).Should().Be(1);
        ((int)PerfilUsuario.AnalistaCredito).Should().Be(2);
        ((int)PerfilUsuario.GerenteCredito).Should().Be(3);
        ((int)PerfilUsuario.Administrador).Should().Be(4);
    }
}
