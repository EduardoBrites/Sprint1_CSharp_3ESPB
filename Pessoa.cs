using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Sprint1
{
    /// <summary>
    /// Classe pessoa
    /// </summary>
    internal class Pessoa
    {
        // Definição das variaveis da classe pessoa
        public Guid Id { get; private set; }
        public string Nome { get; set; }
        public int Minutagem { get; set; }
        public double Litros { get; set; }
        public int Sono { get; set; }

        // Construtor da classe pessoa
        public Pessoa(string nome, int minutagem, double litros, int sono)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Minutagem = minutagem;
            Litros = litros;
            Sono = sono;
        }
    }
}
