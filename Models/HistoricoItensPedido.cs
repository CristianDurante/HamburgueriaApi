using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class HistoricoItensPedido
    {
        public int HistoricoItemId { get; set; }
        public HistoricoPedido HistoricoId { get; set; }
        public string ProdutoNome { get; set; }
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public HistoricoItensPedido()
        {
            
        }

    }
}