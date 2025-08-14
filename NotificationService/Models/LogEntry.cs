namespace NotificationService.Models
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Nivel { get; set; } // "INFO", "WARNING", "ERROR"
        public string Servicio { get; set; } // "PedidoService", "StockService"
        public string Evento { get; set; }
        public string Mensaje { get; set; }
        public string DetallesJson { get; set; }
    }
}