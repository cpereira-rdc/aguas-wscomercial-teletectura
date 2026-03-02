using System;
using System.Data.OracleClient;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;

namespace SINC
{
    /// <summary>
    /// Summary description for ArchivoAdjunto
    /// </summary>
    public class ArchivoAdjunto
    {
        public static IngresoArchivoResponse IngresarV2(string Usuario,
                                                        string Password,
                                                        int ReferenciaId,
                                                        int TipoId,
                                                        string NombreArchivo,
                                                        string Archivo) {

            #region Declaration
            IngresoArchivoResponse ingresoArchivoResponse = new IngresoArchivoResponse();
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Status objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "IngresoArchivoResponse", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                #region Set Parameter

                var r = new IngresoArchivosSolicitudRequest();
                //r.Rut = Rut.ToString();
                //r.IDSolicitud = ReferenciaId;
                r.NombreArchivo = NombreArchivo;
                r.Archivo = Archivo;

                string jsonPar = JsonConvert.SerializeObject(r);

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioSINCArchivos"].ToString();
                var servicio = urlServicio + "/AdjuntoSolicitud";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string ingresoArchivosSolicitudResponse = reader.ReadToEnd();

                var ingresoArchivo = Newtonsoft.Json.JsonConvert.DeserializeObject<IngresoArchivosSolicitudResponse>(ingresoArchivosSolicitudResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (ingresoArchivo.IsOK != 1)
                {
                    throw new System.Exception(ingresoArchivo.Descripcion);
                }
                #endregion
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.Mensaje = ingresoArchivo.Mensaje;
                objStatus.TokenSoporte = Token;
                #endregion


                #region Set objModificarRegistroClienteResult
                ingresoArchivoResponse.Status = objStatus;
                #endregion
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(ingresoArchivoResponse, ingresoArchivoResponse.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return ingresoArchivoResponse;

            }
            catch (Exception ex)
            {
                try
                {
                    #region Set objStatus
                    objStatus = new Status();
                    objStatus.isOK = false;
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex);
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objRegistrarIngenieroProyectistadosResult
                    ingresoArchivoResponse.Status = objStatus;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(ingresoArchivoResponse, ingresoArchivoResponse.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return ingresoArchivoResponse;
            }
        }

        public static IngresoArchivosSolicitud Ingresar(string Usuario,
                                                        string Password,
                                                        int Rut,
                                                        string IDSolicitud,
                                                        string NombreArchivo,
                                                        string Archivo)
        {

            #region Declaration
            OracleConnection myConnection = null;
            IngresoArchivosSolicitud objIngresoArchivosSolicitudResult = new IngresoArchivosSolicitud();
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Status objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "objIngresoArchivosSolicitudResult", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                #region Set Parameter

                var r = new IngresoArchivosSolicitudRequest();
                r.Rut = Rut.ToString();
                r.IDSolicitud = IDSolicitud;
                r.NombreArchivo = NombreArchivo;
                r.Archivo = Archivo;

                string jsonPar = JsonConvert.SerializeObject(r);

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioSINCArchivos"].ToString();
                var servicio = urlServicio + "/AdjuntoSolicitud";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string ingresoArchivosSolicitudResponse = reader.ReadToEnd();

                var ingresoArchivo = Newtonsoft.Json.JsonConvert.DeserializeObject<IngresoArchivosSolicitudResponse>(ingresoArchivosSolicitudResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (ingresoArchivo.IsOK != 1)
                {
                    throw new System.Exception(ingresoArchivo.Descripcion);
                }
                #endregion
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.Mensaje = ingresoArchivo.Mensaje;
                objStatus.TokenSoporte = Token;
                #endregion


                #region Set objModificarRegistroClienteResult
                objIngresoArchivosSolicitudResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoArchivosSolicitudResult, 84), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return objIngresoArchivosSolicitudResult;

            }
            catch (Exception ex)
            {
                try
                {
                    #region Set objStatus
                    objStatus = new Status();
                    objStatus.isOK = false;
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex);
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objRegistrarIngenieroProyectistadosResult
                    objIngresoArchivosSolicitudResult.Status = objStatus;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoArchivosSolicitudResult, 84), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return objIngresoArchivosSolicitudResult;
            }
            finally
            {
                #region Close myConnection
                if (myConnection != null)
                {
                    myConnection.Dispose();
                    myConnection.Close();
                }
                #endregion
            }

        }

