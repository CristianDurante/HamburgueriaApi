using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }
        public Categoria CategoriaId { get; set; }
        public bool Ativo { get; set; }

        public Produto()
        {
            
        }

    }
}