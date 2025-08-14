namespace StockService.Datos.Entidades
{
    public class StockActual
    {
        public int ProductoId { get; set; }
        public int StockDisponible { get; set; }
        public int StockReservado { get; set; }
        public int StockTotal => StockDisponible + StockReservado;
        public DateTime UltimaActualizacion { get; set; }
        
        public virtual Producto Producto { get; set; }
    }
}