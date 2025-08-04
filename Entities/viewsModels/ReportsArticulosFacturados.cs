using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.viewsModels
{
    public class ReportsArticulosFacturados
    {
        public string fecha { get; set; }
        public string cliente { get; set; }
        public string factura { get; set; }
        public string descripcion { get; set; }
        public string cantidad { get; set; }
        public string pUnitario { get; set; }
        public string nTienda { get; set; }
        public string fPOS { get; set; }
        public string comentarios { get; set; }
    }
}
