using OrderManagement.API.Application.DTOs.Pedidos;
using OrderManagement.API.Domain.Entities;
using OrderManagement.API.Domain.Entities.Enums;
using OrderManagement.API.Infrastructure.Data;
using System.Collections.Generic;

namespace OrderManagement.API.Application.Services

{
    public class PedidoService
    {
        private readonly AppDbContext _context;

        public PedidoService(AppDbContext context)
        {
            _context = context;
        }

        public Pedido CriarPedido(CriarPedidoDto dto)
        {
            var cliente = _context.Clientes.Find(dto.ClienteId)
                ?? throw new KeyNotFoundException("Cliente não encontrado");

            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                Status = StatusPedido.Criado
            };

            decimal total = 0;

            foreach (var item in dto.Itens)
            {
                var produto = _context.Produtos.Find(item.ProdutoId)
                    ?? throw new KeyNotFoundException("Produto não encontrado");

                var itemPedido = new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco
                };

                total += item.Quantidade * produto.Preco;
                pedido.Itens.Add(itemPedido);
            }

            pedido.Total = total;

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            return pedido;
        }
    }


}
