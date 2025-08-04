using Entities.Models.PreguntasVentum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebPOS.Security;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.Entity.Infrastructure;
using System.Data;
using Twilio.TwiML.Voice;
using System.Data.Entity.ModelConfiguration.Conventions;
using Antlr.Runtime;

namespace WebPOS.Controllers.Agendas
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class AgendasController : Controller
    {

        public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }


        // GET: Agendas
        public ActionResult AgendaVendedor()
        {            
            ViewBag.ListaPreguntasRespuestas = GetDetallesPreguntasVendedor();
            return View();
        }

        //Obtenemos las preguntas de la Base de datos para mostrarlo en la Agenda del Vendedor.
        public List<Pregunta> GetDetallesPreguntasVendedor()
        {
            //Creamos objeto para guardar los resultados de la consulta                
            List<Pregunta> listaPreguntasDB = new List<Pregunta>();

            try
            {
                //Obtenemos variables de conecion de base de datos
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                //Obtenemos variable spara nuestra consulta 
                string idUser = Session["AdminUserID"].ToString();
                string idStore = Session["IDSTORE"].ToString();

                //Creamos Query
                string querySQL = "select * from RespuestasVentum where IDUser = " + idUser + " and IDStore = " + idStore+ " and Fecha >= convert(date,GETDATE())";

                //Ejecutamos Qeury
                var dt = oDB.EjecutaQry_Tabla(querySQL, CommandType.Text, "AdminUser", connstringWEB);                

                foreach (DataRow rows in dt.Rows)
                {
                    //Obtenemos el detalle de la pregunta desde la API de Ventum
                    string getPregunta  = GetDetallesPregunta(Int32.Parse(rows["IDPreguntaVentum"].ToString())).ToString(); 

                    //Agregamos resultados a la lista de preguntas con respuesta
                    listaPreguntasDB.Add(new Pregunta { descripcion = getPregunta, respuesta = rows["Respuesta"].ToString() }); 
                }
                oDB.CierraBD();
                return listaPreguntasDB;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //Creamos Metodo para obtener los detalles de las preguntas desde la API de Ventum
        public  string GetDetallesPregunta(int idPrgeunta)
        {
            Pregunta ListaPregunta = new Pregunta();
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var client = new HttpClient())
                {
                    HttpResponseMessage response = client.GetAsync("http://ventumsupervision.mx/api/dormimundo/question/" + idPrgeunta).GetAwaiter().GetResult();
                    if (response.IsSuccessStatusCode)
                    {
                        // Leer el contenido de la respuesta de forma síncrona
                        string responseData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        ListaPregunta = JsonConvert.DeserializeObject<Pregunta>(responseData);                        
                    }
                    return ListaPregunta.data[0].nombre;
                }
            }
            catch (Exception ex)
            {
                throw;
            }           
        }





    }
}