using GestaoBibliotecaUniversitaria.Enums;

public class Exemplar
{
    public string CodigoPatrimonio { get; private set; }
    public EstadoConservacao Estado { get; private set; }
    public Livro Livro { get; private set; }
    public bool EstaEmprestado { get; private set; }

    public Exemplar(string codigoPatrimonio, EstadoConservacao estado, Livro livro)
    {
        CodigoPatrimonio = codigoPatrimonio;
        Estado = estado;
        Livro = livro;
        EstaEmprestado = false;

        Livro.AdicionarExemplar(this);
    }

    public bool EstaDisponivel()
    {
        return !EstaEmprestado;
    }

    public bool PodeSerEmprestado()
    {
        return EstaDisponivel() &&
               Estado == EstadoConservacao.Adequado;
    }

    public void AtualizarEstado(EstadoConservacao novoEstado)
    {
        Estado = novoEstado;
    }

    public void RegistrarEmprestimo()
    {
        EstaEmprestado = true;
    }

    public void RegistrarDevolucao()
    {
        EstaEmprestado = false;
    }
}