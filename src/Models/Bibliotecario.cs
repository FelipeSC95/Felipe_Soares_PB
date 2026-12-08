using GestaoBibliotecaUniversitaria.Models;
using System.Collections.Generic;

public class Bibliotecario : UsuarioBiblioteca
{
    public Bibliotecario(string nome) : base(nome)
    {
    }

    public override List<string> ObterPermissoes()
    {
        return new List<string>
        {
            "Cadastrar livros",
            "Gerenciar acervo",
            "Gerenciar membros",
            "Processar emprestimos",
            "Processar devolucoes",
            "Gerenciar reservas",
            "Gerenciar multas"
        };
    }
}