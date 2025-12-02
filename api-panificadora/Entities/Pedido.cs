namespace api_panificadora.Entities
{
    public class Pedido
    {
        public int Id { get; set; }

        // Cliente que fez o pedido
        public Cliente Cliente { get; set; }

        // Lista de produtos e suas quantidades
        public List<PedidoItem> Itens { get; set; } = new();
    }

}
