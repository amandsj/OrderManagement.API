namespace OrderManagement.API.Application.DTOs.Pedidos
{
    public class CriarPedidoDto
    {
        public int ClienteId { get; set; }
        public List<ItemPedidoDto> Itens { get; set; }
    }

    public class ItemPedidoDto
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}

