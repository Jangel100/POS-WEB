using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.viewsModels
{
    public class ReportsFacturacionFranquictario
    {
        public string socioDeNegocio { get; set; }
        public string franquicia{ get; set; }
        public string fecha{ get; set; }
        public string fechaPago{ get; set; }
        public string personaDeContacto{ get; set; }
        public string documentoSAP{ get; set; }
        public string referenciaSAP{ get; set; }
        public string tipoFactura{ get; set; }
        public string total{ get; set; }
        public string cantidadPagada{ get; set; }
        public string restante{ get; set; }
        public string status{ get; set; }

        public string foliPOS { get; set; }
        public string toalVentaSinIva { get; set; }




    }
}
