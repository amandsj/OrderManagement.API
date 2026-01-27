using OrderManagement.API.Domain.Entities.Enums;

namespace OrderManagement.API.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.Now;

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public StatusPedido Status { get; set; } = StatusPedido.Criado;

        public decimal Total { get; set; }

        public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }

}
