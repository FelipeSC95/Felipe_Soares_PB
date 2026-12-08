using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoBibliotecaUniversitaria.Models
{
    using System.Collections.Generic;

    public abstract class UsuarioBiblioteca
    {
        public string Nome { get; protected set; }

        protected UsuarioBiblioteca(string nome)
        {
            Nome = nome;
        }

        public abstract List<string> ObterPermissoes();
    }
}
