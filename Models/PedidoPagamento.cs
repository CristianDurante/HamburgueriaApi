using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class PedidoPagamento
    {
        public int PedidoPagamentoId { get; set; }
        public Pedido PedidoId { get; set; }
        public FormasPagamento FormaPagamentoId { get; set; }

        public PedidoPagamento()
        {
            
        }

    }
}