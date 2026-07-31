using ControleEstoque.API.DTOs;
using ControleEstoque.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEstoque.API.Tests.Services
{
    public class PedidoServiceTest
    {
        [Fact]
        public async Task CriarPedidoAsync_ComEstoqueSuficiente_DeveCriarpedidoEDeduzirEstoque()
        {

            // Arrange: Popular o banco em memória com cliente, forma de pagamento e produtos(estoque = 10)
            using var context = CreateContext(Guid.NewGuid().ToString());
            var service = new PedidoService(context);
            var cliente = new Cliente() { Id = 1, Email = "cliente@mail.com", Perfil = PerfilUsuario.Cliente };
            var formaPagamento = new FormaPagamento() { Id = 1, Nome =  " Cartão de Crédito", Ativo = true };
            var produto = new Produto() { Id = 1, Nome = "Cama", FornecedorId= 1, QuantidadeEstoque = 10 };

            context.Clientes.Add(cliente);
            context.FormasPagamento.Add(formaPagamento);
            context.Produtos.Add(produto);
            await context.SaveChangesAsync();

            var itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = produto.Id, Quantidade = 3  } };

            //Act: Criar pedido compondo 3 unidades do produto
            var pedido = await service.CriarPedidoAsync(cliente.Id, formaPagamento.Id, new List<ItemPedidoDto>
            {
                
            //assert: Valida que o pedido foi criado e o estoque foi reduzido de 10 para?
            Assert .NotNull(pedido);
                Assert.Equal(
        }

    }
}
