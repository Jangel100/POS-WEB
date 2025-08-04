using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Models.PreguntasVentum
{
    public class RespuestasVentum
    {
        public int ID{ get; set; }
        public int IDUser{ get; set; }
        public int IDStore{ get; set; }
        public int IDPreguntaVentum{ get; set; }
        public string respuesta{ get; set; }
        public DateTime fecha{ get; set; }
        public string id_respuesta { get; set; }      

    }



}
