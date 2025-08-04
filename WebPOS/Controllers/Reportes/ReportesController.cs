using BL.Interface;
using BL.Reportes;
using CrystalDecisions.CrystalReports.Engine;
using Entities.viewsModels;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebPOS.Security;
using WebPOS.Utilities;
using WebPOS.Views.Reportes;
using System.Data;
using NPOI.SS.Formula.Functions;
using Entities.Models.Configuracion;


namespace WebPOS.Controllers.Reportes
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class ReportesController : Controller
    {
        private string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
        private string connstringSAP;
        readonly IReportesBL _VentasReportesBL;
        public ReportesController(ReportesBL login)
        {
            _VentasReportesBL = login;
        }

        public ReportesController()
        {
            _VentasReportesBL = new ReportesBL();
        }
        // GET: Reportes
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult VentasReports()
        {
            return View();
        }
        public ActionResult FacturacionReports()
        {
            return View();
        }
        public ActionResult ClienteAvisaReports()
        {
            return View();
        }
        public ActionResult TotalVentasReports()
        {
            return View();
        }

        public ActionResult VentasxArticuloReports()
        {
            return View();
        }
        public ActionResult IngresosReports()
        {
            return View();
        }
        public ActionResult VTxTiendaReports()
        {
            return View();
        }
        public ActionResult VTxVendedorReports()
        {
            return View();
        }

        public ActionResult TransferenciaReports()
        {
            return View();
        }
        public ActionResult ComprasReports()
        {
            return View();
        }

        public ActionResult KardexReports()
        {
            return View();
        }
        public ActionResult PushMoneyReports()
        {
            return View();
        }
        public ActionResult FactPagosReports()
        {
            return View();
        }
        public ActionResult NominaReports()
        {
            return View();
        }
        public ActionResult GetViewReports(string typeReports)
        {
            IEnumerable<TiendaJsonView> tienda = new List<TiendaJsonView>();
            ReportsFilterKardexView reportsView;
            ReportsView reports;
            try
            {

                if (typeReports.Equals("Kardex"))
                {
                    reportsView = new ReportsFilterKardexView();
                    reportsView = GetFilterKardex();

                    reports = new ReportsView()
                    {
                        reportsFilterKardex = reportsView,
                        TiendaJson = tienda,
                        TypeReports = "Kardex"
                    };
                }
                else
                {
                    tienda = GetStorebyUser();
                    reports = new ReportsView()
                    {
                        TypeReports = typeReports,
                        TiendaJson = tienda
                    };
                }

                return PartialView("../ViewPartial/Reportes/_PartialReports", reports);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public List<TiendaJsonView> GetStorebyUser()
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetStorebyUserNew";
                TiendaJsonView tiendaView = new TiendaJsonView() { AdminUserID = Session["AdminUserID"].ToString(), Franquicia = Session["FRCARDCODE"].ToString() };

                HttpClient client = _VentasReportesBL.HttpClientBL();
                HttpResponseMessage responses = client.PostAsJsonAsync(url, tiendaView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<TiendaJsonView>>().Result;
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetVendedorByStore(VendedorView vendedor)
        {            
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetVendedorByStore";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                HttpResponseMessage responses = client.PostAsJsonAsync(url, vendedor).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<VendedorView>>().Result;
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {

            }
            return null;

        }

        //TRAE LA LISTA DE LOS VENDEDORES PARA LLENAR LISTA
        public JsonResult getVendedores()
        {            
             connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            string sQuery;
            DataTable dt = new DataTable();
        retry:
            ;
            sQuery = "SELECT AdminUserID, FirstName+' '+LastName AS Nombre FROM [DORMIMUNDOPOS].[dbo].[AdminUser]  WHERE Status ='A' order by FirstName asc";
            Utilities.DBMaster obj = new Utilities.DBMaster();
            dt = obj.EjecutaQry_Tabla(sQuery.ToString(), CommandType.Text, "AdminUser", connstringWEB);

            var ls = (from DataRow rows in dt.Rows
                      select new VendedorView
                      {
                          AdminUserID = rows["AdminUserID"] is DBNull ? 0 : Convert.ToInt32(rows["AdminUserID"]),
                          Nombre = rows["Nombre"] is DBNull ? "" : (string)rows["Nombre"]
                      }).ToList();
            obj.CierraBD();
            return Json(ls, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetReportsVentas(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            try
            {
                url = "api2/GetReportsVentas";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<string>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }

                //if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                //{
                //    var result = responses.Content.ReadAsAsync<List<ReportsVentasView>>().Result;

                //    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                //    jsonRes.MaxJsonLength = int.MaxValue;

                //    return jsonRes;
                //}
                //else
                //{
                //    return null;
                //}
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsFacturacion(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsFacturacion";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsFacturacionView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsClienteAvisa(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsClienteAvisa";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsClienteAvisaView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsTotalVenta(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsTotalVenta";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsTotalVentaView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetViewVentaxArticuloReports()
        {
            //IEnumerable<TiendaJsonView> tienda = new List<TiendaJsonView>();
            ReportsVentasxArticulo reportsView;
            ReportsView reports;
            try
            {
                reportsView = new ReportsVentasxArticulo();
                reportsView = GetViewVentaxArticulo();

                reports = new ReportsView()
                {
                    reportsVentasxArticulo = reportsView
                };

                return PartialView("../ViewPartial/Reportes/_PartialVentaxArticulo", reports);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ReportsVentasxArticulo GetViewVentaxArticulo()
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            ReportsVentasInputView reports;
            try
            {
                url = "api2/GetDataReportsVentaxArticulo";

                reports = new ReportsVentasInputView();
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.Franquicia = Session["TiendaSesion"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<ReportsVentasxArticulo>().Result;
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public JsonResult GetReportsVentaArticulo(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsVentaxArticulo";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsVentaxArticuloView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }

           
        }
        public ActionResult GetReportsIngresos(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsIngresos";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsIngresosView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsVTotalxTienda(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsVTotalxTienda";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<string>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsVTotalxVendedor(ReportsVentasInputView reports)
        {
            string url = string.Empty;

            try
            {
                url = "api2/GetReportsVTotalxVendedor";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<string>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsTransferencia(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsTransferencia";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsTransferenciasView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult Download_TrasFerenciasDormimundo_PDF(int IdAbono)
        {
            DBMaster oDB = new DBMaster();            
            try
            {
                var connPDF = ConfigurationManager.AppSettings["connPDF"].ToString();
                var path = Server.MapPath("~/Reports/Reportes/TransferenciaDormimundo.rpt");

                using (ReportDocument rd = new ReportDocument())
                {
                    rd.Load(path);

                    rd.SetParameterValue(0, IdAbono);


                    oDB.ConectaDBConnString(ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString);
                    rd.DataSourceConnections[0].SetConnection("10.0.128.110", "DORMIMUNDOPOS", false);
                    oDB.ConectaDBConnString(ConfigurationManager.ConnectionStrings["DBConnSAP"].ConnectionString);
                    rd.DataSourceConnections[1].SetConnection("10.0.128.110", "DORMIMUNDO_PRODUCTIVA", false);
                    rd.DataSourceConnections[0].SetLogon("sa", "SAPB1Admin");
                    rd.DataSourceConnections[1].SetLogon("sa", "SAPB1Admin");

                    Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);                    
                        stream.Seek(0, SeekOrigin.Begin);
                        rd.Close();
                        rd.Dispose();
                        return File(stream, "application/pdf", "_PDF_Report_" + IdAbono + ".pdf");                                       
                }                    
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ActionResult GetReportsCompras(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsCompras";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsComprasView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsKardex(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsKardex";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsKardexView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ReportsFilterKardexView GetFilterKardex()
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            ReportsVentasInputView reports;
            try
            {
                url = "api2/GetFilterKardex";

                reports = new ReportsVentasInputView();
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.Franquicia = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                //client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<ReportsFilterKardexView>().Result;
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetFranquiciasPushMoney(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetFranquiciasPushMoney";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<AdminFranquiciasView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetVendedorPushMoney(ReportsVentasInputView usersView)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetVendedorPushMoney";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, usersView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<UsersView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsPushMoney(ReportsVentasInputView usersView)
        {
            string url = string.Empty;

            try
            {
                url = "api2/GetReportsPushMoney";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, usersView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsPushMoneyVendedorView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsPushMoneyxVendedor(ReportsVentasInputView usersView)
        {
            string url = string.Empty;

            try
            {
                url = "api2/GetReportsPushMoneyxVendedor";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, usersView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsPushMoneyVendedor>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsPushMoneyxGralFranquicia(ReportsVentasInputView usersView)
        {
            string url = string.Empty;

            try
            {
                url = "api2/GetReportsPushMoneyxGralFranquicia";

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, usersView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsPushMoneyGralFranquicia>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsFactPagos(ReportsVentasInputView reports)
        {
            string url = string.Empty;

            try
            {
                url = "api2/GetReportsFactPagos";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<IEnumerable<ReportsFactPagosView>>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public List<TiendaJsonView> GetDataStoreWhsID()
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetDataStoreWhsID";
                TiendaJsonView tiendaView = new TiendaJsonView() { AdminUserID = Session["AdminUserID"].ToString(), Franquicia = Session["FRCARDCODE"].ToString() };

                HttpClient client = _VentasReportesBL.HttpClientBL();
                HttpResponseMessage responses = client.PostAsJsonAsync(url, tiendaView).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<TiendaJsonView>>().Result;
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }

            return null;
        }
        public ActionResult GetReportsNomina(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api2/GetReportsNomina";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<string>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        public ActionResult GetFiltersPayback()
        {
            IEnumerable<TiendaJsonView> tienda = new List<TiendaJsonView>();
            ReportsFilterKardexView reportsView;
            ReportsView reports;
            try
            {

                tienda = GetStorebyUser();
                reports = new ReportsView()
                {
                    TypeReports = "Reporte Payback",
                    TiendaJson = tienda
                };


                return View("ReportPayback", reports);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult GetFiltersDesc()
        {
            IEnumerable<TiendaJsonView> tienda = new List<TiendaJsonView>();
            ReportsFilterKardexView reportsView;
            ReportsView reports;
            try
            {

                tienda = GetStorebyUser();
                reports = new ReportsView()
                {
                    TypeReports = "Reporte Descuento",
                    TiendaJson = tienda
                };


                return View("ReportAprobacionDescView", reports);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult GetReportsPayback(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api3/GetReportsFacturacionPayback";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsFacturacionPayback>>().Result;

                    var jsonRes = JsonConvert.SerializeObject(result);

                    return Json(jsonRes);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return null;
        }
        public ActionResult GetReportsDesc(ReportsVentasInputView reports)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;

            try
            {
                url = "api4/GetReportsDesc";
                reports.AdminUserID = Session["AdminUserID"].ToString();
                reports.FRCARDCODE = Session["FRCARDCODE"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<ReportsFacturacionPayback>>().Result;

                    var jsonRes = JsonConvert.SerializeObject(result);

                    return Json(jsonRes);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return null;
        }
        public ActionResult ReceipExcel(HttpPostedFileBase FileUpload)
        {
            var Response = new ResponsePayback();
            try
            {
                string squery = string.Empty;
                string sError = string.Empty;
                DBMaster oDB = new DBMaster();
                List<InfoArchivoBuzon> InfoArchivoBuzon = new List<InfoArchivoBuzon>();
                List<InfoArchivoBuzon> InfoArchivoExist = new List<InfoArchivoBuzon>();
                var document = FileUpload;
                Stream documentConverted = document.InputStream;
                IWorkbook MiExcel = new XSSFWorkbook(documentConverted);
                ISheet hoja = MiExcel.GetSheetAt(0);
                var nameHoja = hoja.GetRow(0).GetCell(0, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue;
                if (!nameHoja.Equals("Reporte de  Archivos Payback")) {
                    Response.Message = "El documento seleccionado no es un documento válido, favor de revisar e intentar de nuevo";
                    return Json(JsonConvert.SerializeObject(Response)); 
                }
                if (hoja != null)
                {
                    foreach (IRow file in hoja)
                    {
                        if (file.RowNum > 2)
                        {
                            var row = new InfoArchivoBuzon();
                            row.Fechadetransaccion = file.GetCell(2, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(2, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.FechaConciliacion = DateTime.Now;
                            row.Cupon = file.GetCell(11, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(11, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.TipoDoc = file.GetCell(0, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(0, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.Recibo = file.GetCell(3, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(3, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.NumIntPayback = file.GetCell(5, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(5, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.NumeroPayback = file.GetCell(4, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(4, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.NombreArchivo = FileUpload.FileName;
                            row.NumeroTarjeta = file.GetCell(6, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(6, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.Socio = file.GetCell(9, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(9, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.Sucursal = file.GetCell(10, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(10, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.Moneda = file.GetCell(7, MissingCellPolicy.CREATE_NULL_AS_BLANK).StringCellValue != null ? file.GetCell(7, MissingCellPolicy.RETURN_NULL_AND_BLANK).StringCellValue : "";
                            row.TotalCompra = file.GetCell(8, MissingCellPolicy.CREATE_NULL_AS_BLANK).NumericCellValue;
                            row.PuntosOtorgados = file.GetCell(12, MissingCellPolicy.CREATE_NULL_AS_BLANK).NumericCellValue;
                            row.Total = file.GetCell(13, MissingCellPolicy.CREATE_NULL_AS_BLANK).NumericCellValue;
                            InfoArchivoBuzon.Add(row);
                        }
                    }
                }
                else
                {

                }
                if (InfoArchivoBuzon.Count > 0)
                {
                    Response.Total = InfoArchivoBuzon.Count;
                    foreach (var row in InfoArchivoBuzon)
                    {
                        try
                        {
                            squery = $"select idConciliacion from Dat_ConciliacionPayback where Recibo = '{row.Recibo}'";
                            var DtInfo = oDB.EjecutaQry_Tabla(squery, CommandType.Text, "InfoPayback", connstringWEB);
                            if (DtInfo.Rows.Count <= 0)
                            {
                                squery = $"UPDATE Dat_TransactionPayback set Conciliado = 1 WHERE ReceiptNumber = '{row.Recibo}'" + Environment.NewLine;
                                squery += $"Insert Into Dat_ConciliacionPayback (TipoDoc,Fecha,FechaConciliacion,Recibo,NumeroPayback,NumeroInterno,NumeroTarjeta,Moneda,TotalCompra,Socio,Sucursal,Cupon,PuntosOtorgados,Total,NombreArchivo) VALUES('{row.TipoDoc}','{Convert.ToDateTime(row.Fechadetransaccion).ToString("yyyy-MM-dd HH:mm:ss")}','{Convert.ToDateTime(row.FechaConciliacion).ToString("yyyy-MM-dd HH:mm:ss")}','{row.Recibo}','{row.NumeroPayback}','{row.NumIntPayback}','{row.NumeroTarjeta}','{row.Moneda}',{row.TotalCompra},'{row.Socio}','{row.Sucursal}','{row.Cupon}',{row.PuntosOtorgados},{row.Total},'{row.NombreArchivo}')";
                                oDB.EjecutaQry(squery, CommandType.Text, connstringWEB, sError);
                            }
                            else
                            {
                                squery = $"UPDATE Dat_TransactionPayback set Conciliado = 1 WHERE ReceiptNumber = '{row.Recibo}'" + Environment.NewLine;
                                oDB.EjecutaQry(squery, CommandType.Text, connstringWEB, sError);
                            }
                            Response.Conciliados += 1;
                            oDB.CierraBD();
                        }
                        catch (Exception ex)
                        {
                            Response.Erroneos += 1;
                        }                        
                    }
                }
            }
            catch (Exception ex)
            {               
                //return;
            }
            Response.Succes = true;
            Response.Message = "¡El Documento se ha cargado correctamente!";
            return Json(JsonConvert.SerializeObject(Response));
        }
        public ActionResult GetFacturacionFranquictariosView()
        {
            return View();
        }
        public JsonResult ReporteFacturacionFranquiciatarios(DateTime fechaDel, DateTime fechaHasta)
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConnSAP"].ConnectionString;

                var fecha1 = fechaDel.ToString("yyyy-MM-dd");
                var fecha2= fechaHasta.ToString("yyyy-MM-dd");

                string franquicia = Session["FRCARDCODE"].ToString();
                string query = "SELECT \r\n    OINV.CARDCODE [Socio de Negocios],\r\n    OINV.CARDNAME [Franquicia],\r\n    OINV.DOCDATE [Fecha],\r\n    OINV.DOCDATE+25 [FechaPago],\r\n    CASE \r\n        WHEN OINV.DOCDATE+25 < GETDATE() THEN 'Vencido'\r\n        WHEN OINV.DOCDATE+25 = GETDATE() THEN 'Por Vencer' \r\n        WHEN OINV.DOCDATE+25 > GETDATE() THEN 'Vigente' \r\n    END [Status],\r\n    (SELECT CntctPrsn FROM OCRD WHERE OCRD.CARDCODE = OINV.CARDCODE) [Persona de Contacto],\r\n    OINV.U_FOLPOS As [Folio Pos],\r\n    OINV.DocNum [Documento SAP],\r\n    OINV.NumAtCard [Referencia SAP],\r\n    (SELECT SlpName FROM OSLP WHERE OSLP.SlpCode = OINV.SlpCode) [Tipo Factura],\r\n    OINV.DocTotal [Total], \r\n    OINV.PaidToDate [Cantidad Pagada],\r\n    OINV.DocTotal - OINV.PaidToDate [Restante],\r\n    (SELECT SUM(VD.totalLinea - VD.iva) \r\n     FROM DORMIMUNDOPOS.dbo.VentasDetalle VD \r\n     INNER JOIN INV1 ON VD.idventa = INV1.U_IDDOCPOS\r\n     WHERE INV1.DocEntry = OINV.DocEntry) AS [Total_Pedido_Sin_IVA]\r\nFROM DORMIMUNDO_PRODUCTIVA.dbo.OINV OINV\r\nWHERE OINV.cardcode ='" + franquicia + "' and OINV.DocDate BETWEEN '"+ fecha1 + "' and '"+ fecha2 + "'";
                //string query = "select CARDCODE [Socio de Negocios],CARDNAME [Franquicia],DOCDATE [Fecha],DOCDATE+25 [FechaPago],case when DOCDATE+25 < getDate() then 'Vencido'when DOCDATE+25 = getDate() then 'Por Vencer' when DOCDATE+25 > getDate() then 'Vigente' end [Status],(SELECT CntctPrsn FROM OCRD WHERE OCRD.CARDCODE = OINV.CARDCODE) [Persona de Contacto],\r\n\t\tOINV.DocNum [Documento SAP], OINV.NumAtCard [Referencia SAP], (select SlpName from OSLP where OSLP.SlpCode = OINV.SlpCode) [Tipo Factura], \r\n\t\tOINV.DocTotal [Total], PaidToDate [Cantidad Pagada], OINV.DocTotal - PaidToDate [Restante]\r\nfrom OINV  where cardcode ='" + franquicia + "' and OINV.DocDate BETWEEN '"+ fecha1 + "' and '"+ fecha2 + "'";

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "FacturacionFranqucia", connstringWEB);

                var ls = (from DataRow rows in dt.Rows

                          
                          select new ReportsFacturacionFranquictario
                          {
                              socioDeNegocio = rows["Socio de Negocios"] is DBNull ? "" : (rows["Socio de Negocios"]).ToString(),
                              franquicia = rows["Franquicia"] is DBNull ? "" : (rows["Franquicia"]).ToString(),
                              fecha = rows["Fecha"] is DBNull ? null :  Convert.ToDateTime(rows["Fecha"]).ToString("yyyy-MM-dd"),
                              fechaPago = rows["FechaPago"] is DBNull ? null : Convert.ToDateTime(rows["FechaPago"]).ToString("yyyy-MM-dd"),
                              status = rows["Status"] is DBNull ? "" : (rows["Status"]).ToString(),
                              personaDeContacto = rows["Persona de Contacto"] is DBNull ? "" : (rows["Persona de Contacto"]).ToString(),
                              documentoSAP = rows["Documento SAP"] is DBNull ? "" : (rows["Documento SAP"]).ToString(),
                              referenciaSAP = rows["Referencia SAP"] is DBNull ? "" : (rows["Referencia SAP"]).ToString(),
                              tipoFactura = rows["Tipo Factura"] is DBNull ? "" : (rows["Tipo Factura"]).ToString(),
                              total = rows["Total"] is DBNull ? "" : (rows["Total"]).ToString(),
                              cantidadPagada = rows["Cantidad Pagada"] is DBNull ? "" : (rows["Cantidad Pagada"]).ToString(),
                              restante = rows["Restante"] is DBNull ? "" : rows["Restante"].ToString(),
                              foliPOS = rows["Restante"] is DBNull ? "" : rows["Folio Pos"].ToString(),
                              toalVentaSinIva= rows["Restante"] is DBNull ? "" : rows["Total_Pedido_Sin_IVA"].ToString()
                          }).ToList();

                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                serializer.MaxJsonLength = 500000000;

                var json = Json(ls.Distinct(), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = 500000000;
                oDB.CierraBD();
                return json;
            }
            catch (Exception e)
            {

                throw;
            }
            
        }
        public ActionResult GetArticulosFacturadosView()
        {
            return View();
        }
        public JsonResult ReporteArticulosFacturados(DateTime fechaDel, DateTime fechaHasta)
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConnSAP"].ConnectionString;

                var fecha1 = fechaDel.ToString("yyyy-MM-dd");
                var fecha2 = fechaHasta.ToString("yyyy-MM-dd");

                string franquicia = Session["FRCARDCODE"].ToString();
                string query = "select OINV.DocDate [fecha], OINV.CardCode [cliente]\r\n\t\t,oinv.DocNum [factura],INV1.Dscription [descripcion]\r\n\t\t,INV1.Quantity [cantidad],INV1.Price [precio unitario]\r\n\t\t,INV1.U_NTIEPOS [nombre tienda], INV1.U_FOLPOS [folio pos]\r\n\t\t,OINV.Comments [comentarios] from OINV inner join INV1 on OINV.DocEntry = INV1.DocEntry \r\n        where OINV.CardCode='"+ franquicia + "'\r\n\t\tand INV1.ItemCode not like ('%99999%') \r\n\t\tand OINV.DocDate between '"+ fecha1 + "' and '"+ fecha2 + "'";

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "ArticulosFacturados", connstringWEB);

                var ls = (from DataRow rows in dt.Rows
                          select new ReportsArticulosFacturados
                          {

                              fecha = rows["fecha"] is DBNull ? null : Convert.ToDateTime(rows["fecha"]).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
                              cliente = rows["cliente"] is DBNull ? "" : (rows["cliente"]).ToString(),
                              factura = rows["factura"] is DBNull ? "" : (rows["factura"]).ToString(),
                              descripcion = rows["descripcion"] is DBNull ? "" : (rows["descripcion"]).ToString(),
                              cantidad = rows["cantidad"] is DBNull ? "" : (rows["cantidad"]).ToString(),
                              pUnitario = rows["precio unitario"] is DBNull ? "" : (rows["precio unitario"]).ToString(),
                              nTienda = rows["nombre tienda"] is DBNull ? "" : (rows["nombre tienda"]).ToString(),
                              fPOS = rows["folio pos"] is DBNull ? "" : (rows["folio pos"]).ToString(),
                              comentarios = rows["comentarios"] is DBNull ? " " : (rows["comentarios"]).ToString()

                          }).ToList();

                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                serializer.MaxJsonLength = 500000000;

                var json = Json(ls.Distinct(), JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = 500000000;
                oDB.CierraBD();
                return json;
            }
            catch (Exception e)
            {
                throw;
            }

        }       

        public ActionResult ResporteLogs()
        {
            return View();
        }

        public JsonResult GetReporteLogs(DateTime fechaDel, DateTime fechaHasta)
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                var fecha1 = fechaDel.ToString("yyyy-MM-dd");
                var fecha2 = fechaHasta.ToString("yyyy-MM-dd");

                string franquicia = Session["FRCARDCODE"].ToString();
                string query = @"
                                select 
                                Id,
                                IdUsuario,
                                IdOperacion,
                                TipoOperacion,
                                TipoMovimiento,
                                Fecha, 
                                ComentarioDescriptivo,
                                AdminUser.FirstName+' '+AdminUser.LastName as Responsable,
                                Modulo,
                                Folio from
                                LogsGenerales
                                inner join AdminUser on LogsGenerales.IdUsuario = AdminUser.AdminUserID
                                where Fecha between '"+fecha1+"' and '"+fecha2+"'";               

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "ReporteLogs", connstringWEB);

                var ls = (from DataRow rows in dt.Rows

                          select new ReportsLogsGenerales
                          {
                              id = rows["Id"] is DBNull ? "" : (rows["Id"]).ToString(),
                              idOperacion = rows["IdOperacion"] is DBNull ? "" : (rows["IdOperacion"]).ToString(),
                              idUsuario = rows["IdUsuario"] is DBNull ? null : (rows["IdUsuario"]).ToString(),
                              tipoOperacion = rows["TipoOperacion"] is DBNull ? "" : (rows["TipoOperacion"]).ToString(),
                              tipoMovimiento= rows["TipoMovimiento"] is DBNull ? "" : (rows["TipoMovimiento"]).ToString(),
                              fecha = rows["Fecha"] is DBNull ? null : Convert.ToDateTime(rows["Fecha"]).ToString("yyyy-MM-dd"),
                              comentarioDescriptivo = rows["ComentarioDescriptivo"] is DBNull ? "" : (rows["ComentarioDescriptivo"]).ToString(),
                              responsable = rows["Responsable"] is DBNull ? "" : (rows["Responsable"]).ToString(),
                              modulo = rows["Modulo"] is DBNull ? "" : (rows["Modulo"]).ToString(),
                              folio= rows["Folio"] is DBNull ? "" : (rows["Folio"]).ToString()
                              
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

        public ActionResult ReporteVetasFranquicias()
        {
            try
            {


                ViewBag.FranquiciasList = GetFrancuiasXUsuario();

                return View();
            }
            catch (Exception ex)
            {
                return View();                
            }
        }

        public JsonResult GetReporteventasFranquicias(ReportsVentasInputView reports)
        {
            try
            {
                string url = "api2/GetReportsVentasTotalFranquicias";
                reports.AdminUserID = Session["AdminUserID"].ToString();

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.PostAsJsonAsync(url, reports).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<string>().Result;

                    var jsonRes = Json(result, JsonRequestBehavior.AllowGet);
                    jsonRes.MaxJsonLength = int.MaxValue;

                    return jsonRes;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }

        public List<FranquiciasView> GetFrancuiasXUsuario()
        {
            try
            {
                int usuario = 1;
                string url = "api/GetFranquiciasXUsuario?usuario=" + usuario;

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.GetAsync(url).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<FranquiciasView>>().Result;                    

                    return result;
                }
                else
                {
                    return new List<FranquiciasView>();
                }

            }
            catch (Exception)
            {
                
                return new List<FranquiciasView>();
            }
        }

        public  JsonResult GetTiendasFranquicias (string franquicia)
        {
            try
            {
                string usuario = Session["AdminUserID"].ToString();
                string url = "api/GetTiendasXFranquicia?usuario=" + usuario+"&franquicia="+franquicia;

                HttpClient client = _VentasReportesBL.HttpClientBL();
                client.Timeout = TimeSpan.FromMinutes(10);
                HttpResponseMessage responses = client.GetAsync(url).Result;

                if (responses.EnsureSuccessStatusCode().IsSuccessStatusCode)
                {
                    var result = responses.Content.ReadAsAsync<List<TiendaView>>().Result;
                    return Json( result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json( new List<TiendaView>(), JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception)
            {
                return Json(new List<TiendaView>(), JsonRequestBehavior.AllowGet);
                throw;
            }
        }








    }
}