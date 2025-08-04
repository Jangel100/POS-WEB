using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Entities.Models.EnviosQR;
using System.Configuration;
using System.Data;
using System.Net.Mail;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using System.Windows;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;

namespace WebPOS.Controllers.EnviosQRs
{
    public class EnviosQRController : Controller
    {
        // GET: EnviosQR
        public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        public ActionResult Index(int ID)
        {
            ViewBag.DetallesEnvio = DetallesEnvio(ID);            
            ViewBag.EnviosEncabezado = EnvioEncabezado(ID);
            return View();
        }

        public EnviosEncabezado EnvioEncabezado(int ID)
        {
            EnviosEncabezado EnvioEncabezado = new EnviosEncabezado();
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string query = "select top(1) * from EnviosEncabezado where idenvio = " + ID;
                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "EnviosEncabezado", connstringWEB);

                foreach (DataRow Drow in dt.Rows)
                {
                    EnvioEncabezado.IDEnvio = Drow["IDEnvio"] is DBNull ? 0 : Int32.Parse(Drow["IDEnvio"].ToString());
                    EnvioEncabezado.fechaEnvio = Drow["FechaEnvio"] is DBNull ? null : Convert.ToDateTime(Drow["FechaEnvio"]).ToString("dd'-'MM'-'yyyy");
                    EnvioEncabezado.status = Drow["Status"] is DBNull ? "" : Drow["Status"].ToString().Trim();
                    EnvioEncabezado.tipoEnvio = Drow["TipoEnvio"] is DBNull ? "" : Drow["TipoEnvio"].ToString();
                    EnvioEncabezado.idSap = Drow["idSap"] is DBNull ? "" : Drow["idSap"].ToString();
                    EnvioEncabezado.comentarios = Drow["Comentarios"] is DBNull ? "" : Drow["Comentarios"].ToString();
                }
                oDB.CierraBD();
            }
            catch (Exception ex)
            {
                throw;
            }           
            return EnvioEncabezado;
        }
        public List<EnviosDetalle> DetallesEnvio(int ID)
        {

            List<EnviosDetalle> listaEnviosDetalle;
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                string query = " Select ED.IDEnvio, ED.Linea, ED.Articulo,  \r\n " +
               " (select itemname from DORMIMUNDO_PRODUCTIVA.dbo.oitm where itemcode=(select Articulos.ArticuloSBO from Articulos where IDArticulo=ED.Articulo)) AS Descripcion\r\n " +
               " , convert(int,ED.Cantidad) as Cantidad, ED.TiendaOrigen, COALESCE(IA1.nombre_Almacen, IA1V.nombre_Almacen) AS nombreOrigen, \r\n " +
               " ED.TiendaDestino, COALESCE(IA2.nombre_Almacen, IA2V.nombre_Almacen) AS nombreDestino, ED.CantidadPendiente, ED.Status, ED.Comentarios\r\n " +
               " From EnviosDetalle ED \r\n " +
               " LEFT JOIN InfoAlmacenes IA1 ON ED.TiendaOrigen = IA1.ID_almacen \r\n " +
               " LEFT JOIN InfoAlmacenes IA1V ON ED.TiendaOrigen = IA1V.ID_almacenVir \r\n " +
               " LEFT JOIN InfoAlmacenes IA2 ON ED.TiendaDestino = IA2.ID_almacen \r\n " +
               " LEFT JOIN InfoAlmacenes IA2V ON ED.TiendaDestino = IA2V.ID_almacenVir \r\n " +
               " where ED.IDEnvio = " + ID + " order by ED.IDEnvio desc\r\n ";

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "EnviosDetalle", connstringWEB);

                listaEnviosDetalle = (from DataRow rows in dt.Rows
                                      select new EnviosDetalle
                                      {
                                          IDEnvio = rows["IDEnvio"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["IDEnvio"].ToString()),
                                          linea = rows["Linea"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["Linea"].ToString()),
                                          nombreArticulo = rows["Descripcion"] is DBNull ? "" : rows["Descripcion"].ToString(),
                                          cantidad = rows["Cantidad"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["Cantidad"].ToString()),
                                          tiendaOrigen = rows["TiendaOrigen"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["TiendaOrigen"].ToString()),
                                          nombreOrigen = rows["nombreOrigen"] is DBNull ? "" : rows["nombreOrigen"].ToString(),
                                          tiendaDestino = rows["TiendaDestino"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["TiendaDestino"].ToString()),
                                          nombreDestino = rows["nombreDestino"] is DBNull ? "" : rows["nombreDestino"].ToString(),
                                          comentarios = rows["Comentarios"] is DBNull ? "" : rows["Comentarios"].ToString()
                                      }).ToList();
                oDB.CierraBD();
                return listaEnviosDetalle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public JsonResult CambiarStatus(int IDEnvio, string Status, List<EnviosDetalle> listaDetalle, string Geolocalizacion, string comentarios, string idUsuario)
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster(); // Cambiar status debug
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string error = "";
                string query = "";
                string queryLog = "";
                string asuntoStatus = "";
                string cuerpoCorreoStatus = "";

                if (Status == "O")
                {
                    query = "Update EnviosEncabezado Set Status ='C', FechaEscaneoQR = GETDATE(), Comentarios = '"+comentarios+"' where IDEnvio =" + IDEnvio;

                    queryLog = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo) 
                                values(" + IDEnvio + ", " + idUsuario + ",'EscaneosQR traspaso','Insertar registro',GetDate(),'Se cambia de estatus el traspaso a C')";
                }
                if (Status == "C")
                {
                    query = "Update EnviosEncabezado Set Status ='E', FechaEscaneoQR = GETDATE(),Geo_Salida = '" + Geolocalizacion + "' , Comentarios = '"+comentarios+"' where IDEnvio =" + IDEnvio;

                    queryLog = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo) 
                                values(" + IDEnvio + ", " + idUsuario + ",'EscaneosQR traspaso','Insertar registro',GetDate(),'Se cambia de estatus el traspaso a E')";

                    asuntoStatus = "Traspaso " + IDEnvio + " En Ruta";
                    cuerpoCorreoStatus = "El traspaso " + IDEnvio + " se ha entregado al transportista y confirmó de recibido en su totalidad. <br> Este traspaso se originó en la bodega " + listaDetalle[0].nombreOrigen + " #" + listaDetalle[0].tiendaOrigen + ", con dirección a la bodega " + listaDetalle[0].nombreDestino + " #" + listaDetalle[0].tiendaDestino + ".";

                    cuerpoCorreoStatus += "<br> Este traspaso contiende los siguientes artículos: <br><br>";

                    cuerpoCorreoStatus += "<table border=1>";
                    cuerpoCorreoStatus += "<thead>";
                    cuerpoCorreoStatus += "<tr>";
                    cuerpoCorreoStatus += "<th>Articulo</th>";
                    cuerpoCorreoStatus += "<th>Cantidad</th>";
                    cuerpoCorreoStatus += "<tr>";
                    cuerpoCorreoStatus += "</thead>";
                    cuerpoCorreoStatus += "<tbody>";

                    foreach (var item in listaDetalle)
                    {
                        cuerpoCorreoStatus += "<tr>";
                        cuerpoCorreoStatus += "<td>" + item.nombreArticulo + "</td>";
                        cuerpoCorreoStatus += "<td style=\"text-align:center\">" + item.cantidad + "</td>";
                        cuerpoCorreoStatus += "</tr>";
                    }
                    cuerpoCorreoStatus += "</tbody>";
                    cuerpoCorreoStatus += "</table>";

                    EnviarCorreo(asuntoStatus, cuerpoCorreoStatus, listaDetalle[0].tiendaOrigen.ToString(), listaDetalle[0].tiendaDestino.ToString(), false);
                }
                else if (Status == "E")
                {
                    query = "Update EnviosEncabezado Set Status = 'P', FechaEscaneoQR = GETDATE() , Comentarios = '"+comentarios+"' where IDEnvio =" + IDEnvio;

                    queryLog = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo) 
                                values(" + IDEnvio + ", " + idUsuario + ",'EscaneosQR traspaso','Insertar registro',GetDate(),'Se cambia de estatus el traspaso a P')";
                }
                else if (Status == "P")
                {
                    query = "Update EnviosEncabezado Set Status = 'RS', FechaEscaneoQR = GETDATE() , Geo_Llegada = '" + Geolocalizacion + "' , Comentarios = '"+comentarios+"' where IDEnvio =" + IDEnvio;

                    queryLog = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo) 
                                values(" + IDEnvio + ", " + idUsuario + ",'EscaneosQR traspaso','Insertar registro',GetDate(),'Se cambia de estatus el traspaso a P')";

                    asuntoStatus = "Traspaso " + IDEnvio + " Recibido";
                    cuerpoCorreoStatus = "El traspaso " + IDEnvio + " se ha recibido en la bodega " + listaDetalle[0].nombreDestino + " #" + listaDetalle[0].tiendaDestino;

                    cuerpoCorreoStatus += "<br> <br>";

                    cuerpoCorreoStatus += "<table border=1>";
                    cuerpoCorreoStatus += "<thead>";
                    cuerpoCorreoStatus += "<tr>";
                    cuerpoCorreoStatus += "<th>Articulo</th>";
                    cuerpoCorreoStatus += "<th>Cantidad</th>";
                    cuerpoCorreoStatus += "<tr>";
                    cuerpoCorreoStatus += "</thead>";
                    cuerpoCorreoStatus += "<tbody>";

                    foreach (var item in listaDetalle)
                    {
                        cuerpoCorreoStatus += "<tr>";
                        cuerpoCorreoStatus += "<td>" + item.nombreArticulo + "</td>";
                        cuerpoCorreoStatus += "<td style=\"text-align:center\">" + item.cantidadAceptada + "</td>";
                        cuerpoCorreoStatus += "</tr>";
                    }
                    cuerpoCorreoStatus += "</tbody>";
                    cuerpoCorreoStatus += "</table>";

                    EnviarCorreo(asuntoStatus, cuerpoCorreoStatus, listaDetalle[0].tiendaOrigen.ToString(), listaDetalle[0].tiendaDestino.ToString(), true);
                }

                var res = oDB.EjecutaQry(query, CommandType.Text, connstringWEB, error);

                var resLogs = oDB.EjecutaQry(queryLog, CommandType.Text, connstringWEB, error);


                foreach (var item in listaDetalle)
                {
                    if (item.cantidadAceptada < item.cantidad )
                    {
                        int cantidadPendiente = item.cantidad - item.cantidadAceptada;
                        string quueryDetalle = " update EnviosDetalle set cantidad = " + item.cantidadAceptada + ", cantidadPendiente = " + cantidadPendiente + " where IdEnvio = " + IDEnvio + " and Linea = " + item.linea;
                        var respuesta = oDB.EjecutaQry(quueryDetalle, CommandType.Text, connstringWEB, error);

                        DateTime fecha = DateTime.Now;
                        string asunto = "ALERTA: Faltante Mercancía en Traspaso #" + IDEnvio;
                        string cuerpoCorreo = "Se ha detectado un faltante de mercancía en el traspaso " + IDEnvio;
                        cuerpoCorreo += " con status '" + Status + "' en día " + fecha + "<br/> <br/>";
                        cuerpoCorreo += "Los detalles del faltante son los siguientes: <br/>";
                        cuerpoCorreo += "Nombre: " + item.nombreArticulo;
                        cuerpoCorreo += "<br/> Cantidad Esperada: " + item.cantidad;
                        cuerpoCorreo += "<br/> Cantidad Aceptada: " + item.cantidadAceptada;
                        cuerpoCorreo += "<br/> Cantidad Faltante: " + cantidadPendiente;
                        cuerpoCorreo += "<br/> Bodega Origen: " + item.nombreOrigen + " #" + item.tiendaOrigen;
                        cuerpoCorreo += "<br/> Bodega Destino: " + item.tiendaDestino + " #" + item.tiendaDestino;
                        EnviarCorreo(asunto, cuerpoCorreo, listaDetalle[0].tiendaOrigen.ToString(), listaDetalle[0].tiendaDestino.ToString(), true);
                        string mensajeSMS = "ALERTA: Faltante de mercancía en el traspaso #" + IDEnvio + " con estatus: " + Status;
                        if (Status == "C")
                        {
                            mensajeSMS += ".\n Por lo que el responsable de la bodega #" + item.tiendaOrigen + " no entregó completa la mercancía. Favor de contactarlo urgentemente!!";
                        }
                        else if (Status == "E")
                        {
                            mensajeSMS += ".\n Por lo que el transportista no está recibiendo completa la mercancía en la bodega #" + item.tiendaOrigen + ". Favor de contactarlo urgentemente!!";
                        }
                        else if (Status == "P")
                        {
                            mensajeSMS += ".\n Por lo que el transportista no está entregando completa la mercancía a la bodega #" + item.tiendaDestino + ". Favor de contactarlo urgentemente!!";
                        }
                        else if (Status == "RS")
                        {
                            mensajeSMS += ".\n Por lo que el responsable de la bodega #" + item.tiendaDestino + " no recibió completa la mercancía. Favor de contactarlo urgentemente!!";
                        }
                        EnviarSMS(mensajeSMS);
                    }
                }
                oDB.CierraBD();
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }
        private string ObtenerCorreoTienda(string tienda)
        {
            string correo = "";
            string connectionString = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

            string query = "SELECT correo FROM InfoAlmacenes WHERE @tienda IN (ID_Almacen, ID_AlmacenVir)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@tienda", tienda);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        correo = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al obtener el correo: " + ex.Message);
                }
            }

            return correo;
        }
        public void EnviarCorreo(string asunto, string cuerpoCorreo, string tiendaOrigen, string tiendaDestino, bool alerta)
        {
            try
            {
                string mailDestinatarios = "";
                if (alerta)
                {
                    string mailOrigen = ObtenerCorreoTienda(tiendaOrigen);
                    string mailDestino = ObtenerCorreoTienda(tiendaDestino);
                    mailDestinatarios = $"{mailOrigen},{mailDestino},{"noearriaga@dormimundo.com.mx"},{"asistinvfdo@dormimundo.com.mx"}";
                }
                else
                {
                    mailDestinatarios = ObtenerCorreoTienda(tiendaDestino);
                }

                SmtpClient envios2 = new SmtpClient();
                MailMessage correos2 = new MailMessage();
                correos2.To.Clear();
                correos2.SubjectEncoding = System.Text.Encoding.UTF8;
                correos2.BodyEncoding = System.Text.Encoding.UTF8;
                correos2.Body = cuerpoCorreo;
                correos2.Subject = asunto;
                correos2.IsBodyHtml = true;
                correos2.To.Add(mailDestinatarios);
                correos2.From = new MailAddress("sistemaslerma@dormimundo.com.mx");
                envios2.Credentials = new NetworkCredential("sistemaslerma@dormimundo.com.mx", "Sysfdo&91$");
                envios2.Host = "smtp.dormimundo.com.mx";
                envios2.Port = 587;
                envios2.EnableSsl = true;
                ServicePointManager.ServerCertificateValidationCallback = (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
                envios2.Send(correos2);
                envios2.Dispose();
            }
            catch (Exception ex)
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Error en metodo enviarCorreo Traspaso : " + ex.ToString());
            }
        }
        public void EnviarSMS(string mensaje)
        {
            try
            {
                // Credenciales de Twilio
                string accountSid = ConfigurationManager.AppSettings["TwilioAccountSid"].ToString();
                string authToken = ConfigurationManager.AppSettings["TwilioAuthToken"].ToString();
                string numeroDestino = ConfigurationManager.AppSettings["TwilioNumeroDestino"].ToString();

                string[] lista = numeroDestino.Split(',');

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                foreach (var item in lista)
                {
                    TwilioClient.Init(accountSid, authToken);

                    var message = MessageResource.Create(
                        body: mensaje,
                        messagingServiceSid: "MG30cc7132cb3b027da6a6d17fc6cbb85e",
                        to: new PhoneNumber(item)
                    );
                    Console.WriteLine($"Mensaje enviado con SID: {message.Sid}");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public void Log(string mensaje, string carpetaDestino)
        {
            string rutaLog = Directory.GetCurrentDirectory();
            try
            {
                string rutaDestino = Path.Combine(rutaLog, carpetaDestino);

                if (!Directory.Exists(rutaDestino))
                {
                    Directory.CreateDirectory(rutaDestino);
                }

                string nombreArchivo = $"log_{DateTime.Now:dd-MM-yyyy}.txt";
                string rutaArchivo = Path.Combine(rutaDestino, nombreArchivo);

                string contenido = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensaje}";
                System.IO.File.AppendAllText(rutaArchivo, contenido + Environment.NewLine);
            }
            catch (Exception ex)
            {
                string rutaArchivoErrorGlobal = Path.Combine(rutaLog, "log_excepciones.txt");
                string errorMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {ex}";

                System.IO.File.AppendAllText(rutaArchivoErrorGlobal, errorMessage + Environment.NewLine);

                string rutaDestino = Path.Combine(rutaLog, carpetaDestino);
                string nombreArchivo = $"log_{DateTime.Now:dd-MM-yyyy}.txt";
                string rutaArchivo = Path.Combine(rutaDestino, nombreArchivo);

                System.IO.File.AppendAllText(rutaArchivo, errorMessage + Environment.NewLine);
            }
        }

        public ActionResult ReporteEnviosQR()
        {
            List<EnviosDetalle> listaEnviosPendientes;

            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string query = "select top(100) \r\n  EnviosEncabezado.idSap,\r\n  EnviosEncabezado.IDEnvio,\r\n  InfoAlmacenes.nombre_Almacen +' - '+ convert (nvarchar(50),InfoAlmacenes.ID_AlmacenVir) as 'Destino',\r\n  EnviosEncabezado.FechaEnvio,\r\n  EnviosEncabezado.FechaEscaneoQR,\r\n  convert (int,sum(EnviosDetalle.Cantidad)) as 'Cantidad',\r\n  case\r\n  when EnviosEncabezado.Status = 'O' then 'Creado'\r\n  when EnviosEncabezado.Status = 'C' then 'Entrega Origen - 1'\r\n  when EnviosEncabezado.Status = 'E' then 'Entrega Transporte -2 '\r\n  when EnviosEncabezado.Status = 'P' then 'Entrega Destino- 3'\r\n  when EnviosEncabezado.Status = 'RS' then 'Completado - 4'\r\n  end as 'Status',\r\n  DATEDIFF(DAY,EnviosEncabezado.FechaEscaneoQR,GETDATE()) as 'DiasEnaceno'\r\n  from EnviosEncabezado\r\n  inner join EnviosDetalle on EnviosEncabezado.IDEnvio = EnviosDetalle.IDEnvio\r\n  inner Join InfoAlmacenes on EnviosDetalle.TiendaDestino = InfoAlmacenes.ID_AlmacenVir\r\n  where EnviosEncabezado.Status <> 'RS'\r\n  and EnviosEncabezado.FechaEnvio >=convert(date,'20250308')\r\n  group by EnviosEncabezado.idSap, EnviosEncabezado.IDEnvio, InfoAlmacenes.nombre_Almacen ,InfoAlmacenes.ID_AlmacenVir\r\n  , EnviosEncabezado.FechaEnvio, EnviosEncabezado.FechaEscaneoQR, EnviosEncabezado.Status order by IDEnvio";
                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "EnviosPendientes", connstringWEB);

                listaEnviosPendientes = (from DataRow rows in dt.Rows
                                      select new EnviosDetalle
                                      {
                                          IDSap = rows["idSap"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["idSap"].ToString())
                                          ,IDEnvio = rows["IDEnvio"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["IDEnvio"].ToString())
                                          ,nombreTienda = rows["Destino"] is DBNull ? "" : rows["Destino"].ToString()
                                          ,fecha = rows["FechaEnvio"] is DBNull ? "" : rows["FechaEnvio"].ToString()
                                          ,fechaEscaneo = rows["FechaEnvio"] is DBNull ? "" : rows["FechaEnvio"].ToString()
                                          ,cantidad = rows["Cantidad"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["Cantidad"].ToString())
                                          ,dias = rows["DiasEnaceno"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["DiasEnaceno"].ToString())
                                          ,status= rows["Status"] is DBNull ? "" : rows["Status"].ToString()
                                      }).ToList();
                ViewBag.Envios = listaEnviosPendientes;
                oDB.CierraBD();
                return View();
            }
            catch (Exception ex)
            {
                throw;
            }          
        }      
    }
}