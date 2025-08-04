using Entities.viewsModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebPOS.Security;

namespace WebPOS.Controllers.Cotizacion
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class CotizacionController : Controller
    {
        // GET: Cotizaciones
        public ActionResult Index()
        {
            return View();                                                                                               
        }


        public JsonResult ReporteCotizacion(DateTime fechaDel, DateTime fechaHasta)
        {

            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                var fecha1 = fechaDel.ToString("yyyy-MM-dd");
                var fecha2 = fechaHasta.ToString("yyyy-MM-dd");

                string idUsuario = Session["AdminUserID"].ToString();
                string idTienda = Session["IDSTORE"].ToString();
                string franquicia = Session["FRCARDCODE"].ToString();

                string query = "  select  \r\n " +
                    " CotizacionEncabezado.ID\r\n " +
                    " ,concat(CotizacionEncabezado.ID,'-',CotizacionEncabezado.IDUser) AS Consecutivo\r\n " +
                    " ,CONCAT(AdminUser.FirstName,' ', AdminUser.LastName) AS Vendedor\r\n " +
                    " ,CONCAT(ClientesCotizacion.Nombre,' ', ClientesCotizacion.Apellidos) AS Cliente\r\n " +
                    " ,ClientesCotizacion.Telefono AS TelCliente\r\n  ,AdminStore.StoreName AS Tienda\r\n " +
                    " ,CotizacionEncabezado.Fecha [FechaCreacion]\r\n  ,CotizacionEncabezado.FechaValidez [FechaValida]\r\n " +
                    " from CotizacionEncabezado\r\n  inner join AdminUser on CotizacionEncabezado.IDUser = AdminUser.AdminUserID\r\n " +
                    " inner join ClientesCotizacion on CotizacionEncabezado.IDCliente = ClientesCotizacion.Id\r\n " +
                    " inner join AdminStore on CotizacionEncabezado.IDStore = AdminStore.AdminStoreID\r\n " +
                    " where convert(date,CotizacionEncabezado.Fecha ) between'"+ fecha1+"' and '"+fecha2+"'"+
                    " and CotizacionEncabezado.IDUser ='" + idUsuario + "'"+
                    " and CotizacionEncabezado.IDStore ='" + idTienda + "'";
                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "Cotizaciones", connstringWEB);

                var ls = (from DataRow rows in dt.Rows
                          select new ReportsCotizaciones
                          {

                               ID = rows["ID"] is DBNull ? "" : (rows["ID"]).ToString(),
                              Consecutivo = rows["Consecutivo"] is DBNull ? "" : (rows["Consecutivo"]).ToString(),
                              Vendedor= rows["Vendedor"] is DBNull ? "" : (rows["Vendedor"]).ToString(),
                              Cliente= rows["Cliente"] is DBNull ? "" : (rows["Cliente"]).ToString(),
                              TelCliente= rows["TelCliente"] is DBNull ? "" : (rows["TelCliente"]).ToString(),
                              Tienda= rows["Tienda"] is DBNull ? "" : (rows["Tienda"]).ToString(),
                              FechaCreacion= rows["FechaCreacion"] is DBNull ? null : Convert.ToDateTime(rows["FechaCreacion"]).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
                              FechaValida = rows["FechaValida"] is DBNull ? null : Convert.ToDateTime(rows["FechaValida"]).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),

                          }).ToList();

                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                serializer.MaxJsonLength = 500000000;

                var json = Json(ls.Distinct(), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = 500000000;
                oDB.CierraBD();
                return json;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}