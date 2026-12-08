using GestaoBibliotecaUniversitaria.Enums;
using System;

public class Reserva
{
    public DateTime DataReserva { get; private set; }
    public Membro Membro { get; private set; }
    public Livro Livro { get; private set; }
    public SituacaoReserva Situacao { get; private set; }

    public Reserva(Membro membro, Livro livro)
    {
        if (!membro.TemCadastroValido())
            throw new InvalidOperationException("Cadastro inválido.");

        if (!livro.PossuiExemplaresEmprestados())
            throw new InvalidOperationException("Não há exemplares emprestados.");

        Membro = membro;
        Livro = livro;
        DataReserva = DateTime.Now;
        Situacao = SituacaoReserva.Ativa;
    }

    public void CancelarReserva()
    {
        Situacao = SituacaoReserva.Cancelada;
    }

    public void MarcarComoAtendida()
    {
        Situacao = SituacaoReserva.Atendida;
    }
}