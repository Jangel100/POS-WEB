using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Models.PreguntasVentum
{
    public class Pregunta
    {
        public string message { get; set; }
        public int result { get; set; }
        
        public int Id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }

        public List<Pregunta> data { get; set; }


        //Propiedades adicionales para recibir las respuestas del JS como Json y trasnformarlas a objeto 
        public string email { get; set; }
        public int id_respuesta { get; set; }
        public string respuesta { get; set; }
        public List<Pregunta> respuestas { get; set; }
    }
}
