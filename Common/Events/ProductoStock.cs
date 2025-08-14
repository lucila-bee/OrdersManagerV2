using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Events
{
    public class ProductoStock
    {
        public int ProductoId { get; set; }
        public int CantidadSolicitada { get; set; }
        public int StockDisponible { get; set; }
        public bool Disponible { get; set; }
    }
}
