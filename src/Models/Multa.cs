using GestaoBibliotecaUniversitaria.Enums;
using System;

public class Multa
{
    public decimal Valor { get; private set; }
    public SituacaoPagamento Situacao { get; private set; }

    public Membro Membro { get; private set; }
    public Emprestimo Emprestimo { get; private set; }

    public Multa(Membro membro, Emprestimo emprestimo)
    {
        Membro = membro;
        Emprestimo = emprestimo;
        Valor = 0;
        Situacao = SituacaoPagamento.Pendente;
    }

    public decimal CalcularValor(decimal valorPorDia)
    {
        if (valorPorDia < 0)
            throw new ArgumentException("Valor diário inválido.");

        Valor = Emprestimo.CalcularDiasAtraso() * valorPorDia;

        return Valor;
    }

    public void MarcarComoPaga()
    {
        Situacao = SituacaoPagamento.Paga;
    }
}