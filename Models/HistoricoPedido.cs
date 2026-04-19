using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class HistoricoPedido
    {
        public int HistoricoId { get; set; }
        public Pedido PedidoId { get; set; }
        public Cliente ClienteId { get; set; }
        public DateTime DataPerido { get; set; }
        public DateTime DataConclusao { get; set; }
        public string Status { get; set; }
        public double ValorTotal { get; set; }

        public HistoricoPedido()
        {

        }
    }
}