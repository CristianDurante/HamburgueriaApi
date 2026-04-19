using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Nome { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public DateTime DataCadastro { get; set; }
        public Endereco endereco { get; set; }
        public Cliente(string nome, string telefone)
        {
            this.Nome = nome;
            this.Telefone = telefone;

        }

        public Cliente()
        {
        }
    }
}