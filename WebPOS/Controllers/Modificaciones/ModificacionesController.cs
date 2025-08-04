using System;
using System.Collections.Generic;
using System.Web.Mvc;
using WebPOS.Security;
using System.Configuration;
using System.Data;
using Entities.Models.Ventas;
using Entities.Models.Configuracion;
using Entities.Models.Abonos;
using Entities.viewsModels;
using System.Linq;
using WebPOS.Controllers.Correos;
using WebPOS.Controllers.Logs;
using Entities.Models.Franquicias;
using NPOI.SS.Formula.Functions;
using System.Data.Entity.Infrastructure;
using NPOI.POIFS.Crypt.Dsig;

namespace WebPOS.Controllers.Modificaciones
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class ModificacionesController : Controller
    {
        LogsController LG = new LogsController();
        // GET: Modificaciones
        public ActionResult ModificacionesStatusVenta()
        {

            Utilities.DBMaster oDB = new Utilities.DBMaster();
            string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            List<Store> listTiendas = new List<Store>();
            string franquicia = Session["FRANQUICIA"].ToString();


            string query = "SELECT AdminStoreID, StoreName FROM AdminStore where DefaultCustomer = '" + franquicia + "' and StoreTypeID = 1 and Status = 'A' and CodigoPostal is not null order by StoreName";

            var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "VentasEncabezado", connstringWEB);


            foreach (DataRow Drow in dt.Rows)
            {
                Store tienda= new Store();

                tienda.AdminStoreID = Int32.Parse(Drow["AdminStoreID"].ToString());
                tienda.StoreName= Drow["StoreName"].ToString();
                listTiendas.Add(tienda);
            }
            ViewBag.Franquicia = franquicia; 
            ViewBag.tiendas = listTiendas;
            oDB.CierraBD();
            return View();
        }

        public JsonResult GetPedidoModificar( int folio, string idTienda)
        {
            try
            {                
                string sQuery;

                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                List<AddSale> VD = new List<AddSale>();
                

                sQuery = "SELECT * FROM VentasEncabezado where IDStore = "+ idTienda + " and Folio = "+folio;
                var dt = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "VentasEncabezado", connstringWEB);

                foreach (DataRow Drow in dt.Rows)
                {
                    AddSale venta = new AddSale();

                    venta.Idventa = Drow["ID"].ToString();

                    sQuery = "SELECT StoreName FROM Adminstore where AdminStoreID= " + idTienda;
                    var dtStore = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "NombreTienda", connstringWEB);
                    venta.idstore = dtStore.Rows[0]["StoreName"].ToString();


                    sQuery = "SELECT FirstName+' '+ LastName as NombreUsuario FROM AdminUser where AdminUserID = " + Drow["IdUser"].ToString(); 
                    var dtUsuario = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "NombreUsuario", connstringWEB);
                    venta.Idusuario= dtUsuario.Rows[0]["NombreUsuario"].ToString();
                    venta.Comentarios = Drow["Prefijo"].ToString().Trim() + "-" + Drow["Folio"].ToString();

                    venta.fechaventa = Drow["fecha"].ToString();
                    venta.StatusVenta = Drow["StatusVenta"].ToString().Trim();                    

                    VD.Add(venta);
                }
                oDB.CierraBD();
                return Json(VD, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                throw;
            }
        }


        public JsonResult AutoCompletarVendedor(string term)
        {
            //using (var db = new IdentiLabelEntities())
            //{
            //    var lista = db.Usuario.Where(p => p.NombreCompleto.Contains(term) && p.Activo == true)
            //        .Select(p => p.NombreCompleto).Take(5).ToList();
            //    return Json(lista, JsonRequestBehavior.AllowGet);
            //}

            return Json(new { term });
        }


        public JsonResult ModificarStatusVenta(int idVenta, string Status)
        {
            try
            {
                string sQuery;
                string error = "";
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                sQuery = "Update VentasEncabezado Set StatusVenta='" + Status+ "' Where ID =" + idVenta;
                var res = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);


                string folio = LG.GetFolio(idVenta.ToString(), "ventas").ToString();

                string idUsuario = Session["AdminUserID"].ToString();
                string query = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo, Folio) 
                                values(" + idVenta + ", " + idUsuario + ",'Cambio de status venta','Actualizar egistro',GetDate(),'Se actualiza el status de la venta','Ventas','" + folio + "')";

                LG.Logs(query);
                oDB.CierraBD();
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public JsonResult GetAbono(int prefijo, int folio)
        {
            try
            {

                string sQuery;

                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                AddPay Abono = new AddPay();
                sQuery = "SELECT * FROM VentasPagos where Prefijo = '" + prefijo + "' and Folio = " + folio;
                var dt = oDB.EjecutaQry_Tabla(sQuery, CommandType.Text, "VentasPagos", connstringWEB);


                foreach (DataRow rows in dt.Rows)
                {
                    Abono.Id = rows["ID"].ToString();
                    Abono.Monto = rows["Monto"].ToString();
                }
                oDB.CierraBD();
                return Json(Abono, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("Error en el Metodo GetAbono Controller Modificaciones", JsonRequestBehavior.AllowGet);
                throw;
            }
           
        }


        public JsonResult ActualizarMontoAbono(int idAbono)
        {
            try
            {
                    string sQuery;
                    string error = "";
                    Utilities.DBMaster oDB = new Utilities.DBMaster();
                    string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                    sQuery = "Update VentasPagos Set Monto = 0 Where ID =" + idAbono;

                    var res = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);


                string folio = LG.GetFolio(idAbono.ToString(), "pagos").ToString();

                string idUsuario = Session["AdminUserID"].ToString();
                string query = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo, Folio) 
                                values(" + idAbono + ", " + idUsuario + ",'Cambio de monto','Actualizar registro',GetDate(),'Se actualiza el monto del abono a 0','Abonos','" + folio + "')";
                LG.Logs(query);
                
                oDB.CierraBD();
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json("Error", JsonRequestBehavior.AllowGet);
                throw;
            }
        }


        public JsonResult EliminarAbono(int idAbono)
        {
            try
            {
                    string sQuery;
                    string error = "";
                    Utilities.DBMaster oDB = new Utilities.DBMaster();
                    string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                string folio = LG.GetFolio(idAbono.ToString(), "pagos").ToString();
                string idventa = LG.GetFolio(idAbono.ToString(), "idventa").ToString();

                string idUsuario = Session["AdminUserID"].ToString();
                string query = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo, Folio) 
                                values(" + idAbono + ", " + idUsuario + ",'Eliminar abono','Eliminar Registro',GetDate(),'Se elimina el abono de la venta "+ idventa + "','Abonos','" + folio + "')";
                LG.Logs(query);

                sQuery = "DELETE FROM VentasPagos Where ID = " + idAbono;
                    var res = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);
                oDB.CierraBD();
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json("Error", JsonRequestBehavior.AllowGet);
                throw;
            }
        }

        public JsonResult GetCompraCancelar( string idTienda, string idCompra)
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;                

                string query = "";
                query += " select Distinct CE.IDCompra as [Idinterno] ";
                query += " ,DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum AS [Documento SAP]";
                query += " ,DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocNum AS [Referencia SAP]";
                query += " ,OITM.ItemName  AS Artículo";
                query += " ,CD.Cantidad";
                query += "  ,CD.Status";
                query += " ,0 AS [Linea SAP]";
                query += " ,DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocDate AS [Fecha SAP] ";
                query += " ,CE.FechaComWeb as [Fecha Web]";
                query += " ,ADS.DefaultCustomer AS [Socio de negocios]";
                query += " ,(ADU.FirstName + ' ' + ADU.LastName) AS Usuario";
                query += " ,ADS.StoreName AS Tienda";
                query += " ,CAST(CE.IDCompra AS VARCHAR)  as [Folio POS]";
                query += " ,case ";
                query += " when CE.Status ='O' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is not null then 'Facturado'";
                query += " when CE.Status ='O' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is null then 'No Facturado'";
                query += " when CE.Status ='CA' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is null then 'Cancelado'";
                query += " end [StatusCompra]";
                query += " FROM";
                query += " CompraEncabezado CE INNER JOIN";
                query += " CompraDetalle CD ON CD.IDCompra=CE.IDCompra INNER JOIN";
                query += " AdminUser ADU ON ADU.AdminUserID=CE.IDUsuario INNER JOIN";
                query += " AdminStore ADS ON ADS.AdminStoreID=CD.IDTienda INNER JOIN";
                query += " Articulos ART ON ART.IDArticulo=CD.Articulo INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.OITM OITM ON OITM.ItemCode=ART.ArticuloSBO INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.ORDR on 'OCPOS-'+CAST((CE.IDCompra) as varchar(50)) = DORMIMUNDO_PRODUCTIVA.DBO.ORDR.U_FOLPOS INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.RDR1 ON DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocEntry = DORMIMUNDO_PRODUCTIVA.DBO.RDR1.DocEntry LEFT JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.facdeudor on DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocNum = DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.BaseRef";
                query += " WHERE CE.IDCompra = '"+idCompra+"' and cd.IDTIENDA = '"+idTienda+"'";

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "Compra", connstringWEB);

                if (dt != null)
                {
                    var ls = (from DataRow rows in dt.Rows
                              select new ReimpresionComprasView
                              {
                                  IdInterno = rows["IdInterno"] is DBNull ? 0 : Int32.Parse(rows["IdInterno"].ToString()),
                                  DocumentoSAP = rows["Documento SAP"] is DBNull ? "Sin Factura" : rows["Documento SAP"].ToString(),
                                  ReferenciaSAP = rows["Referencia SAP"] is DBNull ? "Sin Referencia" : rows["Referencia SAP"].ToString(),
                                  Articulo = rows["Artículo"] is DBNull ? "" : (string)rows["Artículo"],
                                  Cantidad = rows["Cantidad"] is DBNull ? 0 : (Decimal)(rows["Cantidad"]),
                                  LineaSAP = rows["Linea SAP"] is DBNull ? 0 : Convert.ToInt32(rows["Linea SAP"]),
                                  FechaSAP = rows["Fecha SAP"] is DBNull ? DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") : Convert.ToDateTime(rows["Fecha SAP"]).ToString("yyyy-MM-dd hh:mm:ss"),
                                  FechaWEB = rows["Fecha WEB"] is DBNull ? DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") : Convert.ToDateTime(rows["Fecha WEB"]).ToString("yyyy-MM-dd hh:mm:ss"),
                                  Socio = rows["Socio de negocios"] is DBNull ? "" : (string)rows["Socio de negocios"],
                                  Usuario = rows["Usuario"] is DBNull ? "" : (string)rows["Usuario"],
                                  Tienda = rows["Tienda"] is DBNull ? "" : (string)rows["Tienda"],
                                  U_FOLPOS = rows["Folio POS"] is DBNull ? "" : (string)rows["Folio POS"],
                                  StatusCompra = rows["StatusCompra"] is DBNull ? "" : (string)rows["StatusCompra"],
                                  Status = rows["Status"] is DBNull ? "" : (string)rows["Status"]
                                  //,btnDownloadcompra = "<button type='button' onclick='GetReimprimeCOmpras(" + (rows["IdInterno"] is DBNull ? 0 : (int)rows["IdInterno"]) + ")' name='Reimprimir' class='btn btn-info btn-sm '>" +
                                  //"<span class='fa fa-download'></span> Reimprimir</button>"
                              }).ToList();

                    var json = Json(ls, JsonRequestBehavior.AllowGet);
                    json.MaxJsonLength = 500000000;
                    oDB.CierraBD();
                    return json;
                }
                return null;
            }
            catch (Exception)
            {
                return Json("0", JsonRequestBehavior.AllowGet);
            }            
        }



        public JsonResult CancelarCompra(string idCompra, string comentario)
        {

            try
            {
                string sQuery;
                string error = "";
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                //actualizamos es status de la compra detalle a CA(Cancelado)
                sQuery = "Update CompraEncabezado Set Status='O' Where IDCompra =" + idCompra;
                var res = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);
                if (res != 1)
                {
                    return Json(2, JsonRequestBehavior.AllowGet);
                }
                //actualizamos es status de la compra detalle a CA(Cancelado)
                sQuery = "Update CompraDetalle Set Status='CA' Where IDCompra =" + idCompra;
                var res1 = oDB.EjecutaQry(sQuery, CommandType.Text, connstringWEB, error);
                if (res1 != 1)
                {
                    return Json(2, JsonRequestBehavior.AllowGet);
                }

                if(res==1 && res1 == 1)
                {
                    correo(idCompra, comentario);
                    oDB.CierraBD();
                    return Json(1, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oDB.CierraBD();
                    return Json(2, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception)
            {                
                return Json(2, JsonRequestBehavior.AllowGet);
            }
        }

        public void correo( string idCompra, string comentario)
        {
            try
            {
                string asunto = "";
                string cuerpoCorreo = "";
                string mailDestinatarios = "";
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

                string query = "";
                query += " select Distinct CE.IDCompra as [Idinterno] ";
                query += " ,DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum AS [Documento SAP]";
                query += " ,DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocNum AS [Referencia SAP]";
                query += " ,OITM.ItemName  AS Artículo";
                query += " ,CD.Cantidad";
                query += "  ,CD.Status";
                query += " ,0 AS [Linea SAP]";
                query += " ,GETDATE() AS [Fecha SAP]";
                query += " ,CE.FechaComWeb as [Fecha Web]";
                query += " ,ADS.DefaultCustomer AS [Socio de negocios]";
                query += " ,(ADU.FirstName + ' ' + ADU.LastName) AS Usuario";
                query += " ,ADU.CorreoElectronico AS correoUsuario";
                query += " ,ADS.StoreName AS Tienda";
                query += " ,ADS.DefaultCustomer AS Franquicia";
                query += " ,CAST(CE.IDCompra AS VARCHAR)  as [Folio POS]";
                query += " ,case ";
                query += " when CE.Status ='O' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is not null then 'Facturado'";
                query += " when CE.Status ='O' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is null then 'No Facturado'";
                query += " when CE.Status ='CA' and DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.docnum is null then 'Cancelado'";
                query += " end [StatusCompra]";
                query += " FROM";
                query += " CompraEncabezado CE INNER JOIN";
                query += " CompraDetalle CD ON CD.IDCompra=CE.IDCompra INNER JOIN";
                query += " AdminUser ADU ON ADU.AdminUserID=CE.IDUsuario INNER JOIN";
                query += " AdminStore ADS ON ADS.AdminStoreID=CD.IDTienda INNER JOIN";
                query += " Articulos ART ON ART.IDArticulo=CD.Articulo INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.OITM OITM ON OITM.ItemCode=ART.ArticuloSBO INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.ORDR on 'OCPOS-'+CAST((CE.IDCompra) as varchar(50)) = DORMIMUNDO_PRODUCTIVA.DBO.ORDR.U_FOLPOS INNER JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.RDR1 ON DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocEntry = DORMIMUNDO_PRODUCTIVA.DBO.RDR1.DocEntry LEFT JOIN";
                query += " DORMIMUNDO_PRODUCTIVA.DBO.facdeudor on DORMIMUNDO_PRODUCTIVA.DBO.ORDR.DocNum = DORMIMUNDO_PRODUCTIVA.DBO.facdeudor.BaseRef";
                query += " WHERE CE.IDCompra = '" + idCompra + "'";

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "Compra", connstringWEB);

                List<ReimpresionComprasView>lista = new List<ReimpresionComprasView>();
                if (dt != null)
                {
                     lista = (from DataRow rows in dt.Rows
                              select new ReimpresionComprasView
                              {
                                  IdInterno = rows["IdInterno"] is DBNull ? 0 : Int32.Parse(rows["IdInterno"].ToString()),
                                  DocumentoSAP = rows["Documento SAP"] is DBNull ? "Sin Factura" : rows["Documento SAP"].ToString(),
                                  ReferenciaSAP = rows["Referencia SAP"] is DBNull ? "Sin Referencia" : rows["Referencia SAP"].ToString(),
                                  Articulo = rows["Artículo"] is DBNull ? "" : (string)rows["Artículo"],
                                  Cantidad = rows["Cantidad"] is DBNull ? 0 : (Decimal)(rows["Cantidad"]),
                                  LineaSAP = rows["Linea SAP"] is DBNull ? 0 : Convert.ToInt32(rows["Linea SAP"]),
                                  FechaSAP = rows["Fecha SAP"] is DBNull ? DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") : Convert.ToDateTime(rows["Fecha SAP"]).ToString("yyyy-MM-dd hh:mm:ss"),
                                  FechaWEB = rows["Fecha WEB"] is DBNull ? DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") : Convert.ToDateTime(rows["Fecha WEB"]).ToString("yyyy-MM-dd hh:mm:ss"),
                                  Socio = rows["Socio de negocios"] is DBNull ? "" : (string)rows["Socio de negocios"],
                                  Usuario = rows["Usuario"] is DBNull ? "" : (string)rows["Usuario"],
                                  Tienda = rows["Tienda"] is DBNull ? "" : (string)rows["Tienda"],
                                  U_FOLPOS = rows["Folio POS"] is DBNull ? "" : (string)rows["Folio POS"],
                                  StatusCompra = rows["StatusCompra"] is DBNull ? "" : (string)rows["StatusCompra"],
                                  Status = rows["Status"] is DBNull ? "" : (string)rows["Status"],
                                  correoUsuario = rows["correoUsuario"] is DBNull ? "" : (string)rows["correoUsuario"]
                                  //,btnDownloadcompra = "<button type='button' onclick='GetReimprimeCOmpras(" + (rows["IdInterno"] is DBNull ? 0 : (int)rows["IdInterno"]) + ")' name='Reimprimir' class='btn btn-info btn-sm '>" +
                                  //          "<span class='fa fa-download'></span> Reimprimir</button>"
                              }).ToList();
                }
                oDB.CierraBD();
                if (lista.FirstOrDefault().StatusCompra == "No Facturado")
                {
                    asunto = "Cierre de Orden de Compra OCPOS-"+idCompra;
                    cuerpoCorreo += "Por este medio solicita el usuario "+ lista.FirstOrDefault().Usuario;
                    cuerpoCorreo += "<br> el cierre de la orden de compra de la OCPOS-" + idCompra;
                    cuerpoCorreo += "<br> con relación a la tienda " + lista.FirstOrDefault().Tienda;
                    cuerpoCorreo += "<br> de la franquicia " + lista.FirstOrDefault().Socio;
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += " Comentarios de solicitud: " + comentario;
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<strong> Notificación informativa enviada desde POS.</strong>";
                }
                else
                {
                    asunto = "Cancelación de OCPOS-" + idCompra;
                    cuerpoCorreo += "Por este medio solicita el usuario " + lista.FirstOrDefault().Usuario;
                    cuerpoCorreo += "<br> la cancelación de la OCPOS-" + idCompra;
                    cuerpoCorreo += "<br> con relación a la tienda " + lista.FirstOrDefault().Tienda;
                    cuerpoCorreo += "<br> de la franquicia " + lista.FirstOrDefault().Socio;
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += " Comentarios de solicitud: " + comentario;
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<br> <br>";
                    cuerpoCorreo += "<strong> Notificación informativa enviada desde POS.</strong>";
                }
                //mailDestinatarios = $"{"pedidosyfacturas@dormimundo.com.mx"},{lista.FirstOrDefault().correoUsuario}";
                mailDestinatarios = $"{"sistemaslerma@dormimundo.com.mx"}";
                CorreosController correo = new CorreosController();
                correo.EnviarCorreo(asunto,cuerpoCorreo, mailDestinatarios);
            }
            catch (Exception)
            {
                throw;
            }

        }

       

        public ActionResult AceptarUsuario()
        {
            try
            {
                Utilities.DBMaster oDB = new Utilities.DBMaster();
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string UserId = Session["AdminUserID"].ToString();

                string query = "";
                query = @"select AdminUserID, FirstName, LastName, AdminRole.RoleName from AdminUser
                          inner join AdminRole on AdminUser.AdminRoleID = AdminRole.AdminRoleID where 
                          validacionAlta is null and IdJefeAceptacion = "+ UserId;

                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "Usuarios", connstringWEB);

                var ListaUsuarios = (from DataRow rows in dt.Rows
                          select new UsersAdmin
                          {
                              AdminUserID = rows["AdminUserID"] is DBNull ? 0 : Int32.Parse(rows["AdminUserID"].ToString()),                           
                              FirstName = rows["FirstName"] is DBNull ? "" : rows["FirstName"].ToString(),
                              LastName = rows["LastName"] is DBNull ? "" : rows["LastName"].ToString(),
                              AdminRoleID = rows["RoleName"] is DBNull ? "" : rows["RoleName"].ToString()                              
                          }).ToList();

                ViewBag.ListaUsuario = ListaUsuarios;
                oDB.CierraBD();

            }
            catch (Exception ex)
            {

                throw;
            }            
            return View();
        }


        public JsonResult ActivarUsuarios(string usuarios)
        {
            Utilities.DBMaster oDB = new Utilities.DBMaster();
            string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

            try
            {
                string error = "";
                string query = "Update AdminUser Set Status = 'A', validacionAlta = 1 where AdminUserID in ("+usuarios+")";
                var res = oDB.EjecutaQry(query, CommandType.Text, connstringWEB, error);
                if (res == 1)
                {
                    oDB.CierraBD();
                    return Json("ok", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    oDB.CierraBD();
                    return Json("error", JsonRequestBehavior.AllowGet);
                }                
            }
            catch (Exception ex )
            {
                return Json("error", JsonRequestBehavior.AllowGet);
                throw;
            }
        }
    }
}