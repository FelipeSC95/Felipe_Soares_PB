using GestaoBibliotecaUniversitaria.Enums;
using GestaoBibliotecaUniversitaria.Models;
using System;
using System.Collections.Generic;

public class Membro : UsuarioBiblioteca
{
    public string Matricula { get; private set; }
    public TipoMembro Tipo { get; private set; }
    public bool CadastroValido { get; private set; }

    public Membro(string nome, string matricula, TipoMembro tipo, bool cadastroValido)
        : base(nome)
    {
        Matricula = matricula;
        Tipo = tipo;
        CadastroValido = cadastroValido;
    }

    public bool TemCadastroValido()
    {
        return CadastroValido;
    }

    public bool PodeRealizarNovoEmprestimo(int emprestimosAtivos)
    {
        return CadastroValido && emprestimosAtivos < 3;
    }

    public override List<string> ObterPermissoes()
    {
        return new List<string>
        {
            "Consultar acervo",
            "Consultar disponibilidade",
            "Solicitar emprestimo",
            "Realizar reserva"
        };
    }
}