namespace Common.Events
{
    public class PedidoCreadoEvent
    {
        public int PedidoId { get; set; }
        public string CodigoPedido { get; set; }
        public int ClienteId { get; set; }
        public List<ItemPedido> Items { get; set; } = new();
        public DateTime FechaCreacion { get; set; }
    }
}