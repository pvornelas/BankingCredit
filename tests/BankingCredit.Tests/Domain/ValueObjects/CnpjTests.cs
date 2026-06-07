using BankingCredit.Domain.ValueObjects;
using FluentAssertions;

namespace BankingCredit.Tests.Domain.ValueObjects;

public class CnpjTests
{
    [Fact]
    public void Deve_criar_cnpj_valido_formatado()
    {
        var result = Cnpj.Criar("11.222.333/0001-81");

        result.IsSuccess.Should().BeTrue();
        result.Value.Valor.Should().Be("11222333000181");
    }

    [Fact]
    public void Deve_criar_cnpj_valido_sem_formatacao()
    {
        var result = Cnpj.Criar("11222333000181");

        result.IsSuccess.Should().BeTrue();
        result.Value.Valor.Should().Be("11222333000181");
    }

    [Fact]
    public void Deve_armazenar_valor_normalizado()
    {
        var result = Cnpj.Criar("04.252.011/0001-10");

        result.Value.Valor.Should().Be("04252011000110");
    }

    [Fact]
    public void ToString_deve_retornar_valor_normalizado()
    {
        var result = Cnpj.Criar("04.252.011/0001-10");

        result.Value.ToString().Should().Be("04252011000110");
    }

    [Fact]
    public void Deve_rejeitar_valor_nulo()
    {
        var result = Cnpj.Criar(null);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.Obrigatorio");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Deve_rejeitar_valor_vazio_ou_whitespace(string valor)
    {
        var result = Cnpj.Criar(valor);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.Obrigatorio");
    }

    [Fact]
    public void Deve_rejeitar_valor_com_menos_de_14_digitos()
    {
        var result = Cnpj.Criar("1122233300018");

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.TamanhoInvalido");
    }

    [Fact]
    public void Deve_rejeitar_valor_com_mais_de_14_digitos()
    {
        var result = Cnpj.Criar("112223330001811");

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.TamanhoInvalido");
    }

    [Fact]
    public void Deve_rejeitar_sequencia_repetida()
    {
        var result = Cnpj.Criar("11111111111111");

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.SequenciaInvalida");
    }

    [Fact]
    public void Deve_rejeitar_digitos_verificadores_invalidos()
    {
        var result = Cnpj.Criar("11222333000182");

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle()
            .Which.Code.Should().Be("Cnpj.DigitosInvalidos");
    }

    [Fact]
    public void Deve_considerar_iguais_cnpjs_com_mesma_numeracao_normalizada()
    {
        var primeiro = Cnpj.Criar("11.222.333/0001-81").Value;
        var segundo = Cnpj.Criar("11222333000181").Value;

        primeiro.Equals(segundo).Should().BeTrue();
        primeiro.Equals((object)segundo).Should().BeTrue();
        primeiro.GetHashCode().Should().Be(segundo.GetHashCode());
    }

    [Fact]
    public void Deve_retornar_falha_sem_lancar_exception_para_erro_esperado()
    {
        var act = () => Cnpj.Criar("123");

        act.Should().NotThrow();

        var result = act();
        result.IsFailure.Should().BeTrue();
    }
}
