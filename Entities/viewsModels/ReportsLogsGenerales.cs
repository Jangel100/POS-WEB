using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.viewsModels
{
    public class ReportsLogsGenerales
    {
        public string id{ get; set; }
        public string idOperacion{ get; set; }
        public string tipoOperacion{ get; set; }
        public string idUsuario{ get; set; }
        public string tipoMovimiento{ get; set; }
        public string fecha{ get; set; }        
        public string comentarioDescriptivo{ get; set; }
        public string responsable{ get; set; }
        public string modulo{ get; set; }
        public string folio{ get; set; }
    }
}
