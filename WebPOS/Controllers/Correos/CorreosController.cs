using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;

namespace WebPOS.Controllers.Correos
{
    public class CorreosController : Controller
    {
        // GET: Correos
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult EnviarCorreo(string asunto, string cuerpoCorreo, string mailDestinatarios)
        {
            try
            {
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

                return Json(1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(2, JsonRequestBehavior.AllowGet);
                throw;
            }
            
        }


    }
}