using BL.Configuracion;
using BL.Interface;
using Entities.Models.Franquicias;
using Entities.viewsModels;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Web.Mvc;
using WebPOS.Security;
using WebPOS.Utilities;
using WebPOS.Controllers.Logs;
using WebPOS.Controllers.Correos;

namespace WebPOS.Controllers.Configuracion
{
    [CustomAuthorize(Roles = "AG, US, AF, LC, VL, AG2, AG3, AG4, TO")]
    public class UsuariosController : Controller
    {
        private string connstringWEB;
        LogsController LogsGenerales = new LogsController();

        readonly IUsuariosBL _UsuariosBL;
        public UsuariosController(IUsuariosBL UsuariosBL)
        {
            _UsuariosBL = UsuariosBL;
        }
        public UsuariosController()
        {
            _UsuariosBL = new UsuariosBL();
        }
        // GET: Usuarios
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetConsultaUsuarios()
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {

                UsersView UserView = new UsersView() { AdminUserID = Session["AdminUserID"].ToString(), TypeRole = Session["TypeRole"].ToString(), Franquicia = Session["Franquicia"].ToString() };
                parameterJson = JsonConvert.SerializeObject(UserView);

                url = $"api/GetConsultaUsuarios?json={parameterJson}";
                HttpResponseMessage response = _UsuariosBL.GetResponseAPIUsuarios(url);

                response.EnsureSuccessStatusCode();

                var usuarios = response.Content.ReadAsAsync<List<UsuariosConfiguracionView>>().Result;

                if (usuarios != null)
                {
                    JsonResult = JsonConvert.SerializeObject(usuarios);
                    return Json(new { data = usuarios }, JsonRequestBehavior.AllowGet);
                }

                return Json(null);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult Add()
        {
            UsersConfigView usersConfigView;
            try
            {
                usersConfigView = GetusersConfig();
                return View(usersConfigView);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public JsonResult Save(UsersAdmin usersAdmin)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;
            string queryLogs = "";

            try
            {

                string usuarioLogeado = Session["AdminUserID"].ToString();
                string usuarioDeAceptacion = "";
                connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                DBMaster oDB = new DBMaster();
                DataTable dt = new DataTable(), dtv = new DataTable(), dtck = new DataTable();

                string sQueryOri = "select * from AdminUser where NTUserAccount  ='" + usersAdmin.NTUserAccount + "'";
                var dto = oDB.EjecutaQry_Tabla(sQueryOri, CommandType.Text, "Origen", connstringWEB);
                int registros = dto.Rows.Count;

                if (registros >= 2)
                {
                    oDB.CierraBD();
                    return Json("duplicado", JsonRequestBehavior.AllowGet);
                }
                sQueryOri = "select top(1) idJefeInmediato, CorreoElectronico from AdminUser where AdminuserID = "+ usuarioLogeado;
                dto = oDB.EjecutaQry_Tabla(sQueryOri, CommandType.Text, "IdJefeAceptacion", connstringWEB);
                usuarioDeAceptacion = dto.Rows[0][0].ToString();
                usersAdmin.idJefeAceptacion =  Int32.Parse(usuarioDeAceptacion);

                sQueryOri = "select CorreoElectronico from AdminUser where AdminUserId = (Select IdJefeInmediato from AdminUser where AdminUserID = '"+ usuarioLogeado + "')";
                var dto2 = oDB.EjecutaQry_Tabla(sQueryOri, CommandType.Text, "IdJefeAceptacion", connstringWEB);
                string correoAcetptacion = dto2.Rows[0][0].ToString();                              

                url = "api/AddUsuarios";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, usersAdmin);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<UsersAdmin>().Result;
                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    queryLogs = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo) 
                                values(" + result.AdminUserID + ", " + usuarioLogeado + ",'Alta de usuario','Agregar registro',GetDate(),'Se Agrega nuevo usuario', 'Usuarios')";
                    LogsGenerales.Logs(queryLogs);

                    if (correoAcetptacion != "" && correoAcetptacion != null)
                    {
                       if(FormarCorreoAceptacionUsuario(correoAcetptacion) == 1)
                        {
                            queryLogs = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo) 
                                         values(" + result.AdminUserID + ", " + usuarioLogeado + ",'Envio de correo aceptación','Agregar registro',GetDate(),'Se envió correo de aceptación', 'Usuarios')";
                            LogsGenerales.Logs(queryLogs);
                        }                       
                    }
                    oDB.CierraBD();
                    return Json(JsonResult);
                }
                oDB.CierraBD();
                return Json(null);
            }
            catch (Exception ex)
            {

            }            
            return Json(null);
        }
        public JsonResult AddStore(List<AdminStore> AdminStore)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {
                var ls = (from p in AdminStore select p).FirstOrDefault();
                UsersView UserView = new UsersView() { AdminUserID = ls.AdminUserID.ToString(), Franquicia = Session["Franquicia"].ToString() };
                url = "api/AddStore";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, AdminStore);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<string>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(JsonResult);
                }
                return Json(null);
            }
            catch (Exception exp)
            {
                return null;
            }
        }
        public int StoreDeleteByUSer(UsersView users)
        {
            string url = string.Empty;
            try
            {
                url = "api/StoreDeleteByUSer";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, users);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<int>().Result;

                if (result > 0)
                {
                    return result;
                }

                return 0;
            }
            catch (Exception ex)
            {

            }
            return 0;
        }
        public JsonResult StoreByUserInsert(UsersAdmin usersAdmin)
        {
            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;

            try
            {
                parameterJson = JsonConvert.SerializeObject(usersAdmin);

                url = "api/AddUsuarios";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, usersAdmin);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<UsersAdmin>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    return Json(JsonResult);
                }
                return Json(null);
            }
            catch (Exception ex)
            {

            }
            return Json(null);
        }
        public UsersConfigView GetusersConfig()
        {
            List<RolesView> lsrolesViews;
            List<AdminStore> lsadminStores;
            List<UsersAdmin> listaJefes;
            
            try
            {
                UsersView users = new UsersView()
                {
                    AdminUserID = Session["AdminUserID"].ToString(),
                    Franquicia = Session["Franquicia"].ToString()
                    //Franquicia = Session["FRCARDCODE"].ToString()
                };

                lsrolesViews = GetListaRoles();
                lsadminStores = GetListaAdminTiendas(users);
                listaJefes = GetJefesUsuarios();

                UsersConfigView usersConfigView = new UsersConfigView()
                {
                    Accion = "Agregar",
                    AdminRoleID = 0,
                    //Status = "A",
                    Status = "I",
                    lsRoles = lsrolesViews,
                    lsTiendas = lsadminStores,
                    lsJefes = listaJefes
                };

                return usersConfigView;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public List<UsersAdmin> GetJefesUsuarios()
        {
            List<UsersAdmin> listaJefes;
            Utilities.DBMaster oDB = new Utilities.DBMaster();
            try
            {
                
                string connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                string query = "select AdminUserID AS ID , FirstName +' '+LastName AS Nombre from AdminUser \r\n  inner Join AdminRole on AdminUser.AdminRoleID = AdminRole.AdminRoleID\r\n  where AdminUser.Status='A' and AdminRole.Status ='A'";
                var dt = oDB.EjecutaQry_Tabla(query, CommandType.Text, "EnviosEncabezado", connstringWEB);

                

                listaJefes = (from DataRow rows in dt.Rows
                                      select new UsersAdmin
                                      {
                                          AdminUserID = rows["ID"] is DBNull ? Int32.Parse("0") : Int32.Parse(rows["ID"].ToString()),
                                          FirstName = rows["Nombre"] is DBNull ? "" : rows["Nombre"].ToString()
                                      }).ToList();
            }
            catch (Exception e)
            {                
                throw;
            }
            oDB.CierraBD();
            return listaJefes;
        }
        public List<RolesView> GetListaRoles()
        {
            string JsonResult = string.Empty;
            string Json = string.Empty;
            string Jsonparameter = string.Empty;
            string url = string.Empty;

            try
            {
                UsersView users = new UsersView()
                {
                    TypeRole = Session["TypeRole"].ToString(),
                    Franquicia = Session["Franquicia"].ToString(),
                    IDSTORE = "0"
                };

                Json = JsonConvert.SerializeObject(users);

                url = $"api/GetListaRoles?json={Json}";

                HttpResponseMessage response = _UsuariosBL.GetResponseAPIUsuarios(url);
                response.EnsureSuccessStatusCode();
                var ViewResult = response.Content.ReadAsAsync<List<RolesView>>().Result;

                return ViewResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<AdminStore> GetListaAdminTiendas(UsersView users)
        {
            string JsonResult = string.Empty;
            string Json = string.Empty;
            string Jsonparameter = string.Empty;
            string url = string.Empty;

            try
            {
                Json = JsonConvert.SerializeObject(users);

                url = $"api/GetListaAdminTiendas?json={Json}";

                HttpResponseMessage response = _UsuariosBL.GetResponseAPIUsuarios(url);
                response.EnsureSuccessStatusCode();
                var ViewResult = response.Content.ReadAsAsync<List<AdminStore>>().Result;

                return ViewResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public int DeleteStore(UsersView usersView)
        {
            string url;
            try
            {
                url = "api/AddStore";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, usersView);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<int>().Result;

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult Modify(string AdminUserID, string Action)
        {
            UsersAdmin usersAdmin;
            UsersView usersView = new UsersView();
            UsersConfigView usersConfigView;
            List<RolesView> lsrolesViews;
            List<AdminStore> lsAdminStore;
            List<UsersAdmin> listaJefes;
            try
            {
                usersView.AdminUserID = AdminUserID;
                usersAdmin = SelectUserStore(usersView);

                UsersView users = new UsersView()
                {
                    AdminUserID = AdminUserID,
                    Franquicia = Session["Franquicia"].ToString()
                };

                lsAdminStore = GetStoreByUserSelected(users);
                lsrolesViews = GetListaRoles();
                listaJefes = GetJefesUsuarios();

                usersConfigView = new UsersConfigView()
                {
                    Accion = "Modificar",
                    AdminUserID = usersAdmin.AdminUserID,
                    AdminRoleID = Convert.ToInt32(usersAdmin.AdminRoleID),
                    CorreoElectronico = usersAdmin.CorreoElectronico,
                    EmployeeNum = usersAdmin.EmployeeNum,
                    FirstName = usersAdmin.FirstName,
                    LastName = usersAdmin.LastName,
                    NoCelular = usersAdmin.NoCelular,
                    NTUserAccount = usersAdmin.NTUserAccount,
                    NTUserDomain = usersAdmin.NTUserDomain,
                    Status = usersAdmin.Status,
                    idJefeInmediato= usersAdmin.idJefeInmediato,
                    lsRoles = lsrolesViews,
                    lsTiendas = lsAdminStore,
                    lsJefes = listaJefes,

                };

                return View("Add", usersConfigView);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public UsersAdmin SelectUserStore(UsersView usersView)
        {
            string url;
            try
            {
                url = "api/SelectUser";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, usersView);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<UsersAdmin>().Result;

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public List<AdminStore> GetStoreByUserSelected(UsersView users)
        {
            string JsonResult = string.Empty;
            string Json = string.Empty;
            string Jsonparameter = string.Empty;
            string url = string.Empty;

            try
            {
                Json = JsonConvert.SerializeObject(users);

                url = $"api2/GetStoreSelected?json={Json}";

                HttpResponseMessage response = _UsuariosBL.GetResponseAPIUsuarios(url);
                response.EnsureSuccessStatusCode();
                var ViewResult = response.Content.ReadAsAsync<List<AdminStore>>().Result;

                return ViewResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public JsonResult Update(UsersAdmin usersAdmin)
        {

            string url = string.Empty;
            string JsonResult = string.Empty;
            string parameterJson = string.Empty;
            usersAdmin.Franquicia = Session["Franquicia"].ToString();
            string queryLogs = "";
            try
            {
                connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                DBMaster oDB = new DBMaster();
                DataTable dt = new DataTable(), dtv = new DataTable(), dtck = new DataTable();

                string sQueryOri = "select * from AdminUser where NTUserAccount  ='" + usersAdmin.NTUserAccount + "' and status ='A'";
                var dto = oDB.EjecutaQry_Tabla(sQueryOri, CommandType.Text, "Origen", connstringWEB);
                int registros = dto.Rows.Count;

                if (registros >= 2)
                {
                    oDB.CierraBD();
                    return Json("duplicado", JsonRequestBehavior.AllowGet);
                }

                url = "api2/UdapteUser";
                HttpResponseMessage response = _UsuariosBL.ReadAsStringAsyncAPI(url, usersAdmin);
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<UsersAdmin>().Result;

                if (result != null)
                {
                    JsonResult = JsonConvert.SerializeObject(result);
                    queryLogs = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo) 
                                values(" + usersAdmin.AdminUserID + ", " + Session["AdminUserID"].ToString() + ",'Actualización de usuario','Actualizar registro',GetDate(),'Se actualizaron datos del usuario')";
                    LogsGenerales.Logs(queryLogs);
                    oDB.CierraBD();
                    return Json(JsonResult);                    

                }
                oDB.CierraBD();
                return Json(null);
            }
            catch (Exception ex)
            {

            }            
            return Json(null);
        }
        public JsonResult EditStatus( int idUsuario)
        {
            try
            {
                var connstringWEB = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                DBMaster oDB = new DBMaster();
                DataTable dt = new DataTable(), dtv = new DataTable(), dtck = new DataTable();
                string statusUsuario = "";
                string error = "";                
                string queryLogs = "";

                string query = "Select status from AdminUser where AdminUserID = " + idUsuario;
                var dto = oDB.EjecutaQry_Tabla(query, CommandType.Text, "Origen", connstringWEB);
                string UserId = Session["AdminUserID"].ToString();

                foreach (DataRow Drow in dto.Rows)
                {
                    statusUsuario = Drow[0].ToString();
                }

                if(statusUsuario == "A")
                {

                    query = "Update AdminUser set Status='I' where AdminUserID=" + idUsuario;

                    

                    queryLogs = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo) 
                                values(" + idUsuario + ", " + UserId + ",'Cambio de status usuario','Actualizar registro',GetDate(),'Se actualiza el status a I al usuario','Usuarios')";
                }
                else
                {
                    query = "Update AdminUser set Status='A' where AdminUserID=" + idUsuario;
                    queryLogs = @"insert into LogsGenerales (IdOperacion, IdUsuario, TipoOperacion, TipoMovimiento, Fecha, ComentarioDescriptivo, Modulo) 
                                values(" + idUsuario + ", " + UserId + ",'Cambio de status usuario','Actualizar registro',GetDate(),'Se actualiza el status a A al usuario','Usuarios')";
                }

                int resultado = oDB.EjecutaQry(query, CommandType.Text, connstringWEB, error);
                LogsGenerales.Logs(queryLogs);

                if (resultado == 1)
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
            catch (Exception)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }

        }

        public int FormarCorreoAceptacionUsuario( string correo)
        {
            try
            {
                string asunto = "Acetpación de Usuario";

                string cuerpo = "Hola, se te ha enviado una solicitud de aceptación de usuario <br> ingresa a POS, entra al módulo de aceptación de usuarios y atiende las solicitudes que tengas pendientes";
                cuerpo = cuerpo + "<br> Saludos.";

                CorreosController correos = new CorreosController();
                int respuesta = Convert.ToInt32(correos.EnviarCorreo(asunto, cuerpo, correo));
                return respuesta;
            }
            catch (Exception ex)
            {
                return 2;
                throw;
            }            
        }
    }
}