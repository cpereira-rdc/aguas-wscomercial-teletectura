using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Text;
using System.Web;

namespace SINC
{
    public class Ito
    {
        public static LoginResponseIto ITOLogin(string Usuario, string Password, LoginRequest request)
        {
            #region Declaration
            LoginResponseIto response = new LoginResponseIto();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ITOLogin", Tool.SerializeToJSON(request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response = SINC.Login.LoginITO(request);
                response.Status.TokenSoporte = Token;

                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeToJSON(response), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeToJSON(response), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatosResponse<DatosListarObraResultado> ListarObras(string Usuario, string Password, FiltroObraBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosListarObraResultado> response = new DatosResponse<DatosListarObraResultado>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarObras", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(filtros.AccessToken);
                #endregion

                response.Datos = ListarObras(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatoResponse ObraParaRecepcion(string Usuario, string Password, ParaRecepcionObraRequest request)
        {
            #region Declaration
            DatoResponse response = new DatoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ParaRecepcionObra", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(request.AccessToken);
                #endregion

                ObraParaRepeccion(request);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatosResponse<DatosListarInsResultado> ListarIns(string Usuario, string Password, FiltroInsBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosListarInsResultado> response = new DatosResponse<DatosListarInsResultado>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarIns", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse AccessTokenValidationIto = new AccessTokenValidationItoResponse();
                #region AccessToken
                AccessTokenValidationIto = SINC.Login.AccessTokenValidationIto(filtros.AccessToken);
                #endregion

                response.Datos = ListarIns(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatosResponse<DatosListarInsAdjuntoResultado> ListarAdjuntos(string Usuario, string Password, FiltroInsAdjuntoBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosListarInsAdjuntoResultado> response = new DatosResponse<DatosListarInsAdjuntoResultado>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarInsAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = ListarAdjuntos(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatoResponse AprobarIns(string Usuario, string Password, AprobarInsRequest request)
        {
            #region Declaration
            DatoResponse response = new DatoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarIns", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(request.AccessToken);
                #endregion

                AprobarIns(request);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatoResponse ComentarioIns(string Usuario, string Password, ComentarioInsRequest request)
        {
            #region Declaration
            DatoResponse response = new DatoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarIns", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(request.AccessToken);
                #endregion

                ComentarioIns(request);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatoResponse AgregarAdjunto(string Usuario, string Password, AgregarAdjuntoRequest request)
        {
            #region Declaration
            DatoResponse response = new DatoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AgregarInsAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(request.AccessToken);
                #endregion

                AgregarAdjunto(request);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        public static DatoResponse EliminarAdjunto(string Usuario, string Password, EliminarAdjuntoRequest request)
        {
            #region Declaration
            DatoResponse response = new DatoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "EliminarInsAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationItoResponse accessTokenValidationResponse = new AccessTokenValidationItoResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidationIto(request.AccessToken);
                #endregion

                EliminarAdjunto(request);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                response.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return response;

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
                    response.Status = objStatus;
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(response, response.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return response;
            }
        }

        #region Metodos Privados
        private static List<DatosListarObraResultado> ListarObras(FiltroObraBusqueda filtros)
        {
            List<DatosListarObraResultado> Resultado = new List<DatosListarObraResultado>();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[7];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_rut", OracleType.Number);
            miParams[3] = new OracleParameter("p_numero", OracleType.Number);
            miParams[4] = new OracleParameter("p_fecha_inicio", OracleType.VarChar);
            miParams[5] = new OracleParameter("p_fecha_fin", OracleType.VarChar);
            miParams[6] = new OracleParameter("p_direccion", OracleType.VarChar);


            try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = filtros.Rut;
                miParams[3].Value = Util.ObtValorDBNumber(filtros.Numero);
                miParams[4].Value = Util.ObtValorDBString(filtros.Desde);
                miParams[5].Value = Util.ObtValorDBString(filtros.Hasta);
                miParams[6].Value = Util.ObtValorDBString(filtros.Direccion);

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_obr_buscar");
                if (dr.HasRows)
                {

                    while (dr.Read())
                    {
                        DatosListarObraResultado Item = new DatosListarObraResultado();
                        Item.Id = Convert.ToInt32(dr["ID"].ToString());
                        Item.SolicitudId = Convert.ToInt32(dr["OBR_SOL_ID"].ToString());
                        Item.FactibilidadId = Util.ObtValorDBNumber(dr["FAC_ID"].ToString());

                        Item.Nombre = dr["NOMBRE"].ToString();
                        Item.Numero = dr["OBR_NUMERO"].ToString();

                        Item.Localidad = dr["LOCALIDAD"].ToString();
                        Item.Responsable = dr["Responsable"].ToString();
                        Item.FechaDigitacion = dr["FECHA_DIGITACION"].ToString();
                        Item.Estado = dr["Estado"].ToString();
                        Item.EstadoID = Convert.ToInt32(dr["OBR_ESTADO_EOB_ID"].ToString());

                        Item.Proyecto = dr["PROYECTO_NOMBRE"].ToString();
                        Item.Direccion = String.IsNullOrEmpty(dr["CALLE"].ToString()) ? dr["CALLE_NUMERO"].ToString() : dr["CALLE"].ToString() + " " + dr["CALLE_NUMERO"].ToString();
                        Item.ProyectoNumero = dr["PROYECTO_NUMERO"].ToString();
                        Item.FacNumero = dr["FAC_NUMERO"].ToString();
                        Item.Contratista = dr["CONTRATISTA"].ToString();
                        Item.SePuedeRecep = dr["se_puede_recepcionar"].ToString() != "0";

                        Resultado.Add(Item);
                    }
                }
                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }

            }
        }

        private static List<DatosListarInsResultado> ListarIns(FiltroInsBusqueda filtros)
        {
            List<DatosListarInsResultado> Resultado = new List<DatosListarInsResultado>();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_obr_id", OracleType.Number);

            try
            {
                miParams[1].Value = filtros.ObraId;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_ins");
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        DatosListarInsResultado Item = new DatosListarInsResultado();

                        Item.Id = Convert.ToInt32(dr["ID"].ToString());
                        Item.Estado = dr["ESTADO"].ToString();
                        Item.EstadoID = Util.ObtValorDBNumber(dr["ESTADO_ID"].ToString());

                        Item.FAgendada = dr["AGENDADA_FECHA"].ToString();
                        Item.FEstado = dr["ESTADO_FECHA"].ToString();

                        Item.FInspeccion = dr["INSPECCION_FECHA"].ToString();
                        Item.Obs = dr["INSPECCION_OBSERVACION"].ToString();
                        Item.Comentario = dr["INSPECCION_COMENTARIO"].ToString();
                        Item.Resp = dr["RESPONSABLE"].ToString();
                        Item.Soli = dr["SOLICITANTE"].ToString();

                        Resultado.Add(Item);
                    }
                }
                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }

            }
        }

        private static void AprobarIns(AprobarInsRequest request)
        {
            OracleParameter[] miParams = new OracleParameter[7];
            miParams[0] = new OracleParameter("p_ins_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_rut", OracleType.Number);
            miParams[2] = new OracleParameter("p_aprobado", OracleType.Number);
            miParams[3] = new OracleParameter("p_motivo_id", OracleType.Number);
            miParams[4] = new OracleParameter("p_observacion", OracleType.VarChar);
            miParams[5] = new OracleParameter("p_lat", OracleType.VarChar);
            miParams[6] = new OracleParameter("p_lng", OracleType.VarChar);

            try
            {
                miParams[0].Value = request.Id;
                miParams[1].Value = request.Rut;
                miParams[2].Value = request.Aprobado ? 1 : 0;
                miParams[3].Value = request.MotivoId;
                miParams[4].Value = request.Obs;
                miParams[5].Value = Util.ObtValorDBString(request.Lat);
                miParams[6].Value = Util.ObtValorDBString(request.Lng);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_ins_aprobacion");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void ComentarioIns(ComentarioInsRequest request)
        {
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("p_ins_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_rut", OracleType.Number);
            miParams[2] = new OracleParameter("p_comentario", OracleType.VarChar);

            try
            {
                miParams[0].Value = request.Id;
                miParams[1].Value = request.Rut;
                miParams[2].Value = request.Comentario;

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_ins_comentario");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void AgregarAdjunto(AgregarAdjuntoRequest request)
        {
            OracleParameter[] miParams = new OracleParameter[8];
            miParams[0] = new OracleParameter("p_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_ins_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_rut_id", OracleType.Number);
            miParams[3] = new OracleParameter("p_nombre", OracleType.VarChar);
            miParams[4] = new OracleParameter("p_aws_id", OracleType.VarChar);
            miParams[5] = new OracleParameter("p_lat", OracleType.VarChar);
            miParams[6] = new OracleParameter("p_lng", OracleType.VarChar);
            miParams[7] = new OracleParameter("p_tipo_id", OracleType.Number);


            try
            {
                miParams[0].Direction = ParameterDirection.Output;
                miParams[1].Value = request.InsId;
                miParams[2].Value = request.Rut;
                miParams[3].Value = request.Nombre;
                miParams[4].Value = request.AwsId;
                miParams[5].Value = Util.ObtValorDBString(request.Lat);
                miParams[6].Value = Util.ObtValorDBString(request.Lng);
                miParams[7].Value = Util.ObtValorDBNumber(request.TipoId);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_adjunto_agregar");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void ObraParaRepeccion(ParaRecepcionObraRequest request)
        {
            OracleParameter[] miParams = new OracleParameter[2];
            miParams[0] = new OracleParameter("p_obr_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_rut", OracleType.Number);
       

            try
            {
                miParams[0].Value = request.Id;
                miParams[1].Value = request.Rut;
             
                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_obr_para_recepcion");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void EliminarAdjunto(EliminarAdjuntoRequest request)
        {
            OracleParameter[] miParams = new OracleParameter[1];
            miParams[0] = new OracleParameter("p_id", OracleType.Number);

            try
            {
                miParams[0].Value = request.InsId;
                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_adjunto_eliminar");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<DatosListarInsAdjuntoResultado> ListarAdjuntos(FiltroInsAdjuntoBusqueda filtros)
        {
            List<DatosListarInsAdjuntoResultado> Resultado = new List<DatosListarInsAdjuntoResultado>();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_obr_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_nombre", OracleType.VarChar);

            try
            {
                miParams[1].Value = filtros.InsId;
                miParams[2].Value = filtros.Nombre;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.ito_adjunto_buscar");
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        DatosListarInsAdjuntoResultado Item = new DatosListarInsAdjuntoResultado();

                        Item.Id = Convert.ToInt32(dr["ID"].ToString());
                        Item.AwsId = dr["AWS_ID"].ToString();
                        Item.Fecha = dr["FECHA"].ToString();
                        Item.InsId = Convert.ToInt32(dr["INS_ID"].ToString());
                        Item.Resp = dr["RESPONSABLE"].ToString();

                        Resultado.Add(Item);
                    }
                }
                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                }

            }
        }

        #endregion
    }

    public class FiltroObraBusqueda
    {
        public string AccessToken;
        public int EmpresaId;
        public int Rut;
        public string Desde;
        public string Hasta;
        public string Numero;
        public string Direccion;

        public FiltroObraBusqueda()
        {

        }
    }

    public class FiltroInsBusqueda
    {
        public string AccessToken;
        public int ObraId;

        public FiltroInsBusqueda()
        {

        }
    }


    public class FiltroInsAdjuntoBusqueda
    {
        public string AccessToken;
        public int InsId;
        public string Nombre;

        public FiltroInsAdjuntoBusqueda()
        {

        }
    }

    public class AprobarInsRequest
    {
        public string AccessToken;
        public int Id;
        public int Rut;
        public bool Aprobado;
        public int MotivoId;
        public string Obs;
        public string Lat;
        public string Lng;
        public AprobarInsRequest()
        {

        }
    }

    public class ComentarioInsRequest
    {
        public string AccessToken;
        public int Id;
        public int Rut;
        public string Comentario;
        public ComentarioInsRequest()
        {

        }
    }

    public class ParaRecepcionObraRequest
    {
        public string AccessToken;
        public int Id;
        public int Rut;
     
        public ParaRecepcionObraRequest()
        {

        }
    }

    public class DatosListarObraResultado
    {
        public int Id;
        public string Numero;
        public string Nombre;
        public int SolicitudId;
        public int FactibilidadId;
        public string Responsable;
        public string FechaDigitacion;
        public string Estado;
        public int EstadoID;
        public string Proyecto;
        public string ProyectoNumero;
        public string Direccion;
        public string FacNumero;
        public string Localidad;
        public string Contratista;
        public bool SePuedeRecep;

        public DatosListarObraResultado()
        {
        }
    }

    public class DatosListarInsResultado
    {
        public int Id;
        public string Estado;
        public int EstadoID;
        public string FEstado;
        public string FAgendada;
        public string FInspeccion;
        public string Soli;
        public string Resp;
        public string Obs;
        public string Comentario;

        public DatosListarInsResultado()
        {
        }
    }

    public class AgregarAdjuntoRequest
    {
        public string AccessToken;
        public int InsId;
        public int Rut;
        public string AwsId;
        public string Nombre;
        public string Archivo64;
        public string Lat;
        public string Lng;
        public int TipoId;

        public AgregarAdjuntoRequest()
        {
        }
    }

    public class EliminarAdjuntoRequest
    {
        public string AccessToken;
        public int InsId;
        public string AwsId;

        public EliminarAdjuntoRequest()
        {
        }
    }

    public class DatosListarInsAdjuntoResultado
    {
        public int Id;
        public int InsId;
        public string Fecha;
        public string AwsId;
        public string Resp;

        public DatosListarInsAdjuntoResultado()
        {
        }
    }

}