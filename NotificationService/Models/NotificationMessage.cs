namespace NotificationService.Models
{
    public class NotificationMessage
    {
        public string Tipo { get; set; } // "PedidoCreado", "StockInsuficiente", "PedidoConfirmado"
        public string Destinatario { get; set; } // Email o identificador
        public string Asunto { get; set; }
        public string Mensaje { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public Dictionary<string, object> DatosAdicionales { get; set; } = new();
    }
}