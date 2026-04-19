using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class Endereco
    {
        public int EnderecoId { get; set; }
        public string Rua { get; set; }
        public Cliente ClienteId { get; set; }
        public string Numero { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Cep { get; set; }
        public string Complemento { get; set; }

        public Endereco(string rua, string numero, Cliente cliente)
        {
            this.Rua = rua;
            this.Numero = numero;
            this.ClienteId = cliente;
        }

        public Endereco()
        {
            
        }

    }
}