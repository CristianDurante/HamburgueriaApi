using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class FormasPagamento
    {
        public int FormaPagamentoId { get; set; }
        public string Nome { get; set; }

        public FormasPagamento()
        {
            
        }
    }
}