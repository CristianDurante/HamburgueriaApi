using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Models
{
    public class ItensPedido
    {
        public int ItemPedidoId { get; set; }
        public Pedido PedidoId { get; set; }
        public Produto ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }

        public ItensPedido(Pedido pedidoId, Produto produtoId)
        {
            this.PedidoId = pedidoId;
            this.ProdutoId = produtoId;
        }

        public ItensPedido()
        {
            
        }
    }
}