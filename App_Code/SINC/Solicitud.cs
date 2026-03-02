using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Web;

namespace SINC
{
    public class Solicitud
    {

        public Solicitud()
        {

        }

        public static LoginResponse SolicitudLogin(string Usuario, string Password, LoginRequest request)
        {
            #region Declaration
            LoginResponse response = new LoginResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudLogin", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response = SINC.Login.LoginSolicitud(request);
                response.Status.TokenSoporte = Token;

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
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex); ;
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatosResponse<string> InspeccionFechas(string Usuario, string Password, bool desdeHoy)
        {
            #region Declaration
            DatosResponse<string> response = new DatosResponse<string>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "InspeccionFechas", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = InspeccionFechas(desdeHoy);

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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<DatosSolicitud> DatosSolicitud(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatoResponse<DatosSolicitud> response = new DatoResponse<DatosSolicitud>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ObtenerSolicictud", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = ObtenerSolicitud(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";
                #endregion
                if (response.Dato.Id == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro solicitud";
                    response.Dato = null;
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatosResponse<ArchivoPlano> SolicitudPlanos(string Usuario, string Password, FiltroBusqueda filtro)
        {
            #region Declaration
            DatosResponse<ArchivoPlano> response = new DatosResponse<ArchivoPlano>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudPlanos", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = SolicitudPlanos(filtro);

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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatosPaginaResponse<DatosSolicitudResultado> Buscar(string Usuario, string Password, FiltroSolicitudBusqueda filtros)
        {
            #region Declaration
            DatosPaginaResponse<DatosSolicitudResultado> response = new DatosPaginaResponse<DatosSolicitudResultado>();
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
                #region AccessToken
                SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(filtros.Rut.ToString(), filtros.AccessToken);
                #endregion

                if (filtros.Rut == 0)
                {
                    throw (new Exception("Rut es requerido"));
                }

                if (filtros.PaginaTamano == 0)
                {
                    throw (new Exception("El tamaño  de la pagina es requerido"));
                }
                else if (filtros.PaginaTamano > 100)
                {
                    throw (new Exception("El tamaño  maximo de la pagina es 100"));
                }

                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarSolicitudes", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion
                int cantidadPaginas = 0;
                response.Datos = Buscar(filtros, out cantidadPaginas);
                response.CantidadPaginas = cantidadPaginas;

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

        public static DatosResponse<DatosTipo> ListarTipoProyecto(string Usuario, string Password)
        {
            #region Declaration
            DatosResponse<DatosTipo> response = new DatosResponse<DatosTipo>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarTipoProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = ListarTipoProyecto();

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

        public static DatosResponse<DatosTipo> ListarSolicitanteLocalidades(string Usuario, string Password, int Rut, int EmpresaId)
        {
            #region Declaration
            DatosResponse<DatosTipo> response = new DatosResponse<DatosTipo>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarSolicitanteLocalidades", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = ListarSolicitanteLocalidades(Rut, EmpresaId);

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

        public static DatoResponse<DatosResultadoFactibilidad> BuscarFactibilidad(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatoResponse<DatosResultadoFactibilidad> response = new DatoResponse<DatosResultadoFactibilidad>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BuscarFactibilidad", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = BuscarFactibilidad(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                if (response.Dato.Id == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro factibilidad.";
                    response.Dato = null;
                }
                else
                {
                    if (!String.IsNullOrEmpty(response.Dato.FVencimiento) && Convert.ToDateTime(response.Dato.FVencimiento).Date < DateTime.Now.Date)
                    {
                        objStatus.isOK = false;
                        objStatus.Mensaje = "La factibilidad se encuentra expirada.";
                        response.Dato = null;
                    }
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitanteDatos> BuscarSolicitante(string Usuario, string Password, FiltrosSolicitanteBusqueda filtros)
        {
            #region Declaration
            DatoResponse<SolicitanteDatos> response = new DatoResponse<SolicitanteDatos>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BuscarSolicitante", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = BuscarSolicitante(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                if (response.Dato.Rut == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro solicitante";
                    response.Dato = null;
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> IngresoRevisionProyecto(string Usuario, string Password, SolicitudIngresoRevisionProyectoRequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoRevisionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionRevisionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = IngresoRevisionProyecto(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> RevisionProyecto(string Usuario, string Password, SolicitudRevisionProyectoRequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoRevisionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionRevisionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = RevisionProyecto(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> ReconsideracionProyecto(string Usuario, string Password, SolicitudReconsideracionProyectoRequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoReconsideracionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionReconsideracionProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = ReconsideracionProyecto(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> Factibilidad(string Usuario, string Password, SolicitudFactibilidadRequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoFactibilidad", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionFactibilidad", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = Factibilidad(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> AsignacionITO(string Usuario, string Password, SolicitudAsignacionITORequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoAsignacionITO", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionAsignacionITO", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = AsignacionITO(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudResponse> RecepcionObra(string Usuario, string Password, SolicitudRecepcionObraRequest request, bool esEdicion)
        {
            #region Declaration
            DatoResponse<SolicitudResponse> response = new DatoResponse<SolicitudResponse>();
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
                if (false == esEdicion)
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudIngresoRecepcionObra", Tool.GetParametros(HttpContext.Current.Request), 0);
                }
                else
                {
                    LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudModificacionRecepcionObra", Tool.GetParametros(HttpContext.Current.Request), 0);

                }
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = RecepcionObra(request, esEdicion);
                response.Dato.AccessToken = Login.GenerarAccessToken(response.Dato.Numero.ToString(), response.Dato.Id.ToString(), 0);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static ListarSolicitudAdjuntoConfigResponse ListarSolicitudAdjuntosConfig(string Usuario, string Password, int EmpresaId, int TipoId, int SolId)
        {
            #region Declaration
            ListarSolicitudAdjuntoConfigResponse response = new ListarSolicitudAdjuntoConfigResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarSolicitudAdjuntosConfig", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Adjuntos = ObtenerAdjuntosConfigCheckList(EmpresaId, TipoId, SolId);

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

        public static ListarSolicitudAdjuntosResponse ListarSolicitudAdjuntos(string Usuario, string Password, int EmpresaId, int SolId)
        {
            #region Declaration
            ListarSolicitudAdjuntosResponse response = new ListarSolicitudAdjuntosResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarSolicitudAdjuntosConfig", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Adjuntos = ObtenerAdjuntos(EmpresaId, SolId);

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

        public static ListarMotivoAdjuntoConfigResponse ListarMotivoAdjuntosConfig(string Usuario, string Password, int EmpresaId, int TipoId, int SolId)
        {
            #region Declaration
            ListarMotivoAdjuntoConfigResponse response = new ListarMotivoAdjuntoConfigResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarSolicitudAdjuntosConfig", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Adjuntos = ObtenerMotivoAdjuntosConfig(EmpresaId, TipoId, SolId);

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

        public static DatosResponse<DatosResultadoRevision> BuscarRevision(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosResultadoRevision> response = new DatosResponse<DatosResultadoRevision>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BuscarRevision", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = BuscarRevision(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                if (response.Datos.Count == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro revisión";
                    response.Datos = null;
                }
                else
                {
                    if (response.Datos.Any(d => d.ProyectoEstadoID == "2"))
                    {
                        objStatus.isOK = false;
                        objStatus.Mensaje = "La revisión esta asociada a un proyecto aprobado";
                        response.Datos = null;
                    }
                    else if (response.Datos.Any(d => d.ProyectoEstadoID == "4"))
                    {
                        objStatus.isOK = false;
                        objStatus.Mensaje = "La revisión esta asociada a un proyecto rechazado";
                        response.Datos = null;
                    }
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<DatosResultadoProyecto> BuscarProyecto(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatoResponse<DatosResultadoProyecto> response = new DatoResponse<DatosResultadoProyecto>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BuscarProyecto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = BuscarProyecto(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";
                #endregion
                if (response.Dato.Id == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro proyecto";
                    response.Dato = null;
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<DatosResultadoObra> BuscarObra(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatoResponse<DatosResultadoObra> response = new DatoResponse<DatosResultadoObra>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BuscarObra", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = BuscarObra(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";
                #endregion

                if (response.Dato.Id == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontro obra.";
                    response.Dato = null;
                }
                else if (response.Dato.EstadoID != "3")
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "La obra debe estar en estado para recepción";
                    response.Dato = null;
                }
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatosResponse<DatosProyectistaRevision> ProyectistaRevisiones(string Usuario, string Password, FiltroBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosProyectistaRevision> response = new DatosResponse<DatosProyectistaRevision>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ProyectistaRevisiones", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = ProyectistaRevisiones(filtros);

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

        public static DatoResponse<InspeccionObraResponse> InspeccionObraRegistro(string Usuario, string Password, InspeccionObraRegistroRequest request)
        {
            #region Declaration
            DatoResponse<InspeccionObraResponse> response = new DatoResponse<InspeccionObraResponse>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "InspeccionObraRegistro", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
                #endregion
                response.Dato = InspeccionObraRegistro(request, accessTokenValidationResponse.rut);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<InspeccionObraResponse> InspeccionObraReagendar(string Usuario, string Password, InspeccionObraReagendarRequest request)
        {
            #region Declaration
            DatoResponse<InspeccionObraResponse> response = new DatoResponse<InspeccionObraResponse>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "InspeccionObraReagendar", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
                #endregion
                response.Dato = InspeccionObraReagendar(request, accessTokenValidationResponse.rut);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<InspeccionObraResponse> InspeccionObraModificar(string Usuario, string Password, InspeccionObraModificarRequest request)
        {
            #region Declaration
            DatoResponse<InspeccionObraResponse> response = new DatoResponse<InspeccionObraResponse>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "InspeccionObraModificar", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
                #region AccessToken
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
                #endregion
                response.Dato = InspeccionObraModificar(request, accessTokenValidationResponse.rut);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse<SolicitudCorteRegistroResponse> SolicitudCorteRegistro(string Usuario, string Password, SolicitudCorteRegistroRequest request)
        {
            #region Declaration
            DatoResponse<SolicitudCorteRegistroResponse> response = new DatoResponse<SolicitudCorteRegistroResponse>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudCorteRegistro", Tool.SerializeObject(request, request.GetType()), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Dato = CorteRegistro(request);
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";

                #endregion
                #region Set objModificarRegistroClienteResult
                response.Status = objStatus;
                #endregion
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
                    #region Set objRegistrarIngenieroProyectistadosResult
                    response.Status = objStatus;
                    #endregion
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

        public static DatoResponse SolicitudCorteAgregarAdjunto(string Usuario, string Password, SolicitudCorteDatosAdjunto request)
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "SolicitudCorteAgregarAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();

                SolicitudCorteAgregarAdjunto(request);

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

        private static List<string> InspeccionFechas(bool desdeHoy)
        {
            List<string> DiasFeriados = new List<string>();
            OracleParameter[] miParams = new OracleParameter[17];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("P_ANNO", OracleType.Number);

            miParams[1].Value = DateTime.Now.Year;

            DataTable tbl = UtilityDB.Execute_Table(UtilityDB.MiConexion, miParams, "METODOS_SINC.DIAS_FERIADOS");

            foreach (DataRow fila in tbl.Rows)
            {
                DiasFeriados.Add(fila["FECHA"].ToString());
            }

            List<string> fechas = new List<string>();
            DateTime fechaInicio = DateTime.Now;
            DateTime fechaMax = DateTime.Now;
            int DiasHabilesDesde = desdeHoy ? 0 : 2; // dias a deplazar
            int index = 1;

            fechaMax = fechaMax.AddMonths(2);
            fechaMax = fechaMax.AddDays(2);

            while (fechaInicio.Date <= fechaMax.Date)
            {
                string fecha = fechaInicio.ToString("dd/MM/yyyy");
                if (!EsFinDeSemana(fechaInicio) && !DiasFeriados.Contains(fecha))
                {
                    if (index > DiasHabilesDesde)
                    {
                        fechas.Add(fecha);
                    }
                    index++;
                }
                fechaInicio = fechaInicio.AddDays(1);
            }
			Console.WriteLine(fechas);
            return fechas;
        }

        private static bool EsFinDeSemana(DateTime fecha)
        {
            DayOfWeek dia = fecha.DayOfWeek;
            // Comprobar si es sábado o domingo
            return (dia == DayOfWeek.Saturday || dia == DayOfWeek.Sunday);
        }

        private static List<DatosSolicitudResultado> Buscar(FiltroSolicitudBusqueda filtros, out int numPaginas)
        {
            #region Declaration
            List<DatosSolicitudResultado> Resultado = new List<DatosSolicitudResultado>();
            OracleDataReader dr = null;
            numPaginas = 0;
            #endregion

            OracleParameter[] miParams = new OracleParameter[17];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("P_EMPRESA", OracleType.Number);
            miParams[2] = new OracleParameter("P_N_SOLICITUD", OracleType.VarChar);
            miParams[3] = new OracleParameter("P_TIPO_SOLICITUD", OracleType.Number);
            miParams[4] = new OracleParameter("P_ESTADO", OracleType.Number);
            miParams[5] = new OracleParameter("P_FECHA_INICIO", OracleType.VarChar);
            miParams[6] = new OracleParameter("P_FECHA_FIN", OracleType.VarChar);
            miParams[7] = new OracleParameter("P_LOCALIDAD_ID", OracleType.Number);
            miParams[8] = new OracleParameter("P_DIRECCION", OracleType.VarChar);
            miParams[9] = new OracleParameter("P_RUT", OracleType.VarChar);
            miParams[10] = new OracleParameter("p_numero_pagina", OracleType.Number);
            miParams[11] = new OracleParameter("p_tamano_pagina", OracleType.Number);
            miParams[12] = new OracleParameter("p_is_ok", OracleType.Number);
            miParams[13] = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);

            try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = Util.ObtValorDBString(filtros.Numero);
                miParams[3].Value = Util.ObtValorDBNumber(filtros.TipoId);
                miParams[4].Value = Util.ObtValorDBNumber(filtros.EstadoId);
                miParams[5].Value = Util.ObtValorDBString(filtros.FechaIngresoDesde);
                miParams[6].Value = Util.ObtValorDBString(filtros.FechaIngresoHasta);
                miParams[7].Value = Util.ObtValorDBNumber(filtros.LocalidadId);
                miParams[8].Value = Util.ObtValorDBString(filtros.Direccion);
                miParams[9].Value = filtros.Rut;
                miParams[10].Value = filtros.PaginaNumero;
                miParams[11].Value = filtros.PaginaTamano;

                miParams[12].Direction = ParameterDirection.Output;
                miParams[13].Direction = ParameterDirection.Output;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.SOLICITUDES_PAGINA");

                #region Check isOK
                if (miParams[12].Value.ToString() == "0")
                {
                    throw new System.Exception(miParams[13].Value.ToString());
                }
                #endregion

                if (!dr.HasRows)
                {
                    throw (new Exception("No se encontraron registros"));
                }
                while (dr.Read())
                {
                    DatosSolicitudResultado Item = new DatosSolicitudResultado();
                    Item.Id = Convert.ToInt32(dr["id"].ToString());
                    Item.Num = dr["n_solicitud"].ToString();
                    Item.Tipo = dr["tipo_solicitud"].ToString();
                    Item.TipoId = Convert.ToInt32(dr["tipo_solicitud_id"].ToString());
                    Item.Estado = dr["estado"].ToString();
                    Item.Localidad = dr["localidad"].ToString();
                    Item.CalleNum = dr["calle_numero"].ToString();
                    Item.Calle = dr["calle"].ToString();
                    Item.FRecepcion = dr["fecha_recepcion"].ToString();
                    Item.FPlazo = dr["fecha_plazo"].ToString();
                    Item.InspId = String.IsNullOrEmpty(dr["insp_id"].ToString()) ? 0 : Convert.ToInt32(dr["insp_id"].ToString());
                    Item.SolCorteId = String.IsNullOrEmpty(dr["sol_corte_id"].ToString()) ? 0 : Convert.ToInt32(dr["sol_corte_id"].ToString());
                    Item.ObraId = String.IsNullOrEmpty(dr["obra_id"].ToString()) ? 0 : Convert.ToInt32(dr["obra_id"].ToString());
                    Item.ObraEstadoId = String.IsNullOrEmpty(dr["obra_estado_id"].ToString()) ? 0 : Convert.ToInt32(dr["obra_estado_id"].ToString());
                    Item.PuedeIngIns = dr["num_ins_ingresada"].ToString() == "0";
                    Item.PuedeIngSolCorte = (Item.ObraEstadoId == 2 || Item.ObraEstadoId == 3) && dr["num_solcorte_digitada"].ToString() == "0" && dr["num_ins_confirmada"].ToString() != "0";
                    Item.EntidadEstadoId = Convert.ToInt32(dr["entidad_estado_id"].ToString());
                    Item.EntidadEstado = dr["entidad_estado"].ToString();
                    Item.TienePlanos = Convert.ToInt32(dr["num_planos"].ToString()) > 0;
                    Item.ResultadoId = Convert.ToInt32(dr["resultado_id"].ToString());
                    Item.PuedeReingresar = Convert.ToInt32(dr["puede_reingresar"].ToString()) > 0;

                    #region Adjuntos
                    Item.TieneAdj = false;
                    if (!String.IsNullOrEmpty(dr["sol_cierre_archivo1_id"].ToString()) || !String.IsNullOrEmpty(dr["sol_cierre_archivo2_id"].ToString()))
                    {
                        Item.Adjuntos = new List<SolitudAdjuntoResultado>();
                        Item.TieneAdj = true;
                        if (!String.IsNullOrEmpty(dr["sol_cierre_archivo1_id"].ToString()))
                        {
                            Item.Adjuntos.Add(new SolitudAdjuntoResultado() { Etiqueta = "Documento de Cierre 1", Id = dr["sol_cierre_archivo1_id"].ToString(), Nombre = dr["sol_cierre_archivo1"].ToString(), TipoId = 1 });
                        }
                        if (!String.IsNullOrEmpty(dr["sol_cierre_archivo2_id"].ToString()))
                        {
                            Item.Adjuntos.Add(new SolitudAdjuntoResultado() { Etiqueta = "Documento de Cierre 2", Id = dr["sol_cierre_archivo2_id"].ToString(), Nombre = dr["sol_cierre_archivo2"].ToString(), TipoId = 1 });
                        }
                        if (Item.Adjuntos.Count == 1)
                        {
                            Item.Adjuntos[0].Etiqueta = "Documento de Cierre";
                        }
                    }
                    else
                    {
                        List<string> segmentos = dr["DESCARGA"].ToString().Split('\\').ToList();
                        String archivo = segmentos[segmentos.Count - 1];
                        segmentos.RemoveAt(segmentos.Count - 1);
                        String pathRelativo = String.Join("\\", segmentos);
                        if (Directory.Exists(ConfigurationManager.AppSettings["pahtArchivosSINCValidacion"] + pathRelativo))
                        {
                            var files = Directory.GetFiles(ConfigurationManager.AppSettings["pahtArchivosSINCValidacion"] + pathRelativo, archivo + ".*");
                            if (files != null && files.Length > 0)
                            {
                                FileInfo fi = new FileInfo(files[0]);
                                Item.Adjuntos = new List<SolitudAdjuntoResultado>();
                                Item.TieneAdj = true;
                                Item.Adjuntos.Add(new SolitudAdjuntoResultado() { Etiqueta = "Documento de Cierre", Url = ConfigurationManager.AppSettings["pahtArchivosSINC"] + fi.Name, TipoId = 1 });
                            }
                        }
                    }
                    if (Item.TienePlanos)
                    {
                        Item.TieneAdj = true;
                        if (Item.Adjuntos == null)
                        {
                            Item.Adjuntos = new List<SolitudAdjuntoResultado>();
                        }
                        Item.Adjuntos.Add(new SolitudAdjuntoResultado() { Etiqueta = "Planos", Nombre = "Planos.zip", TipoId = 2 });
                    }
                    #endregion

                    numPaginas = Convert.ToInt32(dr["total_paginas"].ToString());

                    Resultado.Add(Item);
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
                    dr.Close();
            }
        }

        private static DatosResultadoFactibilidad BuscarFactibilidad(FiltroBusqueda filtros)
        {
            DatosResultadoFactibilidad Resultado = new DatosResultadoFactibilidad();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_numero", OracleType.VarChar);
            miParams[3] = new OracleParameter("p_id", OracleType.Number);


            try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = Util.ObtValorDBString(filtros.Numero);
                miParams[3].Value = filtros.Id;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.fac_buscar");
                if (miDrd.Read())
                {
                    DatosResultadoFactibilidad Item = new DatosResultadoFactibilidad();
                    Item.Id = Convert.ToInt32(miDrd["ID"].ToString());
                    Item.EmpresaId = Convert.ToInt32(miDrd["EMPRESA_ID"].ToString());
                    Item.SolicitudId = Convert.ToInt32(miDrd["SOL_ID"].ToString());
                    Item.Numero = miDrd["FACT_NUMERO"].ToString();
                    Item.CalleNumero = miDrd["CALLE_NUMERO"].ToString();
                    Item.Calle = miDrd["CALLE"].ToString();
                    Item.Localidad = miDrd["LOCALIDAD"].ToString();
                    Item.Materia = miDrd["MATERIA"].ToString();
                    Item.Tipo = miDrd["TIPO"].ToString();
                    Item.NumeroVivienda = miDrd["CANTIDAD_VIVIENDA"].ToString();
                    Item.FVencimiento = miDrd["FAC_APROB_FECHA_VENCIMIENTO"].ToString();

                    Resultado = Item;
                }

                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static List<DatosTipo> ListarTipoProyecto()
        {
            List<DatosTipo> Resultado = new List<DatosTipo>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[1];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);

            try
            {
                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.pro_listar_tipo");
                while (miDrd.Read())
                {
                    DatosTipo Item = new DatosTipo();
                    Item.Id = Convert.ToInt32(miDrd["ID"]);
                    Item.Descripcion = miDrd["DESCRIPCION"].ToString();

                    Resultado.Add(Item);
                }

                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static List<DatosTipo> ListarSolicitanteLocalidades(int rut, int empresaId)
        {
            List<DatosTipo> Resultado = new List<DatosTipo>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_rut", OracleType.Number);
            miParams[2] = new OracleParameter("p_empresa_id", OracleType.Number);

            try
            {
                miParams[1].Value = rut;
                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.solicitante_listar_loc");
                while (miDrd.Read())
                {
                    DatosTipo Item = new DatosTipo();
                    Item.Id = Convert.ToInt32(miDrd["ID"]);
                    Item.Descripcion = miDrd["DESCRIPCION"].ToString();

                    Resultado.Add(Item);
                }

                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static SolicitanteDatos BuscarSolicitante(FiltrosSolicitanteBusqueda filtros)
        {
            SolicitanteDatos Resultado = new SolicitanteDatos();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_rut", OracleType.Number);

            try
            {
                miParams[1].Value = filtros.Id;
                miParams[2].Value = filtros.Rut;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.solicitante_buscar");
                if (miDrd.Read())
                {
                    SolicitanteDatos Item = new SolicitanteDatos();
                    Item.EsEmpresa = miDrd["ES_EMPRESA"].ToString() == "1";
                    Item.Rut = Convert.ToInt32(miDrd["RUT"].ToString());
                    Item.Dv = miDrd["DV"].ToString();
                    Item.Nombre = miDrd["NOMBRE"].ToString();
                    Item.Giro = miDrd["GIRO"].ToString();
                    Item.ApellidoPat = miDrd["PATERNO"].ToString();
                    Item.ApellidoMat = miDrd["MATERNO"].ToString();
                    Item.Email = miDrd["EMAIL"].ToString();
                    Item.Calle = miDrd["CALLE"].ToString();
                    Item.NroMunicipal = miDrd["NUMERO"].ToString();
                    Item.Comuna = miDrd["COMUNA"].ToString();
                    Item.Ciudad = miDrd["CIUDAD"].ToString();
                    Item.ComunaId = Util.ObtValorDBNumber(miDrd["COMUNA_ID"].ToString());
                    Item.CiudadId = Util.ObtValorDBNumber(miDrd["CIUDAD_ID"].ToString());
                    Item.Celular = miDrd["CELULAR"].ToString();
                    Item.Telefono = miDrd["TELEFONO"].ToString();

                    Item.ContactoRut = String.IsNullOrEmpty(miDrd["CONTACTO_RUT"].ToString()) ? 0 : Convert.ToInt32(miDrd["CONTACTO_RUT"].ToString());
                    Item.ContactoDv = miDrd["CONTACTO_DV"].ToString();
                    Item.ContactoNombre = miDrd["CONTACTO_NOMBRE"].ToString();
                    Item.ContactoApellidoPat = miDrd["CONTACTO_PATERNO"].ToString();
                    Item.ContactoApellidoMat = miDrd["CONTACTO_MATERNO"].ToString();
                    Item.ContactoCelular = miDrd["CONTACTO_CELULAR"].ToString();
                    Item.ContactoTelefono = miDrd["CONTACTO_TELEFONO"].ToString();
                    Item.ContactoEmail = miDrd["CONTACTO_EMAIL"].ToString();

                    Resultado = Item;
                }

                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static SolicitudResponse IngresoRevisionProyecto(SolicitudIngresoRevisionProyectoRequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);
            OracleParameter FacIdParam = new OracleParameter("P_FAC_ID", OracleType.Number);
            OracleParameter PryIdParam = new OracleParameter("P_PRY_ID", OracleType.Number);
            OracleParameter ComentarioParam = new OracleParameter("P_COMENTARIO", OracleType.VarChar);
            OracleParameter ProyectoParam = new OracleParameter("P_PROYECTO", OracleType.VarChar);
            OracleParameter ProyectoTipoIdParam = new OracleParameter("P_PROYECTO_TIPO_ID", OracleType.Number);
            OracleParameter EsEmpresaParam = new OracleParameter("P_ES_EMPRESA", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("P_RUT", OracleType.Number);
            OracleParameter DvParam = new OracleParameter("P_DV", OracleType.VarChar);
            OracleParameter NombreParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
            OracleParameter PaternoParam = new OracleParameter("P_PATERNO", OracleType.VarChar);
            OracleParameter MaternoParam = new OracleParameter("P_MATERNO", OracleType.VarChar);
            OracleParameter GiroParam = new OracleParameter("P_GIRO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_EMAIL", OracleType.VarChar);
            OracleParameter TelefonoParam = new OracleParameter("P_TELEFONO", OracleType.VarChar);
            OracleParameter CelularParam = new OracleParameter("P_CELULAR", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ComunaIdParam = new OracleParameter("P_COMUNA_ID", OracleType.Number);
            OracleParameter CuidadIdParam = new OracleParameter("P_CIUDAD_ID", OracleType.Number);
            OracleParameter ContactoRutParam = new OracleParameter("P_CONTACTO_RUT", OracleType.Number);
            OracleParameter ContactoDvParam = new OracleParameter("P_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ContactoNombreParam = new OracleParameter("P_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ContactoPaternoParam = new OracleParameter("P_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ContactoMaternoParam = new OracleParameter("P_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ContactoEmailParam = new OracleParameter("P_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ContactoCelularParam = new OracleParameter("P_CONTACTO_CELULAR", OracleType.VarChar);
            OracleParameter ContactoTelefonoParam = new OracleParameter("P_CONTACTO_TELEFONO", OracleType.VarChar);
            OracleParameter PadreIdParam = new OracleParameter("P_PADRE_ID", OracleType.Number);

            try
            {
                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;
                IdParam.Direction = ParameterDirection.InputOutput;
                SolNumeroParam.Direction = ParameterDirection.Output;

                EsEdicionParam.Value = esEdicion ? 1 : 0;
                if (esEdicion)
                {
                    IdParam.Value = datos.Id;
                }

                EmpresaIdParam.Value = datos.EmpresaId;
                FacIdParam.Value = datos.FactibilidadId;
                PryIdParam.Value = datos.ProyectistaId;
                ComentarioParam.Value = datos.Comentario;
                ProyectoParam.Value = datos.ProyectoNombre;
                ProyectoTipoIdParam.Value = datos.ProyectoTipoId;
                EsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
                RutParam.Value = datos.Solicitante.Rut;
                DvParam.Value = datos.Solicitante.Dv;
                NombreParam.Value = datos.Solicitante.Nombre;
                PaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
                MaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
                GiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
                EmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
                TelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
                CelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
                CalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
                CalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
                ComunaIdParam.Value = datos.Solicitante.ComunaId;
                CuidadIdParam.Value = datos.Solicitante.CiudadId;
                ContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
                ContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
                ContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
                ContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
                ContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
                ContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
                ContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);
                ContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoTelefono);
                PadreIdParam.Value = Util.ObtValorDBNumber(datos.PadreId);

                oraParameters.Add(EsEdicionParam);
                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(SolNumeroParam);
                oraParameters.Add(EmpresaIdParam);
                oraParameters.Add(FacIdParam);
                oraParameters.Add(PryIdParam);
                oraParameters.Add(ComentarioParam);
                oraParameters.Add(ProyectoParam);
                oraParameters.Add(ProyectoTipoIdParam);
                oraParameters.Add(EsEmpresaParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(DvParam);
                oraParameters.Add(NombreParam);
                oraParameters.Add(PaternoParam);
                oraParameters.Add(MaternoParam);
                oraParameters.Add(GiroParam);
                oraParameters.Add(EmailParam);
                oraParameters.Add(TelefonoParam);
                oraParameters.Add(CelularParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(CalleNumeroParam);
                oraParameters.Add(ComunaIdParam);
                oraParameters.Add(CuidadIdParam);
                oraParameters.Add(ContactoRutParam);
                oraParameters.Add(ContactoDvParam);
                oraParameters.Add(ContactoNombreParam);
                oraParameters.Add(ContactoPaternoParam);
                oraParameters.Add(ContactoMaternoParam);
                oraParameters.Add(ContactoEmailParam);
                oraParameters.Add(ContactoCelularParam);
                oraParameters.Add(ContactoTelefonoParam);
                oraParameters.Add(PadreIdParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_ing_rev_pro");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                    response.Numero = SolNumeroParam.Value.ToString();
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static SolicitudResponse RevisionProyecto(SolicitudRevisionProyectoRequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);
            OracleParameter ProdIdParam = new OracleParameter("P_PRO_ID", OracleType.Number);
            OracleParameter FacIdParam = new OracleParameter("P_FAC_ID", OracleType.Number);
            OracleParameter PryIdParam = new OracleParameter("P_PRY_ID", OracleType.Number);
            OracleParameter RevIdParam = new OracleParameter("P_REV_ID", OracleType.Number);
            OracleParameter ComentarioParam = new OracleParameter("P_COMENTARIO", OracleType.VarChar);
            OracleParameter ProyectoParam = new OracleParameter("P_PROYECTO", OracleType.VarChar);
            OracleParameter ProyectoTipoIdParam = new OracleParameter("P_PROYECTO_TIPO_ID", OracleType.Number);
            OracleParameter EsEmpresaParam = new OracleParameter("P_ES_EMPRESA", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("P_RUT", OracleType.Number);
            OracleParameter DvParam = new OracleParameter("P_DV", OracleType.VarChar);
            OracleParameter NombreParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
            OracleParameter PaternoParam = new OracleParameter("P_PATERNO", OracleType.VarChar);
            OracleParameter MaternoParam = new OracleParameter("P_MATERNO", OracleType.VarChar);
            OracleParameter GiroParam = new OracleParameter("P_GIRO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_EMAIL", OracleType.VarChar);
            OracleParameter TelefonoParam = new OracleParameter("P_TELEFONO", OracleType.VarChar);
            OracleParameter CelularParam = new OracleParameter("P_CELULAR", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ComunaIdParam = new OracleParameter("P_COMUNA_ID", OracleType.Number);
            OracleParameter CuidadIdParam = new OracleParameter("P_CIUDAD_ID", OracleType.Number);
            OracleParameter ContactoRutParam = new OracleParameter("P_CONTACTO_RUT", OracleType.Number);
            OracleParameter ContactoDvParam = new OracleParameter("P_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ContactoNombreParam = new OracleParameter("P_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ContactoPaternoParam = new OracleParameter("P_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ContactoMaternoParam = new OracleParameter("P_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ContactoEmailParam = new OracleParameter("P_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ContactoCelularParam = new OracleParameter("P_CONTACTO_CELULAR", OracleType.VarChar);
            OracleParameter ContactoTelefonoParam = new OracleParameter("P_CONTACTO_TELEFONO", OracleType.VarChar);
            OracleParameter PadreIdParam = new OracleParameter("P_PADRE_ID", OracleType.Number);


            IsOkParam.Direction = ParameterDirection.Output;
            MensajeErrorParam.Direction = ParameterDirection.Output;
            IdParam.Direction = ParameterDirection.InputOutput;
            SolNumeroParam.Direction = ParameterDirection.Output;

            EsEdicionParam.Value = esEdicion ? 1 : 0;
            if (esEdicion)
            {
                IdParam.Value = datos.Id;
            }

            EmpresaIdParam.Value = datos.EmpresaId;
            ProdIdParam.Value = datos.ProyectoId;
            FacIdParam.Value = datos.FactibilidadId;
            PryIdParam.Value = datos.ProyectistaId;
            RevIdParam.Value = datos.RevisionId;
            ComentarioParam.Value = datos.Comentario;
            ProyectoParam.Value = datos.ProyectoNombre;
            ProyectoTipoIdParam.Value = datos.ProyectoTipoId;
            EsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
            RutParam.Value = datos.Solicitante.Rut;
            DvParam.Value = datos.Solicitante.Dv;
            NombreParam.Value = datos.Solicitante.Nombre;
            PaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
            MaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
            GiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
            EmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
            TelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
            CelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
            CalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
            CalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
            ComunaIdParam.Value = datos.Solicitante.ComunaId;
            CuidadIdParam.Value = datos.Solicitante.CiudadId;
            ContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
            ContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
            ContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
            ContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
            ContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
            ContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
            ContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);
            ContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoTelefono);
            PadreIdParam.Value = Util.ObtValorDBNumber(datos.PadreId);

            oraParameters.Add(EsEdicionParam);
            oraParameters.Add(IsOkParam);
            oraParameters.Add(MensajeErrorParam);
            oraParameters.Add(IdParam);
            oraParameters.Add(SolNumeroParam);
            oraParameters.Add(EmpresaIdParam);
            oraParameters.Add(ProdIdParam);
            oraParameters.Add(FacIdParam);
            oraParameters.Add(PryIdParam);
            oraParameters.Add(RevIdParam);
            oraParameters.Add(ComentarioParam);
            oraParameters.Add(ProyectoParam);
            oraParameters.Add(ProyectoTipoIdParam);
            oraParameters.Add(EsEmpresaParam);
            oraParameters.Add(RutParam);
            oraParameters.Add(DvParam);
            oraParameters.Add(NombreParam);
            oraParameters.Add(PaternoParam);
            oraParameters.Add(MaternoParam);
            oraParameters.Add(GiroParam);
            oraParameters.Add(EmailParam);
            oraParameters.Add(TelefonoParam);
            oraParameters.Add(CelularParam);
            oraParameters.Add(CalleParam);
            oraParameters.Add(CalleNumeroParam);
            oraParameters.Add(ComunaIdParam);
            oraParameters.Add(CuidadIdParam);
            oraParameters.Add(ContactoRutParam);
            oraParameters.Add(ContactoDvParam);
            oraParameters.Add(ContactoNombreParam);
            oraParameters.Add(ContactoPaternoParam);
            oraParameters.Add(ContactoMaternoParam);
            oraParameters.Add(ContactoEmailParam);
            oraParameters.Add(ContactoCelularParam);
            oraParameters.Add(ContactoTelefonoParam);
            oraParameters.Add(PadreIdParam);

            UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_rev_pro");

            if (IsOkParam.Value.ToString() == "0")
            {
                throw new Exception(MensajeErrorParam.Value.ToString().Trim());
            }
            else if (IdParam.Value != DBNull.Value)
            {
                response.Id = Convert.ToInt32(IdParam.Value.ToString());
                response.Numero = SolNumeroParam.Value.ToString().Trim();
            }
            return response;

        }

        private static SolicitudResponse ReconsideracionProyecto(SolicitudReconsideracionProyectoRequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);
            OracleParameter ProdIdParam = new OracleParameter("P_PRO_ID", OracleType.Number);
            OracleParameter FacIdParam = new OracleParameter("P_FAC_ID", OracleType.Number);
            OracleParameter PryIdParam = new OracleParameter("P_PRY_ID", OracleType.Number);
            OracleParameter MotivoIdParam = new OracleParameter("P_MOTIVO_ID", OracleType.Number);
            OracleParameter ComentarioParam = new OracleParameter("P_COMENTARIO", OracleType.VarChar);
            OracleParameter ProyectoParam = new OracleParameter("P_PROYECTO", OracleType.VarChar);
            OracleParameter ProyectoTipoIdParam = new OracleParameter("P_PROYECTO_TIPO_ID", OracleType.Number);
            OracleParameter EsEmpresaParam = new OracleParameter("P_ES_EMPRESA", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("P_RUT", OracleType.Number);
            OracleParameter DvParam = new OracleParameter("P_DV", OracleType.VarChar);
            OracleParameter NombreParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
            OracleParameter PaternoParam = new OracleParameter("P_PATERNO", OracleType.VarChar);
            OracleParameter MaternoParam = new OracleParameter("P_MATERNO", OracleType.VarChar);
            OracleParameter GiroParam = new OracleParameter("P_GIRO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_EMAIL", OracleType.VarChar);
            OracleParameter TelefonoParam = new OracleParameter("P_TELEFONO", OracleType.VarChar);
            OracleParameter CelularParam = new OracleParameter("P_CELULAR", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ComunaIdParam = new OracleParameter("P_COMUNA_ID", OracleType.Number);
            OracleParameter CuidadIdParam = new OracleParameter("P_CIUDAD_ID", OracleType.Number);
            OracleParameter ContactoRutParam = new OracleParameter("P_CONTACTO_RUT", OracleType.Number);
            OracleParameter ContactoDvParam = new OracleParameter("P_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ContactoNombreParam = new OracleParameter("P_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ContactoPaternoParam = new OracleParameter("P_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ContactoMaternoParam = new OracleParameter("P_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ContactoEmailParam = new OracleParameter("P_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ContactoCelularParam = new OracleParameter("P_CONTACTO_CELULAR", OracleType.VarChar);
            OracleParameter ContactoTelefonoParam = new OracleParameter("P_CONTACTO_TELEFONO", OracleType.VarChar);
            OracleParameter EsEnvergaduraParam = new OracleParameter("P_ES_ENVERGADURA", OracleType.Number);
            OracleParameter PadreIdParam = new OracleParameter("P_PADRE_ID", OracleType.Number);

            try
            {
                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;
                IdParam.Direction = ParameterDirection.InputOutput;
                SolNumeroParam.Direction = ParameterDirection.Output;

                EsEdicionParam.Value = esEdicion ? 1 : 0;
                if (esEdicion)
                {
                    IdParam.Value = datos.Id;
                }

                EmpresaIdParam.Value = datos.EmpresaId;
                FacIdParam.Value = datos.FactibilidadId;
                ProdIdParam.Value = datos.ProyectoId;
                PryIdParam.Value = datos.ProyectistaId;
                MotivoIdParam.Value = datos.MotivoId;
                ComentarioParam.Value = datos.Comentario;
                ProyectoParam.Value = datos.ProyectoNombre;
                ProyectoTipoIdParam.Value = datos.ProyectoTipoId;
                EsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
                RutParam.Value = datos.Solicitante.Rut;
                DvParam.Value = datos.Solicitante.Dv;
                NombreParam.Value = datos.Solicitante.Nombre;
                PaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
                MaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
                GiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
                EmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
                TelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
                CelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
                CalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
                CalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
                ComunaIdParam.Value = datos.Solicitante.ComunaId;
                CuidadIdParam.Value = datos.Solicitante.CiudadId;
                ContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
                ContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
                ContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
                ContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
                ContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
                ContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
                ContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);
                ContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoTelefono);
                EsEnvergaduraParam.Value = datos.EsEnvergadura == null ? OracleNumber.Null : (object)datos.EsEnvergadura;
                PadreIdParam.Value = Util.ObtValorDBNumber(datos.PadreId);

                oraParameters.Add(EsEdicionParam);
                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(SolNumeroParam);
                oraParameters.Add(EmpresaIdParam);
                oraParameters.Add(ProdIdParam);
                oraParameters.Add(FacIdParam);
                oraParameters.Add(PryIdParam);
                oraParameters.Add(MotivoIdParam);
                oraParameters.Add(ComentarioParam);
                oraParameters.Add(ProyectoParam);
                oraParameters.Add(ProyectoTipoIdParam);
                oraParameters.Add(EsEmpresaParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(DvParam);
                oraParameters.Add(NombreParam);
                oraParameters.Add(PaternoParam);
                oraParameters.Add(MaternoParam);
                oraParameters.Add(GiroParam);
                oraParameters.Add(EmailParam);
                oraParameters.Add(TelefonoParam);
                oraParameters.Add(CelularParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(CalleNumeroParam);
                oraParameters.Add(ComunaIdParam);
                oraParameters.Add(CuidadIdParam);
                oraParameters.Add(ContactoRutParam);
                oraParameters.Add(ContactoDvParam);
                oraParameters.Add(ContactoNombreParam);
                oraParameters.Add(ContactoPaternoParam);
                oraParameters.Add(ContactoMaternoParam);
                oraParameters.Add(ContactoEmailParam);
                oraParameters.Add(ContactoCelularParam);
                oraParameters.Add(ContactoTelefonoParam);
                oraParameters.Add(EsEnvergaduraParam);
                oraParameters.Add(PadreIdParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_rec_pro");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                    response.Numero = SolNumeroParam.Value.ToString();
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static SolicitudResponse Factibilidad(SolicitudFactibilidadRequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);

            OracleParameter RolPropiedadParam = new OracleParameter("P_ROL_PROPIEDAD", OracleType.VarChar);
            OracleParameter NumClienteParam = new OracleParameter("P_NUM_CLIENTE", OracleType.Number);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter UTMXParam = new OracleParameter("P_UTM_X", OracleType.Number);
            OracleParameter UTMYParam = new OracleParameter("P_UTM_Y", OracleType.Number);
            //OracleParameter InsTipoIdParam = new OracleParameter("P_INS_TIPO_ID", OracleType.Number);
            OracleParameter GisIdParam = new OracleParameter("P_GIS_ID", OracleType.VarChar);
            OracleParameter LocalidadParam = new OracleParameter("P_LOCALIDAD", OracleType.VarChar);
            OracleParameter NumIntersecParam = new OracleParameter("P_NUM_INTERSEC", OracleType.VarChar);

            OracleParameter ProEsEmpresaParam = new OracleParameter("P_PRO_ES_EMPRESA", OracleType.Number);
            OracleParameter ProRutParam = new OracleParameter("P_PRO_RUT", OracleType.Number);
            OracleParameter ProDvParam = new OracleParameter("P_PRO_DV", OracleType.VarChar);
            OracleParameter ProNombreParam = new OracleParameter("P_PRO_NOMBRE", OracleType.VarChar);
            OracleParameter ProPaternoParam = new OracleParameter("P_PRO_PATERNO", OracleType.VarChar);
            OracleParameter ProMaternoParam = new OracleParameter("P_PRO_MATERNO", OracleType.VarChar);
            OracleParameter ProGiroParam = new OracleParameter("P_PRO_GIRO", OracleType.VarChar);
            OracleParameter ProEmailParam = new OracleParameter("P_PRO_EMAIL", OracleType.VarChar);
            OracleParameter ProTelefonoParam = new OracleParameter("P_PRO_TELEFONO", OracleType.VarChar);
            OracleParameter ProCelularParam = new OracleParameter("P_PRO_CELULAR", OracleType.VarChar);
            OracleParameter ProCalleParam = new OracleParameter("P_PRO_CALLE", OracleType.VarChar);
            OracleParameter ProCalleNumeroParam = new OracleParameter("P_PRO_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ProComunaIdParam = new OracleParameter("P_PRO_COMUNA_ID", OracleType.Number);
            OracleParameter ProCiudadIdParam = new OracleParameter("P_PRO_CIUDAD_ID", OracleType.Number);
            OracleParameter ProContactoRutParam = new OracleParameter("P_PRO_CONTACTO_RUT", OracleType.Number);
            OracleParameter ProContactoDvParam = new OracleParameter("P_PRO_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ProContactoNombreParam = new OracleParameter("P_PRO_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ProContactoPaternoParam = new OracleParameter("P_PRO_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ProContactoMaternoParam = new OracleParameter("P_PRO_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ProContactoEmailParam = new OracleParameter("P_PRO_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ProContactoTelefonoParam = new OracleParameter("P_PRO_CONTACTO_TELEFONO", OracleType.VarChar);
            OracleParameter ProContactoCelularParam = new OracleParameter("P_PRO_CONTACTO_CELULAR", OracleType.VarChar);

            OracleParameter SolEsEmpresaParam = new OracleParameter("P_SOL_ES_EMPRESA", OracleType.Number);
            OracleParameter SolRutParam = new OracleParameter("P_SOL_RUT", OracleType.Number);
            OracleParameter SolDvParam = new OracleParameter("P_SOL_DV", OracleType.VarChar);
            OracleParameter SolNombreParam = new OracleParameter("P_SOL_NOMBRE", OracleType.VarChar);
            OracleParameter SolPaternoParam = new OracleParameter("P_SOL_PATERNO", OracleType.VarChar);
            OracleParameter SolMaternoParam = new OracleParameter("P_SOL_MATERNO", OracleType.VarChar);
            OracleParameter SolGiroParam = new OracleParameter("P_SOL_GIRO", OracleType.VarChar);
            OracleParameter SolEmailParam = new OracleParameter("P_SOL_EMAIL", OracleType.VarChar);
            OracleParameter SolTelefonoParam = new OracleParameter("P_SOL_TELEFONO", OracleType.VarChar);
            OracleParameter SolCelularParam = new OracleParameter("P_SOL_CELULAR", OracleType.VarChar);
            OracleParameter SolCalleParam = new OracleParameter("P_SOL_CALLE", OracleType.VarChar);
            OracleParameter SolCalleNumeroParam = new OracleParameter("P_SOL_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter SolComunaIdParam = new OracleParameter("P_SOL_COMUNA_ID", OracleType.Number);
            OracleParameter SolCiudadIdParam = new OracleParameter("P_SOL_CIUDAD_ID", OracleType.Number);
            OracleParameter SolContactoRutParam = new OracleParameter("P_SOL_CONTACTO_RUT", OracleType.Number);
            OracleParameter SolContactoDvParam = new OracleParameter("P_SOL_CONTACTO_DV", OracleType.VarChar);
            OracleParameter SolContactoNombreParam = new OracleParameter("P_SOL_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter SolContactoPaternoParam = new OracleParameter("P_SOL_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter SolContactoMaternoParam = new OracleParameter("P_SOL_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter SolContactoEmailParam = new OracleParameter("P_SOL_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter SolContactoCelularParam = new OracleParameter("P_SOL_CONTACTO_CELULAR", OracleType.VarChar);
            OracleParameter SolContactoTelefonoParam = new OracleParameter("P_SOL_CONTACTO_TELEFONO", OracleType.VarChar);

            OracleParameter PadreIdParam = new OracleParameter("P_PADRE_ID", OracleType.Number);

            OracleParameter EliminarAdjIDsParam = new OracleParameter("P_ELIMINAR_ADJ_IDS", OracleType.VarChar);

            try
            {
                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;
                IdParam.Direction = ParameterDirection.InputOutput;
                SolNumeroParam.Direction = ParameterDirection.Output;

                EsEdicionParam.Value = esEdicion ? 1 : 0;
                if (esEdicion)
                {
                    IdParam.Value = datos.Id;
                }

                EmpresaIdParam.Value = datos.EmpresaId;
                RolPropiedadParam.Value = datos.RolPropiedad;
                NumClienteParam.Value = Util.ObtValorDBNumber(datos.NumCliente);
                CalleParam.Value = datos.Calle;
                CalleNumeroParam.Value = datos.CalleNumero;
                UTMXParam.Value = Util.ObtValorDBString(datos.UTMX);
                UTMYParam.Value = Util.ObtValorDBString(datos.UTMY);
                //InsTipoIdParam.Value = datos.TipoInsId;
                GisIdParam.Value = Util.ObtValorDBString(datos.GisId);
                LocalidadParam.Value = datos.Localidad;
                NumIntersecParam.Value = datos.NumIntersec;

                ProEsEmpresaParam.Value = datos.Propietario.EsEmpresa ? 1 : 0;
                ProRutParam.Value = datos.Propietario.Rut;
                ProDvParam.Value = datos.Propietario.Dv;
                ProNombreParam.Value = datos.Propietario.Nombre;
                ProPaternoParam.Value = Util.ObtValorDBString(datos.Propietario.ApellidoPat);
                ProMaternoParam.Value = Util.ObtValorDBString(datos.Propietario.ApellidoMat);
                ProGiroParam.Value = Util.ObtValorDBString(datos.Propietario.Giro);
                ProEmailParam.Value = Util.ObtValorDBString(datos.Propietario.Email);
                ProTelefonoParam.Value = Util.ObtValorDBString(datos.Propietario.Telefono);
                ProCelularParam.Value = Util.ObtValorDBString(datos.Propietario.Celular);
                ProCalleParam.Value = Util.ObtValorDBString(datos.Propietario.Calle);
                ProCalleNumeroParam.Value = Util.ObtValorDBString(datos.Propietario.NroMunicipal);
                ProComunaIdParam.Value = datos.Propietario.ComunaId;
                ProCiudadIdParam.Value = datos.Propietario.CiudadId;
                ProContactoRutParam.Value = Util.ObtValorDBNumber(datos.Propietario.ContactoRut);
                ProContactoDvParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoDv);
                ProContactoNombreParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoNombre);
                ProContactoPaternoParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoApellidoPat);
                ProContactoMaternoParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoApellidoMat);
                ProContactoEmailParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoEmail);
                ProContactoCelularParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoCelular);
                ProContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Propietario.ContactoTelefono);

                SolEsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
                SolRutParam.Value = datos.Solicitante.Rut;
                SolDvParam.Value = datos.Solicitante.Dv;
                SolNombreParam.Value = datos.Solicitante.Nombre;
                SolPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
                SolMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
                SolGiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
                SolEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
                SolTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
                SolCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
                SolCalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
                SolCalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
                SolComunaIdParam.Value = datos.Solicitante.ComunaId;
                SolCiudadIdParam.Value = datos.Solicitante.CiudadId;
                SolContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
                SolContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
                SolContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
                SolContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
                SolContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
                SolContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
                SolContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);
                SolContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoTelefono);

                EliminarAdjIDsParam.Value = datos.EliminarAdjIDs.Count == 0 ? "" : "," + String.Join(",", datos.EliminarAdjIDs) + ",";

                PadreIdParam.Value = Util.ObtValorDBNumber(datos.PadreId);

                oraParameters.Add(EsEdicionParam);
                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(SolNumeroParam);
                oraParameters.Add(EmpresaIdParam);
                oraParameters.Add(RolPropiedadParam);
                oraParameters.Add(NumClienteParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(CalleNumeroParam);
                oraParameters.Add(UTMXParam);
                oraParameters.Add(UTMYParam);
                //oraParameters.Add(InsTipoIdParam);
                oraParameters.Add(GisIdParam);
                oraParameters.Add(LocalidadParam);
                oraParameters.Add(NumIntersecParam);

                oraParameters.Add(ProEsEmpresaParam);
                oraParameters.Add(ProRutParam);
                oraParameters.Add(ProDvParam);
                oraParameters.Add(ProNombreParam);
                oraParameters.Add(ProPaternoParam);
                oraParameters.Add(ProMaternoParam);
                oraParameters.Add(ProGiroParam);
                oraParameters.Add(ProEmailParam);
                oraParameters.Add(ProTelefonoParam);
                oraParameters.Add(ProCelularParam);
                oraParameters.Add(ProCalleParam);
                oraParameters.Add(ProCalleNumeroParam);
                oraParameters.Add(ProComunaIdParam);
                oraParameters.Add(ProCiudadIdParam);
                oraParameters.Add(ProContactoRutParam);
                oraParameters.Add(ProContactoDvParam);
                oraParameters.Add(ProContactoNombreParam);
                oraParameters.Add(ProContactoPaternoParam);
                oraParameters.Add(ProContactoMaternoParam);
                oraParameters.Add(ProContactoEmailParam);
                oraParameters.Add(ProContactoCelularParam);
                oraParameters.Add(ProContactoTelefonoParam);

                oraParameters.Add(SolEsEmpresaParam);
                oraParameters.Add(SolRutParam);
                oraParameters.Add(SolDvParam);
                oraParameters.Add(SolNombreParam);
                oraParameters.Add(SolPaternoParam);
                oraParameters.Add(SolMaternoParam);
                oraParameters.Add(SolGiroParam);
                oraParameters.Add(SolEmailParam);
                oraParameters.Add(SolTelefonoParam);
                oraParameters.Add(SolCelularParam);
                oraParameters.Add(SolCalleParam);
                oraParameters.Add(SolCalleNumeroParam);
                oraParameters.Add(SolComunaIdParam);
                oraParameters.Add(SolCiudadIdParam);
                oraParameters.Add(SolContactoRutParam);
                oraParameters.Add(SolContactoDvParam);
                oraParameters.Add(SolContactoNombreParam);
                oraParameters.Add(SolContactoPaternoParam);
                oraParameters.Add(SolContactoMaternoParam);
                oraParameters.Add(SolContactoEmailParam);
                oraParameters.Add(SolContactoCelularParam);
                oraParameters.Add(SolContactoTelefonoParam);

                oraParameters.Add(PadreIdParam);
                oraParameters.Add(EliminarAdjIDsParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_fac");

                if (IsOkParam.Value.ToString() == "0")
                {
                    throw new Exception(MensajeErrorParam.Value.ToString().Trim());
                }
                else if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                    response.Numero = SolNumeroParam.Value.ToString();
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static SolicitudResponse AsignacionITO(SolicitudAsignacionITORequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();

            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);
            OracleParameter ProIdParam = new OracleParameter("P_PRO_ID", OracleType.Number);
            OracleParameter ConIdParam = new OracleParameter("P_CON_ID", OracleType.Number);
            OracleParameter FacIdParam = new OracleParameter("P_FAC_ID", OracleType.Number);
            OracleParameter ComentarioParam = new OracleParameter("P_COMENTARIO", OracleType.VarChar);
            OracleParameter EsEmpresaParam = new OracleParameter("P_ES_EMPRESA", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("P_RUT", OracleType.Number);
            OracleParameter DvParam = new OracleParameter("P_DV", OracleType.VarChar);
            OracleParameter NombreParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
            OracleParameter PaternoParam = new OracleParameter("P_PATERNO", OracleType.VarChar);
            OracleParameter MaternoParam = new OracleParameter("P_MATERNO", OracleType.VarChar);
            OracleParameter GiroParam = new OracleParameter("P_GIRO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_EMAIL", OracleType.VarChar);
            OracleParameter TelefonoParam = new OracleParameter("P_TELEFONO", OracleType.VarChar);
            OracleParameter CelularParam = new OracleParameter("P_CELULAR", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ComunaIdParam = new OracleParameter("P_COMUNA_ID", OracleType.Number);
            OracleParameter CuidadIdParam = new OracleParameter("P_CIUDAD_ID", OracleType.Number);
            OracleParameter ContactoRutParam = new OracleParameter("P_CONTACTO_RUT", OracleType.Number);
            OracleParameter ContactoDvParam = new OracleParameter("P_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ContactoNombreParam = new OracleParameter("P_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ContactoPaternoParam = new OracleParameter("P_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ContactoMaternoParam = new OracleParameter("P_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ContactoEmailParam = new OracleParameter("P_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ContactoCelularParam = new OracleParameter("P_CONTACTO_CELULAR", OracleType.VarChar);

            OracleParameter MandanteEsEmpresaParam = new OracleParameter("P_MAN_ES_EMPRESA", OracleType.Number);
            OracleParameter MandanteRutParam = new OracleParameter("P_MAN_RUT", OracleType.Number);
            OracleParameter MandanteDvParam = new OracleParameter("P_MAN_DV", OracleType.VarChar);
            OracleParameter MandanteNombreParam = new OracleParameter("P_MAN_NOMBRE", OracleType.VarChar);
            OracleParameter MandantePaternoParam = new OracleParameter("P_MAN_PATERNO", OracleType.VarChar);
            OracleParameter MandanteMaternoParam = new OracleParameter("P_MAN_MATERNO", OracleType.VarChar);
            OracleParameter MandanteGiroParam = new OracleParameter("P_MAN_GIRO", OracleType.VarChar);
            OracleParameter MandanteEmailParam = new OracleParameter("P_MAN_EMAIL", OracleType.VarChar);
            OracleParameter MandanteTelefonoParam = new OracleParameter("P_MAN_TELEFONO", OracleType.VarChar);
            OracleParameter MandanteCelularParam = new OracleParameter("P_MAN_CELULAR", OracleType.VarChar);
            OracleParameter MandanteCalleParam = new OracleParameter("P_MAN_CALLE", OracleType.VarChar);
            OracleParameter MandanteCalleNumeroParam = new OracleParameter("P_MAN_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter MandanteComunaIdParam = new OracleParameter("P_MAN_COMUNA_ID", OracleType.Number);
            OracleParameter MandanteCuidadIdParam = new OracleParameter("P_MAN_CIUDAD_ID", OracleType.Number);
            OracleParameter MandanteContactoRutParam = new OracleParameter("P_MAN_CONTACTO_RUT", OracleType.Number);
            OracleParameter MandanteContactoDvParam = new OracleParameter("P_MAN_CONTACTO_DV", OracleType.VarChar);
            OracleParameter MandanteContactoNombreParam = new OracleParameter("P_MAN_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter MandanteContactoPaternoParam = new OracleParameter("P_MAN_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter MandanteContactoMaternoParam = new OracleParameter("P_MAN_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter MandanteContactoEmailParam = new OracleParameter("P_MAN_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter MandanteContactoCelularParam = new OracleParameter("P_MAN_CONTACTO_CELULAR", OracleType.VarChar);

            try
            {
                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;
                IdParam.Direction = ParameterDirection.InputOutput;
                SolNumeroParam.Direction = ParameterDirection.Output;

                EsEdicionParam.Value = esEdicion ? 1 : 0;
                if (esEdicion)
                {
                    IdParam.Value = datos.Id;
                }

                EmpresaIdParam.Value = datos.EmpresaId;
                ProIdParam.Value = datos.ProyectoId;
                ConIdParam.Value = datos.ContratistaId;
                FacIdParam.Value = datos.FactibilidadId;
                ComentarioParam.Value = datos.Comentario;
                EsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
                RutParam.Value = datos.Solicitante.Rut;
                DvParam.Value = datos.Solicitante.Dv;
                NombreParam.Value = datos.Solicitante.Nombre;
                PaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
                MaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
                GiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
                EmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
                TelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
                CelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
                CalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
                CalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
                ComunaIdParam.Value = datos.Solicitante.ComunaId;
                CuidadIdParam.Value = datos.Solicitante.CiudadId;
                ContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
                ContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
                ContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
                ContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
                ContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
                ContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
                ContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);

                MandanteEsEmpresaParam.Value = datos.Mandante.EsEmpresa ? 1 : 0;
                MandanteRutParam.Value = datos.Mandante.Rut;
                MandanteDvParam.Value = datos.Mandante.Dv;
                MandanteNombreParam.Value = datos.Mandante.Nombre;
                MandantePaternoParam.Value = Util.ObtValorDBString(datos.Mandante.ApellidoPat);
                MandanteMaternoParam.Value = Util.ObtValorDBString(datos.Mandante.ApellidoMat);
                MandanteGiroParam.Value = Util.ObtValorDBString(datos.Mandante.Giro);
                MandanteEmailParam.Value = Util.ObtValorDBString(datos.Mandante.Email);
                MandanteTelefonoParam.Value = Util.ObtValorDBString(datos.Mandante.Telefono);
                MandanteCelularParam.Value = Util.ObtValorDBString(datos.Mandante.Celular);
                MandanteCalleParam.Value = Util.ObtValorDBString(datos.Mandante.Calle);
                MandanteCalleNumeroParam.Value = Util.ObtValorDBString(datos.Mandante.NroMunicipal);
                MandanteComunaIdParam.Value = datos.Mandante.ComunaId;
                MandanteCuidadIdParam.Value = datos.Mandante.CiudadId;
                MandanteContactoRutParam.Value = Util.ObtValorDBNumber(datos.Mandante.ContactoRut);
                MandanteContactoDvParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoDv);
                MandanteContactoNombreParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoNombre);
                MandanteContactoPaternoParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoApellidoPat);
                MandanteContactoMaternoParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoApellidoMat);
                MandanteContactoEmailParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoEmail);
                MandanteContactoCelularParam.Value = Util.ObtValorDBString(datos.Mandante.ContactoCelular);

                oraParameters.Add(EsEdicionParam);
                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(SolNumeroParam);
                oraParameters.Add(EmpresaIdParam);
                oraParameters.Add(ProIdParam);
                oraParameters.Add(ConIdParam);
                oraParameters.Add(FacIdParam);
                oraParameters.Add(ComentarioParam);
                oraParameters.Add(EsEmpresaParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(DvParam);
                oraParameters.Add(NombreParam);
                oraParameters.Add(PaternoParam);
                oraParameters.Add(MaternoParam);
                oraParameters.Add(GiroParam);
                oraParameters.Add(EmailParam);
                oraParameters.Add(TelefonoParam);
                oraParameters.Add(CelularParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(CalleNumeroParam);
                oraParameters.Add(ComunaIdParam);
                oraParameters.Add(CuidadIdParam);
                oraParameters.Add(ContactoRutParam);
                oraParameters.Add(ContactoDvParam);
                oraParameters.Add(ContactoNombreParam);
                oraParameters.Add(ContactoPaternoParam);
                oraParameters.Add(ContactoMaternoParam);
                oraParameters.Add(ContactoEmailParam);
                oraParameters.Add(ContactoCelularParam);

                oraParameters.Add(MandanteEsEmpresaParam);
                oraParameters.Add(MandanteRutParam);
                oraParameters.Add(MandanteDvParam);
                oraParameters.Add(MandanteNombreParam);
                oraParameters.Add(MandantePaternoParam);
                oraParameters.Add(MandanteMaternoParam);
                oraParameters.Add(MandanteGiroParam);
                oraParameters.Add(MandanteEmailParam);
                oraParameters.Add(MandanteTelefonoParam);
                oraParameters.Add(MandanteCelularParam);
                oraParameters.Add(MandanteCalleParam);
                oraParameters.Add(MandanteCalleNumeroParam);
                oraParameters.Add(MandanteComunaIdParam);
                oraParameters.Add(MandanteCuidadIdParam);
                oraParameters.Add(MandanteContactoRutParam);
                oraParameters.Add(MandanteContactoDvParam);
                oraParameters.Add(MandanteContactoNombreParam);
                oraParameters.Add(MandanteContactoPaternoParam);
                oraParameters.Add(MandanteContactoMaternoParam);
                oraParameters.Add(MandanteContactoEmailParam);
                oraParameters.Add(MandanteContactoCelularParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_asi_ito");

                if (IsOkParam.Value.ToString() == "0")
                {
                    throw new Exception(MensajeErrorParam.Value.ToString().Trim());
                }
                else if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                    response.Numero = SolNumeroParam.Value.ToString().Trim();
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static SolicitudResponse RecepcionObra(SolicitudRecepcionObraRequest datos, bool esEdicion)
        {
            SolicitudResponse response = new SolicitudResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter EsEdicionParam = new OracleParameter("p_es_edicion", OracleType.Number);
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("P_SOL_ID", OracleType.Number);
            OracleParameter SolNumeroParam = new OracleParameter("P_SOL_NUMERO", OracleType.VarChar, 30);
            OracleParameter EmpresaIdParam = new OracleParameter("P_EMPRESA_ID", OracleType.Number);
            OracleParameter ObrIdParam = new OracleParameter("P_OBR_ID", OracleType.Number);
            OracleParameter FacIdParam = new OracleParameter("P_FAC_ID", OracleType.Number);
            OracleParameter ComentarioParam = new OracleParameter("P_COMENTARIO", OracleType.VarChar);
            OracleParameter EsEmpresaParam = new OracleParameter("P_ES_EMPRESA", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("P_RUT", OracleType.Number);
            OracleParameter DvParam = new OracleParameter("P_DV", OracleType.VarChar);
            OracleParameter NombreParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
            OracleParameter PaternoParam = new OracleParameter("P_PATERNO", OracleType.VarChar);
            OracleParameter MaternoParam = new OracleParameter("P_MATERNO", OracleType.VarChar);
            OracleParameter GiroParam = new OracleParameter("P_GIRO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_EMAIL", OracleType.VarChar);
            OracleParameter TelefonoParam = new OracleParameter("P_TELEFONO", OracleType.VarChar);
            OracleParameter CelularParam = new OracleParameter("P_CELULAR", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_CALLE", OracleType.VarChar);
            OracleParameter CalleNumeroParam = new OracleParameter("P_CALLE_NUMERO", OracleType.VarChar);
            OracleParameter ComunaIdParam = new OracleParameter("P_COMUNA_ID", OracleType.Number);
            OracleParameter CuidadIdParam = new OracleParameter("P_CIUDAD_ID", OracleType.Number);
            OracleParameter ContactoRutParam = new OracleParameter("P_CONTACTO_RUT", OracleType.Number);
            OracleParameter ContactoDvParam = new OracleParameter("P_CONTACTO_DV", OracleType.VarChar);
            OracleParameter ContactoNombreParam = new OracleParameter("P_CONTACTO_NOMBRE", OracleType.VarChar);
            OracleParameter ContactoPaternoParam = new OracleParameter("P_CONTACTO_PATERNO", OracleType.VarChar);
            OracleParameter ContactoMaternoParam = new OracleParameter("P_CONTACTO_MATERNO", OracleType.VarChar);
            OracleParameter ContactoEmailParam = new OracleParameter("P_CONTACTO_EMAIL", OracleType.VarChar);
            OracleParameter ContactoCelularParam = new OracleParameter("P_CONTACTO_CELULAR", OracleType.VarChar);
            OracleParameter ContactoTelefonoParam = new OracleParameter("P_CONTACTO_TELEFONO", OracleType.VarChar);
            OracleParameter PadreIdParam = new OracleParameter("P_PADRE_ID", OracleType.Number);

            try
            {
                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;
                IdParam.Direction = ParameterDirection.InputOutput;
                SolNumeroParam.Direction = ParameterDirection.Output;

                EsEdicionParam.Value = esEdicion ? 1 : 0;
                if (esEdicion)
                {
                    IdParam.Value = datos.Id;
                }

                EmpresaIdParam.Value = datos.EmpresaId;
                ObrIdParam.Value = datos.ObraId;
                FacIdParam.Value = datos.FactibilidadId;
                ComentarioParam.Value = datos.Comentario;
                EsEmpresaParam.Value = datos.Solicitante.EsEmpresa ? 1 : 0;
                RutParam.Value = datos.Solicitante.Rut;
                DvParam.Value = datos.Solicitante.Dv;
                NombreParam.Value = datos.Solicitante.Nombre;
                PaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoPat);
                MaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ApellidoMat);
                GiroParam.Value = Util.ObtValorDBString(datos.Solicitante.Giro);
                EmailParam.Value = Util.ObtValorDBString(datos.Solicitante.Email);
                TelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.Telefono);
                CelularParam.Value = Util.ObtValorDBString(datos.Solicitante.Celular);
                CalleParam.Value = Util.ObtValorDBString(datos.Solicitante.Calle);
                CalleNumeroParam.Value = Util.ObtValorDBString(datos.Solicitante.NroMunicipal);
                ComunaIdParam.Value = datos.Solicitante.ComunaId;
                CuidadIdParam.Value = datos.Solicitante.CiudadId;
                ContactoRutParam.Value = Util.ObtValorDBNumber(datos.Solicitante.ContactoRut);
                ContactoDvParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoDv);
                ContactoNombreParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoNombre);
                ContactoPaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoPat);
                ContactoMaternoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoApellidoMat);
                ContactoEmailParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoEmail);
                ContactoCelularParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoCelular);
                ContactoTelefonoParam.Value = Util.ObtValorDBString(datos.Solicitante.ContactoTelefono);
                PadreIdParam.Value = Util.ObtValorDBNumber(datos.PadreId);

                oraParameters.Add(EsEdicionParam);
                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(SolNumeroParam);
                oraParameters.Add(EmpresaIdParam);
                oraParameters.Add(ObrIdParam);
                oraParameters.Add(FacIdParam);
                oraParameters.Add(ComentarioParam);
                oraParameters.Add(EsEmpresaParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(DvParam);
                oraParameters.Add(NombreParam);
                oraParameters.Add(PaternoParam);
                oraParameters.Add(MaternoParam);
                oraParameters.Add(GiroParam);
                oraParameters.Add(EmailParam);
                oraParameters.Add(TelefonoParam);
                oraParameters.Add(CelularParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(CalleNumeroParam);
                oraParameters.Add(ComunaIdParam);
                oraParameters.Add(CuidadIdParam);
                oraParameters.Add(ContactoRutParam);
                oraParameters.Add(ContactoDvParam);
                oraParameters.Add(ContactoNombreParam);
                oraParameters.Add(ContactoPaternoParam);
                oraParameters.Add(ContactoMaternoParam);
                oraParameters.Add(ContactoEmailParam);
                oraParameters.Add(ContactoCelularParam);
                oraParameters.Add(ContactoTelefonoParam);
                oraParameters.Add(PadreIdParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.solicitud_rec_obra");

                if (IsOkParam.Value.ToString() == "0")
                {
                    throw new Exception(MensajeErrorParam.Value.ToString().Trim());
                }
                else if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                    response.Numero = SolNumeroParam.Value.ToString().Trim();
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private static List<SolicitudAdjuntoConfigCheckList> ObtenerAdjuntosConfigCheckList(int empresaId, int tipoId, int solId)
        {
            List<SolicitudAdjuntoConfigCheckList> AdjuntosConfig = new List<SolicitudAdjuntoConfigCheckList>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_tipo_id", OracleType.Number);
            miParams[3] = new OracleParameter("p_sol_id", OracleType.Number);


            try
            {
                miParams[0].Direction = ParameterDirection.Output;
                miParams[1].Value = empresaId;
                miParams[2].Value = tipoId;
                miParams[3].Value = solId;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.sol_adjuntos_config_checklist");
                while (miDrd.Read())
                {
                    SolicitudAdjuntoConfigCheckList Config = new SolicitudAdjuntoConfigCheckList();
                    Config.Id = Convert.ToInt32(miDrd["ID"]);
                    Config.TipoId = Convert.ToInt32(miDrd["TIPO_ID"]);
                    Config.Descripcion = miDrd["DESCRIPCION"].ToString();
                    Config.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
                    if (!String.IsNullOrEmpty(miDrd["ARCHIVO_ID"].ToString()))
                    {
                        Config.Archivo = new Archivo()
                        {
                            Nombre = miDrd["ARCHIVO_NOMBRE"].ToString(),
                            Id = miDrd["ARCHIVO_ID"].ToString(),
                            ConfigId = Convert.ToInt32(miDrd["ARCHIVO_INTERNAL_ID"])
                        };
                    }
                    AdjuntosConfig.Add(Config);
                }

                return AdjuntosConfig;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static List<Archivo> ObtenerAdjuntos(int empresaId, int solId)
        {
            List<Archivo> archivos = new List<Archivo>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[2];
            miParams[0] = new OracleParameter("p_sal", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_sol_id", OracleType.Number);

            try
            {
                miParams[0].Direction = ParameterDirection.Output;
                miParams[1].Value = solId;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.listar_sol_adjuntos");
                while (miDrd.Read())
                {
                    Archivo archivo = new Archivo()
                    {
                        Nombre = miDrd["ARCHIVO_NOMBRE"].ToString(),
                        Id = miDrd["ARCHIVO_ID"].ToString(),
                        ConfigId = Convert.ToInt32(miDrd["ARCHIVO_INTERNAL_ID"])
                    };
                    archivos.Add(archivo);
                }
                return archivos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static List<MotivoReconsideracionConfig> ObtenerMotivoAdjuntosConfig(int empresaId, int tipoId, int solId)
        {
            List<MotivoReconsideracionConfig> AdjuntosConfig = new List<MotivoReconsideracionConfig>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_tipo_id", OracleType.Number);
            miParams[3] = new OracleParameter("p_sol_id", OracleType.Number);


            try
            {
                miParams[0].Direction = ParameterDirection.Output;
                miParams[1].Value = empresaId;
                miParams[2].Value = tipoId;
                miParams[3].Value = solId;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.motivo_adjuntos_config");
                while (miDrd.Read())
                {
                    MotivoReconsideracionConfig Config = new MotivoReconsideracionConfig();
                    Config.Id = Convert.ToInt32(miDrd["ID"]);
                    Config.TipoId = Convert.ToInt32(miDrd["TIPO_ID"]);
                    Config.Descripcion = miDrd["DESCRIPCION"].ToString();
                    Config.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
                    if (!String.IsNullOrEmpty(miDrd["ARCHIVO_ID"].ToString()))
                    {
                        Config.Archivo = new Archivo()
                        {
                            Nombre = miDrd["ARCHIVO_NOMBRE"].ToString(),
                            Id = miDrd["ARCHIVO_ID"].ToString(),
                            ConfigId = Convert.ToInt32(miDrd["ARCHIVO_INTERNAL_ID"])
                        };
                    }
                    AdjuntosConfig.Add(Config);
                }

                return AdjuntosConfig;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (miDrd != null)
                    miDrd.Close();
            }
        }

        private static List<DatosResultadoRevision> BuscarRevision(FiltroBusqueda filtros)
        {
            List<DatosResultadoRevision> Resultado = new List<DatosResultadoRevision>();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_numero", OracleType.VarChar);
            miParams[3] = new OracleParameter("p_id", OracleType.Number);


            try
            {
                miParams[1].Value = filtros.EmpresaId;
                if (!String.IsNullOrEmpty(filtros.Numero))
                {
                    if (!filtros.Numero.Contains("-"))
                    {
                        miParams[2].Value = filtros.Numero.Split('-')[0] + "-";
                    }
                    else
                    {
                        miParams[2].Value = filtros.Numero;
                    }
                }
                else
                {
                    miParams[2].Value = String.Empty;
                }

                miParams[3].Value = filtros.Id;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.rev_buscar");
                while (dr.Read())
                {
                    DatosResultadoRevision Item = new DatosResultadoRevision();
                    Item.Id = Convert.ToInt32(dr["REV_ID"].ToString());
                    Item.FechaRespuesta = dr["REV_PARA_CIERRE_FECHA"].ToString();
                    Item.Numero = dr["REV_NUMERO"].ToString();
                    Item.Responsable = dr["RESPONSABLE"].ToString();
                    Item.FechaCierreRevision = dr["CIERRE_FECHA"].ToString();
                    Item.EmpresaId = Convert.ToInt32(dr["PRO_EMPRESA_ID"].ToString());
                    Item.SolicitudId = Convert.ToInt32(dr["PRO_SOL_ID"].ToString());


                    Item.ProyectoId = Convert.ToInt32(dr["ID"].ToString());
                    Item.ProyectoNombre = dr["NOMBRE"].ToString();
                    Item.ProyectoNumero = dr["PRO_NUMERO"].ToString();
                    Item.ProyectoTipoId = Convert.ToInt32(dr["PRO_TIPO_TPR_ID"].ToString());
                    Item.ProyectoTipo = dr["TIPO PROYECTO"].ToString();
                    Item.ProyectoNumFactibilidad = dr["FACTIBILIDAD"].ToString();
                    Item.ProyectoEstado = dr["ESTADO"].ToString();
                    Item.ProyectoEstadoID = dr["PRO_ESTADO_EPR_ID"].ToString();
                    Item.ProyectoCalle = dr["CALLE"].ToString();
                    Item.ProyectoCalleNum = dr["PRO_CALLE_NUMERO"].ToString();
                    Item.ProyectoLocalidad = dr["LOCALIDAD"].ToString();
                    Item.ProyectoFacID = dr["FAC_ID"].ToString();
                    Item.ProyectoDias = dr["DIAS"].ToString();

                    string antSolIds = dr["SOL_ANT"].ToString();
                    if (!String.IsNullOrWhiteSpace(antSolIds))
                    {
                        Item.RevAntSolicitudId = Convert.ToInt32(antSolIds.Split(',')[0]);
                    }
                    else if (Item.Numero.EndsWith("-1"))
                    {
                        // Se crea desde la sol. inicial
                        Item.RevAntSolicitudId = Item.SolicitudId;
                    }

                    //if (!String.IsNullOrEmpty(dr["PRO_PROYECTISTA_CLI_ID"].ToString()))
                    //{
                    //    FiltrosSolicitanteBusqueda filtrosSol = new FiltrosSolicitanteBusqueda();
                    //    filtrosSol.Id = Convert.ToInt32(dr["PRO_PROYECTISTA_CLI_ID"].ToString());
                    //    Item.solicitante = BuscarSolicitante(filtrosSol);
                    //}

                    Resultado.Add(Item);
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
                    dr.Close();
            }
        }

        private static DatosResultadoProyecto BuscarProyecto(FiltroBusqueda filtros)
        {
            DatosResultadoProyecto Resultado = new DatosResultadoProyecto();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_numero", OracleType.VarChar);
            miParams[3] = new OracleParameter("p_id", OracleType.Number);


            try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = Util.ObtValorDBString(filtros.Numero);
                miParams[3].Value = filtros.Id;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.pro_buscar");
                while (dr.Read())
                {
                    DatosResultadoProyecto Item = new DatosResultadoProyecto();
                    Item.Id = Convert.ToInt32(dr["ID"].ToString());
                    Item.EmpresaId = Convert.ToInt32(dr["PRO_EMPRESA_ID"].ToString());
                    Item.SolicitudId = Convert.ToInt32(dr["PRO_SOL_ID"].ToString());

                    Item.Nombre = dr["NOMBRE"].ToString();
                    Item.Numero = dr["PRO_NUMERO"].ToString();
                    Item.TipoId = Convert.ToInt32(dr["PRO_TIPO_TPR_ID"].ToString());
                    Item.Tipo = dr["TIPO PROYECTO"].ToString();
                    Item.NumFactibilidad = dr["FACTIBILIDAD"].ToString();
                    Item.Estado = dr["ESTADO"].ToString();
                    Item.EstadoID = dr["PRO_ESTADO_EPR_ID"].ToString();
                    Item.Calle = dr["CALLE"].ToString();
                    Item.CalleNum = dr["PRO_CALLE_NUMERO"].ToString();
                    Item.Localidad = dr["LOCALIDAD"].ToString();
                    Item.FactibilidadId = Util.ObtValorDBNumber(dr["FAC_ID"].ToString());
                    Item.Dias = dr["DIAS"].ToString();
                    Item.Envergadura = dr["ENVERGADURA"].ToString();

                    if (!String.IsNullOrEmpty(dr["PRO_PROYECTISTA_CLI_ID"].ToString()))
                    {
                        FiltrosSolicitanteBusqueda filtroBusqueda = new FiltrosSolicitanteBusqueda();
                        filtroBusqueda.Id = Convert.ToInt32(dr["PRO_PROYECTISTA_CLI_ID"].ToString());
                        Item.solicitante = BuscarSolicitante(filtroBusqueda);
                    }

                    Resultado = Item;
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
                    dr.Close();
            }
        }

        private static DatosResultadoObra BuscarObra(FiltroBusqueda filtros)
        {
            DatosResultadoObra Resultado = new DatosResultadoObra();
            DataSet ds = null;
            OracleParameter[] miParams = new OracleParameter[6];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("cur_hist_insp", OracleType.Cursor);
            miParams[2] = new OracleParameter("cur_hist_corte", OracleType.Cursor);
            miParams[3] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[4] = new OracleParameter("p_numero", OracleType.Number);
            miParams[5] = new OracleParameter("p_id", OracleType.Number);


            try
            {
                miParams[3].Value = filtros.EmpresaId;
                miParams[4].Value = String.IsNullOrEmpty(filtros.Numero) ? 0 : Convert.ToInt32(filtros.Numero);
                miParams[5].Value = filtros.Id;

                ds = UtilityDB.Execute_DataSet(UtilityDB.MiConexion, miParams, "METODOS_SINC.obr_buscar");
                if (ds.Tables.Count > 0)
                {
                    DatosResultadoObra Item = new DatosResultadoObra();
                    foreach (DataRow fila in ds.Tables[0].Rows)
                    {
                        Item.Id = Convert.ToInt32(fila["ID"].ToString());
                        Item.EmpresaId = Convert.ToInt32(fila["OBR_EMPRESA_ID"].ToString());
                        Item.SolicitudId = Convert.ToInt32(fila["OBR_SOL_ID"].ToString());
                        Item.FactibilidadId = Util.ObtValorDBNumber(fila["FAC_ID"].ToString());

                        Item.Nombre = fila["NOMBRE"].ToString();
                        Item.Numero = fila["OBR_NUMERO"].ToString();

                        Item.ObservacionPreChequeo = fila["OBR_OBSERVACION_PRE_CHEQUEO"].ToString();
                        Item.Localidad = fila["LOCALIDAD"].ToString();
                        Item.Responsable = fila["Responsable"].ToString();
                        Item.FechaDigitacion = fila["FECHA_DIGITACION"].ToString();
                        Item.Estado = fila["Estado"].ToString();
                        Item.EstadoID = fila["OBR_ESTADO_EOB_ID"].ToString();
                        Item.ProyectoIDAP = fila["OBR_CIERRE_AP_PRO_ID"].ToString();
                        Item.ProyectoIDAS = fila["OBR_CIERRE_AS_PRO_ID"].ToString();
                        Item.ResponsableCierre = fila["RESPONSABLE_CIERRE"].ToString();
                        Item.FechaDigitacionCierre = fila["CIERRE_FECHA"].ToString();
                        Item.AporteAP = fila["OBR_CIERRE_AP_APORTE_TERCERO"].ToString();
                        Item.AporteAS = fila["OBR_CIERRE_AS_APORTE_TERCERO"].ToString();
                        Item.ValoracionAP = fila["OBR_CIERRE_AP_VALORIZACION"].ToString();
                        Item.ValoracionAS = fila["OBR_CIERRE_AS_VALORIZACION"].ToString();
                        Item.Camaras = fila["OBR_CIERRE_AS_NUM_CAMARA"].ToString();
                        Item.NumGrifos = fila["OBR_CIERRE_AP_NUM_GRIFO"].ToString();
                        Item.Arranque = fila["OBR_CIERRE_AP_ARRANQUE"].ToString();
                        Item.Medidor = fila["OBR_CIERRE_AP_MEDIDOR"].ToString();
                        Item.NumValvulas = fila["OBR_CIERRE_AP_NUM_VALVULA"].ToString();
                        Item.Arranque = fila["OBR_CIERRE_AP_ARRANQUE"].ToString();
                        Item.UD = fila["OBR_CIERRE_AS_UD"].ToString();

                        Item.ProyectoNombre = fila["PROYECTO_NOMBRE"].ToString();
                        Item.Calle = fila["CALLE"].ToString();
                        Item.CalleNumero = fila["CALLE_NUMERO"].ToString();
                        Item.ProyectoNumero = fila["PROYECTO_NUMERO"].ToString();
                        Item.ProyectoTipoId = Util.ObtValorDBNumber(fila["PROYECTO_TIPO_ID"].ToString());
                        Item.FacNumero = fila["FAC_NUMERO"].ToString();
                        Item.Contratista = fila["CONTRATISTA"].ToString();
                        Item.ItoDesignado = fila["ITO"].ToString();

                        if (!String.IsNullOrEmpty(fila["OBR_MANDANTE_CLI_ID"].ToString()))
                        {
                            FiltrosSolicitanteBusqueda filtrosSol = new FiltrosSolicitanteBusqueda();
                            filtrosSol.Id = Convert.ToInt32(fila["OBR_MANDANTE_CLI_ID"].ToString());
                            Item.Mandante = BuscarSolicitante(filtrosSol);
                        }

                        Resultado = Item;
                    }

                    List<DatosHistorialVisitas> visitas = new List<DatosHistorialVisitas>();
                    foreach (DataRow fila in ds.Tables[1].Rows)
                    {
                        DatosHistorialVisitas datosHistorial = new DatosHistorialVisitas();
                        datosHistorial.FSolicitud = String.IsNullOrEmpty(fila["FECHA_SOLICITUD"].ToString()) ? "" : Convert.ToDateTime(fila["FECHA_SOLICITUD"].ToString()).ToString("dd/MM/yyyy");
                        datosHistorial.FConfirmada = String.IsNullOrEmpty(fila["FECHA_CONFIRMACION"].ToString()) ? "" : Convert.ToDateTime(fila["FECHA_CONFIRMACION"].ToString()).ToString("dd/MM/yyyy");
                        datosHistorial.Resultado = fila["ESTADO"].ToString();
                        datosHistorial.Motivo = fila["MOTIVO"].ToString();

                        visitas.Add(datosHistorial);
                    }
                    Resultado.HistorialVisitas = visitas;

                    List<DatosHistorialCortes> cortes = new List<DatosHistorialCortes>();
                    foreach (DataRow fila in ds.Tables[2].Rows)
                    {
                        DatosHistorialCortes datosHistorial = new DatosHistorialCortes();
                        datosHistorial.FSolicitud = String.IsNullOrEmpty(fila["FECHA_SOLICITUD"].ToString()) ? "" : Convert.ToDateTime(fila["FECHA_SOLICITUD"].ToString()).ToString("dd/MM/yyyy");
                        datosHistorial.FConfirmada = String.IsNullOrEmpty(fila["FECHA_CONFIRMACION"].ToString()) ? "" : Convert.ToDateTime(fila["FECHA_CONFIRMACION"].ToString()).ToString("dd/MM/yyyy");
                        datosHistorial.Resultado = fila["ESTADO"].ToString();
                        datosHistorial.Motivo = fila["MOTIVO"].ToString();

                        cortes.Add(datosHistorial);
                    }
                    Resultado.HistorialCortes = cortes;
                }
                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<DatosProyectistaRevision> ProyectistaRevisiones(FiltroBusqueda filtros)
        {
            List<DatosProyectistaRevision> Resultado = new List<DatosProyectistaRevision>();
            OracleDataReader dr = null;
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_pry_id", OracleType.Number);
            miParams[3] = new OracleParameter("p_pro_id", OracleType.Number);


            try
            {
                bool tieneVersion = null != filtros.Numero && filtros.Numero.Contains("-");
                int numero = 0;
                if (null != filtros.Numero)
                {
                    numero = Util.ObtValorDBNumber(filtros.Numero.Split('-')[0]);
                }
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = filtros.Id;
                miParams[3].Value = numero;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.pry_revisiones");
                while (dr.Read())
                {
                    DatosProyectistaRevision Item = new DatosProyectistaRevision();
                    Item.ProyectoID = Convert.ToInt32(dr["PROYECTO_ID"].ToString());
                    Item.RevisionID = Convert.ToInt32(dr["REVISION_ID"].ToString());

                    Item.ProyectoNumero = dr["PROYECTO_NUMERO"].ToString();
                    Item.RevisionNumero = dr["REVISION_NUMERO"].ToString();
                    Item.Responsable = dr["RESPONSABLE"].ToString();
                    if (!tieneVersion)
                    {
                        Resultado.Add(Item);
                    }
                    else if (Item.RevisionNumero == filtros.Numero)
                    {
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
                    dr.Close();
            }
        }

        private static DatosSolicitud ObtenerSolicitud(FiltroBusqueda filtros)
        {
            DatosSolicitud Resultado = new DatosSolicitud();
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("cur_planos", OracleType.Cursor);
            miParams[2] = new OracleParameter("p_sol_id", OracleType.Number);


            try
            {
                miParams[2].Value = filtros.Id;

                DataSet ds = UtilityDB.Execute_DataSet(UtilityDB.MiConexion, miParams, "METODOS_SINC.solicitud_obt");
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow fila in ds.Tables[0].Rows)
                    {
                        DatosSolicitud Item = new DatosSolicitud();
                        Item.Id = Convert.ToInt32(fila["ID"].ToString());
                        Item.EmpresaId = Util.ObtValorDBNumber(fila["EMPRESA ID"].ToString());
                        Item.Empresa = fila["EMPRESA"].ToString();
                        Item.Numero = fila["NUM SOLICITUD"].ToString();
                        Item.EstadoId = Util.ObtValorDBNumber(fila["ESTADO ID"].ToString());
                        Item.Estado = fila["ESTADO ID"].ToString();
                        Item.FechaDigitacion = fila["FECHA DIGITACION"].ToString();
                        Item.TipoId = Util.ObtValorDBNumber(fila["TIPO SOLICITUD ID"].ToString());
                        Item.Tipo = fila["TIPO SOLICITUD"].ToString();
                        Item.SolicitanteId = Util.ObtValorDBNumber(fila["SOLICITANTE ID"].ToString());
                        Item.Solicitante = fila["SOLICITANTE"].ToString();
                        Item.RespuestaMedioId = Util.ObtValorDBNumber(fila["RESPUESTA MEDIO ID"].ToString());
                        Item.RespuestaMedio = fila["RESPUESTA MEDIO"].ToString();
                        Item.RespuestaDireccion = fila["RESPUESTA DIRECCION"].ToString();
                        Item.RecepcionLugarId = Util.ObtValorDBNumber(fila["RECEPCION LUGAR ID"].ToString());
                        Item.RecepcionLugar = fila["RECEPCION LUGAR"].ToString();
                        Item.FechaRecepcion = fila["RECEPCION FECHA"].ToString();
                        Item.RecepcionEnvAnalistaId = Util.ObtValorDBNumber(fila["RECEPCION ENV ANALISTA ID"].ToString());
                        Item.RecepcionEnvAnalista = fila["RECEPCION ENV ANALISTA"].ToString();
                        Item.PlazoDias = fila["PLAZO DIAS"].ToString();
                        Item.DiasTranscurridos = fila["DIAS TRANSCURRIDOS"].ToString();
                        Item.FechaVencimiento = fila["Fecha Vencimiento"].ToString();
                        Item.Observacion = fila["OBSERVACION"].ToString();
                        Item.ResponsableId = Util.ObtValorDBNumber(fila["RESPONSABLE ID"].ToString());
                        Item.Responsable = fila["RESPONSABLE"].ToString();
                        Item.FacNumCliente = fila["FACT NUM CLIENTE"].ToString();
                        Item.FacCalle = fila["FACT CALLE"].ToString();
                        Item.FacCalleNumero = fila["FACT CALLE NUM"].ToString();
                        Item.FacUTMX = fila["FACT UTM X"].ToString();
                        Item.FacUTMY = fila["FACT UTM Y"].ToString();
                        Item.FacLongitud = fila["FACT LONGITUD"].ToString();
                        Item.FacLatitud = fila["FACT LATITUD"].ToString();
                        Item.FacGisId = fila["FACT GIS ID"].ToString();
                        Item.FacTipoInstalacionId = Util.ObtValorDBNumber(fila["FACT TIPO INST ID"].ToString());
                        Item.FacTipoInstalacion = fila["FACT TIPO INST"].ToString();
                        Item.FacLocalidadId = Util.ObtValorDBNumber(fila["FACT LOCALIDAD ID"].ToString());
                        Item.FacLocalidad = fila["FACT LOCALIDAD"].ToString();
                        Item.FacPropietarioId = Util.ObtValorDBNumber(fila["FACT PROPIETARIO ID"].ToString());
                        Item.FacPropietarioRut = fila["FACT PROPIETARIO RUT"].ToString();
                        Item.FacRolPropiedad = fila["SOL_FACT_ROL_PROPIEDAD"].ToString();
                        Item.TipoPropietarioId = Util.ObtValorDBNumber(fila["TIPO PROPIETARIO ID"].ToString());
                        Item.ProyFacId = Util.ObtValorDBNumber(fila["PROY FAC ID"].ToString());
                        Item.ProyId = Util.ObtValorDBNumber(fila["PROY ID"].ToString());
                        Item.ProyTipoId = Util.ObtValorDBNumber(fila["PROY TPR ID"].ToString());
                        Item.ProyTipo = fila["PROY TIPO"].ToString();
                        Item.ProyNombre = fila["PROY NOMBRE"].ToString();
                        Item.ProyEsEnvergadura = fila["PRO_ES_ENVERGADURA"].ToString() != "0";
                        Item.ProyectistaId = Util.ObtValorDBNumber(fila["PROY PROYECTISTA ID"].ToString());
                        Item.ProyectistaRut = fila["PROY PROYECTISTA RUT"].ToString();
                        Item.ProyectistaTipoId = Util.ObtValorDBNumber(fila["TIPO PROYECTISTA ID"].ToString());
                        Item.RevisionId = Util.ObtValorDBNumber(fila["REVI REVI ID"].ToString());
                        Item.AsignacionRepresentanteId = Util.ObtValorDBNumber(fila["ASIG REPRESENTANTE ID"].ToString());
                        Item.AsignacionMandanteId = Util.ObtValorDBNumber(fila["ASIG MANDANTE ID"].ToString());
                        Item.AsignacionContratistaId = Util.ObtValorDBNumber(fila["ASIG CONTRATISTA ID"].ToString());
                        Item.RecepcionObraId = Util.ObtValorDBNumber(fila["RECE OBR ID"].ToString());
                        Item.CierreObservacion = fila["CIERRE OBSERVACION"].ToString();
                        Item.CierreResptaFecha = fila["CIERRE FECHA RESPTA"].ToString();
                        Item.CierreResptaDocFecha = fila["CIERRE FECHA DCTO"].ToString();
                        Item.CierreNumDcto = fila["CIERRE NUM DCTO"].ToString();
                        Item.CierreMedioRespaldoId = Util.ObtValorDBNumber(fila["CIERRE MEDIO RESPTA ID"].ToString());
                        Item.CierreMedioRespaldo = fila["CIERRE MEDIO RESPTA"].ToString();
                        Item.CierreDireccionRespta = fila["CIERRE DIRECCION RESPTA"].ToString();
                        Item.AsignacionId = Util.ObtValorDBNumber(fila["ASIGNADOR ID"].ToString());
                        Item.OperadorId = Util.ObtValorDBNumber(fila["OPERADOR ID"].ToString());
                        Item.FechaAsignacion = fila["FECHA ASIGNACION"].ToString();
                        Item.AnalistaId = Util.ObtValorDBNumber(fila["SOL_ASIGNADA_ANALISTA_ID"].ToString());
                        Item.NumRequerimientoCRM = fila["NUM REQUERIMIENTO CRM"].ToString();
                        Item.NumRequerimientoSAR = fila["NUM REQUERIMIENTO SAR"].ToString();
                        Item.AsignacionObraId = Util.ObtValorDBNumber(fila["SOL_ASIG_OBR_ID"].ToString());
                        Item.Reclasificada = fila["RECLASIFICADA"].ToString();
                        Item.ParametroMeta = fila["PARAMETRO_META"].ToString();
                        Item.EsViaWeb = fila["SOL_ES_VIA_WEB"].ToString() == "1";
                        Item.NumInterseccion = fila["SOL_NUM_INTERSEC"].ToString();
                        Item.Contratista = fila["NOM_CON"].ToString();
                        Item.Proyectista = fila["NOM_PRY"].ToString();
                        Item.MotivoReconsideracionId = Util.ObtValorDBNumber(fila["MOT_RECON_ID"].ToString());
                        Item.MotivoReconsideracion = fila["MOT_RECON"].ToString();
                        Item.ObraId = Util.ObtValorDBNumber(fila["OBRA_ID"].ToString());
                        Item.PuedeIngEnvergadura = fila["num_envergadura"].ToString() == "0";

                        if (0 != Item.RevisionId)
                        {
                            FiltroBusqueda filtrosB = new FiltroBusqueda();
                            filtrosB.Id = Convert.ToInt32(Item.RevisionId);
                            var revisiones = BuscarRevision(filtrosB);
                            if (revisiones.Count > 0)
                            {
                                Item.DatosRevision = revisiones[0];
                            }
                        }

                        if (0 != Item.ProyId)
                        {
                            FiltroBusqueda filtrosB = new FiltroBusqueda();
                            filtrosB.Id = Convert.ToInt32(Item.ProyId);
                            Item.DatosProyecto = BuscarProyecto(filtrosB);
                        }

                        if (0 != Item.ProyFacId)
                        {
                            FiltroBusqueda filtrosB = new FiltroBusqueda();
                            filtrosB.Id = Convert.ToInt32(Item.ProyFacId);
                            Item.DatosFactibilidad = BuscarFactibilidad(filtrosB);
                        }

                        if (0 != Item.RecepcionObraId && Item.TipoId == 7)
                        {
                            FiltroBusqueda filtrosB = new FiltroBusqueda();
                            filtrosB.Id = Convert.ToInt32(Item.RecepcionObraId);
                            Item.DatosObra = BuscarObra(filtrosB);
                        }
                        if (0 != Item.ObraId && Item.TipoId == 6)
                        {
                            FiltroBusqueda filtrosB = new FiltroBusqueda();
                            filtrosB.Id = Convert.ToInt32(Item.ObraId);
                            Item.DatosObra = BuscarObra(filtrosB);
                        }

                        if (0 != Item.SolicitanteId)
                        {
                            FiltrosSolicitanteBusqueda filtrosSol = new FiltrosSolicitanteBusqueda();
                            filtrosSol.Id = Item.SolicitanteId;
                            Item.DatosSolicitante = BuscarSolicitante(filtrosSol);
                        }

                        if (0 != Item.AsignacionMandanteId)
                        {
                            FiltrosSolicitanteBusqueda filtrosSol = new FiltrosSolicitanteBusqueda();
                            filtrosSol.Id = Item.AsignacionMandanteId;
                            Item.DatosMandante = BuscarSolicitante(filtrosSol);
                        }

                        if (0 != Item.FacPropietarioId)
                        {
                            FiltrosSolicitanteBusqueda filtrosSol = new FiltrosSolicitanteBusqueda();
                            filtrosSol.Id = Item.FacPropietarioId;
                            Item.DatosPropietario = BuscarSolicitante(filtrosSol);
                        }

                        Resultado = Item;
                    }

                    if (ds.Tables.Count > 1)
                    {
                        Resultado.Planos = new List<ArchivoPlano>();
                        foreach (DataRow fila in ds.Tables[1].Rows)
                        {
                            ArchivoPlano archivoPlano = new ArchivoPlano();
                            archivoPlano.Id = fila["ID"].ToString();
                            archivoPlano.ConfigId = Convert.ToInt32(fila["ARCHIVO_INTERNAL_ID"].ToString());
                            archivoPlano.Nombre = fila["NOMBRE"].ToString();
                            archivoPlano.TipoID = Convert.ToInt32(fila["TIPO_ID"].ToString());
                            archivoPlano.Tipo = fila["TIPO"].ToString();

                            Resultado.Planos.Add(archivoPlano);
                        }
                    }
                }

                return Resultado;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<ArchivoPlano> SolicitudPlanos(FiltroBusqueda filtro)
        {
            List<ArchivoPlano> Planos = new List<ArchivoPlano>();
            OracleParameter[] miParams = new OracleParameter[3];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_sol_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_tiene_qr", OracleType.Number);



            try
            {
                miParams[1].Value = filtro.Id;
                miParams[2].Value = filtro.PlanoTieneQR ? 1 : 0;
                DataTable tbl = UtilityDB.Execute_Table(UtilityDB.MiConexion, miParams, "METODOS_SINC.solicitud_planos");

                foreach (DataRow fila in tbl.Rows)
                {
                    ArchivoPlano archivoPlano = new ArchivoPlano();
                    archivoPlano.Id = fila["ID"].ToString();
                    archivoPlano.ConfigId = Convert.ToInt32(fila["ARCHIVO_INTERNAL_ID"].ToString());
                    archivoPlano.Nombre = fila["NOMBRE"].ToString();
                    archivoPlano.TipoID = Convert.ToInt32(fila["TIPO_ID"].ToString());
                    archivoPlano.Tipo = fila["TIPO"].ToString();

                    Planos.Add(archivoPlano);
                }
                return Planos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static InspeccionObraResponse InspeccionObraRegistro(InspeccionObraRegistroRequest registroRequest, int rut)
        {
            InspeccionObraResponse response = new InspeccionObraResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_ID", OracleType.Number);
            OracleParameter ObrIdParam = new OracleParameter("P_OBR_ID", OracleType.Number);
            OracleParameter ObsParam = new OracleParameter("P_OBSERVACION", OracleType.VarChar);
            OracleParameter RutParam = new OracleParameter("P_RUT_ID", OracleType.Number);
            OracleParameter FechaParam = new OracleParameter("P_FECHA", OracleType.DateTime);
            OracleParameter LatParam = new OracleParameter("P_LAT", OracleType.VarChar);
            OracleParameter LngParam = new OracleParameter("P_LNG", OracleType.VarChar);

            try
            {
                IdParam.Direction = ParameterDirection.InputOutput;

                ObrIdParam.Value = registroRequest.ObraId;
                ObsParam.Value = Util.ObtValorDBString(registroRequest.Observacion);
                FechaParam.Value = registroRequest.Fecha;
                RutParam.Value = rut;
                LatParam.Value = Util.ObtValorDBString(registroRequest.Lat);
                LngParam.Value = Util.ObtValorDBString(registroRequest.Lng);

                oraParameters.Add(IdParam);
                oraParameters.Add(ObrIdParam);
                oraParameters.Add(ObsParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(FechaParam);
                oraParameters.Add(LatParam);
                oraParameters.Add(LngParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.guardar_ins");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static InspeccionObraResponse InspeccionObraModificar(InspeccionObraModificarRequest request, int rut)
        {
            InspeccionObraResponse response = new InspeccionObraResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_ID", OracleType.Number);
            OracleParameter ObsParam = new OracleParameter("P_OBSERVACION", OracleType.VarChar);
            OracleParameter RutParam = new OracleParameter("P_RUT_ID", OracleType.Number);
            OracleParameter FechaParam = new OracleParameter("P_FECHA", OracleType.DateTime);

            try
            {
                IdParam.Value = request.Id;
                ObsParam.Value = Util.ObtValorDBString(request.Observacion);
                FechaParam.Value = Util.ObtValorDBDate(request.Fecha);
                RutParam.Value = rut;

                oraParameters.Add(IdParam);
                oraParameters.Add(ObsParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(FechaParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_ins");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static InspeccionObraResponse InspeccionObraReagendar(InspeccionObraReagendarRequest request, int rut)
        {
            InspeccionObraResponse response = new InspeccionObraResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_ID", OracleType.Number);
            OracleParameter IdInsParam = new OracleParameter("P_INS_ID", OracleType.Number);
            OracleParameter MotivoIdParam = new OracleParameter("P_MOTIVO_ID", OracleType.Number);
            OracleParameter ObsParam = new OracleParameter("P_OBSERVACION", OracleType.VarChar);
            OracleParameter RutParam = new OracleParameter("P_RUT_ID", OracleType.Number);
            OracleParameter FechaParam = new OracleParameter("P_FECHA", OracleType.DateTime);

            try
            {
                IdParam.Direction = ParameterDirection.InputOutput;
                IdInsParam.Value = request.Id;
                MotivoIdParam.Value = Util.ObtValorDBNumber(request.MotivoId);
                ObsParam.Value = Util.ObtValorDBString(request.Observacion);
                FechaParam.Value = Util.ObtValorDBDate(request.Fecha);
                RutParam.Value = rut;

                oraParameters.Add(IdParam);
                oraParameters.Add(IdInsParam);
                oraParameters.Add(MotivoIdParam);
                oraParameters.Add(ObsParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(FechaParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.reagendar_ins");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static SolicitudCorteRegistroResponse CorteRegistro(SolicitudCorteRegistroRequest registroRequest)
        {
            SolicitudCorteRegistroResponse response = new SolicitudCorteRegistroResponse();
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_ID", OracleType.Number);
            OracleParameter SolIdParam = new OracleParameter("P_SOL_ID", OracleType.Number);

            try
            {
                IdParam.Direction = ParameterDirection.InputOutput;

                SolIdParam.Value = registroRequest.SolicitudId;

                oraParameters.Add(IdParam);
                oraParameters.Add(SolIdParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.guardar_sol_corte");
                if (IdParam.Value != DBNull.Value)
                {
                    response.Id = Convert.ToInt32(IdParam.Value.ToString());
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void SolicitudCorteAgregarAdjunto(SolicitudCorteDatosAdjunto datos)
        {
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("p_soc_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_archivo", OracleType.VarChar);
            miParams[2] = new OracleParameter("p_archivo_id", OracleType.VarChar);
            miParams[3] = new OracleParameter("p_tipo_id", OracleType.Number);


            try
            {
                miParams[0].Value = datos.SolicitudID;
                miParams[1].Value = datos.Archivo;
                miParams[2].Value = datos.ArchivoID;
                miParams[3].Value = datos.TipoID;

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.soc_agregar_adjunto");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }

    #region LISTADOS
    public class FiltrosSolicitanteBusqueda
    {
        public int Id;
        public int Rut;

        public FiltrosSolicitanteBusqueda()
        {

        }
    }

    public class FiltroBusqueda
    {
        public int EmpresaId;
        public int Id;
        public string Numero;
        public bool PlanoTieneQR;

        public FiltroBusqueda()
        {

        }
    }

    public class FiltroSolicitudBusqueda
    {
        public string AccessToken;
        public int EmpresaId;
        public int Id;
        public string Numero;
        public int TipoId;
        public string FechaIngresoDesde;
        public string FechaIngresoHasta;
        public string Direccion;
        public int LocalidadId;
        public int EstadoId;
        public int Rut;

        public int PaginaTamano;
        public int PaginaNumero;

        public FiltroSolicitudBusqueda()
        {

        }
    }

    public class DatosSolicitud
    {
        public int Id;
        public int EmpresaId;
        public string Empresa;
        public string Numero;
        public int EstadoId;
        public string Estado;
        public string FechaDigitacion;
        public int TipoId;
        public string Tipo;
        public int SolicitanteId;
        public string Solicitante;
        public int RespuestaMedioId;
        public string RespuestaMedio;
        public string RespuestaDireccion;
        public int RecepcionLugarId;
        public string RecepcionLugar;
        public string FechaRecepcion;
        public int RecepcionEnvAnalistaId;
        public string RecepcionEnvAnalista;
        public string PlazoDias;
        public string DiasTranscurridos;
        public string FechaVencimiento;
        public string Observacion;
        public int ResponsableId;
        public string Responsable;
        public string FacNumCliente;
        public string FacCalle;
        public string FacCalleNumero;
        public string FacUTMX;
        public string FacUTMY;
        public string FacLongitud;
        public string FacLatitud;
        public string FacGisId;
        public int FacTipoInstalacionId;
        public string FacTipoInstalacion;
        public int FacLocalidadId;
        public string FacLocalidad;
        public int FacPropietarioId;
        public string FacPropietarioRut;
        public string FacRolPropiedad;
        public int TipoPropietarioId;
        public int ProyFacId;
        public int ProyId;
        public int ProyTipoId;
        public string ProyTipo;
        public string ProyNombre;
        public bool ProyEsEnvergadura;
        public int ProyectistaId;
        public string ProyectistaRut;
        public int ProyectistaTipoId;
        public int RevisionId;
        public int AsignacionRepresentanteId;
        public int AsignacionMandanteId;
        public int AsignacionContratistaId;
        public int RecepcionObraId;
        public string CierreObservacion;
        public string CierreResptaFecha;
        public string CierreResptaDocFecha;
        public string CierreNumDcto;
        public int CierreMedioRespaldoId;
        public string CierreMedioRespaldo;
        public string CierreDireccionRespta;
        public int AsignacionId;
        public int OperadorId;
        public string FechaAsignacion;
        public int AnalistaId;
        public string NumRequerimientoCRM;
        public string NumRequerimientoSAR;
        public int AsignacionObraId;
        public string Reclasificada;
        public string ParametroMeta;
        public bool EsViaWeb;
        public string NumInterseccion;
        public string Contratista;
        public string Proyectista;
        public int MotivoReconsideracionId;
        public string MotivoReconsideracion;
        public int ObraId;
        public bool PuedeIngEnvergadura;
        public List<ArchivoPlano> Planos;

        public DatosResultadoObra DatosObra;
        public DatosResultadoProyecto DatosProyecto;
        public DatosResultadoRevision DatosRevision;
        public DatosResultadoFactibilidad DatosFactibilidad;
        public SolicitanteDatos DatosSolicitante;
        public SolicitanteDatos DatosMandante;
        public SolicitanteDatos DatosPropietario;

        public DatosSolicitud()
        {

        }
    }

    public class DatosResultadoFactibilidad
    {
        public int Id;
        public int EmpresaId;
        public int SolicitudId;
        public string Numero;
        public string Calle;
        public string CalleNumero;
        public string Localidad;
        public string Materia;
        public string Tipo;
        public string NumeroVivienda;
        public string FVencimiento;

        public DatosResultadoFactibilidad()
        {

        }
    }

    public class DatosResultadoRevision
    {
        public int Id;
        public int EmpresaId;
        public int SolicitudId;
        public string Numero;
        public string Responsable;
        public string FechaRespuesta;
        public string FechaCierreRevision;

        public int ProyectoId;
        public string ProyectoNumero;
        public string ProyectoNombre;
        public int ProyectoTipoId;
        public string ProyectoTipo;
        public string ProyectoNumFactibilidad;
        public string ProyectoEstado;
        public string ProyectoEstadoID;
        public string ProyectoCalle;
        public string ProyectoCalleNum;
        public string ProyectoLocalidad;
        public string ProyectoFacID;
        public string ProyectoDias;

        public int RevAntSolicitudId;
        //public SolicitanteDatos solicitante;

        public DatosResultadoRevision()
        {

        }
    }

    public class DatosResultadoProyecto
    {
        public int Id;
        public int EmpresaId;
        public int SolicitudId;
        public string Numero;
        public string Nombre;
        public int TipoId;
        public string Tipo;
        public string NumFactibilidad;
        public string Estado;
        public string EstadoID;
        public string Calle;
        public string CalleNum;
        public string Localidad;
        public int FactibilidadId;
        public string Dias;
        public string Envergadura;

        public SolicitanteDatos solicitante;

        public DatosResultadoProyecto()
        {

        }
    }

    public class DatosResultadoObra
    {
        public int Id;
        public int EmpresaId;
        public int SolicitudId;
        public int FactibilidadId;
        public string Numero;
        public string ObservacionPreChequeo;
        public string Responsable;
        public string Nombre;
        public string FechaDigitacion;
        public string ProyectoIDAP;
        public string ProyectoIDAS;
        public string ResponsableCierre;
        public string FechaDigitacionCierre;
        public string AporteAP;
        public string AporteAS;
        public string ValoracionAP;
        public string ValoracionAS;
        public string Camaras;
        public string NumGrifos;
        public string Arranque;
        public string Medidor;
        public string NumValvulas;
        public string UD;
        public string Estado;
        public string EstadoID;
        public string Localidad;

        public string ProyectoNombre;
        public string ProyectoNumero;
        public int ProyectoTipoId;
        public string Calle;
        public string CalleNumero;
        public string FacNumero;
        public string Contratista;
        public string ItoDesignado;

        public SolicitanteDatos Mandante;

        public List<DatosHistorialVisitas> HistorialVisitas;
        public List<DatosHistorialCortes> HistorialCortes;

        public DatosResultadoObra()
        {

        }
    }

    public class DatosHistorialVisitas
    {
        public string FSolicitud;
        public string FConfirmada;
        public string Resultado;
        public string Motivo;
    }

    public class DatosHistorialCortes
    {
        public string FSolicitud;
        public string FConfirmada;
        public string Resultado;
        public string Motivo;
    }

    public class DatosTipo
    {
        public int Id;
        public string Descripcion;

        public DatosTipo()
        {

        }
    }

    public class SolicitudIngresoRevisionProyectoRequest
    {
        public int Id;
        public int EmpresaId;
        public int ProyectoTipoId;
        public string ProyectoNombre;
        public int ProyectistaId;
        public int FactibilidadId;
        public SolicitanteDatos Solicitante;
        public string Comentario;
        public int PadreId;
    }

    public class SolicitudRevisionProyectoRequest
    {
        public int Id;
        public int EmpresaId;
        public int RevisionId;
        public int ProyectoId;
        public int ProyectoTipoId;
        public string ProyectoNombre;
        public int ProyectistaId;
        public int FactibilidadId;
        public SolicitanteDatos Solicitante;
        public string Comentario;
        public int PadreId;
    }

    public class SolicitudReconsideracionProyectoRequest
    {
        public int Id;
        public int EmpresaId;
        public int ProyectoTipoId;
        public string ProyectoNombre;
        public int ProyectistaId;
        public int FactibilidadId;
        public int ProyectoId;
        public int MotivoId;
        public SolicitanteDatos Solicitante;
        public string Comentario;
        public bool? EsEnvergadura;
        public int PadreId;
    }

    public class SolicitudAsignacionITORequest
    {
        public int Id;
        public int EmpresaId;
        public int ProyectoId;
        public int ContratistaId;
        public int FactibilidadId;
        public SolicitanteDatos Solicitante;
        public SolicitanteDatos Mandante;
        public string Comentario;
    }

    public class SolicitudRecepcionObraRequest
    {
        public int Id;
        public int EmpresaId;
        public int ObraId;
        public int FactibilidadId;
        public SolicitanteDatos Solicitante;
        public string Comentario;
        public int PadreId;
    }

    public class InspeccionObraRegistroRequest
    {
        public string AccessToken;
        public int ObraId;
        public string Observacion;
        public string Fecha;
        public string Lat;
        public string Lng;
    }

    public class InspeccionObraModificarRequest
    {
        public int Id;
        public string AccessToken;
        public string Observacion;
        public string Fecha;
    }

    public class InspeccionObraReagendarRequest
    {
        public int Id;
        public string AccessToken;
        public int MotivoId;
        public string Observacion;
        public string Fecha;
    }

    public class SolicitudFactibilidadRequest
    {
        public int Id;
        public int EmpresaId;
        public string RolPropiedad;
        public SolicitanteDatos Propietario;
        public SolicitanteDatos Solicitante;
        public int NumCliente;
        public string Calle;
        public string CalleNumero;
        public string UTMX;
        public string UTMY;
        //public int TipoInsId;
        public string GisId;
        public int LocalidadId;
        public string Localidad;
        public string NumIntersec;
        public int PadreId;
        public List<int> EliminarAdjIDs;
    }

    public class InspeccionObraResponse
    {
        public int Id;
    }

    public class SolicitudCorteRegistroRequest
    {
        public string AccessToken;
        public int SolicitudId;
        public Archivo ArchivoFactura;
        public Archivo ArchivoCroquis;
        public Archivo ArchivoCertificado;
        public Archivo ArchivoEsquema;
        public Archivo ArchivoCuadrilla;
        public Archivo ArchivoEquipos;
        public Archivo ArchivoPlanB;
    }

    public class SolicitudCorteRegistroResponse
    {
        public int Id;
    }

    public class SolicitudResponse
    {
        public int Id;
        public string Numero;
        public string AccessToken;
    }

    public class SolicitanteDatos
    {
        public bool EsEmpresa;
        public int Rut;
        public string Dv;
        public string Nombre;
        public string Giro;
        public string ApellidoPat;
        public string ApellidoMat;
        public string Email;
        public string Calle;
        public string NroMunicipal;
        public string Comuna;
        public string Ciudad;
        public int ComunaId;
        public int CiudadId;
        public string Celular;
        public string Telefono;

        public int ContactoRut;
        public string ContactoDv;
        public string ContactoNombre;
        public string ContactoApellidoPat;
        public string ContactoApellidoMat;
        public string ContactoCelular;
        public string ContactoTelefono;
        public string ContactoEmail;

    }

    public class ListarSolicitudAdjuntoConfigResponse
    {
        public Status Status;
        public List<SolicitudAdjuntoConfigCheckList> Adjuntos;
        public ListarSolicitudAdjuntoConfigResponse()
        {

        }
    }

    public class ListarSolicitudAdjuntosResponse
    {
        public Status Status;
        public List<Archivo> Adjuntos;
        public ListarSolicitudAdjuntosResponse()
        {

        }
    }

    public class ListarMotivoAdjuntoConfigResponse
    {
        public Status Status;
        public List<MotivoReconsideracionConfig> Adjuntos;
        public ListarMotivoAdjuntoConfigResponse()
        {

        }
    }

    public class SolicitudAdjuntoConfigCheckList
    {
        public int Id;
        public int TipoId;
        public string Codigo;
        public string Descripcion;
        public bool Requerido;
        public Archivo Archivo;
        public SolicitudAdjuntoConfigCheckList()
        {
        }
    }

    public class MotivoReconsideracionConfig
    {
        public int Id;
        public int TipoId;
        public string Codigo;
        public string Descripcion;
        public bool Requerido;
        public Archivo Archivo;

        public MotivoReconsideracionConfig()
        {
        }
    }

    public class DatosProyectistaRevision
    {
        public int ProyectoID;
        public int RevisionID;
        public string ProyectoNumero;
        public string RevisionNumero;
        public string Responsable;

        public DatosProyectistaRevision()
        {
        }
    }

    public class SolitudAdjuntoResultado
    {
        private string id;
        public string Etiqueta;
        public string Nombre;
        public string Url;
        public int TipoId;

        public string Id
        {
            get
            {
                if (!String.IsNullOrEmpty(id))
                    return EncryptUtil.ConvertStringToHex(id, System.Text.Encoding.Unicode);
                else
                    return id;
            }
            set
            {
                id = value;
            }
        }
    }

    public class DatosSolicitudResultado
    {
        public int Id;
        public string Num;
        public string Tipo;
        public int TipoId;
        public string Estado;
        public string Localidad;
        public string Calle;
        public string CalleNum;
        public string FRecepcion;
        public string FPlazo;
        public int InspId;
        public int SolCorteId;
        public int ObraId;
        public int ObraEstadoId;
        public bool PuedeIngIns;
        public bool PuedeIngSolCorte;
        public bool TieneAdj;
        public bool TienePlanos;
        public int EntidadEstadoId;
        public int ResultadoId;
        public bool PuedeReingresar;
        public string EntidadEstado;
        public List<SolitudAdjuntoResultado> Adjuntos;

        public DatosSolicitudResultado()
        {
        }
    }
    public class SolicitudCorteDatosAdjunto
    {
        public int SolicitudID;
        public string Archivo;
        public string ArchivoID;
        public int TipoID;

        public SolicitudCorteDatosAdjunto()
        {

        }
    }

    public class ItoInsAprobacionRequest
    {
        public int InspeccionID;
        public bool Aprobada;
        public int RechazoMotivoID;
        public string RechazoObs;

        public ItoInsAprobacionRequest()
        {

        }
    }

    public class ItoInspeccionesRequest
    {
        public int ObraID;

        public ItoInspeccionesRequest()
        {

        }
    }

    public class ItoBuscarObrasRequest
    {
        public int EmpresaID;
        public int Numero;
        public string FDesde;
        public string FHasta;
        public string Direccion;

        public ItoBuscarObrasRequest()
        {

        }
    }

    #endregion
}