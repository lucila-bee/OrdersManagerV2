namespace Common.Events
{
    public class StockVerificadoEvent
    {
        public int PedidoId { get; set; }
        public bool StockSuficiente { get; set; }
        public List<ProductoStock> ProductosVerificados { get; set; } = new();
        public string Mensaje { get; set; }
    }
}