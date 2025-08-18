using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Pedidoswise.Datos.DTOs
{
    public class ItemDTO
    {
        public int ProductoId { get; set; }

        [Required]
        public int Cantidad { get; set; }
    }
}
