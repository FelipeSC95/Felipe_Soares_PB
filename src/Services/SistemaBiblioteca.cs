using GestaoBibliotecaUniversitaria.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

public class SistemaBiblioteca
{
    private readonly List<Livro> _livros = new();
    private readonly List<Membro> _membros = new();
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly List<Reserva> _reservas = new();
    private readonly List<Multa> _multas = new();

    public IReadOnlyCollection<Livro> Livros => _livros.AsReadOnly();
    public IReadOnlyCollection<Membro> Membros => _membros.AsReadOnly();
    public IReadOnlyCollection<Emprestimo> Emprestimos => _emprestimos.AsReadOnly();
    public IReadOnlyCollection<Reserva> Reservas => _reservas.AsReadOnly();
    public IReadOnlyCollection<Multa> Multas => _multas.AsReadOnly();

    public void CadastrarLivro(Livro livro)
    {
        if (livro == null)
            throw new ArgumentNullException(nameof(livro));

        if (_livros.Any(l => l.ISBN == livro.ISBN))
            throw new InvalidOperationException("ISBN já cadastrado.");

        _livros.Add(livro);
    }

    public void CadastrarMembro(Membro membro)
    {
        if (membro == null)
            throw new ArgumentNullException(nameof(membro));

        if (_membros.Any(m => m.Matricula == membro.Matricula))
            throw new InvalidOperationException("Membro já cadastrado.");

        _membros.Add(membro);
    }

    public Exemplar CadastrarExemplar(
        Livro livro,
        string codigoPatrimonio,
        EstadoConservacao estado)
    {
        if (!_livros.Contains(livro))
            throw new InvalidOperationException("Livro não cadastrado.");

        return new Exemplar(codigoPatrimonio, estado, livro);
    }

    public List<Livro> ConsultarAcervo(string pesquisa)
    {
        if (string.IsNullOrWhiteSpace(pesquisa))
            return new List<Livro>(_livros);

        return _livros.Where(l =>
            l.Titulo.Contains(pesquisa, StringComparison.OrdinalIgnoreCase) ||
            l.Autor.Contains(pesquisa, StringComparison.OrdinalIgnoreCase) ||
            l.ISBN.Contains(pesquisa, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public bool ConsultarDisponibilidade(string isbn)
    {
        Livro? livro = _livros.FirstOrDefault(l => l.ISBN == isbn);

        if (livro == null)
            throw new InvalidOperationException("Livro não encontrado.");

        return livro.ConsultarDisponibilidade();
    }

    public Emprestimo ProcessarEmprestimo(
        Membro membro,
        Exemplar exemplar,
        DateTime dataRetirada)
    {
        if (!_membros.Contains(membro))
            throw new InvalidOperationException("Membro não cadastrado.");

        if (!_livros.Contains(exemplar.Livro))
            throw new InvalidOperationException("Livro não cadastrado.");

        int ativos = _emprestimos.Count(e =>
            e.Membro == membro && e.EstaAtivo());

        if (!membro.PodeRealizarNovoEmprestimo(ativos))
            throw new InvalidOperationException(
                "Cadastro inválido ou limite de empréstimos atingido.");

        Emprestimo emprestimo =
            new Emprestimo(membro, exemplar, dataRetirada);

        _emprestimos.Add(emprestimo);

        return emprestimo;
    }

    public Multa? ProcessarDevolucao(
        Emprestimo emprestimo,
        DateTime dataDevolucao,
        decimal valorPorDia)
    {
        if (!_emprestimos.Contains(emprestimo))
            throw new InvalidOperationException("Empréstimo não encontrado.");

        emprestimo.RegistrarDevolucao(dataDevolucao);

        if (emprestimo.CalcularDiasAtraso() > 0)
        {
            Multa multa = new Multa(emprestimo.Membro, emprestimo);

            multa.CalcularValor(valorPorDia);
            _multas.Add(multa);

            return multa;
        }

        return null;
    }

    public Reserva RealizarReserva(Membro membro, Livro livro)
    {
        if (!_membros.Contains(membro))
            throw new InvalidOperationException("Membro não cadastrado.");

        if (!_livros.Contains(livro))
            throw new InvalidOperationException("Livro não cadastrado.");

        Reserva reserva = new Reserva(membro, livro);

        _reservas.Add(reserva);

        return reserva;
    }

    public void RegistrarPagamento(Multa multa)
    {
        if (!_multas.Contains(multa))
            throw new InvalidOperationException("Multa não encontrada.");

        multa.MarcarComoPaga();
    }
}