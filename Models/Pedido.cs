using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; }
        public Cliente ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public string Status { get; set; } = "Pendente";
        public double ValorTotal { get; set; }

        public Pedido()
        {
            
        }

    }
}