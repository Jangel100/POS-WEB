using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebPOS.Security;
using BL.Interface;
using BL.Franquicias;
using Entities.Models.Configuracion;
using System.Net.Http;
using Newtonsoft.Json;
using Entities.viewsModels;
using System.Configuration;
using Entities.Models.Ventas;
using System.Data;

namespace WebPOS.Controllers.VentasFranquicias
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class VentasConsultasFranquiciasController : Controller
    {
        readonly IFranquiciasBL _VentasFranquiciasBL;
        public VentasConsultasFranquiciasController(IFranquiciasBL ventasfranquiciasBL)
        {
            _VentasFranquiciasBL = ventasfranquiciasBL;
        }
        public VentasConsultasFranquiciasController()
        {
            _VentasFranquiciasBL = new FranquiciasBL();
        }
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetInfoClienteConsultasF(string Prefix)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            Clientes clientes;
            try
            {
                clientes = new Clientes()
                {
                    IdStore = Convert.ToInt32(Session["IDSTORE"]),
                    Nombre = Prefix
                };


                url = "api/GetInfoClienteConsultasF";
                HttpResponseMessage response = _VentasFranquiciasBL.ReadAsStringAsyncAPI(url, clientes);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<List<Clientes>>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        public ActionResult GetPeriodoClienteConsultasF(Clientes clientes)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {

                url = "api/GetPeriodoClienteConsultasF";
                HttpResponseMessage response = _VentasFranquiciasBL.ReadAsStringAsyncAPI(url, clientes);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<List<PeriodoView>>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        public ActionResult GetDiaClienteConsultasF(PeriodoView periodo)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {
                periodo.idStore = Convert.ToInt32(Session["IDSTORE"]);

                url = "api/GetDiaClienteConsultasF";
                HttpResponseMessage response = _VentasFranquiciasBL.ReadAsStringAsyncAPI(url, periodo);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<List<DiaView>>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        public ActionResult GetFolioClienteConsultasF(PeriodoView periodo)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {

                periodo.idStore = Convert.ToInt32(Session["IDSTORE"]);
                url = "api/GetFolioClienteConsultasF";
                HttpResponseMessage response = _VentasFranquiciasBL.ReadAsStringAsyncAPI(url, periodo);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<List<FolioView>>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        public ActionResult GetClientePedidoConsultF(PedidoParameterIntoView pedido)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;
            try
            {
                pedido.IdStore = Convert.ToInt32(Session["IDSTORE"]);
                url = "api/GetClientePedidoConsultF";
                HttpResponseMessage response = _VentasFranquiciasBL.ReadAsStringAsyncAPI(url, pedido);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<List<PedidosView>>().Result;
                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public ActionResult ConfirmaEntregaF(string IdAbono)
        {
            string JsonResult = string.Empty;
            string url = "api/GetConfirmaEntregaF";           
            JsonResult = _VentasFranquiciasBL.ConfirmaEntrega(IdAbono);
            if (JsonResult != null)
            {
                return Json(JsonResult, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null);
            }


        }

        public JsonResult GetDetallesVentasF(int folio)
        {
            try
            {
                int idTienda = Convert.ToInt32(Session["IDSTORE"]);
                string sQuery;

                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                List<VentaDetalleView> VD = new List<VentaDetalleView>();

                sQuery = "SELECT ID,(SELECT ItemName FROM DORMIMUNDO_PRODUCTIVA.dbo.OITM WHERE OITM.ITEMCODE = ART.ArticuloSBO ) as Nombre, Cantidad, Descuento,IVA, PrecioUnitario, TotalLinea FROM VentasDetalle VD INNER JOIN Articulos ART ON ART.IDArticulo =VD.IDARTICULO where IDVenta  = (SELECT id FROM VentasEncabezado where IDStore = " + idTienda + " and Folio = " + folio + ")";
                var dt = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "VentasDetalle", connstringWEB);
                foreach (DataRow Drow in dt.Rows)
                {
                    VentaDetalleView venta = new VentaDetalleView();

                    venta.IdVenta = Convert.ToInt32(Drow["ID"]);
                    venta.Nombre = Drow["Nombre"].ToString();
                    venta.Cantidad = Drow["Cantidad"].ToString();
                    venta.Descuento = Drow["Descuento"].ToString();
                    venta.IVA = Drow["IVA"].ToString();
                    venta.PUnitario = Drow["PrecioUnitario"].ToString();
                    venta.Total = Drow["TotalLinea"].ToString();

                    VD.Add(venta);
                }
                oDB.CierraBD();
                return Json(VD, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }

        }

        public JsonResult InsertarDescuentoF(int id, string descuento, string Cantidad)
        {
            try
            {
                string sQuery;
                string error = "";
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                sQuery = "Select * from VentasDetalle where id = " + id;
                var dt = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "VentasDetalle", connstringWEB);

                VentaDetalleView venta = new VentaDetalleView();

                double totalDescuento = 0;
                double total = 0;
                double totalConDescuento = 0;
                double IVA = 0;
                foreach (DataRow Drow in dt.Rows)
                {
                    venta.IdVenta = Convert.ToInt32(Drow["ID"]);
                    venta.Cantidad = Drow["Cantidad"].ToString();
                    venta.Descuento = Drow["Descuento"].ToString();
                    venta.IVA = Drow["IVA"].ToString();
                    venta.PUnitario = Drow["PrecioUnitario"].ToString();
                    venta.Total = Drow["TotalLinea"].ToString();
                }
                
                if (descuento == "" && Cantidad != "")
                {
                    descuento = (Double.Parse(Cantidad) / Double.Parse(venta.PUnitario)).ToString();
                    descuento = (Double.Parse(descuento) * 100).ToString();

                }



                total = Double.Parse(venta.PUnitario) * Double.Parse(venta.Cantidad);
                totalDescuento = Double.Parse(descuento) * total / 100;

                totalConDescuento = total - totalDescuento;
                totalConDescuento = totalConDescuento + Double.Parse(venta.IVA);

                IVA = 0.16 * total;

                sQuery = "Update VentasDetalle Set Descuento=" + totalDescuento + ", TotalLinea = " + totalConDescuento + ", IVA = " + IVA + " Where ID =" + id;

                var res = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);
                oDB.CierraBD();
                return Json(res, JsonRequestBehavior.AllowGet);

            }
            catch (Exception)
            {
                throw;
            }
        }




    }
}