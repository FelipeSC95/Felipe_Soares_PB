using System.Collections.Generic;
using System.Linq;

public class Livro
{
    private readonly List<Exemplar> _exemplares = new();

    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public string ISBN { get; private set; }

    public IReadOnlyCollection<Exemplar> Exemplares => _exemplares.AsReadOnly();

    public Livro(string titulo, string autor, string isbn)
    {
        Titulo = titulo;
        Autor = autor;
        ISBN = isbn;
    }

    public void AdicionarExemplar(Exemplar exemplar)
    {
        if (!_exemplares.Contains(exemplar))
        {
            _exemplares.Add(exemplar);
        }
    }

    public bool ConsultarDisponibilidade()
    {
        return _exemplares.Any(e => e.PodeSerEmprestado());
    }

    public bool PossuiExemplaresEmprestados()
    {
        return _exemplares.Any(e => e.EstaEmprestado);
    }
}