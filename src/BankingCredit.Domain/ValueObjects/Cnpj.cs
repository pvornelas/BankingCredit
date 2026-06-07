using BankingCredit.Domain.Common.Results;

namespace BankingCredit.Domain.ValueObjects;

public sealed class Cnpj : IEquatable<Cnpj>
{
    private const int TamanhoCnpj = 14;

    private Cnpj(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Result<Cnpj> Criar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return Result<Cnpj>.Failure(new Error("Cnpj.Obrigatorio", "CNPJ é obrigatório."));
        }

        var valorNormalizado = Normalizar(valor);

        if (valorNormalizado.Length != TamanhoCnpj)
        {
            return Result<Cnpj>.Failure(new Error("Cnpj.TamanhoInvalido", "CNPJ deve conter exatamente 14 dígitos."));
        }

        if (PossuiSequenciaRepetida(valorNormalizado))
        {
            return Result<Cnpj>.Failure(new Error("Cnpj.SequenciaInvalida", "CNPJ não pode ser uma sequência repetida."));
        }

        if (!PossuiDigitosVerificadoresValidos(valorNormalizado))
        {
            return Result<Cnpj>.Failure(new Error("Cnpj.DigitosInvalidos", "CNPJ possui dígitos verificadores inválidos."));
        }

        return Result<Cnpj>.Success(new Cnpj(valorNormalizado));
    }

    public override string ToString()
    {
        return Valor;
    }

    public bool Equals(Cnpj? other)
    {
        return other is not null && Valor == other.Valor;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Cnpj);
    }

    public override int GetHashCode()
    {
        return Valor.GetHashCode(StringComparison.Ordinal);
    }

    private static string Normalizar(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    private static bool PossuiSequenciaRepetida(string valor)
    {
        return valor.All(digito => digito == valor[0]);
    }

    private static bool PossuiDigitosVerificadoresValidos(string valor)
    {
        var primeiroDigito = CalcularDigitoVerificador(valor, [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);
        var segundoDigito = CalcularDigitoVerificador(valor, [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);

        return valor[12] == primeiroDigito && valor[13] == segundoDigito;
    }

    private static char CalcularDigitoVerificador(string valor, int[] pesos)
    {
        var soma = 0;

        for (var i = 0; i < pesos.Length; i++)
        {
            soma += (valor[i] - '0') * pesos[i];
        }

        var resto = soma % 11;
        var digito = resto < 2 ? 0 : 11 - resto;

        return (char)('0' + digito);
    }
}
