using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Models.EnviosQR
{
    public class EnviosDetalle
    {
        public int IDEnvio { get; set; }
        public int linea { get; set; }
        public int idArticulo { get; set; }
        public string nombreArticulo { get; set; }
        public int tiendaOrigen { get; set; }
        public string nombreOrigen { get; set; }
        public string nombreDestino { get; set; }
        public int tiendaDestino{ get; set; }
        public int cantidad{ get; set; }
        public int cantidadAceptada { get; set; }
        public int cantidadPendiente{ get; set; }        
        public string status{ get; set; }
        public string comentarios{ get; set; }

        public int IDSap { get; set; }
        public string fecha { get; set; }
        public string fechaEscaneo { get; set; }
        public string nombreTienda { get; set; }
        public int dias{ get; set; }



    }
}
