using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebPOS.Utilities;

namespace WebPOS.Controllers.Logs
{
    public class LogsController : Controller
    {
        private string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
        DBMaster oDB = new DBMaster();
        DataTable dt = new DataTable(), dtv = new DataTable(), dtck = new DataTable();
        public JsonResult Logs(string query)
        {
            try
            {               
                string sError2 = "";
                var res = oDB.EjecutaQry(query, CommandType.Text, connstringWEB, sError2);
                oDB.CierraBD();
                return Json("ok", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                PaybackController payback = new PaybackController();
                String LogWeb = AppDomain.CurrentDomain.BaseDirectory + @"logErrorPayback\LogWeb_" + System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss").Replace("T", "_").Replace("-", "_").Substring(0, 10) + ".txt";
                payback.anade_linea_archivo2(LogWeb, "Error al intentar ejecutar el siguiente query: "+query+"   " +ex.ToString());

                return Json("error", JsonRequestBehavior.AllowGet);
                throw;
            }
        }

        public JsonResult GetFolio(string id, string tabla)
        {
            try
            {
                string folio = "";
                string query = "";                
                if(tabla == "ventas")
                {
                    query = "select top(1) prefijo + '-'+ folio as Folio from VentasEncabezado where id  =" + id + " order by id desc";
                }
                else if(tabla =="pagos")
                {
                    query = "select top(1) prefijo + '-'+ folio as Folio from VentasPagos where id  =" + id + " order by id desc";
                }else if (tabla == "idventa")
                {
                    query = "select top(1) IdVenta from VentasPagos where id  =" + id + " order by id desc";
                }                

                dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "VentasEncabezado", connstringWEB);
                folio = dt.Rows[0][0].ToString();
                oDB.CierraBD();
                return Json(folio, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }



    }
}