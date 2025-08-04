using System;
using System.Collections.Generic;
using System.Web.Mvc;
using WebPOS.Security;
using BL.Interface;
using BL.Franquicias;
using Entities.Models.Garantias;
using Newtonsoft.Json;
using System.IO;
using System.Configuration;
using System.Data;
using System.Net.Mail;
using System.Net;
using Entities.Models.Payback;
using WebPOS.Utilities;
using System.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using NPOI.SS.Formula.Functions;


namespace WebPOS.Controllers.Garantias
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]

    public class GarantiasController : Controller
    {

        readonly IFranquiciasBL _GarantiasBL;
        private string connstringWEB;

        // GET: Garantias
        public GarantiasController(IFranquiciasBL garantiasBL)
        {
            _GarantiasBL = garantiasBL;
        }
        public GarantiasController()
        {
            _GarantiasBL = new FranquiciasBL();
        }
        public ActionResult Index()
        {
            return View("Index");
        }
        public JsonResult LoadDatas()
        {
            string JsonResult = string.Empty;
            List<GarantiasIn> ListGarantias;
            try
            {
                ListGarantias = _GarantiasBL.GetGarantias();
                if (ListGarantias != null)
                {
                    //JsonResult = JsonConvert.SerializeObject(ListGarantias);
                    //return Json(JsonResult, JsonRequestBehavior.AllowGet);
                    System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                    serializer.MaxJsonLength = 500000000;

                    var json = Json(ListGarantias, JsonRequestBehavior.AllowGet);
                    json.MaxJsonLength = 500000000;
                    return json;
                }
            }
            catch (Exception ex)
            {
                return Json(ex, JsonRequestBehavior.AllowGet);
            }
            return Json(null);
        }
        public ActionResult ApruebaGarantia()
        {
            return View();
        }
        public JsonResult GarantiasxAprobar()
        {
            string JsonResult = string.Empty;
            List<GarantiasIn> ListaGaxAprobar;
            try
            {
                ListaGaxAprobar = _GarantiasBL.GetGarantiasxAprobar();
                if (ListaGaxAprobar != null)
                {
                    JsonResult = JsonConvert.SerializeObject(ListaGaxAprobar);
                    return Json(JsonResult);
                }
            }
            catch (Exception ex)
            {
            }
            return Json(null);
        }

        public JsonResult RealizaAccion(string JsonObj)
        {
            try
            {
                string folderPath = @"C:\UploadedFiles";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string JsonString = string.Empty;
                var ResponseAction = _GarantiasBL.ResponseAction(JsonObj);
                var JsonResult = JsonConvert.SerializeObject(ResponseAction);
                return Json(JsonResult);
            }
            catch (Exception Ex)
            {
            }
            return Json(null);
        }

        public ActionResult SolicitudGarantia()
        {
            try
            {
                List<SelectListItem> listaFranquicias = new List<SelectListItem>();
                List<SelectListItem> listaModelos = new List<SelectListItem>();

                connstringWEB = ConfigurationManager.ConnectionStrings["DBConnSAP"].ConnectionString;
                string sQuery;
                string sQuery2;
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();
                sQuery = "SELECT OC.CardCode,OC.CardName FROM DORMIMUNDO_PRODUCTIVA.dbo.OCRD OC JOIN DORMIMUNDOPOS.dbo.AdminFranquicia AF ON (AF.Franquicia = OC.CardCode)";
                Utilities.DBMaster obj = new Utilities.DBMaster();
                dt = obj.EjecutaQry_Tabla(sQuery.ToString(), CommandType.Text, "Codigo,Nombre", connstringWEB);

                string franquicia = Session["Franquicia"].ToString();

                foreach (DataRow Drow in dt.Rows)
                {
                    string codigo = Drow.ItemArray[0].ToString();
                    string nombre = Drow.ItemArray[1].ToString();

                    listaFranquicias.Add(new SelectListItem { Value = codigo, Text = nombre });
                }
                listaFranquicias.Insert(0, new SelectListItem { Value = "", Text = "--Seleccione Franquicia--" });


                //sQuery = "";
                //connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                //string idTienda = Session["IDSTORE"].ToString();
                //sQuery = "Select storeName,Delegacion from AdminStore where AdminStoreID=" + idTienda;
                //dt = obj.EjecutaQry_Tabla(sQuery.ToString(), CommandType.Text, "storeName,Delegacion", connstringWEB);

                //AdminStore Tienda = new AdminStore();

                //foreach (DataRow Drow in dt.Rows)
                //{
                //    string nombre = Drow.ItemArray[0].ToString();
                //    string ciudad = Drow.ItemArray[1].ToString();
                //    Tienda.StoreName = nombre;
                //    Tienda.StoreCiudad = ciudad;
                //}




                connstringWEB = ConfigurationManager.ConnectionStrings["DBConnSAP"].ConnectionString;
                sQuery2 = "select distinct ItemCode as code, ItemName as NAME, isnull(U_BXP_CVEB, 'N/A') as CCorta from DORMIMUNDO_PRODUCTIVA.dbo.OITM where QryGroup7 = 'Y' and QryGroup8 = 'N' and(QryGroup43 = 'N' or QryGroup42 = 'Y') or QryGroup7='N' and QryGroup8='Y' order by NAME";
                dt2 = obj.EjecutaQry_Tabla(sQuery2.ToString(), CommandType.Text, "Codigo,Nombre,Siglas", connstringWEB);

                foreach (DataRow Drow in dt2.Rows)
                {
                    string codigo = Drow.ItemArray[0].ToString();
                    string nombre = Drow.ItemArray[1].ToString();
                    listaModelos.Add(new SelectListItem { Value = codigo, Text = nombre });
                }
                listaModelos.Insert(0, new SelectListItem { Value = "", Text = "--Seleccione Modelo--" });



                //return Json(ObFact, JsonRequestBehavior.AllowGet);

                ViewBag.franquicias = listaFranquicias;
                ViewBag.modelos = listaModelos;
                //ViewBag.tienda = Tienda;
                obj.CierraBD();
                return View();
            }
            catch (Exception ex)
            {
                var payback = new PaybackController();
                ListRquestPurchase requestR = new ListRquestPurchase();
                String archivo_log = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogTimbrado_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Garantias/SolicitudGarantia: " + ex);
                throw;
            }

        }


        public JsonResult CrearGarantia(GarantiasIn garantia)
        {
            try
            {
                if (garantia == null)
                {
                    return Json(0, JsonRequestBehavior.AllowGet);
                }
                int hundimiento = garantia.Hundimiento == true ? 1 : 0;
                int resortes = garantia.Resortes == true ? 1 : 0;
                int tela = garantia.Tela == true ? 1 : 0;
                int otros = garantia.Otros == true ? 1 : 0;

                connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string squery;
                DataTable dt = new DataTable();
                Utilities.DBMaster obj = new Utilities.DBMaster();



                string nombreArticulo = "select ItemCode from DORMIMUNDO_PRODUCTIVA.dbo.OITM where ItemName  = '" + garantia.ItemName + "'";
                dt = obj.EjecutaQry_Tabla(nombreArticulo.ToString(), CommandType.Text, "OITM", connstringWEB);

                garantia.ItemName = dt.Rows[0]["ItemCode"].ToString();


                squery = "insert into garantias (fecha, franquicia, tienda, fechaventa, fechagaranti, cliente, direccion, quiensol, modelo, auditor, e_mail, estatus, archivos, observaciones, pedidopos, hundimiento, resortes, tela, otros, otros_c, ciudad)";
                squery = squery + "values(getdate(),'" + garantia.Franquicia + "','" + garantia.Tienda + "','" + garantia.FechaVentaString + "','" + garantia.FechaGarantiaString + "','" + garantia.Cliente + "','" + garantia.Direccion + "','" + garantia.QuienSol + "','" + garantia.ItemName + "','" + garantia.Auditor + "','" + garantia.e_mail + "',0,' C:\\ArchivosPruebaGarantias\\UploadedFiles\\" + garantia.rutaArchivo + "','" + garantia.Comentarios + "','" + garantia.pedidoPOS + "'," + hundimiento + "," + resortes + "," + tela + "," + otros + ",'" + garantia.OtrosComentarios + "','" + garantia.Ciudad + "')";

                int registrosafectados = obj.EjecutaQry(squery.ToString(), CommandType.Text, connstringWEB, "");

                //string consultaUltimaGarantia = "select max(id_garantia)as ID_garantia from[DORMIMUNDOPOS_PRUEBAS].[dbo].[Garantias]";
                string consultaUltimaGarantia = "select max(id_garantia)as ID_garantia from Garantias";
                dt = obj.EjecutaQry_Tabla(consultaUltimaGarantia.ToString(), CommandType.Text, "Garantias", connstringWEB);

                int idUltimaGarantia = Int32.Parse(dt.Rows[0]["ID_garantia"].ToString());

                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Se genero la garantía correctamente idGatantia: " + idUltimaGarantia);
                obj.CierraBD();
                return Json(idUltimaGarantia, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Error en metodo CrearGarantia: no se pudo guardar la garantia " + e.ToString());
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> GuardarArchivo(HttpPostedFileBase archivo, int idGarantia)
        {
            GarantiasIn Garantia = new GarantiasIn();
            try
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Garantia entra al metodo Guardar archivo");

                connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();
                Utilities.DBMaster obj = new Utilities.DBMaster();

                //string UltimaGarantia = "select * from [DORMIMUNDOPOS_PRUEBAS].[dbo].[Garantias] where id_garantia =" + idGarantia;
                string UltimaGarantia = "select * from Garantias where id_garantia =" + idGarantia;
                dt = obj.EjecutaQry_Tabla(UltimaGarantia.ToString(), CommandType.Text, "Garantias", connstringWEB);

                string nombreArticulo = "select ItemName from DORMIMUNDO_PRODUCTIVA.dbo.OITM where ItemCode = '" + dt.Rows[0]["Modelo"].ToString() + "'";
                dt2 = obj.EjecutaQry_Tabla(nombreArticulo.ToString(), CommandType.Text, "OITM", connstringWEB);

                Garantia.id_garantia = dt.Rows[0]["id_garantia"].ToString();
                Garantia.Tienda = dt.Rows[0]["Tienda"].ToString();
                Garantia.Comentarios = dt.Rows[0]["Observaciones"].ToString();
                Garantia.Resortes = dt.Rows[0]["Resortes"].ToString() == "True" ? true : false;
                Garantia.Tela = dt.Rows[0]["Tela"].ToString() == "True" ? true : false;
                Garantia.Hundimiento = dt.Rows[0]["Hundimiento"].ToString() == "True" ? true : false;
                Garantia.Otros = dt.Rows[0]["Otros"].ToString() == "True" ? true : false;
                Garantia.OtrosComentarios = dt.Rows[0]["Observaciones"].ToString();
                Garantia.e_mail = dt.Rows[0]["e_mail"].ToString();
                Garantia.NombreModelo = dt2.Rows[0]["ItemName"].ToString();

                ////string Ruta = Server.MapPath("C:\\ArchivosPruebaGarantias\\UploadedFiles\\");
                string rutaLocalPruebas = "C:\\ArchivosGarantias\\UploadedFiles\\";
                ////string Ruta = Server.MapPath(rutaLocal);
                ////string Ruta = Server.MapPath("~/ArchivosGarantias/");
                if (!Directory.Exists(rutaLocalPruebas))
                {
                    Directory.CreateDirectory(rutaLocalPruebas);
                }
                //Oarchivo.SaveAs(rutaLocalPruebas + "\\" + Oarchivo.FileName);
                archivo.SaveAs(rutaLocalPruebas + "\\" + archivo.FileName);

                string rutaDirectorioActual = rutaLocalPruebas + "\\" + archivo.FileName;
                string nuevoNombreDirectorio = Garantia.id_garantia + ".ZIP";

                string rutaDirectorioNuevo = Path.Combine(Path.GetDirectoryName(rutaDirectorioActual), nuevoNombreDirectorio);
                Directory.Move(rutaDirectorioActual, rutaDirectorioNuevo);

                payback.anade_linea_archivo2(LogWeb, "Garantia se guarda correctamente el archivo");
                EnviarCorreo(archivo, Garantia);
                obj.CierraBD();
                return Json(1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Error en metodo GuardarArchivos: " + ex.ToString());
                //EnviarCorreo(archivo, Garantia);
                //payback.anade_linea_archivo2(LogWeb, "Error en metodo GuardarArchivos: se envio el correo pero no se pudo guardar el archivo zip" + ex.ToString());
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EnviarCorreo(System.Web.HttpPostedFileBase Oarchivo, GarantiasIn Garantia)
        {
            try
            {

                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Garantia entra al metodo EnviarCorreo");

                string rutaLocal = "C:\\ArchivosGarantias\\UploadedFiles";
                string mailDestinoVentas = "mmendoza@dormimundo.com.mx,serviciosalcliente@dormimundo.com.mx";
                //string contraseña = "Sysfdo&91$";
                //string contraseña = "rwnfdycseebpnsea";
                string Asunto = "Solicitud de garantía: " + Garantia.id_garantia + " de la tienda: " + Garantia.Tienda;
                string CuerpoCorreo = "<!DOCTYPE html><html>Hemos Enviado un correo electrónico a nuestro departamento de garantías para que revicen tu solicutud con el número:<b>" + Garantia.id_garantia + "</b><br><br>";
                CuerpoCorreo = CuerpoCorreo + "Adjunto encontrarás los archivos correspondientes a esta solicitud.<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Descripción de la Garantía:<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Artículo: " + Garantia.NombreModelo + "<br><br>";
                CuerpoCorreo = CuerpoCorreo + "<b>Defecto(s):</b><br><br>";

                if (Garantia.Hundimiento == true)
                {
                    CuerpoCorreo = CuerpoCorreo + "Hundimiento/";
                }
                if (Garantia.Tela == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Tela/";
                }
                if (Garantia.Resortes == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Resortes/";
                }
                if (Garantia.Otros == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Otros:" + Garantia.OtrosComentarios;
                }
                CuerpoCorreo = CuerpoCorreo + "<br><br><b>Comentario(s):</b><br><br>";
                CuerpoCorreo = CuerpoCorreo + Garantia.Comentarios + "<br><br>";
                CuerpoCorreo = CuerpoCorreo + "No es necesario responder a este correo, solo es con fines informativos.<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Saludos.</html>";




                SmtpClient envios = new SmtpClient();
                MailMessage correos = new MailMessage();

                correos.To.Clear();
                correos.SubjectEncoding = System.Text.Encoding.UTF8;
                correos.BodyEncoding = System.Text.Encoding.UTF8;
                correos.Body = "";
                correos.Subject = "";
                correos.Body = CuerpoCorreo;
                correos.Subject = Asunto;
                correos.IsBodyHtml = true;
                //
                correos.Attachments.Clear();
                Attachment archivoAdjunto = new System.Net.Mail.Attachment(rutaLocal + "\\" + Garantia.id_garantia + ".ZIP");
                correos.Attachments.Add(archivoAdjunto);
                //
                correos.To.Add(Garantia.e_mail);
                correos.From = new MailAddress("sistemaslerma@dormimundo.com.mx");
                envios.Credentials = new NetworkCredential("sistemaslerma@dormimundo.com.mx", "Sysfdo&91$");
                envios.Host = "smtp.dormimundo.com.mx";
                envios.Port = 587;
                envios.EnableSsl = true;

                ServicePointManager.ServerCertificateValidationCallback = (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
                envios.Send(correos);



                SmtpClient envios2 = new SmtpClient();
                MailMessage correos2 = new MailMessage();

                CuerpoCorreo = "";
                CuerpoCorreo = "<!DOCTYPE html><html>Tienes una nueva Solicitud de Aprobación de Garantía con número: <b>" + Garantia.id_garantia + "</b><br><br>";
                CuerpoCorreo = CuerpoCorreo + "Adjunto encontrarás los archivos correspondientes a esta solicitud.<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Descripción de la Garantía:<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Artículo: " + Garantia.NombreModelo + "<br><br>";
                CuerpoCorreo = CuerpoCorreo + "<b>Defecto(s):</b><br><br>";

                if (Garantia.Hundimiento == true)
                {
                    CuerpoCorreo = CuerpoCorreo + "Hundimiento/";
                }
                if (Garantia.Tela == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Tela/";
                }
                if (Garantia.Resortes == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Resortes/";
                }
                if (Garantia.Otros == true)
                {
                    CuerpoCorreo = CuerpoCorreo + " Otros:" + Garantia.OtrosComentarios;
                }
                CuerpoCorreo = CuerpoCorreo + "<br><br><b>Comentario(s):</b><br><br>";
                CuerpoCorreo = CuerpoCorreo + Garantia.Comentarios + "<br><br>";
                CuerpoCorreo = CuerpoCorreo + "No es Necesario responder a este correo, solo es con fines informativos.<br><br>";
                CuerpoCorreo = CuerpoCorreo + " Link de Acceso http://35.173.68.36 <br><br>";
                //CuerpoCorreo = CuerpoCorreo + "<br>Usuario: GARANTIAS<br>";
                //CuerpoCorreo = CuerpoCorreo + "<br>Contraseña: VENTAS <br><br>";
                CuerpoCorreo = CuerpoCorreo + "No es Necesario responder a este correo, solo es con fines informativos.<br><br>";
                CuerpoCorreo = CuerpoCorreo + "Saludos.</html>";

                correos2.To.Clear();
                correos2.SubjectEncoding = System.Text.Encoding.UTF8;
                correos2.BodyEncoding = System.Text.Encoding.UTF8;
                correos2.Body = "";
                correos2.Subject = "";
                correos2.Body = CuerpoCorreo;
                correos2.Subject = Asunto;
                correos2.IsBodyHtml = true;
                correos2.Attachments.Clear();
                correos2.Attachments.Add(archivoAdjunto);
                correos2.To.Add(mailDestinoVentas);
                correos2.From = new MailAddress("sistemaslerma@dormimundo.com.mx");
                envios2.Credentials = new NetworkCredential("sistemaslerma@dormimundo.com.mx", "Sysfdo&91$");
                envios2.Host = "smtp.dormimundo.com.mx";
                envios2.Port = 587;
                envios2.EnableSsl = true;

                ServicePointManager.ServerCertificateValidationCallback = (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
                envios2.Send(correos2);
                envios2.Dispose();

                payback.anade_linea_archivo2(LogWeb, "Garantia se envian los dos correos de garantias correctamente");
            }
            catch (Exception ex)
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Error en metodo enviarCorreo Garantía : " + ex.ToString());
            }
            return null;
        }



        public JsonResult DescargarArchivo(string id_garantia)
        {
            try
            {
                WebClient cliente = new WebClient();

                string _connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                DataTable dt = new DataTable();
                DBMaster oDB1 = new DBMaster();
                string DescargarArc;
                string sQuery = "Select Archivos from Garantias where id_garantia=" + id_garantia;
                dt = oDB1.EjecutaQry_Tabla(sQuery, CommandType.Text, "DatosCorreo", _connstringWEB);
                DescargarArc = dt.Rows[0]["Archivos"].ToString();
                //return File(DescargarArc, "application/force- download","Garantia " + id_garantia);     


                //string rutaGuardar = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string rutaGuardar = "C:\\Users\\Admin\\Downloads";
                cliente.DownloadFile(new Uri(DescargarArc), rutaGuardar + "\\Garantía " + id_garantia + ".zip");
                oDB1.CierraBD();
                return Json("Garantía " + id_garantia + ".zip", JsonRequestBehavior.AllowGet);
                //return Json(0, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }
    }
}