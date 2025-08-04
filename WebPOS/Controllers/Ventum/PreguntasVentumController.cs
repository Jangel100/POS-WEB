using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebPOS.Security;
using Newtonsoft.Json;
using Entities.Models.PreguntasVentum;
using Microsoft.Ajax.Utilities;
using CrystalDecisions.Shared.Json;
using System.Text;
using NPOI.POIFS.Crypt.Dsig;
using System.Configuration;
using System.Data;
using Entities.viewsModels;

namespace WebPOS.Controllers
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class PreguntasVentumController : Controller
    {
        // GET: PreguntasVentum
        public ActionResult Index()
        
        {
            return View();
        }

        public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public async Task<JsonResult> GetPreguntasRandomList(int limit, bool random)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, "http://ventumsupervision.mx/api/dormimundo/question?limit="+limit+"&random="+random);
                    request.Headers.Add("accept", "application/json");
                    var content = new MultipartFormDataContent();
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    var respuesta = response.Content.ReadAsStringAsync().Result;

                    Pregunta ListaPregunta = JsonConvert.DeserializeObject<Pregunta>(respuesta);

                    return Json(ListaPregunta.data, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> GetPreguntasList()
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, "http://ventumsupervision.mx/api/dormimundo/question");
                    request.Headers.Add("accept", "application/json");
                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent("1"), "limit");
                    content.Add(new StringContent("true"), "random");
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    var respuesta = response.Content.ReadAsStringAsync().Result;

                    Pregunta ListaPregunta = JsonConvert.DeserializeObject<Pregunta>(respuesta);

                    return Json(ListaPregunta.data, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> GuardarPregunta(string question, string description)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {

                    var request = new HttpRequestMessage(HttpMethod.Post, "http://ventumsupervision.mx/api/dormimundo/question");
                    request.Headers.Add("Accept", "application/json");
                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent(question), "question");
                    content.Add(new StringContent(description), "description");
                    request.Content = content;
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    var respuesta1 = await response.Content.ReadAsStringAsync();
                    string respuesta = response.StatusCode.ToString();
                    return Json(respuesta, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> DeletePregunta(int idPregunta)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Delete, "http://ventumsupervision.mx/api/dormimundo/question/" + idPregunta);
                    request.Headers.Add("Accept", "application/json");
                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent("1"), "limit");
                    content.Add(new StringContent("true"), "random");
                    request.Content = content;
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    //var respuesta1 = await response.Content.ReadAsStringAsync();
                    string respuesta = response.StatusCode.ToString();
                    return Json(respuesta, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> EnviarRespuestas(string JsonStringon)
        {            
            string error = "";
            Utilities.DBMaster oDB = new Utilities.DBMaster();           
            try
            {               
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, "http://ventumsupervision.mx/api/dormimundo/answer");
                    dynamic JsonSt = Newtonsoft.Json.JsonConvert.DeserializeObject(JsonStringon);                    
                    var content = new StringContent(JsonSt, null, "application/json");
                    request.Content = content;
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    var res = await response.Content.ReadAsStringAsync();
                    string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                    string idUser = Session["AdminUserID"].ToString();
                    string idStore= Session["IDSTORE"].ToString();
                    Pregunta ListaPregunta = JsonConvert.DeserializeObject<Pregunta>(JsonSt);
                    foreach (var item in ListaPregunta.respuestas)
                    {
                        var sQuery = "insert into RespuestasVentum (IDUser,IDStore, IDPreguntaVentum, Respuesta, Fecha) values (" + idUser+","+ idStore +","+ item.id_respuesta+",'"+item.respuesta+"' ,GETDATE())";
                        var resUpdate = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);
                    }
                    return Json(res, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult ConsultarRegistroVentum()
        {
            try
            {
                string sQuery;
                string error = "";
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string idUser = Session["AdminUserID"].ToString();
                string idStore = Session["IDSTORE"].ToString();

                sQuery = "select fecha from RespuestasVentum Where IDUser=" + idUser+ " And IDStore ="+idStore+ " and Fecha >= convert(date,GETDATE())";

                var dt = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "AdminUser", connstringWEB);

                string fecha = "";
                foreach (DataRow rows in dt.Rows)
                {
                    fecha = rows["fechaVentum"].ToString();
                }

                string fechaDB="";
                if (fecha != "")
                {
                     fechaDB = Convert.ToDateTime(fecha).ToString("dd/MM/yyyy");
                }                
                var fechaHoy= DateTime.Now.ToString("dd/MM/yyyy");

                TiendaSelectedView info = new TiendaSelectedView();
                info.Franquicia = Session["FRCARDCODE"].ToString();

                if (fechaDB == fechaHoy)
                {
                    info.DBName = "NoMostrar";
                    return Json(info, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    info.DBName = "SiMostrar";
                    return Json(info, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("Error", JsonRequestBehavior.AllowGet);
                throw;
            }
           
        }
    }
}