        public static ListarParametroResponse ListarParametrizados(string Usuario, string Password, int SolicitudTipoID)
        {
            #region Declaration
            OracleConnection myConnection = null;
            ListarParametroResponse objResponse = new ListarParametroResponse();
            OracleDataReader dr = null;
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Status objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ParametrosSINC20", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion
                #region Open Connection
                myConnection = new OracleConnection(Global.ConnectionString);
                myConnection.Open();
                #endregion
                #region Set OracleCommand
                OracleCommand cmd = myConnection.CreateCommand();
                cmd.CommandText = "METODOS_SINC.LISTAR_PARAMETRO";
                cmd.CommandType = CommandType.StoredProcedure;
                #endregion
                #region Set Parameter
                OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
                p_cur.Direction = ParameterDirection.Output;

                OracleParameter p_solicitud_tipo_id = cmd.Parameters.Add("p_solicitud_tipo_id", OracleType.Number);
                p_solicitud_tipo_id.Direction = ParameterDirection.Input;
                p_solicitud_tipo_id.Value = SolicitudTipoID;

                OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
                p_is_ok.Direction = ParameterDirection.Output;
                OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
                p_mensaje_error.Direction = ParameterDirection.Output;
                #endregion
                #region Ejecuta Reader
                dr = cmd.ExecuteReader();
                #endregion
                #region Check isOK
                if (p_is_ok.Value.ToString() == "0")
                {
                    throw new System.Exception(p_mensaje_error.Value.ToString());
                }
                #endregion
                #region Check tiene Registros
                if (!dr.HasRows)
                {
                    throw (new Exception("No se encontraron registros"));
                }
                #endregion
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                #endregion
                #region Loop
                while (dr.Read())
                {
                    var parametro = new Parametro();
                    parametro.Id = dr["id"].ToString();
                    parametro.Codigo = dr["codigo"].ToString();
                    parametro.Descripcion = dr["descripcion"].ToString();

                    objResponse.Parametros.Add(parametro);
                }
                #endregion
                objResponse.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, typeof(ListarParametroResponse)), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                #region Close Reader
                dr.Close();
                #endregion
                return objResponse;
            }
            catch (Exception ex)
            {
                try
                {
                    #region Set objStatus
                    objStatus = new Status();
                    objStatus.isOK = false;
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex);
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objLeeComunasResult
                    objResponse.Status = objStatus;
                    objResponse.Parametros = null;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, typeof(ListarParametroResponse)), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return objResponse;
            }
            finally
            {
                #region Close myConnection
                if (myConnection != null)
                {
                    myConnection.Dispose();
                    myConnection.Close();
                }
                #endregion
            }
        }

        public static ListarParametroResponse ListarSolicictud(string Usuario, string Password, int SolicitudID)
        {
            #region Declaration
            OracleConnection myConnection = null;
            ListarParametroResponse objResponse = new ListarParametroResponse();
            OracleDataReader dr = null;
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Status objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ParametrosSINC20", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion
                #region Open Connection
                myConnection = new OracleConnection(Global.ConnectionString);
                myConnection.Open();
                #endregion
                #region Set OracleCommand
                OracleCommand cmd = myConnection.CreateCommand();
                cmd.CommandText = "METODOS_SINC.LISTAR_PARAMETRO";
                cmd.CommandType = CommandType.StoredProcedure;
                #endregion
                #region Set Parameter
                OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
                p_cur.Direction = ParameterDirection.Output;

                OracleParameter p_solicitud_id = cmd.Parameters.Add("p_solicitud_id", OracleType.Number);
                p_solicitud_id.Direction = ParameterDirection.Input;
                p_solicitud_id.Value = SolicitudID;

                OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
                p_is_ok.Direction = ParameterDirection.Output;
                OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
                p_mensaje_error.Direction = ParameterDirection.Output;
                #endregion
                #region Ejecuta Reader
                dr = cmd.ExecuteReader();
                #endregion
                #region Check isOK
                if (p_is_ok.Value.ToString() == "0")
                {
                    throw new System.Exception(p_mensaje_error.Value.ToString());
                }
                #endregion
                #region Check tiene Registros
                if (!dr.HasRows)
                {
                    throw (new Exception("No se encontraron registros"));
                }
                #endregion
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                #endregion
                #region Loop
                while (dr.Read())
                {
                    var parametro = new Parametro();
                    parametro.Id = dr["id"].ToString();
                    parametro.Codigo = dr["codigo"].ToString();
                    parametro.Descripcion = dr["descripcion"].ToString();

                    objResponse.Parametros.Add(parametro);
                }
                #endregion
                objResponse.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, typeof(ListarParametroResponse)), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                #region Close Reader
                dr.Close();
                #endregion
                return objResponse;
            }
            catch (Exception ex)
            {
                try
                {
                    #region Set objStatus
                    objStatus = new Status();
                    objStatus.isOK = false;
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex);
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objLeeComunasResult
                    objResponse.Status = objStatus;
                    objResponse.Parametros = null;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, typeof(ListarParametroResponse)), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return objResponse;
            }
            finally
            {
                #region Close myConnection
                if (myConnection != null)
                {
                    myConnection.Dispose();
                    myConnection.Close();
                }
                #endregion
            }
        }
    }

    public class IngresoArchivoResponse
    {
        public Status Status;
    }
}