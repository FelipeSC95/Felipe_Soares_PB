using System;

public class Emprestimo
{
    public DateTime DataRetirada { get; private set; }
    public DateTime PrazoDevolucao { get; private set; }
    public DateTime? DataEfetivaDevolucao { get; private set; }

    public Membro Membro { get; private set; }
    public Exemplar Exemplar { get; private set; }

    public Emprestimo(Membro membro, Exemplar exemplar, DateTime dataRetirada)
    {
        if (!membro.TemCadastroValido())
            throw new InvalidOperationException("Cadastro do membro inválido.");

        if (!exemplar.PodeSerEmprestado())
            throw new InvalidOperationException("Exemplar indisponível para empréstimo.");

        Membro = membro;
        Exemplar = exemplar;
        DataRetirada = dataRetirada.Date;
        PrazoDevolucao = DataRetirada.AddDays(14);

        Exemplar.RegistrarEmprestimo();
    }

    public bool EstaAtivo()
    {
        return DataEfetivaDevolucao == null;
    }

    public int CalcularDiasAtraso()
    {
        if (DataEfetivaDevolucao is not DateTime dataDevolucao)
            return 0;

        return Math.Max(0,
            (dataDevolucao.Date - PrazoDevolucao.Date).Days);
    }

    public void RegistrarDevolucao(DateTime dataDevolucao)
    {
        if (!EstaAtivo())
            throw new InvalidOperationException("Empréstimo já encerrado.");

        if (dataDevolucao.Date < DataRetirada.Date)
            throw new ArgumentException("Data de devolução inválida.");

        DataEfetivaDevolucao = dataDevolucao.Date;
        Exemplar.RegistrarDevolucao();
    }
}