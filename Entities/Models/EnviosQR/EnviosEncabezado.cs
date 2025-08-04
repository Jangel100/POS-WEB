using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Models.EnviosQR
{
    public class EnviosEncabezado
    {
        public int IDEnvio { get; set; }
        public string fechaEnvio{ get; set; }
        public string status{ get; set; }
        public string idUsuario{ get; set; }
        public string tipoEnvio{ get; set; }
        public string idSap{ get; set; }
        public string fechaScaneoQR { get; set; }
        public string comentarios { get; set; }
    }
}
