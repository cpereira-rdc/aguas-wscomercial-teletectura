using AguasAraucaniaSoporte;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Text;
using System.Web;

namespace SINC
{
    /// <summary>
    /// Summary description for Class1
    /// </summary>
    public class Proyectista
    {
        public static LoginResponse Login(string Usuario, string Password, LoginRequest request)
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ProyectistaLogin", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response = SINC.Login.LoginProyectista(request);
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

        public static ListarIngenierosProyectistasSINCdos Listar(string Usuario,
                                                                string Password,
                                                                int EmpresaID,
                                                                string Rut,
                                                                string Apellido,
                                                                int LocalidadID,
                                                                int NumeroPagina,
                                                                int TamanoPagina)
        {

            #region Declaration
            OracleConnection myConnection = null;
            ListarIngenierosProyectistasSINCdos objListarproyectistasSINCResult = new ListarIngenierosProyectistasSINCdos();
            OracleDataReader dr = null;
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Statuslist objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            ArrayList arrComunas = new ArrayList();
            ListarIngenierosProyectistasSINC20 objListarIngenierosProyectistasSINC;
            int Total_Pagina = 0;
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "TipoClientesSINC20", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                cmd.CommandText = "METODOS_SINC.LISTADOPROYECTISTA";
                cmd.CommandType = CommandType.StoredProcedure;
                #endregion
                #region Set Parameter
                OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
                p_cur.Direction = ParameterDirection.Output;

                OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
                p_empresa.Direction = ParameterDirection.Input;
                p_empresa.Value = EmpresaID;

                OracleParameter p_apellido = cmd.Parameters.Add("p_apellido", OracleType.VarChar, 255);
                p_apellido.Direction = ParameterDirection.Input;
                p_apellido.Value = Apellido;

                OracleParameter p_tipo_solicitud = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
                p_tipo_solicitud.Direction = ParameterDirection.Input;
                p_tipo_solicitud.Value = Rut;

                OracleParameter p_estado = cmd.Parameters.Add("p_loc_id", OracleType.Number);
                p_estado.Direction = ParameterDirection.Input;
                p_estado.Value = LocalidadID;

                OracleParameter p_numero_pagina = cmd.Parameters.Add("p_numero_pagina", OracleType.Number);
                p_numero_pagina.Direction = ParameterDirection.Input;
                p_numero_pagina.Value = NumeroPagina;

                OracleParameter p_tamano_pagina = cmd.Parameters.Add("p_tamano_pagina", OracleType.Number);
                p_tamano_pagina.Direction = ParameterDirection.Input;
                p_tamano_pagina.Value = TamanoPagina;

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
                objStatus = new Statuslist();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                #endregion
                #region Loop
                while (dr.Read())
                {
                    objListarIngenierosProyectistasSINC = new ListarIngenierosProyectistasSINC20();
                    objListarIngenierosProyectistasSINC.Nombre = dr["pry_nombre"].ToString();
                    objListarIngenierosProyectistasSINC.ApellidoPaterno = dr["pry_apellido_pat"].ToString();
                    objListarIngenierosProyectistasSINC.ApellidoMaterno = dr["pry_apellido_mat"].ToString();
                    objListarIngenierosProyectistasSINC.Rut = dr["pry_rut"].ToString();
                    objListarIngenierosProyectistasSINC.Direccion = dr["pry_direccion"].ToString();
                    objListarIngenierosProyectistasSINC.Profesion = dr["pry_profesion"].ToString();
                    objListarIngenierosProyectistasSINC.Universidad = dr["pry_universidad"].ToString();
                    objListarIngenierosProyectistasSINC.Telefono = dr["pry_telefono"].ToString();
                    objListarIngenierosProyectistasSINC.Email = dr["pry_email"].ToString();
                    objListarIngenierosProyectistasSINC.Aprobado = dr["pry_aprobado"].ToString();
                    Total_Pagina = Convert.ToInt32(dr["TOTAL_PAGINAS"].ToString());

                    arrComunas.Add(objListarIngenierosProyectistasSINC);
                }
                #endregion
                #region Set objLeeComunasResult
                objStatus.CantidadPaginas = Total_Pagina;
                objListarproyectistasSINCResult.Status = objStatus;
                objListarproyectistasSINCResult.ListarIngenierosProyectistasSINC20 = (ListarIngenierosProyectistasSINC20[])arrComunas.ToArray(typeof(ListarIngenierosProyectistasSINC20));
                #endregion
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarproyectistasSINCResult, 62), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                #region Close Reader
                dr.Close();
                #endregion
                return objListarproyectistasSINCResult;
            }
            catch (Exception ex)
            {
                try
                {
                    #region Set objStatus
                    objStatus = new Statuslist();
                    objStatus.isOK = false;
                    objStatus.Mensaje = Util.MostrarErrorUsuario(ex);
                    objStatus.TokenSoporte = Token;
                    #endregion
                    #region Set objLeeComunasResult
                    objListarproyectistasSINCResult.Status = objStatus;
                    objListarproyectistasSINCResult.ListarIngenierosProyectistasSINC20 = null;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarproyectistasSINCResult, 62), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return objListarproyectistasSINCResult;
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

        public static RegistrarIngenieroProyectistados Registro(string Usuario,
                                                                string Password,
                                                                string EmpresaID,
                                                                string Nombre,
                                                                string Universidad,
                                                                string ApellidoPaterno,
                                                                string Rut,
                                                                string DigitoRut,
                                                                string ApellidoMaterno,
                                                                string Telefono,
                                                                string Direccion,
                                                                string Email,
                                                                //string Profesion,
                                                                string Localidades,
                                                                string Calle,
                                                                string NumeroMunicipal,
                                                                string Ciudad,
                                                                string Comuna,
                                                                string Nacionalidad,
                                                                string Celular,
                                                                int EsProfesional,
                                                                string NumCredencial,
                                                                string FechaEmision,
                                                                string FechaVencimiento,
                                                                int TipoID,
                                                                int ProfesionID
                                                                ) {
            #region Declaration
            OracleConnection myConnection = null;
            RegistrarIngenieroProyectistados objRegistrarIngenieroProyectistadosResult = new RegistrarIngenieroProyectistados();
            string Token = Guid.NewGuid().ToString();
            Usuario objUsuario;
            Status objStatus;
            int LogID = 0;
            TimeSpan Runtime;
            long DateTimeStart = DateTime.Now.Ticks;
            int UsuarioID = 0;
            string id_proyectista = "";
            #endregion
            try
            {
                #region Insertar Log
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                #region Ingreso Proyectista
                #region Set OracleCommand
                OracleCommand cmd = myConnection.CreateCommand();
                cmd.CommandText = "METODOS_SINC.REGISTRO_INGENIERO_PROYECTISTA";
                cmd.CommandType = CommandType.StoredProcedure;
                #endregion
                #region Set Parameter

                OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.VarChar, 4000);
                OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 4000);
                OracleParameter p_universidad = cmd.Parameters.Add("p_universidad", OracleType.VarChar, 4000);
                OracleParameter p_apellidopaterno = cmd.Parameters.Add("p_apellidopaterno", OracleType.VarChar, 4000);
                OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 4000);
                OracleParameter p_apellidomaterno = cmd.Parameters.Add("p_apellidomaterno", OracleType.VarChar, 4000);
                OracleParameter p_telefono = cmd.Parameters.Add("p_telefono", OracleType.VarChar, 4000);
                OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 4000);
                OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 4000);
                //OracleParameter p_profesion = cmd.Parameters.Add("p_profesion", OracleType.VarChar, 4000);
                OracleParameter p_profesion_id = cmd.Parameters.Add("p_profesion_id", OracleType.Number);
                OracleParameter p_digito = cmd.Parameters.Add("p_digito", OracleType.VarChar, 4000);
                OracleParameter p_localidades = cmd.Parameters.Add("p_localidades", OracleType.VarChar, 4000);
                OracleParameter p_calle = cmd.Parameters.Add("p_calle", OracleType.VarChar, 4000);
                OracleParameter p_numeromunicipal = cmd.Parameters.Add("p_numeromunicipal", OracleType.VarChar, 4000);
                OracleParameter p_ciudad = cmd.Parameters.Add("p_ciudad", OracleType.VarChar, 4000);
                OracleParameter p_comuna = cmd.Parameters.Add("p_comuna", OracleType.VarChar, 4000);

                OracleParameter p_nacionalidad = cmd.Parameters.Add("p_nacionalidad", OracleType.VarChar, 4000);
                OracleParameter p_celular = cmd.Parameters.Add("p_celular", OracleType.VarChar, 4000);
                OracleParameter p_es_profesional = cmd.Parameters.Add("p_es_profesional", OracleType.Number);
                OracleParameter p_num_credencial = cmd.Parameters.Add("p_num_credencial", OracleType.VarChar, 4000);
                OracleParameter p_fecha_emision = cmd.Parameters.Add("p_fecha_emision", OracleType.DateTime);
                OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
                OracleParameter p_tipo_id = cmd.Parameters.Add("p_tipo_id", OracleType.Number);

                OracleParameter p_id_proyectista = cmd.Parameters.Add("p_id_solicitud", OracleType.VarChar, 4000);
                OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
                OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

                p_empresa.Direction = ParameterDirection.Input;
                p_nombre.Direction = ParameterDirection.Input;
                p_universidad.Direction = ParameterDirection.Input;
                p_apellidopaterno.Direction = ParameterDirection.Input;
                p_rut.Direction = ParameterDirection.Input;
                p_apellidomaterno.Direction = ParameterDirection.Input;
                p_telefono.Direction = ParameterDirection.Input;
                p_direccion.Direction = ParameterDirection.Input;
                p_email.Direction = ParameterDirection.Input;
                p_profesion_id.Direction = ParameterDirection.Input;
                p_digito.Direction = ParameterDirection.Input;
                p_localidades.Direction = ParameterDirection.Input;

                p_id_proyectista.Direction = ParameterDirection.Output;
                p_is_ok.Direction = ParameterDirection.Output;
                p_mensaje.Direction = ParameterDirection.Output;

                p_empresa.Value = EmpresaID;
                p_nombre.Value = Nombre;
                p_universidad.Value = Universidad;
                p_apellidopaterno.Value = ApellidoPaterno;
                p_rut.Value = Rut;
                p_digito.Value = DigitoRut;
                p_apellidomaterno.Value = ApellidoMaterno;
                p_telefono.Value = String.IsNullOrEmpty(Telefono) ? String.Empty : (Object)Telefono;
                p_direccion.Value = Direccion;
                p_email.Value = Email;
                //p_profesion.Value = Profesion;
                p_profesion_id.Value = ProfesionID == 0 ? OracleNumber.Null : (Object)ProfesionID;
                p_localidades.Value = Localidades;
                p_calle.Value = Calle;
                p_numeromunicipal.Value = String.IsNullOrEmpty(NumeroMunicipal) ? String.Empty : (Object)NumeroMunicipal;
                p_ciudad.Value = Ciudad;
                p_comuna.Value = Comuna;

                p_nacionalidad.Value = Nacionalidad;
                p_celular.Value = String.IsNullOrEmpty(Celular) ? String.Empty : (Object)Celular;
                p_es_profesional.Value = EsProfesional == 1 ? 1 : 0;
                p_num_credencial.Value = String.IsNullOrEmpty(NumCredencial) ? String.Empty : (Object)NumCredencial;
                p_fecha_emision.Value = String.IsNullOrEmpty(FechaEmision) ? OracleDateTime.Null : (Object)FechaEmision;
                p_fecha_vencimiento.Value = String.IsNullOrEmpty(FechaVencimiento) ? OracleDateTime.Null : (Object)FechaVencimiento;
                p_tipo_id.Value = TipoID == 0 ? OracleNumber.Null : (Object)TipoID;

                #endregion
                #region Ejecuta ExecuteNonQuery
                cmd.ExecuteNonQuery();
                #endregion
                #region Check isOK
                if (p_is_ok.Value.ToString() == "0")
                {
                    throw new System.Exception(p_mensaje.Value.ToString());
                }
                id_proyectista = p_id_proyectista.Value.ToString();
                objRegistrarIngenieroProyectistadosResult.AccessToken = SINC.Login.GenerarAccessToken(Rut.ToString(), id_proyectista.ToString(), Convert.ToInt32(EmpresaID));
                #endregion
                #endregion
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = p_mensaje.Value.ToString();

                #endregion
                #region Set objModificarRegistroClienteResult
                objRegistrarIngenieroProyectistadosResult.Status = objStatus;
                objRegistrarIngenieroProyectistadosResult.Id_Proyectista = id_proyectista;
                #endregion
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarIngenieroProyectistadosResult, objRegistrarIngenieroProyectistadosResult.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
                #endregion
                return objRegistrarIngenieroProyectistadosResult;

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
                    objRegistrarIngenieroProyectistadosResult.Status = objStatus;
                    objRegistrarIngenieroProyectistadosResult.Id_Proyectista = id_proyectista;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarIngenieroProyectistadosResult, objRegistrarIngenieroProyectistadosResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                    }
                    #endregion
                }
                catch (Exception ex2)
                {
                    Utility.SendEmailError(ex2);
                }
                return objRegistrarIngenieroProyectistadosResult;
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

        public static ProyectistaEditarResponse Editar(string Usuario, string Password, ProyectistaEditarRequest request)
        {
            #region Declaration
            ProyectistaEditarResponse response = new ProyectistaEditarResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "EditarProyectistaDatos", Tool.SerializeObject(request, request.GetType()), 0);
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
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(1, request.AccessToken);
                #endregion

                Modificar(request.Datos);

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

        public static ProyectistaDatosResponse ObtenerDatos(string Usuario, string Password, ProyectistaDatosRequest request)
        {
            #region Declaration
            ProyectistaDatosResponse response = new ProyectistaDatosResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ObtenerDatosProyectista", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(1, request.AccessToken);
                #endregion

                response.Datos = Obtener(accessTokenValidationResponse.id);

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

        public static SINC.ListarProfesionResponse ListarProfesiones(string Usuario, string Password)
        {
            #region Declaration
            OracleConnection myConnection = null;
            SINC.ListarProfesionResponse objResponse = new SINC.ListarProfesionResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ProfesionesProyectistaSINC20", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                cmd.CommandText = "METODOS_SINC.LISTAR_PRY_PROFESION";
                cmd.CommandType = CommandType.StoredProcedure;
                #endregion
                #region Set Parameter
                OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
                p_cur.Direction = ParameterDirection.Output;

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
                objResponse.Profesiones = new List<Profesion>();
                while (dr.Read())
                {
                    var profesion = new Profesion();
                    profesion.Id = Convert.ToInt32(dr["ID"]);
                    profesion.Codigo = dr["CODIGO"].ToString();
                    profesion.Descripcion = dr["DESCRIPCION"].ToString();
                   
                    objResponse.Profesiones.Add(profesion);
                }
                #endregion
                objResponse.Status = objStatus;
                #region Actualizar Log
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, objResponse.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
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
                    objResponse.Profesiones = null;
                    #endregion
                    #region Actualizar Log
                    if (LogID > 0)
                    {
                        Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                        Tool.ActualizarLog(LogID, Tool.SerializeObject(objResponse, objResponse.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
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

        public static ProyectistaDatosAdjuntoResponse AgregarDatosAdjunto(string Usuario, string Password, ProyectistaEditarDatosRequest<ProyectistaDatosAdjunto> request)
        {
            #region Declaration
            ProyectistaDatosAdjuntoResponse response = new ProyectistaDatosAdjuntoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ProyectistaAgregarDatosAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(1, request.AccessToken);
                #endregion

                AgregarAdjunto(request.Datos);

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

        public static Status CambiarEstadoProyectista(string Usuario, string Password, int ProyectistaID, int EstadoID)
        {
            #region Declaration
            Status response = new Status();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "CambiarEstadoProyectista", Tool.GetParametros(HttpContext.Current.Request), 0);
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

                CambiarEstado(ProyectistaID, EstadoID);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";
                #endregion
                response = objStatus;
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
                    response = objStatus;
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

        public static ProyectistaCertificadoResponse ProyectistaCertificado(string Usuario, string Password, int ContratistaID)
        {
            #region Declaration
            ProyectistaCertificadoResponse response = new ProyectistaCertificadoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaCertificado", Tool.GetParametros(HttpContext.Current.Request), 0);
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

                response.bytes = Encoding.ASCII.GetBytes("Prueba");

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

        public static DatosResponse<DatosResultadoProyectistaBusqueda> Buscar(string Usuario, string Password, FiltrosProyectistaBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosResultadoProyectistaBusqueda> response = new DatosResponse<DatosResultadoProyectistaBusqueda>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ProyectistaBuscar", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Datos = Buscar(filtros);

                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = true;
                objStatus.TokenSoporte = Token;
                objStatus.Mensaje = "";
                #endregion
                if (response.Datos.Count == 0)
                {
                    objStatus.isOK = false;
                    objStatus.Mensaje = "No se encontraron proyectistas";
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
        private static ProyectistaDatos Obtener(int Id)
        {
            ProyectistaDatos response = new ProyectistaDatos();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[2];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("P_PRY_ID", OracleType.Number);
            miParams[1].Value = Id;
            try
            {
                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.obt_pry_proyectista");
                if (miDrd.HasRows)
                {
                    miDrd.Read();
                    response.Id = Convert.ToInt32(miDrd["PRY_ID"].ToString());
                    response.Nombre = miDrd["PRY_NOMBRE"].ToString();
                    response.Direccion = miDrd["PRY_DIRECCION"].ToString();
                    response.ApellidoPat = miDrd["PRY_APELLIDO_PAT"].ToString();
                    response.ApellidoMat = miDrd["PRY_APELLIDO_MAT"].ToString();
                    response.Universidad = miDrd["PRY_UNIVERSIDAD"].ToString();
                    response.Rut = miDrd["PRY_RUT"].ToString();
                    response.Dv = miDrd["PRY_DV"].ToString();
                    response.Telefono = miDrd["PRY_TELEFONO"].ToString();
                    response.Email = miDrd["PRY_EMAIL"].ToString();
                    response.EmpresaId = Convert.ToInt32(miDrd["PRY_EMPRESA_ID"].ToString());
                    response.Calle = miDrd["PRY_CALLE"].ToString();
                    response.NroMunicipal = miDrd["PRY_NRO_MUNICIPAL"].ToString();
                    response.Comuna = miDrd["PRY_COMUNA"].ToString();
                    response.Ciudad = miDrd["PRY_CIUDAD"].ToString();
                   
                    response.Nacionalidad = miDrd["PRY_NACIONALIDAD"].ToString();
                    response.Celular = miDrd["PRY_CELULAR"].ToString();
                    response.EsProfesional = miDrd["PRY_ES_PROFESIONAL"].ToString() == "1";
                    response.NumCredencial = miDrd["PRY_NUM_CREDENCIAL"].ToString();
                    response.FechaEmision = miDrd["PRY_FECHA_EMISION"].ToString();
                    response.FechaVencimiento = miDrd["PRY_FECHA_VENCIMIENTO"].ToString();
                    response.InstaladorId = miDrd["PRY_INSTALADOR_DTP_ID"].ToString();
                    response.InstaladorTipo = miDrd["INSTALADOR"].ToString();
                    response.Timestamp = miDrd["PRY_TIMESTAMP"].ToString();
                    response.ProfesionId = miDrd["PRY_PROFESION_ID"].ToString();
                    response.Profesion = miDrd["PROFESION"].ToString();

                    response.EstadoId = Convert.ToInt32(miDrd["ESTADO_ID"].ToString());
                    response.Estado = miDrd["ESTADO"].ToString();
                    response.EstadoObs = miDrd["ESTADO_OBSERVACION"].ToString();
                    response.EstadoFecha = miDrd["ESTADO_FECHA"].ToString();
                    response.RechazoMotivo = miDrd["ESTADO_RECHAZO_MOTIVO"].ToString();
                    response.EstadoResponsable = miDrd["ESTADO_RESPONSABLE"].ToString();
                    response.EstadoResponsableId = miDrd["ESTADO_RESPONSABLE_ID"].ToString();

                    if (!String.IsNullOrEmpty(miDrd["PRY_CEDULA_ID"].ToString()))
                    {
                        response.ArchivoCedula = new Archivo() { Id = miDrd["PRY_CEDULA_ID"].ToString(), Nombre = miDrd["PRY_CEDULA"].ToString() };
                    }

                    if (!String.IsNullOrEmpty(miDrd["PRY_CERT_TITULO_ID"].ToString()))
                    {
                        response.ArchivoCertificadoTitulo = new Archivo() { Id = miDrd["PRY_CERT_TITULO_ID"].ToString(), Nombre = miDrd["PRY_CERT_TITULO"].ToString() };
                    }

                    if (!String.IsNullOrEmpty(miDrd["PRY_CREDENCIAL_SISS_ID"].ToString()))
                    {
                        response.ArchivoCredencialSISS = new Archivo() { Id = miDrd["PRY_CREDENCIAL_SISS_ID"].ToString(), Nombre = miDrd["PRY_CREDENCIAL_SISS"].ToString() };
                    }

                    if (!String.IsNullOrEmpty(miDrd["PRY_CERT_AWS_ID"].ToString()) && Convert.ToInt32(miDrd["PRY_CERT_TIENE_DEC"].ToString()) > 0)
                    {
                        response.ArchivoCertificado = new Archivo() { Id = miDrd["PRY_CERT_AWS_ID"].ToString(), Nombre = "Certificado.pdf" };
                    }

                    response.Localidades = LocalidadProyectista.Listar(response.Id);

                }

                return response;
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

        private static void Modificar(ProyectistaEditar datos) {
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_PRY_ID", OracleType.Number);
            OracleParameter TelefonoParam = new OracleParameter("P_PRY_TELEFONO", OracleType.VarChar);
            OracleParameter EmailParam = new OracleParameter("P_PRY_EMAIL", OracleType.VarChar);
            OracleParameter CalleParam = new OracleParameter("P_PRY_CALLE", OracleType.VarChar);
            OracleParameter NroMunicipalParam = new OracleParameter("P_PRY_NRO_MUNICIPAL", OracleType.VarChar);
            OracleParameter ComunaParam = new OracleParameter("P_PRY_COMUNA", OracleType.Number);
            OracleParameter CiudadParam = new OracleParameter("P_PRY_CIUDAD", OracleType.Number);
            OracleParameter CelularParam = new OracleParameter("P_PRY_CELULAR", OracleType.VarChar);
            OracleParameter EsProfesionalParam = new OracleParameter("P_PRY_ES_PROFESIONAL", OracleType.Number);
            OracleParameter UniversidadParam = new OracleParameter("P_PRY_UNIVERSIDAD", OracleType.VarChar);
            OracleParameter NumCredencialParam = new OracleParameter("P_PRY_NUM_CREDENCIAL", OracleType.VarChar);
            OracleParameter FechaEmisionParam = new OracleParameter("P_PRY_FECHA_EMISION", OracleType.DateTime);
            OracleParameter FechaVencimientoParam = new OracleParameter("P_PRY_FECHA_VENCIMIENTO", OracleType.DateTime);
            OracleParameter InstaladorIdParam = new OracleParameter("P_PRY_INSTALADOR_DTP_ID", OracleType.Number);
            OracleParameter ProfesionIdParam = new OracleParameter("P_PRY_PROFESION_ID", OracleType.Number);
            OracleParameter LocalidadesParam = new OracleParameter("P_PRY_LOCALIDAD_IDS", OracleType.VarChar);
            OracleParameter NacionalidadParam = new OracleParameter("P_PRY_NACIONALIDAD", OracleType.VarChar);

            try
            {
                //Asignar Valores
                IdParam.Value = datos.Id;
                TelefonoParam.Value = (String.IsNullOrEmpty(datos.Telefono)) ? string.Empty : (object)datos.Telefono;
                EmailParam.Value = (String.IsNullOrEmpty(datos.Email)) ? string.Empty : (object)datos.Email;
                CalleParam.Value = (String.IsNullOrEmpty(datos.Calle)) ? string.Empty : (object)datos.Calle;
                NroMunicipalParam.Value = (String.IsNullOrEmpty(datos.NroMunicipal)) ? string.Empty : (object)datos.NroMunicipal;
                ComunaParam.Value = (datos.Comuna == 0) ? OracleNumber.Null : (object)datos.Comuna;
                CiudadParam.Value = (datos.Ciudad == 0) ? OracleNumber.Null : (object)datos.Ciudad;
                CelularParam.Value = (String.IsNullOrEmpty(datos.Celular)) ? string.Empty : (object)datos.Celular;
                EsProfesionalParam.Value = (datos.EsProfesional) ? 1 : 0;
                UniversidadParam.Value = datos.Universidad;
                NumCredencialParam.Value = (String.IsNullOrEmpty(datos.NumCredencial)) ? string.Empty : (object)datos.NumCredencial;
                FechaEmisionParam.Value = String.IsNullOrEmpty(datos.FechaEmision) ? OracleDateTime.Null : (object)datos.FechaEmision;
                FechaVencimientoParam.Value = String.IsNullOrEmpty(datos.FechaVencimiento) ? OracleDateTime.Null : (object)datos.FechaVencimiento;
                InstaladorIdParam.Value = (datos.InstaladorId == 0) ? OracleNumber.Null : (object)datos.InstaladorId;
                ProfesionIdParam.Value = (datos.ProfesionId == 0) ? OracleNumber.Null : (object)datos.ProfesionId;
                LocalidadesParam.Value = String.IsNullOrEmpty(datos.Localidades) ? "-" : (object)datos.Localidades;
                NacionalidadParam.Value = datos.Nacionalidad;

                oraParameters.Add(IdParam);
                oraParameters.Add(TelefonoParam);
                oraParameters.Add(EmailParam);
                oraParameters.Add(CalleParam);
                oraParameters.Add(NroMunicipalParam);
                oraParameters.Add(ComunaParam);
                oraParameters.Add(CiudadParam);
                oraParameters.Add(CelularParam);
                oraParameters.Add(EsProfesionalParam);
                oraParameters.Add(UniversidadParam);
                oraParameters.Add(NumCredencialParam);
                oraParameters.Add(FechaEmisionParam);
                oraParameters.Add(FechaVencimientoParam);
                oraParameters.Add(InstaladorIdParam);
                oraParameters.Add(ProfesionIdParam);
                oraParameters.Add(LocalidadesParam);
                oraParameters.Add(NacionalidadParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_pry_datos");
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void AgregarAdjunto(ProyectistaDatosAdjunto datos)
        {
            List<ContratistaAdjuntoConfig> Adjuntos = new List<ContratistaAdjuntoConfig>();
            OracleParameter[] miParams = new OracleParameter[4];
            miParams[0] = new OracleParameter("p_referencia_id", OracleType.Number);
            miParams[1] = new OracleParameter("p_archivo", OracleType.VarChar);
            miParams[2] = new OracleParameter("p_archivo_id", OracleType.VarChar);
            miParams[3] = new OracleParameter("p_tipo_id", OracleType.Number);


            try
            {
                miParams[0].Value = datos.ReferenciaID;
                miParams[1].Value = datos.Archivo;
                miParams[2].Value = datos.ArchivoID;
                miParams[3].Value = datos.TipoID;

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.pry_agregar_adjunto");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void CambiarEstado(int ProyectistaID, int EstadoID)
        {
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter ConIdParam = new OracleParameter("P_PRY_ID", OracleType.Number);
            OracleParameter EstadoIdParam = new OracleParameter("P_ESTADO_ID", OracleType.Number);

            try
            {
                //Asignar Valores
                ConIdParam.Value = ProyectistaID;
                EstadoIdParam.Value = EstadoID;

                oraParameters.Add(ConIdParam);
                oraParameters.Add(EstadoIdParam);


                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.pry_cambio_estado");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<DatosResultadoProyectistaBusqueda> Buscar(FiltrosProyectistaBusqueda filtros)
        {
            List<DatosResultadoProyectistaBusqueda> Resultado = new List<DatosResultadoProyectistaBusqueda>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[5];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_rut", OracleType.Number);
            miParams[3] = new OracleParameter("p_nombre", OracleType.VarChar);
            miParams[4] = new OracleParameter("p_id", OracleType.Number);


            try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = filtros.Rut;
                miParams[3].Value = (String.IsNullOrEmpty(filtros.Nombre)) ? string.Empty : filtros.Nombre;
                miParams[4].Value = 0;

                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.pry_buscar");
                while (miDrd.Read())
                {
                    DatosResultadoProyectistaBusqueda Item = new DatosResultadoProyectistaBusqueda();
                    Item.Id = Convert.ToInt32(miDrd["ID"]);
                    Item.Rut = miDrd["RUT"].ToString();
                    Item.Nombre = miDrd["NOMBRE"].ToString();
                    Item.EsProfesional = miDrd["ES_PROFESIONAL"].ToString() == "1";
                    Item.AccessToken = SINC.Login.GenerarAccessToken(Item.Rut.ToString(), miDrd["ID"].ToString(), filtros.EmpresaId);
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

        #endregion

    }

    public class ProyectistaDatos {
        public int Id = 0;
        public string Nombre;
        public string Direccion;
        public string ApellidoPat;
        public string ApellidoMat;
        public string Universidad;
        public string Rut;
        public string Dv;
        public string Telefono;
        public string Email;
        public int EmpresaId = 0;
        public string Empresa;
        public string Calle;
        public string NroMunicipal;
        public string Comuna;
        public string Ciudad;
        public string Nacionalidad;
        public string Celular;
        public bool EsProfesional;
        public string NumCredencial;
        public string FechaEmision;
        public string FechaVencimiento;
        public string InstaladorId;
        public string InstaladorTipo;
        public string Timestamp;
        public string ProfesionId;
        public string Profesion;

        public int EstadoId = 0;
        public string Estado;
        public string EstadoFecha;
        public string RechazoMotivo;
        public string EstadoObs;
        public string EstadoResponsableId;
        public string EstadoResponsable;

        public Archivo ArchivoCedula;
        public Archivo ArchivoCertificadoTitulo;
        public Archivo ArchivoCredencialSISS;
        public Archivo ArchivoCertificado;

        public List<LocalidadDatos> Localidades;
        public ProyectistaDatos()
        {
            
        }
    }

    public class ProyectistaDatosRequest
    {
        public string AccessToken;

        public ProyectistaDatosRequest()
        {

        }
    }

    public class ProyectistaDatosResponse
    {
        public Status Status;
        public ProyectistaDatos Datos;

        public ProyectistaDatosResponse()
        {

        }
    }

    public class ProyectistaEditar
    {
        public int Id = 0;
        public string Telefono;
        public string Email;
        public string Calle;
        public string NroMunicipal;
        public int Comuna;
        public int Ciudad;
        public string Celular;
        public bool EsProfesional;
        public string Universidad;
        public string NumCredencial;
        public string FechaEmision;
        public string FechaVencimiento;
        public int InstaladorId;
        public int ProfesionId;
        public string Nacionalidad;

        public Archivo ArchivoCedula;
        public Archivo ArchivoCertificadoTitulo;
        public Archivo ArchivoCredencialSISS;
       
        public string Localidades;
        public ProyectistaEditar()
        {

        }
    }

    public class ProyectistaEditarRequest
    {
        public string AccessToken;
        public ProyectistaEditar Datos;
        public ProyectistaEditarRequest()
        {

        }
    }

    public class ProyectistaEditarResponse
    {
        public Status Status;

        public ProyectistaEditarResponse()
        {

        }
    }

    public class ProyectistaEditarDatosRequest<T>
    {
        public string AccessToken;
        public T Datos;
        public ProyectistaEditarDatosRequest()
        {

        }
    }

    public class ProyectistaDatosAdjunto
    {
        public int ReferenciaID;
        public string Archivo;
        public string ArchivoID;
        public int TipoID;

        public ProyectistaDatosAdjunto()
        {

        }
    }

    public class ProyectistaDatosAdjuntoResponse
    {
        public Status Status;

        public ProyectistaDatosAdjuntoResponse()
        {

        }
    }

    public class ProyectistaCertificadoResponse
    {
        public Status Status;
        public byte[] bytes;

        public ProyectistaCertificadoResponse()
        {

        }
    }

    #region LISTADOS
    public class FiltrosProyectistaBusqueda
    {
        public int EmpresaId;
        public int Rut;
        public string Nombre;

        public FiltrosProyectistaBusqueda()
        {

        }
    }
    public class DatosResultadoProyectistaBusqueda
    {
        public int Id;
        public string Rut;
        public string APaterno;
        public string AMaterno;
        public string Nombre;
        public bool EsProfesional;

        public string AccessToken;

        public DatosResultadoProyectistaBusqueda()
        {

        }
    }
    #endregion
}