using GestaoBibliotecaUniversitaria.Enums;
using GestaoBibliotecaUniversitaria.Models;
using System;
using System.Collections.Generic;

SistemaBiblioteca sistema = new();

try
{
    Membro membro = new(
        "Carlos Silva",
        "2026001",
        TipoMembro.Aluno,
        true
    );

    Bibliotecario bibliotecario = new("Ana Souza");

    Livro livro = new(
        "Clean Code",
        "Robert C. Martin",
        "9780132350884"
    );

    sistema.CadastrarLivro(livro);
    sistema.CadastrarMembro(membro);

    Exemplar exemplar = sistema.CadastrarExemplar(
        livro,
        "PAT-001",
        EstadoConservacao.Adequado
    );

    Exemplar segundoExemplar = sistema.CadastrarExemplar(
        livro,
        "PAT-002",
        EstadoConservacao.Adequado
    );

    Console.WriteLine("\nExemplares cadastrados:");

    foreach (Exemplar item in livro.Exemplares)
    {
        Console.WriteLine($"- {item.CodigoPatrimonio}");
    }

    List<UsuarioBiblioteca> usuarios = new()
    {
        membro,
        bibliotecario
    };

    foreach (UsuarioBiblioteca usuario in usuarios)
    {
        Console.WriteLine($"\n{usuario.Nome}:");

        foreach (string permissao in usuario.ObterPermissoes())
        {
            Console.WriteLine($"- {permissao}");
        }
    }

    try
    {
        Emprestimo emprestimo = sistema.ProcessarEmprestimo(
            membro,
            exemplar,
            DateTime.Today
        );

        Console.WriteLine("\nEmpréstimo realizado!");
        Console.WriteLine($"Livro: {livro.Titulo}");
        Console.WriteLine($"Membro: {membro.Nome}");
        Console.WriteLine($"Devolução: {emprestimo.PrazoDevolucao:d}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Não foi possível realizar o empréstimo: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Dados inválidos: {ex.Message}");
    }

    try
    {
        Livro livroDuplicado = new(
            "Clean Code",
            "Robert C. Martin",
            "9780132350884"
        );

        sistema.CadastrarLivro(livroDuplicado);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"\nErro no cadastro: {ex.Message}");
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erro nos dados: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Operação não permitida: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Erro inesperado: {ex.Message}");
}
