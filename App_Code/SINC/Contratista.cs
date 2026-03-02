using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Text;
using System.Web;

namespace SINC
{
	public class Contratista
	{

		public Contratista()
		{

		}

		public static RegistroContratistaResponse Registrar(string Usuario, string Password, RegistroContratistaRequest request) {
			#region Declaration
			RegistroContratistaResponse registroContratista = new RegistroContratistaResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "RegistroContratista", Tool.SerializeObject(request, request.GetType()), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				Insertar(request);

				#region Set objStatus
				objStatus = new Status();
				objStatus.isOK = true;
				objStatus.TokenSoporte = Token;
				objStatus.Mensaje = "";

				#endregion
				#region Set objModificarRegistroClienteResult
				registroContratista.Status = objStatus;
				registroContratista.Id = request.Id;
				registroContratista.AccessToken = SINC.Login.GenerarAccessToken(request.Rut.ToString(), request.Id.ToString(), request.EmpresaId);
				#endregion
				#region Actualizar Log
				Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
				Tool.ActualizarLog(LogID, Tool.SerializeObject(registroContratista, registroContratista.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
				#endregion
				return registroContratista;

			}
			catch (Exception ex)
			{
				try
				{
					#region Set objStatus
					objStatus = new Status();
					objStatus.isOK = false;
					objStatus.Mensaje = ex.Message.ToString();
					objStatus.TokenSoporte = Token;
					#endregion
					#region Set objRegistrarIngenieroProyectistadosResult
					registroContratista.Status = objStatus;
					#endregion
					#region Actualizar Log
					if (LogID > 0)
					{
						Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
						Tool.ActualizarLog(LogID, Tool.SerializeObject(registroContratista, registroContratista.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
					}
					#endregion
				}
				catch (Exception ex2)
				{
					Utility.SendEmailError(ex2);
				}
				return registroContratista;

			}

		}

		public static ListarContratistaAdjuntoConfigResponse ListarAdjuntosConfig(string Usuario, string Password, int CatId, int TpcId)
		{
			#region Declaration
			ListarContratistaAdjuntoConfigResponse response = new ListarContratistaAdjuntoConfigResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarAdjuntosConfig", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				response.Adjuntos = ObtenerAdjuntosConfig(CatId, TpcId);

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
					objStatus.Mensaje = ex.Message.ToString();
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

        public static ListarContratistaAdjuntoResponse ListarAdjuntos(string Usuario, string Password, int ConId)
        {
            #region Declaration
            ListarContratistaAdjuntoResponse response = new ListarContratistaAdjuntoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarAdjuntos", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
                #endregion

                response.Adjuntos = ObtenerAdjuntos(ConId);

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

        public static ListarProfesionResponse ListarProfesion(string Usuario, string Password)
		{
			#region Declaration
			ListarProfesionResponse response = new ListarProfesionResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarProfesionContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				response.Profesiones = ObtenerContratistaProfesion();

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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ListarProfesionResponse ListarSocioProfesion(string Usuario, string Password)
		{
			#region Declaration
			ListarProfesionResponse response = new ListarProfesionResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarProfesionSocioContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				response.Profesiones = ObtenerSocioProfesion();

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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaExperienciaResponse AgregarExperiencia(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosExperiencia> request)
		{
			#region Declaration
			ContratistaExperienciaResponse response = new ContratistaExperienciaResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AgregarExperienciaContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion

				InsertarExperiencia(request.Datos);

				response.Id = request.Datos.Id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaExperienciaResponse ModificarExperiencia(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosExperienciaEditar> request)
		{
			#region Declaration
			ContratistaExperienciaResponse response = new ContratistaExperienciaResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ModificarExperienciaContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion

				ModificarExperiencia(request.Datos);

                response.Id = request.Datos.Id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaSocioResponse AgregarSocio(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosSocio> request)
		{
			#region Declaration
			ContratistaSocioResponse response = new ContratistaSocioResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AgregarSocio", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				InsertarSocio(request.Datos);

				response.Id = request.Datos.Id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaSocioResponse ModificarSocio(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosSocioEditar> request)
		{
			#region Declaration
			ContratistaSocioResponse response = new ContratistaSocioResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ModificarSocioContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				ModificarSocio(request.Datos);

                response.Id = request.Datos.Id;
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
					objStatus.Mensaje = ex.Message.ToString();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaLogin", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				response = SINC.Login.LoginContratista(request);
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosResponse ObtenerDatos(string Usuario, string Password, ContratistaDatosRequest request)
		{
			#region Declaration
			ContratistaDatosResponse response = new ContratistaDatosResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatos", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosEditarResponse EditarDatosNatural(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosNaturalEditar> request)
		{
			#region Declaration
			ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosNaturalEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				request.Datos.Id = accessTokenValidationResponse.id;
				ModificarDatosNatural(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosEditarResponse EditarDatosJuridica(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosJuridicaEditar> request)
		{
			#region Declaration
			ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosJuridicaEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				request.Datos.Id = accessTokenValidationResponse.id;
				ModificarDatosJuridica(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosEditarResponse EditarDatosJuridicaLegal(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosJuridicaLegalEditar> request)
		{
			#region Declaration
			ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosJuridicaLegalEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				request.Datos.Id = accessTokenValidationResponse.id;
				ModificarDatosJuridicaLegal(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

        public static ContratistaDatosEditarResponse EditarDatosNaturalLegal(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosNaturalLegalEditar> request)
        {
            #region Declaration
            ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosNaturalLegalEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
                #endregion
                request.Datos.Id = accessTokenValidationResponse.id;
                ModificarDatosNaturalLegal(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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

        public static ContratistaDatosEditarResponse EditarDatosProfesion(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosProfesionEditar> request)
		{
			#region Declaration
			ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosProfesionEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				request.Datos.Id = accessTokenValidationResponse.id;
				ModificarDatosProfesion(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosEditarResponse EditarDatosBoleta(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosBoletaEditar> request)
		{
			#region Declaration
			ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaDatosBoletaEditar", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				request.Datos.Id = accessTokenValidationResponse.id;
				ModificarDatosBoleta(request.Datos);
				response.Id = accessTokenValidationResponse.id;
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
					objStatus.Mensaje = ex.Message.ToString();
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

        public static ContratistaDatosEditarResponse EditarDatosCategoria(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosCategoriaEditar> request)
        {
            #region Declaration
            ContratistaDatosEditarResponse response = new ContratistaDatosEditarResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "EditarDatosCategoria", Tool.SerializeObject(request, request.GetType()), 0);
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
                accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
                #endregion
                ModificarDatosCategoria(accessTokenValidationResponse.id, request.Datos);
                response.Id = accessTokenValidationResponse.id;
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
                    objStatus.Mensaje = ex.Message.ToString();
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

        public static ContratistaDatosEliminarResponse EliminarDatosSocio(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosEliminar> request)
		{
			#region Declaration
			ContratistaDatosEliminarResponse response = new ContratistaDatosEliminarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "EliminarDatosSocio", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion
				
				EliminarSocio(request.Datos.Id);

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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosEliminarResponse EliminarDatosExperiencia(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosEliminar> request)
		{
			#region Declaration
			ContratistaDatosEliminarResponse response = new ContratistaDatosEliminarResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "EliminarDatosExperiencai", Tool.SerializeObject(request, request.GetType()), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
				#endregion

				EliminarExperiencia(request.Datos.Id);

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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaDatosAdjuntoResponse AgregarDatosAdjunto(string Usuario, string Password, ContratistaEditarDatosRequest<ContratistaDatosAdjunto> request)
		{
			#region Declaration
			ContratistaDatosAdjuntoResponse response = new ContratistaDatosAdjuntoResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AgregarDatosAdjunto", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				accessTokenValidationResponse = SINC.Login.AccessTokenValidation(2, request.AccessToken);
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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static Status CambiarEstadoContratista(string Usuario, string Password, int ContratistaID, int EstadoID)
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "CambiarEstadoContratista", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				
				CambiarEstado(ContratistaID, EstadoID);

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
					objStatus.Mensaje = ex.Message.ToString();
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

		public static ContratistaCertificadoResponse ContratistaCertificado(string Usuario, string Password, int ContratistaID)
		{
			#region Declaration
			ContratistaCertificadoResponse response = new ContratistaCertificadoResponse();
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
					objStatus.Mensaje = ex.Message.ToString();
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


        public static BoletaGarantiaConfigResponse BoletaGarantiaConfig(string Usuario, string Password, int EmpresaID)
        {
            #region Declaration
            BoletaGarantiaConfigResponse response = new BoletaGarantiaConfigResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "BoletaGarantiaConfig", Tool.GetParametros(HttpContext.Current.Request), 0);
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

                response = BoletaGarantiaConfig(EmpresaID);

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


        public static DatosResponse<DatosResultadoContratistaBusqueda> Buscar(string Usuario, string Password, FiltrosContratistaBusqueda filtros)
        {
            #region Declaration
            DatosResponse<DatosResultadoContratistaBusqueda> response = new DatosResponse<DatosResultadoContratistaBusqueda>();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ContratistaBuscar", Tool.GetParametros(HttpContext.Current.Request), 0);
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
                    objStatus.Mensaje = "No se encontraron contratistas";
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

		public static DatosPaginaResponse<DatosContratistaListarResultado> Listar(string Usuario, string Password, FiltroContratistaListar filtros)
		{
			#region Declaration
			DatosPaginaResponse<DatosContratistaListarResultado> response = new DatosPaginaResponse<DatosContratistaListarResultado>();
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
				if (filtros.PaginaTamano == 0)
				{
					throw (new Exception("El tamaño  de la pagina es requerido"));
				}
				else if (filtros.PaginaTamano > 100)
				{
					throw (new Exception("El tamaño  maximo de la pagina es 100"));
				}

				#region Insertar Log
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ListarContratistas", Tool.GetParametros(HttpContext.Current.Request), 0);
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
				response.Datos = Listar(filtros, out cantidadPaginas);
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
					objStatus.Mensaje = ex.Message.ToString();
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

		private static List<DatosContratistaListarResultado> Listar(FiltroContratistaListar filtros, out int numPaginas)
		{
			#region Declaration
			List<DatosContratistaListarResultado> Resultado = new List<DatosContratistaListarResultado>();
			OracleDataReader dr = null;
			numPaginas = 0;
			#endregion

			OracleParameter[] miParams = new OracleParameter[11];
			miParams[0] = new OracleParameter("cur", OracleType.Cursor);
			miParams[1] = new OracleParameter("P_EMPRESA", OracleType.Number);
			miParams[2] = new OracleParameter("P_RUT", OracleType.VarChar);
			miParams[3] = new OracleParameter("P_APELLIDO", OracleType.VarChar);
			miParams[4] = new OracleParameter("P_LOC_ID", OracleType.Number);
			miParams[5] = new OracleParameter("P_TPC_ID", OracleType.Number);
			miParams[6] = new OracleParameter("P_PCT_ID", OracleType.Number);
			miParams[7] = new OracleParameter("p_numero_pagina", OracleType.Number);
			miParams[8] = new OracleParameter("p_tamano_pagina", OracleType.Number);
			miParams[9] = new OracleParameter("p_is_ok", OracleType.Number);
			miParams[10] = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);

			try
			{
				miParams[1].Value = filtros.EmpresaId;
				miParams[2].Value = Util.ObtValorDBString(filtros.Rut);
				miParams[3].Value = Util.ObtValorDBString(filtros.Apellido);
				miParams[4].Value = Util.ObtValorDBNumber(filtros.LocId);
				miParams[5].Value = Util.ObtValorDBNumber(filtros.TpcId);
				miParams[6].Value = Util.ObtValorDBNumber(filtros.PctId);
				miParams[7].Value = filtros.PaginaNumero;
				miParams[8].Value = filtros.PaginaTamano;

				miParams[9].Direction = ParameterDirection.Output;
				miParams[10].Direction = ParameterDirection.Output;

				dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.CONTRATISTA_PAGINA");

				#region Check isOK
				if (miParams[9].Value.ToString() == "0")
				{
					throw new System.Exception(miParams[10].Value.ToString());
				}
				#endregion
				if (!dr.HasRows)
				{
					throw (new Exception("No se encontraron registros"));
				}

				while (dr.Read())
				{
					DatosContratistaListarResultado Item = new DatosContratistaListarResultado();
					Item.Id = Convert.ToInt32(dr["id"].ToString());
					Item.Rut = dr["rut"].ToString();
					Item.Nombre = dr["nombre"].ToString();
					Item.APaterno = dr["apellido_paterno"].ToString();
					Item.AMaterno = dr["apellido_materno"].ToString();
					Item.Direccion = dr["direccion"].ToString();
					Item.Profesion = dr["profesion"].ToString();
					Item.Universidad = dr["universidad"].ToString();
					Item.Telefono = dr["telefono"].ToString();
					Item.Email = dr["email"].ToString();
					Item.Categoria = dr["categoria"].ToString();
					Item.TipoPers = dr["tipo_persona"].ToString();
					Item.TipoProy = dr["tipo_proyecto"].ToString();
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

		private static void ModificarDatosNatural (ContratistaDatosNaturalEditar datos)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter TelefonoParam = new OracleParameter("P_CON_TELEFONO", OracleType.VarChar);
			OracleParameter EmailParam = new OracleParameter("P_CON_EMAIL", OracleType.VarChar);
			OracleParameter CalleParam = new OracleParameter("P_CON_CALLE", OracleType.VarChar);
			OracleParameter NroMunicipalParam = new OracleParameter("P_CON_NRO_MUNICIPAL", OracleType.VarChar);
			OracleParameter ComunaParam = new OracleParameter("P_CON_COMUNA", OracleType.Number);
			OracleParameter CiudadParam = new OracleParameter("P_CON_CIUDAD", OracleType.Number);
			OracleParameter CelularParam = new OracleParameter("P_CON_CELULAR", OracleType.VarChar);
			OracleParameter LocalidadesParam = new OracleParameter("P_CON_LOCALIDAD_IDS", OracleType.VarChar);
            OracleParameter NacionalidadParam = new OracleParameter("P_CON_NACIONALIDAD", OracleType.VarChar);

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
				LocalidadesParam.Value = String.IsNullOrEmpty(datos.Localidades) ? "-" : (object)datos.Localidades;
                NacionalidadParam.Value = (String.IsNullOrEmpty(datos.Nacionalidad)) ? string.Empty : (object)datos.Nacionalidad;

                oraParameters.Add(IdParam);
				oraParameters.Add(TelefonoParam);
				oraParameters.Add(EmailParam);
				oraParameters.Add(CalleParam);
				oraParameters.Add(NroMunicipalParam);
				oraParameters.Add(ComunaParam);
				oraParameters.Add(CiudadParam);
				oraParameters.Add(CelularParam);
				oraParameters.Add(LocalidadesParam);
                oraParameters.Add(NacionalidadParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_natural");

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void ModificarDatosJuridica(ContratistaDatosJuridicaEditar datos)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter TelefonoParam = new OracleParameter("P_CON_TELEFONO", OracleType.VarChar);
			OracleParameter EmailParam = new OracleParameter("P_CON_EMAIL", OracleType.VarChar);
			OracleParameter CalleParam = new OracleParameter("P_CON_CALLE", OracleType.VarChar);
			OracleParameter NroMunicipalParam = new OracleParameter("P_CON_NRO_MUNICIPAL", OracleType.VarChar);
			OracleParameter ComunaParam = new OracleParameter("P_CON_COMUNA", OracleType.Number);
			OracleParameter CiudadParam = new OracleParameter("P_CON_CIUDAD", OracleType.Number);
			OracleParameter CelularParam = new OracleParameter("P_CON_CELULAR", OracleType.VarChar);
			OracleParameter NacionalidadParam = new OracleParameter("P_CON_NACIONALIDAD", OracleType.VarChar);
			OracleParameter RepreLegalTelefonoParam = new OracleParameter("P_CON_REPRE_LEGAL_TELEFONO", OracleType.VarChar);
			OracleParameter RepreLegalCelularParam = new OracleParameter("P_CON_REPRE_LEGAL_CELULAR", OracleType.VarChar);
			OracleParameter ContactoRutParam = new OracleParameter("P_CON_CONTACTO_RUT", OracleType.Number);
			OracleParameter ContactoDvParam = new OracleParameter("P_CON_CONTACTO_DV", OracleType.VarChar);
			OracleParameter ContactoNombreParam = new OracleParameter("P_CON_CONTACTO_NOMBRE", OracleType.VarChar);
			OracleParameter ContactoApellidoPatParam = new OracleParameter("P_CON_CONTACTO_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter ContactoApellidoMatParam = new OracleParameter("P_CON_CONTACTO_APELLIDO_MAT", OracleType.VarChar);
			OracleParameter ContactoTelefonoParam = new OracleParameter("P_CON_CONTACTO_TELEFONO", OracleType.VarChar);
			OracleParameter ContactoCelularParam = new OracleParameter("P_CON_CONTACTO_CELULAR", OracleType.VarChar);
			OracleParameter ContactoEmailParam = new OracleParameter("P_CON_CONTACTO_EMAIL", OracleType.VarChar);
			OracleParameter LocalidadesParam = new OracleParameter("P_CON_LOCALIDAD_IDS", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = datos.Id;
				CalleParam.Value = (String.IsNullOrEmpty(datos.Calle)) ? string.Empty : (object)datos.Calle;
				NroMunicipalParam.Value = (String.IsNullOrEmpty(datos.NroMunicipal)) ? string.Empty : (object)datos.NroMunicipal;
				ComunaParam.Value = (datos.Comuna == 0) ? OracleNumber.Null : (object)datos.Comuna;
				CiudadParam.Value = (datos.Ciudad == 0) ? OracleNumber.Null : (object)datos.Ciudad;
				NacionalidadParam.Value = (String.IsNullOrEmpty(datos.Nacionalidad)) ? string.Empty : (object)datos.Nacionalidad;

				RepreLegalTelefonoParam.Value = (String.IsNullOrEmpty(datos.RepreLegalTelefono)) ? string.Empty : (object)datos.RepreLegalTelefono;
				RepreLegalCelularParam.Value = (String.IsNullOrEmpty(datos.RepreLegalCelular)) ? string.Empty : (object)datos.RepreLegalCelular;
				
				ContactoRutParam.Value = (datos.ContactoRut == 0) ? OracleNumber.Null : (object)datos.ContactoRut;
				ContactoDvParam.Value = (String.IsNullOrEmpty(datos.ContactoDv)) ? string.Empty : (object)datos.ContactoDv;
				ContactoNombreParam.Value = (String.IsNullOrEmpty(datos.ContactoNombre)) ? string.Empty : (object)datos.ContactoNombre;
				ContactoApellidoPatParam.Value = (String.IsNullOrEmpty(datos.ContactoApellidoPat)) ? string.Empty : (object)datos.ContactoApellidoPat;
				ContactoApellidoMatParam.Value = (String.IsNullOrEmpty(datos.ContactoApellidoMat)) ? string.Empty : (object)datos.ContactoApellidoMat;
				ContactoTelefonoParam.Value = (String.IsNullOrEmpty(datos.ContactoTelefono)) ? string.Empty : (object)datos.ContactoTelefono;
				ContactoCelularParam.Value = (String.IsNullOrEmpty(datos.ContactoCelular)) ? string.Empty : (object)datos.ContactoCelular;
				ContactoEmailParam.Value = (String.IsNullOrEmpty(datos.ContactoEmail)) ? string.Empty : (object)datos.ContactoEmail;

				LocalidadesParam.Value = String.IsNullOrEmpty(datos.Localidades) ? "-" : (object)datos.Localidades;


				oraParameters.Add(IdParam);
				oraParameters.Add(TelefonoParam);
				oraParameters.Add(EmailParam);
				oraParameters.Add(CalleParam);
				oraParameters.Add(NroMunicipalParam);
				oraParameters.Add(ComunaParam);
				oraParameters.Add(CiudadParam);
				oraParameters.Add(CelularParam);
				oraParameters.Add(NacionalidadParam);
				oraParameters.Add(RepreLegalTelefonoParam);
				oraParameters.Add(RepreLegalCelularParam);
				oraParameters.Add(ContactoRutParam);
				oraParameters.Add(ContactoDvParam);
				oraParameters.Add(ContactoNombreParam);
				oraParameters.Add(ContactoApellidoPatParam);
				oraParameters.Add(ContactoApellidoMatParam);
				oraParameters.Add(ContactoTelefonoParam);
				oraParameters.Add(ContactoCelularParam);
				oraParameters.Add(ContactoEmailParam);
				oraParameters.Add(LocalidadesParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_juridica");

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void ModificarDatosProfesion(ContratistaDatosProfesionEditar datos)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter EsProfesionalParam = new OracleParameter("P_CON_ES_PROFESIONAL", OracleType.Number);
			OracleParameter UniversidadParam = new OracleParameter("P_CON_UNIVERSIDAD", OracleType.VarChar);
			OracleParameter NumCredencialParam = new OracleParameter("P_CON_NUM_CREDENCIAL", OracleType.VarChar);
			OracleParameter FechaEmisionParam = new OracleParameter("P_CON_FECHA_EMISION", OracleType.DateTime);
			OracleParameter FechaVencimientoParam = new OracleParameter("P_CON_FECHA_VENCIMIENTO", OracleType.DateTime);
			OracleParameter InstaladorDtpIdParam = new OracleParameter("P_CON_INSTALADOR_DTP_ID", OracleType.Number);
			OracleParameter ProfesionIdParam = new OracleParameter("P_CON_PROFESION_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				IdParam.Value = datos.Id;
				EsProfesionalParam.Value = (datos.EsProfesional) ? 1 : 0;
				UniversidadParam.Value = (String.IsNullOrEmpty(datos.Universidad)) ? string.Empty : (object)datos.Universidad;
				NumCredencialParam.Value = (String.IsNullOrEmpty(datos.NumCredencial)) ? string.Empty : (object)datos.NumCredencial;
				FechaEmisionParam.Value = String.IsNullOrEmpty(datos.FechaEmision) ? OracleDateTime.Null : (object)datos.FechaEmision;
				FechaVencimientoParam.Value = String.IsNullOrEmpty(datos.FechaVencimiento) ? OracleDateTime.Null : (object)datos.FechaVencimiento;
				InstaladorDtpIdParam.Value = (datos.InstaladorId == 0) ? OracleNumber.Null : (object)datos.InstaladorId;
				ProfesionIdParam.Value = (datos.ProfesionId == 0) ? OracleNumber.Null : (object)datos.ProfesionId;

				oraParameters.Add(IdParam);
				oraParameters.Add(EsProfesionalParam);
				oraParameters.Add(UniversidadParam);
				oraParameters.Add(NumCredencialParam);
				oraParameters.Add(FechaEmisionParam);
				oraParameters.Add(FechaVencimientoParam);
				oraParameters.Add(InstaladorDtpIdParam);
				oraParameters.Add(ProfesionIdParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_profesion");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void ModificarDatosJuridicaLegal(ContratistaDatosJuridicaLegalEditar datos)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter NombreParam = new OracleParameter("P_CON_NOMBRE", OracleType.VarChar);
			OracleParameter GiroDtpIdParam = new OracleParameter("P_CON_GIRO_DTP_ID", OracleType.Number);
			OracleParameter GiroOtroParam = new OracleParameter("P_CON_GIRO_OTRO", OracleType.VarChar);
			OracleParameter RepreLegalRutParam = new OracleParameter("P_CON_REPRE_LEGAL_RUT", OracleType.Number);
			OracleParameter RepreLegalDvParam = new OracleParameter("P_CON_REPRE_LEGAL_DV", OracleType.VarChar);
			OracleParameter RepreLegalNombreParam = new OracleParameter("P_CON_REPRE_LEGAL_NOMBRE", OracleType.VarChar);
			OracleParameter RepreLegalApellidoPatParam = new OracleParameter("P_CON_REPRE_LEGAL_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter RepreLegalApellidoMatParam = new OracleParameter("P_CON_REPRE_LEGAL_APELLIDO_MAT", OracleType.VarChar);


			try
			{
				//Asignar Valores
				IdParam.Value = datos.Id;
				NombreParam.Value = datos.Nombre;

				GiroDtpIdParam.Value = (datos.GiroId == 0) ? OracleNumber.Null : (object)datos.GiroId;
				GiroOtroParam.Value = (String.IsNullOrEmpty(datos.GiroOtro)) ? string.Empty : (object)datos.GiroOtro;

				RepreLegalRutParam.Value = (datos.RepreLegalRut == 0) ? OracleNumber.Null : (object)datos.RepreLegalRut;
				RepreLegalDvParam.Value = (String.IsNullOrEmpty(datos.RepreLegalDv)) ? string.Empty : (object)datos.RepreLegalDv;
				RepreLegalNombreParam.Value = (String.IsNullOrEmpty(datos.RepreLegalNombre)) ? string.Empty : (object)datos.RepreLegalNombre;
				RepreLegalApellidoPatParam.Value = (String.IsNullOrEmpty(datos.RepreLegalApellidoPat)) ? string.Empty : (object)datos.RepreLegalApellidoPat;
				RepreLegalApellidoMatParam.Value = (String.IsNullOrEmpty(datos.RepreLegalApellidoMat)) ? string.Empty : (object)datos.RepreLegalApellidoMat;


				oraParameters.Add(IdParam);
				oraParameters.Add(NombreParam);
				oraParameters.Add(GiroDtpIdParam);
				oraParameters.Add(GiroOtroParam);
				oraParameters.Add(RepreLegalRutParam);
				oraParameters.Add(RepreLegalDvParam);
				oraParameters.Add(RepreLegalNombreParam);
				oraParameters.Add(RepreLegalApellidoPatParam);
				oraParameters.Add(RepreLegalApellidoMatParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_juridica_legal");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        private static void ModificarDatosNaturalLegal(ContratistaDatosNaturalLegalEditar datos)
        {
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
            OracleParameter EsProfesionalParam = new OracleParameter("P_CON_ES_PROFESIONAL", OracleType.Number);
            OracleParameter UniversidadParam = new OracleParameter("P_CON_UNIVERSIDAD", OracleType.VarChar);
            OracleParameter ProfesionIdParam = new OracleParameter("P_CON_PROFESION_ID", OracleType.Number);
            OracleParameter NumCredencialParam = new OracleParameter("P_CON_NUM_CREDENCIAL", OracleType.VarChar);
            OracleParameter FechaEmisionParam = new OracleParameter("P_CON_FECHA_EMISION", OracleType.DateTime);
            OracleParameter FechaVencimientoParam = new OracleParameter("P_CON_FECHA_VENCIMIENTO", OracleType.DateTime);
            OracleParameter InstaladorDtpIdParam = new OracleParameter("P_CON_INSTALADOR_DTP_ID", OracleType.Number);
            OracleParameter CedulaParam = new OracleParameter("P_CON_CEDULA", OracleType.VarChar);
            OracleParameter CedulaIdParam = new OracleParameter("P_CON_CEDULA_ID", OracleType.VarChar);
            OracleParameter CertTituloParam = new OracleParameter("P_CON_CERT_TITULO", OracleType.VarChar);
            OracleParameter CertTituloIdParam = new OracleParameter("P_CON_CERT_TITULO_ID", OracleType.VarChar);
            OracleParameter CredencialSissParam = new OracleParameter("P_CON_CREDENCIAL_SISS", OracleType.VarChar);
            OracleParameter CredencialSissIdParam = new OracleParameter("P_CON_CREDENCIAL_SISS_ID", OracleType.VarChar);


            try
            {
                //Asignar Valores
                IdParam.Value = datos.Id;
               
                EsProfesionalParam.Value = (datos.EsProfesional) ? 1 : 0;
                UniversidadParam.Value = (String.IsNullOrEmpty(datos.Universidad)) ? string.Empty : (object)datos.Universidad;
                ProfesionIdParam.Value = (datos.ProfesionId == 0) ? OracleNumber.Null : (object)datos.ProfesionId;
                NumCredencialParam.Value = (String.IsNullOrEmpty(datos.NumCredencial)) ? string.Empty : (object)datos.NumCredencial;
                FechaEmisionParam.Value = String.IsNullOrEmpty(datos.FechaEmision) ? OracleDateTime.Null : (object)datos.FechaEmision;
                FechaVencimientoParam.Value = String.IsNullOrEmpty(datos.FechaVencimiento) ? OracleDateTime.Null : (object)datos.FechaVencimiento;
                InstaladorDtpIdParam.Value = (datos.InstaladorId == 0) ? OracleNumber.Null : (object)datos.InstaladorId;


                CedulaParam.Value = (null == datos.ArchivoCedula || String.IsNullOrEmpty(datos.ArchivoCedula.Nombre)) ? string.Empty : (object)datos.ArchivoCedula.Nombre;
                CedulaIdParam.Value = (null == datos.ArchivoCedula || String.IsNullOrEmpty(datos.ArchivoCedula.decodeId)) ? string.Empty : (object)datos.ArchivoCedula.decodeId;
                CertTituloParam.Value = (null == datos.ArchivoCertificadoTitulo || String.IsNullOrEmpty(datos.ArchivoCertificadoTitulo.Nombre)) ? string.Empty : (object)datos.ArchivoCertificadoTitulo.Nombre;
                CertTituloIdParam.Value = (null == datos.ArchivoCertificadoTitulo || String.IsNullOrEmpty(datos.ArchivoCertificadoTitulo.decodeId)) ? string.Empty : (object)datos.ArchivoCertificadoTitulo.decodeId;
                CredencialSissParam.Value = (null == datos.ArchivoCredencialSISS || String.IsNullOrEmpty(datos.ArchivoCredencialSISS.Nombre)) ? string.Empty : (object)datos.ArchivoCredencialSISS.Nombre;
                CredencialSissIdParam.Value = (null == datos.ArchivoCredencialSISS || String.IsNullOrEmpty(datos.ArchivoCredencialSISS.decodeId)) ? string.Empty : (object)datos.ArchivoCredencialSISS.decodeId;



                oraParameters.Add(IdParam);
                oraParameters.Add(EsProfesionalParam);
                oraParameters.Add(UniversidadParam);
                oraParameters.Add(ProfesionIdParam);
                oraParameters.Add(NumCredencialParam);
                oraParameters.Add(FechaEmisionParam);
                oraParameters.Add(FechaVencimientoParam);
                oraParameters.Add(InstaladorDtpIdParam);
                oraParameters.Add(CedulaParam);
                oraParameters.Add(CedulaIdParam);
                oraParameters.Add(CertTituloParam);
                oraParameters.Add(CertTituloIdParam);
                oraParameters.Add(CredencialSissParam);
                oraParameters.Add(CredencialSissIdParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_natural_legal");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void ModificarDatosBoleta(ContratistaDatosBoletaEditar datos)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter BoleGaraTomadorRutParam = new OracleParameter("P_CON_BOLE_GARA_TOMADOR_RUT", OracleType.VarChar);
			OracleParameter BoleGaraTomadorDvParam = new OracleParameter("P_CON_BOLE_GARA_TOMADOR_DV", OracleType.VarChar);
			OracleParameter BoleGaraTomadorNombreParam = new OracleParameter("P_CON_BOLE_GARA_TOMADOR_NOMBRE", OracleType.VarChar);
			OracleParameter BoleGaraNumDocumentoParam = new OracleParameter("P_CON_BOLE_GARA_NUM_DOCUMENTO", OracleType.VarChar);
			OracleParameter BoleGaraBancoParam = new OracleParameter("P_CON_BOLE_GARA_BANCO", OracleType.VarChar);
			OracleParameter BoleGaraFechaEmisionParam = new OracleParameter("P_CON_BOLE_GARA_FECHA_EMISION", OracleType.DateTime);
			OracleParameter BoleGaraFechaVencimientoParam = new OracleParameter("P_CON_BOLE_GARA_FECHA_VENCIMIENTO", OracleType.DateTime);
			OracleParameter BoleGaraMontoParam = new OracleParameter("P_CON_BOLE_GARA_MONTO", OracleType.Number);
			OracleParameter BoleGaraBoletaParam = new OracleParameter("P_CON_BOLE_GARA_BOLETA", OracleType.VarChar);
			OracleParameter BoleGaraBoletaIdParam = new OracleParameter("P_CON_BOLE_GARA_BOLETA_ID", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = datos.Id;
				BoleGaraTomadorRutParam.Value = datos.BoleGaraTomadorRut;
				BoleGaraTomadorDvParam.Value = datos.BoleGaraTomadorDv;
				BoleGaraTomadorNombreParam.Value = datos.BoleGaraTomadorNombre;
				BoleGaraNumDocumentoParam.Value = (String.IsNullOrEmpty(datos.BoleGaraNumDocumento)) ? string.Empty : (object)datos.BoleGaraNumDocumento;
				BoleGaraBancoParam.Value = (String.IsNullOrEmpty(datos.BoleGaraBanco)) ? string.Empty : (object)datos.BoleGaraBanco;
				BoleGaraFechaEmisionParam.Value = (datos.BoleGaraFechaEmision == "") ? OracleDateTime.Null : (object)datos.BoleGaraFechaEmision;
				BoleGaraFechaVencimientoParam.Value = (datos.BoleGaraFechaVencimiento == "") ? OracleDateTime.Null : (object)datos.BoleGaraFechaVencimiento;
				BoleGaraMontoParam.Value = (datos.BoleGaraMonto == 0) ? OracleNumber.Null : (object)datos.BoleGaraMonto;
				BoleGaraBoletaParam.Value = (null == datos.ArchivoBoleta || String.IsNullOrEmpty(datos.ArchivoBoleta.Nombre)) ? string.Empty : (object)datos.ArchivoBoleta.Nombre;
				BoleGaraBoletaIdParam.Value = (null == datos.ArchivoBoleta || String.IsNullOrEmpty(datos.ArchivoBoleta.decodeId)) ? string.Empty : (object)datos.ArchivoBoleta.decodeId;

				oraParameters.Add(IdParam);
				oraParameters.Add(BoleGaraTomadorRutParam);
				oraParameters.Add(BoleGaraTomadorDvParam);
				oraParameters.Add(BoleGaraTomadorNombreParam);
				oraParameters.Add(BoleGaraNumDocumentoParam);
				oraParameters.Add(BoleGaraBancoParam);
				oraParameters.Add(BoleGaraFechaEmisionParam);
				oraParameters.Add(BoleGaraFechaVencimientoParam);
				oraParameters.Add(BoleGaraMontoParam);
				oraParameters.Add(BoleGaraBoletaParam);
				oraParameters.Add(BoleGaraBoletaIdParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_boleta");

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static ContratistaDatos Obtener(int ConId)
		{
			ContratistaDatos response = new ContratistaDatos();
			OracleDataReader miDrd = null;
			OracleParameter[] miParams = new OracleParameter[2];
			miParams[0] = new OracleParameter("cur", OracleType.Cursor);
			miParams[1] = new OracleParameter("P_CON_ID", OracleType.Number);
			miParams[1].Value = ConId;
			try
			{
				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.obt_con_contratista");
				if (miDrd.HasRows)
				{
					miDrd.Read();
					response.Id = Convert.ToInt32(miDrd["CON_ID"].ToString());
					response.EmpresaId = Convert.ToInt32(miDrd["CON_EMPRESA_ID"].ToString());
					response.Timestamp = miDrd["CON_TIMESTAMP"].ToString();
					response.CatId = Convert.ToInt32(miDrd["CON_CAT_ID"].ToString());
					response.Categoria = miDrd["CON_CAT_ID"].ToString();
					response.TpcId = Convert.ToInt32(miDrd["CON_TPC_ID"].ToString());
					response.TipoPersona = miDrd["TIPO_PERSONA"].ToString();
					response.Rut = Convert.ToInt32(miDrd["CON_RUT"].ToString());
					response.Dv = miDrd["CON_DV"].ToString();
					response.Nombre = miDrd["CON_NOMBRE"].ToString();
					response.ApellidoPat = miDrd["CON_APELLIDO_PAT"].ToString();
					response.ApellidoMat = miDrd["CON_APELLIDO_MAT"].ToString();
					response.Nacionalidad = miDrd["CON_NACIONALIDAD"].ToString();
					response.Email = miDrd["CON_EMAIL"].ToString();
					response.Calle = miDrd["CON_CALLE"].ToString();
					response.NroMunicipal = miDrd["CON_NRO_MUNICIPAL"].ToString();
					response.Comuna = Convert.ToInt32(miDrd["CON_COMUNA"].ToString());
					response.Ciudad = Convert.ToInt32(miDrd["CON_CIUDAD"].ToString());
					response.Telefono = miDrd["CON_TELEFONO"].ToString();
					response.Celular = miDrd["CON_CELULAR"].ToString();
					response.EsProfesional = miDrd["CON_ES_PROFESIONAL"].ToString() == "1";
					response.Universidad = miDrd["CON_UNIVERSIDAD"].ToString();
					response.ProfesionId = String.IsNullOrEmpty(miDrd["CON_PROFESION_ID"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_PROFESION_ID"].ToString());
					response.Profesion = miDrd["PROFESION"].ToString();
					response.NumCredencial = miDrd["CON_NUM_CREDENCIAL"].ToString();
					response.FechaEmision = miDrd["CON_FECHA_EMISION"].ToString();
					response.FechaVencimiento = miDrd["CON_FECHA_VENCIMIENTO"].ToString();
					response.InstaladorId = String.IsNullOrEmpty(miDrd["CON_INSTALADOR_DTP_ID"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_INSTALADOR_DTP_ID"].ToString());
					response.InstaladorTipo = miDrd["INSTALADOR"].ToString();
					response.GiroId = String.IsNullOrEmpty(miDrd["GIRO_ID"].ToString()) ? 0 : Convert.ToInt32(miDrd["GIRO_ID"].ToString());
					response.GiroTipo = miDrd["GIRO"].ToString();
					response.GiroOtro = miDrd["GIRO_OTRO"].ToString();

					response.EstadoId = Convert.ToInt32(miDrd["ESTADO_ID"].ToString());
					response.Estado = miDrd["ESTADO"].ToString();
					response.EstadoObs = miDrd["ESTADO_OBSERVACION"].ToString();
					response.EstadoFecha = miDrd["ESTADO_FECHA"].ToString();
					response.RechazoMotivo = miDrd["ESTADO_RECHAZO_MOTIVO"].ToString();
					response.EstadoResponsable = miDrd["ESTADO_RESPONSABLE"].ToString();
					response.EstadoResponsableId = miDrd["ESTADO_RESPONSABLE_ID"].ToString();

					response.RepreLegalRut = String.IsNullOrEmpty(miDrd["CON_REPRE_LEGAL_RUT"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_REPRE_LEGAL_RUT"].ToString());
					response.RepreLegalDv = miDrd["CON_REPRE_LEGAL_DV"].ToString();
					response.RepreLegalNombre = miDrd["CON_REPRE_LEGAL_NOMBRE"].ToString();
					response.RepreLegalApellidoPat = miDrd["CON_REPRE_LEGAL_APELLIDO_PAT"].ToString();
					response.RepreLegalApellidoMat = miDrd["CON_REPRE_LEGAL_APELLIDO_MAT"].ToString();
					response.RepreLegalTelefono = miDrd["CON_REPRE_LEGAL_TELEFONO"].ToString();
					response.RepreLegalCelular = miDrd["CON_REPRE_LEGAL_CELULAR"].ToString();
					response.ContactoRut = String.IsNullOrEmpty(miDrd["CON_CONTACTO_RUT"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_CONTACTO_RUT"].ToString());
					response.ContactoDv = miDrd["CON_CONTACTO_DV"].ToString();
					response.ContactoNombre = miDrd["CON_CONTACTO_NOMBRE"].ToString();
					response.ContactoApellidoPat = miDrd["CON_CONTACTO_APELLIDO_PAT"].ToString();
					response.ContactoApellidoMat = miDrd["CON_CONTACTO_APELLIDO_MAT"].ToString();
					response.ContactoTelefono = miDrd["CON_CONTACTO_TELEFONO"].ToString();
					response.ContactoCelular = miDrd["CON_CONTACTO_CELULAR"].ToString();
					response.ContactoEmail = miDrd["CON_CONTACTO_EMAIL"].ToString();

					response.BoleGaraTomadorRut = String.IsNullOrEmpty(miDrd["CON_BOLE_GARA_TOMADOR_RUT"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_BOLE_GARA_TOMADOR_RUT"].ToString());
					response.BoleGaraTomadorDv = miDrd["CON_BOLE_GARA_TOMADOR_DV"].ToString();
					response.BoleGaraTomadorNombre = miDrd["CON_BOLE_GARA_TOMADOR_NOMBRE"].ToString();
					response.BoleGaraNumDocumento = miDrd["CON_BOLE_GARA_NUM_DOCUMENTO"].ToString();
					response.BoleGaraBanco = miDrd["CON_BOLE_GARA_BANCO"].ToString();
					response.BoleGaraFechaEmision = miDrd["CON_BOLE_GARA_FECHA_EMISION"].ToString();
					response.BoleGaraFechaVencimiento = miDrd["CON_BOLE_GARA_FECHA_VENCIMIENTO"].ToString();
					response.BoleGaraMonto = String.IsNullOrEmpty(miDrd["CON_BOLE_GARA_MONTO"].ToString()) ? 0 : Convert.ToInt32(miDrd["CON_BOLE_GARA_MONTO"].ToString());
					
					if (!String.IsNullOrEmpty(miDrd["CON_BOLE_GARA_BOLETA_ID"].ToString()))
					{
						response.ArchivoBoleta = new Archivo() { Id = miDrd["CON_BOLE_GARA_BOLETA_ID"].ToString(), Nombre = miDrd["CON_BOLE_GARA_BOLETA"].ToString() };
					}

					if (!String.IsNullOrEmpty(miDrd["CON_CEDULA_ID"].ToString()))
					{
						response.ArchivoCedula = new Archivo() { Id = miDrd["CON_CEDULA_ID"].ToString(), Nombre = miDrd["CON_CEDULA"].ToString() };
					}

					if (!String.IsNullOrEmpty(miDrd["CON_CERT_TITULO_ID"].ToString()))
					{
						response.ArchivoCertificadoTitulo = new Archivo() { Id = miDrd["CON_CERT_TITULO_ID"].ToString(), Nombre = miDrd["CON_CERT_TITULO"].ToString() };
					}

					if (!String.IsNullOrEmpty(miDrd["CON_CREDENCIAL_SISS_ID"].ToString()))
					{
						response.ArchivoCredencialSISS = new Archivo() { Id = miDrd["CON_CREDENCIAL_SISS_ID"].ToString(), Nombre = miDrd["CON_CREDENCIAL_SISS"].ToString() };
					}

					if (!String.IsNullOrEmpty(miDrd["CON_CERT_AWS_ID"].ToString()) && Convert.ToInt32(miDrd["CON_CERT_TIENE_DEC"].ToString()) > 0)
					{
						response.ArchivoCertificado = new Archivo() { Id = miDrd["CON_CERT_AWS_ID"].ToString(), Nombre = "Certificado.pdf" };
					}

					response.Localidades = LocalidadContratista.Listar(response.Id);
					response.Experiencias = ObtenerExperiencias(response.Id);
					response.Socios = ObtenerSocios(response.Id);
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

		private static void Insertar(RegistroContratistaRequest request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);
			OracleParameter EmpresaIdParam = new OracleParameter("P_CON_EMPRESA_ID", OracleType.Number);
			OracleParameter CatIdParam = new OracleParameter("P_CON_CAT_ID", OracleType.Number);
			OracleParameter TpcIdParam = new OracleParameter("P_CON_TPC_ID", OracleType.Number);
			OracleParameter RutParam = new OracleParameter("P_CON_RUT", OracleType.Number);
			OracleParameter DvParam = new OracleParameter("P_CON_DV", OracleType.VarChar);
			OracleParameter NombreParam = new OracleParameter("P_CON_NOMBRE", OracleType.VarChar);
			OracleParameter ApellidoPatParam = new OracleParameter("P_CON_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter ApellidoMatParam = new OracleParameter("P_CON_APELLIDO_MAT", OracleType.VarChar);
			OracleParameter NacionalidadParam = new OracleParameter("P_CON_NACIONALIDAD", OracleType.VarChar);
			OracleParameter EmailParam = new OracleParameter("P_CON_EMAIL", OracleType.VarChar);
			OracleParameter CalleParam = new OracleParameter("P_CON_CALLE", OracleType.VarChar);
			OracleParameter NroMunicipalParam = new OracleParameter("P_CON_NRO_MUNICIPAL", OracleType.VarChar);
			OracleParameter ComunaParam = new OracleParameter("P_CON_COMUNA", OracleType.Number);
			OracleParameter CiudadParam = new OracleParameter("P_CON_CIUDAD", OracleType.Number);
			OracleParameter TelefonoParam = new OracleParameter("P_CON_TELEFONO", OracleType.VarChar);
			OracleParameter CelularParam = new OracleParameter("P_CON_CELULAR", OracleType.VarChar);
			OracleParameter EsProfesionalParam = new OracleParameter("P_CON_ES_PROFESIONAL", OracleType.Number);
			OracleParameter UniversidadParam = new OracleParameter("P_CON_UNIVERSIDAD", OracleType.VarChar);
			OracleParameter ProfesionIdParam = new OracleParameter("P_CON_PROFESION_ID", OracleType.Number);
			OracleParameter NumCredencialParam = new OracleParameter("P_CON_NUM_CREDENCIAL", OracleType.VarChar);
			OracleParameter FechaEmisionParam = new OracleParameter("P_CON_FECHA_EMISION", OracleType.DateTime);
			OracleParameter FechaVencimientoParam = new OracleParameter("P_CON_FECHA_VENCIMIENTO", OracleType.DateTime);
			OracleParameter InstaladorDtpIdParam = new OracleParameter("P_CON_INSTALADOR_DTP_ID", OracleType.Number);
			OracleParameter GiroDtpIdParam = new OracleParameter("P_CON_GIRO_DTP_ID", OracleType.Number);
			OracleParameter GiroOtroParam = new OracleParameter("P_CON_GIRO_OTRO", OracleType.VarChar);
			OracleParameter RepreLegalRutParam = new OracleParameter("P_CON_REPRE_LEGAL_RUT", OracleType.Number);
			OracleParameter RepreLegalDvParam = new OracleParameter("P_CON_REPRE_LEGAL_DV", OracleType.VarChar);
			OracleParameter RepreLegalNombreParam = new OracleParameter("P_CON_REPRE_LEGAL_NOMBRE", OracleType.VarChar);
			OracleParameter RepreLegalApellidoPatParam = new OracleParameter("P_CON_REPRE_LEGAL_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter RepreLegalApellidoMatParam = new OracleParameter("P_CON_REPRE_LEGAL_APELLIDO_MAT", OracleType.VarChar);
			OracleParameter RepreLegalTelefonoParam = new OracleParameter("P_CON_REPRE_LEGAL_TELEFONO", OracleType.VarChar);
			OracleParameter RepreLegalCelularParam = new OracleParameter("P_CON_REPRE_LEGAL_CELULAR", OracleType.VarChar);
			OracleParameter ContactoRutParam = new OracleParameter("P_CON_CONTACTO_RUT", OracleType.Number);
			OracleParameter ContactoDvParam = new OracleParameter("P_CON_CONTACTO_DV", OracleType.VarChar);
			OracleParameter ContactoNombreParam = new OracleParameter("P_CON_CONTACTO_NOMBRE", OracleType.VarChar);
			OracleParameter ContactoApellidoPatParam = new OracleParameter("P_CON_CONTACTO_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter ContactoApellidoMatParam = new OracleParameter("P_CON_CONTACTO_APELLIDO_MAT", OracleType.VarChar);
			OracleParameter ContactoTelefonoParam = new OracleParameter("P_CON_CONTACTO_TELEFONO", OracleType.VarChar);
			OracleParameter ContactoCelularParam = new OracleParameter("P_CON_CONTACTO_CELULAR", OracleType.VarChar);
			OracleParameter ContactoEmailParam = new OracleParameter("P_CON_CONTACTO_EMAIL", OracleType.VarChar);
			OracleParameter CedulaParam = new OracleParameter("P_CON_CEDULA", OracleType.VarChar);
			OracleParameter CedulaIdParam = new OracleParameter("P_CON_CEDULA_ID", OracleType.VarChar);
			OracleParameter CertTituloParam = new OracleParameter("P_CON_CERT_TITULO", OracleType.VarChar);
			OracleParameter CertTituloIdParam = new OracleParameter("P_CON_CERT_TITULO_ID", OracleType.VarChar);
			OracleParameter CredencialSissParam = new OracleParameter("P_CON_CREDENCIAL_SISS", OracleType.VarChar);
			OracleParameter CredencialSissIdParam = new OracleParameter("P_CON_CREDENCIAL_SISS_ID", OracleType.VarChar);
			OracleParameter LocalidadIdsParam = new OracleParameter("P_CON_LOCALIDAD_IDS", OracleType.VarChar);

			OracleParameter p_is_ok = new OracleParameter("p_is_ok", OracleType.Number);
			OracleParameter p_mensaje_error = new OracleParameter("p_mensaje_error", OracleType.VarChar, 1000);



			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				EmpresaIdParam.Value = request.EmpresaId;
				CatIdParam.Value = request.CatId;
				TpcIdParam.Value = request.TpcId;
				RutParam.Value = request.Rut;
				DvParam.Value = request.Dv;
				NombreParam.Value = request.Nombre;
				ApellidoPatParam.Value = (String.IsNullOrEmpty(request.ApellidoPat)) ? string.Empty : (object)request.ApellidoPat;
				ApellidoMatParam.Value = (String.IsNullOrEmpty(request.ApellidoMat)) ? string.Empty : (object)request.ApellidoMat;
				NacionalidadParam.Value = (String.IsNullOrEmpty(request.Nacionalidad)) ? string.Empty : (object)request.Nacionalidad;
				EmailParam.Value = (String.IsNullOrEmpty(request.Email)) ? string.Empty : (object)request.Email;
				CalleParam.Value = (String.IsNullOrEmpty(request.Calle)) ? string.Empty : (object)request.Calle;
				NroMunicipalParam.Value = (String.IsNullOrEmpty(request.NroMunicipal)) ? string.Empty : (object)request.NroMunicipal;
				ComunaParam.Value = (request.Comuna == 0) ? OracleNumber.Null : (object)request.Comuna;
				CiudadParam.Value = (request.Ciudad == 0) ? OracleNumber.Null : (object)request.Ciudad;
				TelefonoParam.Value = (String.IsNullOrEmpty(request.Telefono)) ? string.Empty : (object)request.Telefono;
				CelularParam.Value = (String.IsNullOrEmpty(request.Celular)) ? string.Empty : (object)request.Celular;
				EsProfesionalParam.Value = (request.EsProfesional) ? 1 : 0;
				UniversidadParam.Value = (String.IsNullOrEmpty(request.Universidad)) ? string.Empty : (object)request.Universidad;
				ProfesionIdParam.Value = (request.ProfesionId == 0) ? OracleNumber.Null : (object)request.ProfesionId;
				NumCredencialParam.Value = (String.IsNullOrEmpty(request.NumCredencial)) ? string.Empty : (object)request.NumCredencial;
				FechaEmisionParam.Value = String.IsNullOrEmpty(request.FechaEmision) ? OracleDateTime.Null : (object)request.FechaEmision;
				FechaVencimientoParam.Value = String.IsNullOrEmpty(request.FechaVencimiento) ? OracleDateTime.Null : (object)request.FechaVencimiento;
				InstaladorDtpIdParam.Value = (request.InstaladorId == 0) ? OracleNumber.Null : (object)request.InstaladorId;
				GiroDtpIdParam.Value = (request.GiroId == 0) ? OracleNumber.Null : (object)request.GiroId;
				GiroOtroParam.Value = (String.IsNullOrEmpty(request.GiroOtro)) ? string.Empty : (object)request.GiroOtro;
				RepreLegalRutParam.Value = (request.RepreLegalRut == 0) ? OracleNumber.Null : (object)request.RepreLegalRut;
				RepreLegalDvParam.Value = (String.IsNullOrEmpty(request.RepreLegalDv)) ? string.Empty : (object)request.RepreLegalDv;
				RepreLegalNombreParam.Value = (String.IsNullOrEmpty(request.RepreLegalNombre)) ? string.Empty : (object)request.RepreLegalNombre;
				RepreLegalApellidoPatParam.Value = (String.IsNullOrEmpty(request.RepreLegalApellidoPat)) ? string.Empty : (object)request.RepreLegalApellidoPat;
				RepreLegalApellidoMatParam.Value = (String.IsNullOrEmpty(request.RepreLegalApellidoMat)) ? string.Empty : (object)request.RepreLegalApellidoMat;
				RepreLegalTelefonoParam.Value = (String.IsNullOrEmpty(request.RepreLegalTelefono)) ? string.Empty : (object)request.RepreLegalTelefono;
				RepreLegalCelularParam.Value = (String.IsNullOrEmpty(request.RepreLegalCelular)) ? string.Empty : (object)request.RepreLegalCelular;
				ContactoRutParam.Value = (request.ContactoRut == 0) ? OracleNumber.Null : (object)request.ContactoRut;
				ContactoDvParam.Value = (String.IsNullOrEmpty(request.ContactoDv)) ? string.Empty : (object)request.ContactoDv;
				ContactoNombreParam.Value = (String.IsNullOrEmpty(request.ContactoNombre)) ? string.Empty : (object)request.ContactoNombre;
				ContactoApellidoPatParam.Value = (String.IsNullOrEmpty(request.ContactoApellidoPat)) ? string.Empty : (object)request.ContactoApellidoPat;
				ContactoApellidoMatParam.Value = (String.IsNullOrEmpty(request.ContactoApellidoMat)) ? string.Empty : (object)request.ContactoApellidoMat;
				ContactoTelefonoParam.Value = (String.IsNullOrEmpty(request.ContactoTelefono)) ? string.Empty : (object)request.ContactoTelefono;
				ContactoCelularParam.Value = (String.IsNullOrEmpty(request.ContactoCelular)) ? string.Empty : (object)request.ContactoCelular;
				ContactoEmailParam.Value = (String.IsNullOrEmpty(request.ContactoEmail)) ? string.Empty : (object)request.ContactoEmail;
				CedulaParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.Nombre)) ? string.Empty : (object)request.ArchivoCedula.Nombre;
				CedulaIdParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.decodeId)) ? string.Empty : (object)request.ArchivoCedula.decodeId;
				CertTituloParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.Nombre)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.Nombre;
				CertTituloIdParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.decodeId)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.decodeId;
				CredencialSissParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.Nombre)) ? string.Empty : (object)request.ArchivoCredencialSISS.Nombre;
				CredencialSissIdParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.decodeId)) ? string.Empty : (object)request.ArchivoCredencialSISS.decodeId;
				LocalidadIdsParam.Value = String.IsNullOrEmpty(request.LocalidadesIds) ? "-" : request.LocalidadesIds;

				oraParameters.Add(IdParam);
				oraParameters.Add(EmpresaIdParam);
				oraParameters.Add(CatIdParam);
				oraParameters.Add(TpcIdParam);
				oraParameters.Add(RutParam);
				oraParameters.Add(DvParam);
				oraParameters.Add(NombreParam);
				oraParameters.Add(ApellidoPatParam);
				oraParameters.Add(ApellidoMatParam);
				oraParameters.Add(NacionalidadParam);
				oraParameters.Add(EmailParam);
				oraParameters.Add(CalleParam);
				oraParameters.Add(NroMunicipalParam);
				oraParameters.Add(ComunaParam);
				oraParameters.Add(CiudadParam);
				oraParameters.Add(TelefonoParam);
				oraParameters.Add(CelularParam);
				oraParameters.Add(EsProfesionalParam);
				oraParameters.Add(UniversidadParam);
				oraParameters.Add(ProfesionIdParam);
				oraParameters.Add(NumCredencialParam);
				oraParameters.Add(FechaEmisionParam);
				oraParameters.Add(FechaVencimientoParam);
				oraParameters.Add(InstaladorDtpIdParam);
				oraParameters.Add(GiroDtpIdParam);
				oraParameters.Add(GiroOtroParam);
				oraParameters.Add(RepreLegalRutParam);
				oraParameters.Add(RepreLegalDvParam);
				oraParameters.Add(RepreLegalNombreParam);
				oraParameters.Add(RepreLegalApellidoPatParam);
				oraParameters.Add(RepreLegalApellidoMatParam);
				oraParameters.Add(RepreLegalTelefonoParam);
				oraParameters.Add(RepreLegalCelularParam);
				oraParameters.Add(ContactoRutParam);
				oraParameters.Add(ContactoDvParam);
				oraParameters.Add(ContactoNombreParam);
				oraParameters.Add(ContactoApellidoPatParam);
				oraParameters.Add(ContactoApellidoMatParam);
				oraParameters.Add(ContactoTelefonoParam);
				oraParameters.Add(ContactoCelularParam);
				oraParameters.Add(ContactoEmailParam);
				oraParameters.Add(CedulaParam);
				oraParameters.Add(CedulaIdParam);
				oraParameters.Add(CertTituloParam);
				oraParameters.Add(CertTituloIdParam);
				oraParameters.Add(CredencialSissParam);
				oraParameters.Add(CredencialSissIdParam);
				oraParameters.Add(LocalidadIdsParam);
				oraParameters.Add(p_is_ok);
				oraParameters.Add(p_mensaje_error);


				IdParam.Direction = ParameterDirection.Output;
				p_is_ok.Direction = ParameterDirection.Output;
				p_mensaje_error.Direction = ParameterDirection.Output;
				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.con_contratista_registrar");

				if (p_is_ok.Value.ToString() == "0")
				{
					throw new System.Exception(p_mensaje_error.Value.ToString());
				}

				if (IdParam.Value != DBNull.Value)
				{
					request.Id = Convert.ToInt32(IdParam.Value.ToString());
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static List<ContratistaAdjuntoConfig> ObtenerAdjuntosConfig(int CatId, int TpcId)
		{
			List<ContratistaAdjuntoConfig> Adjuntos = new List<ContratistaAdjuntoConfig>();
			OracleDataReader miDrd = null;
			OracleParameter[] miParams = new OracleParameter[5];
			miParams[0] = new OracleParameter("p_sal", OracleType.Cursor);
			miParams[1] = new OracleParameter("p_is_ok", OracleType.Number);
			miParams[2] = new OracleParameter("p_mensaje_error", OracleType.Number, 500);
			miParams[3] = new OracleParameter("p_cat_id", OracleType.Number);
			miParams[4] = new OracleParameter("p_tpc_id", OracleType.Number);
			//miParams[5] = new OracleParameter("p_tipo_id", OracleType.Number);


			try
			{
				miParams[0].Direction = ParameterDirection.Output;
				miParams[1].Direction = ParameterDirection.Output;
				miParams[2].Direction = ParameterDirection.Output;
				miParams[3].Value = CatId;
				miParams[4].Value = TpcId;
				//miParams[5].Value = TipoId;

				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.listar_con_adjuntos");
				while (miDrd.Read())
				{
					ContratistaAdjuntoConfig Adjunto = new ContratistaAdjuntoConfig();
					Adjunto.Id = Convert.ToInt32(miDrd["ID"]);
					Adjunto.TipoId = Convert.ToInt32(miDrd["TIPO_ID"]);
					Adjunto.Codigo = miDrd["CODIGO"].ToString();
					Adjunto.Descripcion = miDrd["DESCRIPCION"].ToString();
					Adjunto.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
					Adjuntos.Add(Adjunto);
				}

				return Adjuntos;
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

        private static List<ContratistaAdjunto> ObtenerAdjuntos(int ConId)
        {
            List<ContratistaAdjunto> Adjuntos = new List<ContratistaAdjunto>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[2];
            miParams[0] = new OracleParameter("p_sal", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_con_id", OracleType.Number);

            try
            {
                miParams[0].Direction = ParameterDirection.Output;
                miParams[1].Value = ConId;
               
                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.listar_con_adjuntos");
                while (miDrd.Read())
                {
                    ContratistaAdjunto Adjunto = new ContratistaAdjunto();
                    Adjunto.Id = Convert.ToInt32(miDrd["ID"]);
                    Adjunto.TipoId = Convert.ToInt32(miDrd["TIPO_ID"]);
                    Adjunto.Codigo = miDrd["CODIGO"].ToString();
                    Adjunto.Descripcion = miDrd["DESCRIPCION"].ToString();
                    Adjunto.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
                    if (!String.IsNullOrEmpty(miDrd["ARCHIVO_ID"].ToString())) {
                        Adjunto.Archivo = new Archivo() { 
							Nombre = miDrd["ARCHIVO_NOMBRE"].ToString(), 
							Id = miDrd["ARCHIVO_ID"].ToString(), 
							ConfigId = Convert.ToInt32(miDrd["ARCHIVO_INTERNAL_ID"]) 
						};
                    }
                    Adjuntos.Add(Adjunto);
                }

                return Adjuntos;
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

        private static void AgregarAdjunto(ContratistaDatosAdjunto datos)
		{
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

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.con_agregar_adjunto");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static List<Profesion> ObtenerContratistaProfesion()
		{
			List<Profesion> Profesiones = new List<Profesion>();
			OracleDataReader miDrd = null;
			OracleParameter[] miParams = new OracleParameter[3];
			miParams[0] = new OracleParameter("p_sal", OracleType.Cursor);
			miParams[1] = new OracleParameter("p_is_ok", OracleType.Number);
			miParams[2] = new OracleParameter("p_mensaje_error", OracleType.Number, 500);


			try
			{
				miParams[0].Direction = ParameterDirection.Output;
				miParams[1].Direction = ParameterDirection.Output;
				miParams[2].Direction = ParameterDirection.Output;

				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.listar_con_profesion");
				while (miDrd.Read())
				{
					Profesion profesion = new Profesion();
					profesion.Id = Convert.ToInt32(miDrd["ID"]);
					profesion.TipoId = String.IsNullOrEmpty(miDrd["TIPO_ID"].ToString()) ? 0 : Convert.ToInt32(miDrd["TIPO_ID"]);
					profesion.Tipo = miDrd["TIPO"].ToString();
					profesion.Codigo = miDrd["CODIGO"].ToString();
					profesion.Descripcion = miDrd["DESCRIPCION"].ToString();
					profesion.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
					Profesiones.Add(profesion);
				}

				return Profesiones;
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

		private static List<Profesion> ObtenerSocioProfesion()
		{
			List<Profesion> Profesiones = new List<Profesion>();
			OracleDataReader miDrd = null;
			OracleParameter[] miParams = new OracleParameter[3];
			miParams[0] = new OracleParameter("p_sal", OracleType.Cursor);
			miParams[1] = new OracleParameter("p_is_ok", OracleType.Number);
			miParams[2] = new OracleParameter("p_mensaje_error", OracleType.Number, 500);


			try
			{
				miParams[0].Direction = ParameterDirection.Output;
				miParams[1].Direction = ParameterDirection.Output;
				miParams[2].Direction = ParameterDirection.Output;

				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.listar_cso_profesion");
				while (miDrd.Read())
				{
					Profesion profesion = new Profesion();
					profesion.Id = Convert.ToInt32(miDrd["ID"]);
					profesion.TipoId = String.IsNullOrEmpty(miDrd["TIPO_ID"].ToString()) ? 0 : Convert.ToInt32(miDrd["TIPO_ID"]);
					profesion.Tipo = miDrd["TIPO"].ToString();
					profesion.Codigo = miDrd["CODIGO"].ToString();
					profesion.Descripcion = miDrd["DESCRIPCION"].ToString();
					profesion.Requerido = miDrd["OBLIGATORIO"].ToString() == "1";
					Profesiones.Add(profesion);
				}

				return Profesiones;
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

		private static void InsertarExperiencia(ContratistaDatosExperiencia request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CEX_ID", OracleType.Number);
			OracleParameter ConIdParam = new OracleParameter("P_CEX_CON_ID", OracleType.Number);
			OracleParameter TexIdParam = new OracleParameter("P_CEX_TEX_ID", OracleType.Number);
			OracleParameter ApasDtpIdParam = new OracleParameter("P_CEX_APAS_DTP_ID", OracleType.Number);
			OracleParameter InstalacionDtpIdParam = new OracleParameter("P_CEX_INSTALACION_DTP_ID", OracleType.Number);
			OracleParameter CantidadParam = new OracleParameter("P_CEX_CANTIDAD", OracleType.Number);
			OracleParameter InstitucionParam = new OracleParameter("P_CEX_INSTITUCION", OracleType.VarChar);
			OracleParameter AdjuntoParam = new OracleParameter("P_CEX_ADJUNTO", OracleType.VarChar);
			OracleParameter AdjuntoIdParam = new OracleParameter("P_CEX_ADJUNTO_ID", OracleType.VarChar);
			OracleParameter EmpresaParam = new OracleParameter("P_CEX_EMPRESA", OracleType.VarChar);
			OracleParameter DepartamentoParam = new OracleParameter("P_CEX_DEPARTAMENTO", OracleType.VarChar);
			OracleParameter CargoParam = new OracleParameter("P_CEX_CARGO", OracleType.VarChar);
			OracleParameter NumMesesParam = new OracleParameter("P_CEX_NUM_MESES", OracleType.Number);
			OracleParameter RazonSocialParam = new OracleParameter("P_CEX_RAZON_SOCIAL", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				ConIdParam.Value = request.ConId;
				TexIdParam.Value = request.TexId;
				ApasDtpIdParam.Value = (request.ApasId == 0) ? OracleNumber.Null : (object)request.ApasId;
				InstalacionDtpIdParam.Value = (request.InstalacionId == 0) ? OracleNumber.Null : (object)request.InstalacionId;
				CantidadParam.Value = request.Cantidad;
				InstitucionParam.Value = request.Institucion;
				AdjuntoParam.Value = (null == request.ArchivoAdjunto || String.IsNullOrEmpty(request.ArchivoAdjunto.Nombre)) ? string.Empty : (object)request.ArchivoAdjunto.Nombre;
				AdjuntoIdParam.Value = (null == request.ArchivoAdjunto || String.IsNullOrEmpty(request.ArchivoAdjunto.decodeId)) ? string.Empty : (object)request.ArchivoAdjunto.decodeId;
				EmpresaParam.Value = (String.IsNullOrEmpty(request.Empresa)) ? string.Empty : (object)request.Empresa;
				DepartamentoParam.Value = (String.IsNullOrEmpty(request.Departamento)) ? string.Empty : (object)request.Departamento;
				CargoParam.Value = (String.IsNullOrEmpty(request.Cargo)) ? string.Empty : (object)request.Cargo;
				NumMesesParam.Value = (request.NumMeses == 0) ? OracleNumber.Null : (object)request.NumMeses;
				RazonSocialParam.Value = (String.IsNullOrEmpty(request.RazonSocial)) ? string.Empty : (object)request.RazonSocial;

				oraParameters.Add(IdParam);
				oraParameters.Add(ConIdParam);
				oraParameters.Add(TexIdParam);
				oraParameters.Add(ApasDtpIdParam);
				oraParameters.Add(InstalacionDtpIdParam);
				oraParameters.Add(CantidadParam);
				oraParameters.Add(InstitucionParam);
				oraParameters.Add(AdjuntoParam);
				oraParameters.Add(AdjuntoIdParam);
				oraParameters.Add(EmpresaParam);
				oraParameters.Add(DepartamentoParam);
				oraParameters.Add(CargoParam);
				oraParameters.Add(NumMesesParam);
				oraParameters.Add(RazonSocialParam);

				IdParam.Direction = ParameterDirection.Output;
				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.guardar_cex_contratista_experiencia");
				if (IdParam.Value != DBNull.Value)
				{
					request.Id = Convert.ToInt32(IdParam.Value.ToString());
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void ModificarExperiencia(ContratistaDatosExperienciaEditar request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CEX_ID", OracleType.Number);
			OracleParameter TexIdParam = new OracleParameter("P_CEX_TEX_ID", OracleType.Number);
			OracleParameter ApasDtpIdParam = new OracleParameter("P_CEX_APAS_DTP_ID", OracleType.Number);
			OracleParameter InstalacionDtpIdParam = new OracleParameter("P_CEX_INSTALACION_DTP_ID", OracleType.Number);
			OracleParameter CantidadParam = new OracleParameter("P_CEX_CANTIDAD", OracleType.Number);
			OracleParameter InstitucionParam = new OracleParameter("P_CEX_INSTITUCION", OracleType.VarChar);
			OracleParameter AdjuntoParam = new OracleParameter("P_CEX_ADJUNTO", OracleType.VarChar);
			OracleParameter AdjuntoIdParam = new OracleParameter("P_CEX_ADJUNTO_ID", OracleType.VarChar);
			OracleParameter EmpresaParam = new OracleParameter("P_CEX_EMPRESA", OracleType.VarChar);
			OracleParameter DepartamentoParam = new OracleParameter("P_CEX_DEPARTAMENTO", OracleType.VarChar);
			OracleParameter CargoParam = new OracleParameter("P_CEX_CARGO", OracleType.VarChar);
			OracleParameter NumMesesParam = new OracleParameter("P_CEX_NUM_MESES", OracleType.Number);
			OracleParameter RazonSocialParam = new OracleParameter("P_CEX_RAZON_SOCIAL", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				TexIdParam.Value = request.TexId;
				ApasDtpIdParam.Value = (request.ApasId == 0) ? OracleNumber.Null : (object)request.ApasId;
				InstalacionDtpIdParam.Value = (request.InstalacionId == 0) ? OracleNumber.Null : (object)request.InstalacionId;
				CantidadParam.Value = request.Cantidad;
				InstitucionParam.Value = request.Institucion;
				AdjuntoParam.Value = (null == request.ArchivoAdjunto || String.IsNullOrEmpty(request.ArchivoAdjunto.Nombre)) ? string.Empty : (object)request.ArchivoAdjunto.Nombre;
				AdjuntoIdParam.Value = (null == request.ArchivoAdjunto || String.IsNullOrEmpty(request.ArchivoAdjunto.decodeId)) ? string.Empty : (object)request.ArchivoAdjunto.decodeId;
				EmpresaParam.Value = (String.IsNullOrEmpty(request.Empresa)) ? string.Empty : (object)request.Empresa;
				DepartamentoParam.Value = (String.IsNullOrEmpty(request.Departamento)) ? string.Empty : (object)request.Departamento;
				CargoParam.Value = (String.IsNullOrEmpty(request.Cargo)) ? string.Empty : (object)request.Cargo;
				NumMesesParam.Value = (request.NumMeses == 0) ? OracleNumber.Null : (object)request.NumMeses;
				RazonSocialParam.Value = (String.IsNullOrEmpty(request.RazonSocial)) ? string.Empty : (object)request.RazonSocial;

				oraParameters.Add(IdParam);
				oraParameters.Add(TexIdParam);
				oraParameters.Add(ApasDtpIdParam);
				oraParameters.Add(InstalacionDtpIdParam);
				oraParameters.Add(CantidadParam);
				oraParameters.Add(InstitucionParam);
				oraParameters.Add(AdjuntoParam);
				oraParameters.Add(AdjuntoIdParam);
				oraParameters.Add(EmpresaParam);
				oraParameters.Add(DepartamentoParam);
				oraParameters.Add(CargoParam);
				oraParameters.Add(NumMesesParam);
				oraParameters.Add(RazonSocialParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_cex_contratista_experiencia");
				request.Id = Convert.ToInt32(IdParam.Value.ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static List<ContratistaDatosExperiencia> ObtenerExperiencias(int contratistaID)
		{
			List<ContratistaDatosExperiencia> experiencias = new List<ContratistaDatosExperiencia>();
			OracleDataReader dr = null;
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter curParam = new OracleParameter("cur", OracleType.Cursor);
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				curParam.Direction = ParameterDirection.Output;
				IdParam.Value = contratistaID;

				oraParameters.Add(curParam);
				oraParameters.Add(IdParam);

				dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.obtener_cex_contratista_experiencia");
				while (dr.Read())
				{
					ContratistaDatosExperiencia experiencia = new ContratistaDatosExperiencia();
					experiencia.Id = Convert.ToInt32(dr["ID"]);
					experiencia.InstalacionId = String.IsNullOrEmpty(dr["TIPO_INSTALACION_ID"].ToString()) ? 0 : Convert.ToInt32(dr["TIPO_INSTALACION_ID"].ToString());
					experiencia.Instalacion = dr["TIPO_INSTALACION"].ToString();
					experiencia.Institucion = dr["INSTITUCION"].ToString();
					experiencia.NumMeses = String.IsNullOrEmpty(dr["NUM_MESES"].ToString()) ? 0 : Convert.ToInt32(dr["NUM_MESES"].ToString());
					experiencia.RazonSocial = dr["RAZON_SOCIAL"].ToString();
					experiencia.TexId = String.IsNullOrEmpty(dr["TEX_ID"].ToString()) ? 0 : Convert.ToInt32(dr["TEX_ID"].ToString());
					experiencia.Empresa = dr["EMPRESA"].ToString();
					experiencia.Cargo = dr["CARGO"].ToString();
					experiencia.Departamento = dr["DEPARTAMENTO"].ToString();
					experiencia.ApasId = String.IsNullOrEmpty(dr["APAS_ID"].ToString()) ? 0 : Convert.ToInt32(dr["APAS_ID"].ToString());
					experiencia.Apas = dr["APAS"].ToString();
					experiencia.Cantidad = String.IsNullOrEmpty(dr["CANTIDAD"].ToString()) ? 0 : Convert.ToInt32(dr["CANTIDAD"].ToString());
					if (!String.IsNullOrEmpty(dr["ADJUNTO_ID"].ToString())) {
						experiencia.ArchivoAdjunto = new Archivo();
						experiencia.ArchivoAdjunto.Nombre = dr["ADJUNTO"].ToString();
						experiencia.ArchivoAdjunto.Id = dr["ADJUNTO_ID"].ToString();
					}

					experiencias.Add(experiencia);
				}

				return experiencias;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void EliminarExperiencia(int experienciaID)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CEX_ID", OracleType.Number);
			
			try
			{
				//Asignar Valores
				IdParam.Value = experienciaID;
				
				oraParameters.Add(IdParam);
				
				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.eliminar_cex_contratista_experiencia");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void InsertarSocio(ContratistaDatosSocio request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CSO_ID", OracleType.Number);
			OracleParameter ConIdParam = new OracleParameter("P_CSO_CON_ID", OracleType.Number);
			OracleParameter PoseeCredencialSissParam = new OracleParameter("P_CSO_POSEE_CREDENCIAL_SISS", OracleType.Number);
			OracleParameter RutParam = new OracleParameter("P_CSO_RUT", OracleType.Number);
			OracleParameter DvParam = new OracleParameter("P_CSO_DV", OracleType.VarChar);
			OracleParameter NombreParam = new OracleParameter("P_CSO_NOMBRE", OracleType.VarChar);
			OracleParameter ApellidoPatParam = new OracleParameter("P_CSO_APELLIDO_PAT", OracleType.VarChar);
			OracleParameter ApellidoMatParam = new OracleParameter("P_CSO_APELLIDO_MAT", OracleType.VarChar);
			OracleParameter TelefonoParam = new OracleParameter("P_CSO_TELEFONO", OracleType.VarChar);
			OracleParameter CelularParam = new OracleParameter("P_CSO_CELULAR", OracleType.VarChar);
			OracleParameter ProfesionIdParam = new OracleParameter("P_CSO_PROFESION_ID", OracleType.Number);
			OracleParameter CedulaParam = new OracleParameter("P_CSO_CEDULA", OracleType.VarChar);
			OracleParameter CedulaIdParam = new OracleParameter("P_CSO_CEDULA_ID", OracleType.VarChar);
			OracleParameter CertTituloParam = new OracleParameter("P_CSO_CERT_TITULO", OracleType.VarChar);
			OracleParameter CertTituloIdParam = new OracleParameter("P_CSO_CERT_TITULO_ID", OracleType.VarChar);
			OracleParameter CredencialSissParam = new OracleParameter("P_CSO_CREDENCIAL_SISS", OracleType.VarChar);
			OracleParameter CredencialSissIdParam = new OracleParameter("P_CSO_CREDENCIAL_SISS_ID", OracleType.VarChar);
			OracleParameter NumCredencialParam = new OracleParameter("P_CSO_NUM_CREDENCIAL", OracleType.VarChar);
			OracleParameter FechaEmisionParam = new OracleParameter("P_CSO_FECHA_EMISION", OracleType.DateTime);
			OracleParameter FechaVencimientoParam = new OracleParameter("P_CSO_FECHA_VENCIMIENTO", OracleType.DateTime);
			OracleParameter InstaladorDtpIdParam = new OracleParameter("P_CSO_INSTALADOR_DTP_ID", OracleType.Number);
			OracleParameter OtraProfesionParam = new OracleParameter("P_CSO_OTRA_PROFESION", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				ConIdParam.Value = request.ConId;
				PoseeCredencialSissParam.Value = request.PoseeCredencialSiss ? 1 : 0;
				RutParam.Value = request.Rut;
				DvParam.Value = request.Dv;
				NombreParam.Value = request.Nombre;
				ApellidoPatParam.Value = (String.IsNullOrEmpty(request.ApellidoPat)) ? string.Empty : (object)request.ApellidoPat;
				ApellidoMatParam.Value = (String.IsNullOrEmpty(request.ApellidoMat)) ? string.Empty : (object)request.ApellidoMat;
				TelefonoParam.Value = (String.IsNullOrEmpty(request.Telefono)) ? string.Empty : (object)request.Telefono;
				CelularParam.Value = (String.IsNullOrEmpty(request.Celular)) ? string.Empty : (object)request.Celular;
				ProfesionIdParam.Value = request.ProfesionId;
				CedulaParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.Nombre)) ? string.Empty : (object)request.ArchivoCedula.Nombre;
				CedulaIdParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.decodeId)) ? string.Empty : (object)request.ArchivoCedula.decodeId;
				CertTituloParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.Nombre)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.Nombre;
				CertTituloIdParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.decodeId)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.decodeId;
				CredencialSissParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.Nombre)) ? string.Empty : (object)request.ArchivoCredencialSISS.Nombre;
				CredencialSissIdParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.decodeId)) ? string.Empty : (object)request.ArchivoCredencialSISS.decodeId;
				NumCredencialParam.Value = (String.IsNullOrEmpty(request.NumCredencial)) ? string.Empty : (object)request.NumCredencial;
				FechaEmisionParam.Value = (request.FechaEmision == "") ? OracleDateTime.Null : (object)request.FechaEmision;
				FechaVencimientoParam.Value = (request.FechaVencimiento == "") ? OracleDateTime.Null : (object)request.FechaVencimiento;
				InstaladorDtpIdParam.Value = (request.TipoInstaladorId == 0) ? OracleNumber.Null : (object)request.TipoInstaladorId;
				OtraProfesionParam.Value = (String.IsNullOrEmpty(request.OtraProfesion)) ? string.Empty : (object)request.OtraProfesion;

				oraParameters.Add(IdParam);
				oraParameters.Add(ConIdParam);
				oraParameters.Add(PoseeCredencialSissParam);
				oraParameters.Add(RutParam);
				oraParameters.Add(DvParam);
				oraParameters.Add(NombreParam);
				oraParameters.Add(ApellidoPatParam);
				oraParameters.Add(ApellidoMatParam);
				oraParameters.Add(TelefonoParam);
				oraParameters.Add(CelularParam);
				oraParameters.Add(ProfesionIdParam);
				oraParameters.Add(CedulaParam);
				oraParameters.Add(CedulaIdParam);
				oraParameters.Add(CertTituloParam);
				oraParameters.Add(CertTituloIdParam);
				oraParameters.Add(CredencialSissParam);
				oraParameters.Add(CredencialSissIdParam);
				oraParameters.Add(NumCredencialParam);
				oraParameters.Add(FechaEmisionParam);
				oraParameters.Add(FechaVencimientoParam);
				oraParameters.Add(InstaladorDtpIdParam);
				oraParameters.Add(OtraProfesionParam);

				if (request.Id == 0)
				{
					IdParam.Direction = ParameterDirection.Output;
					UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.guardar_cso_contratista_socio");
					if (IdParam.Value != DBNull.Value)
					{
						request.Id = Convert.ToInt32(IdParam.Value.ToString());
					}
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void ModificarSocio(ContratistaDatosSocioEditar request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CSO_ID", OracleType.Number);
			OracleParameter PoseeCredencialSissParam = new OracleParameter("P_CSO_POSEE_CREDENCIAL_SISS", OracleType.Number);
			OracleParameter ProfesionIdParam = new OracleParameter("P_CSO_PROFESION_ID", OracleType.Number);
			OracleParameter CedulaParam = new OracleParameter("P_CSO_CEDULA", OracleType.VarChar);
			OracleParameter CedulaIdParam = new OracleParameter("P_CSO_CEDULA_ID", OracleType.VarChar);
			OracleParameter CertTituloParam = new OracleParameter("P_CSO_CERT_TITULO", OracleType.VarChar);
			OracleParameter CertTituloIdParam = new OracleParameter("P_CSO_CERT_TITULO_ID", OracleType.VarChar);
			OracleParameter CredencialSissParam = new OracleParameter("P_CSO_CREDENCIAL_SISS", OracleType.VarChar);
			OracleParameter CredencialSissIdParam = new OracleParameter("P_CSO_CREDENCIAL_SISS_ID", OracleType.VarChar);
			OracleParameter NumCredencialParam = new OracleParameter("P_CSO_NUM_CREDENCIAL", OracleType.VarChar);
			OracleParameter FechaEmisionParam = new OracleParameter("P_CSO_FECHA_EMISION", OracleType.DateTime);
			OracleParameter FechaVencimientoParam = new OracleParameter("P_CSO_FECHA_VENCIMIENTO", OracleType.DateTime);
			OracleParameter InstaladorDtpIdParam = new OracleParameter("P_CSO_INSTALADOR_DTP_ID", OracleType.Number);
			OracleParameter OtraProfesionParam = new OracleParameter("P_CSO_OTRA_PROFESION", OracleType.VarChar);

			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				PoseeCredencialSissParam.Value = request.PoseeCredencialSiss ? 1 : 0;
				ProfesionIdParam.Value = request.ProfesionId;
				CedulaParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.Nombre)) ? string.Empty : (object)request.ArchivoCedula.Nombre;
				CedulaIdParam.Value = (null == request.ArchivoCedula || String.IsNullOrEmpty(request.ArchivoCedula.decodeId)) ? string.Empty : (object)request.ArchivoCedula.decodeId;
				CertTituloParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.Nombre)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.Nombre;
				CertTituloIdParam.Value = (null == request.ArchivoCertificadoTitulo || String.IsNullOrEmpty(request.ArchivoCertificadoTitulo.decodeId)) ? string.Empty : (object)request.ArchivoCertificadoTitulo.decodeId;
				CredencialSissParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.Nombre)) ? string.Empty : (object)request.ArchivoCredencialSISS.Nombre;
				CredencialSissIdParam.Value = (null == request.ArchivoCredencialSISS || String.IsNullOrEmpty(request.ArchivoCredencialSISS.decodeId)) ? string.Empty : (object)request.ArchivoCredencialSISS.decodeId;
				NumCredencialParam.Value = (String.IsNullOrEmpty(request.NumCredencial)) ? string.Empty : (object)request.NumCredencial;
				FechaEmisionParam.Value = String.IsNullOrEmpty(request.FechaEmision) ? OracleDateTime.Null : (object)request.FechaEmision;
				FechaVencimientoParam.Value = String.IsNullOrEmpty(request.FechaVencimiento) ? OracleDateTime.Null : (object)request.FechaVencimiento;
				InstaladorDtpIdParam.Value = (request.TipoInstaladorId == 0) ? OracleNumber.Null : (object)request.TipoInstaladorId;
				OtraProfesionParam.Value = (String.IsNullOrEmpty(request.OtraProfesion)) ? string.Empty : (object)request.OtraProfesion;

				oraParameters.Add(IdParam);
				oraParameters.Add(PoseeCredencialSissParam);
				oraParameters.Add(ProfesionIdParam);
				oraParameters.Add(CedulaParam);
				oraParameters.Add(CedulaIdParam);
				oraParameters.Add(CertTituloParam);
				oraParameters.Add(CertTituloIdParam);
				oraParameters.Add(CredencialSissParam);
				oraParameters.Add(CredencialSissIdParam);
				oraParameters.Add(NumCredencialParam);
				oraParameters.Add(FechaEmisionParam);
				oraParameters.Add(FechaVencimientoParam);
				oraParameters.Add(InstaladorDtpIdParam);
				oraParameters.Add(OtraProfesionParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_cso_contratista_socio");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static List<ContratistaDatosSocio> ObtenerSocios(int contratistaID)
		{
			List<ContratistaDatosSocio> socios = new List<ContratistaDatosSocio>();
			OracleDataReader dr = null;
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter curParam = new OracleParameter("cur", OracleType.Cursor);
			OracleParameter IdParam = new OracleParameter("P_CON_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				curParam.Direction = ParameterDirection.Output;
				IdParam.Value = contratistaID;

				oraParameters.Add(curParam);
				oraParameters.Add(IdParam);

				dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.obtener_con_contratista_socio");
				while (dr.Read())
				{
					ContratistaDatosSocio socio = new ContratistaDatosSocio();
					socio.Id = Convert.ToInt32(dr["ID"]);
					socio.ApellidoMat = dr["APELLIDO_MAT"].ToString();
					socio.ApellidoPat = dr["APELLIDO_PAT"].ToString();
					socio.Celular = dr["CELULAR"].ToString();
					socio.ConId = Convert.ToInt32(dr["CON_ID"]);
					socio.Nombre = dr["NOMBRE"].ToString();
					socio.Rut = Convert.ToInt32(dr["RUT"].ToString());
					socio.Dv = dr["DV"].ToString();
					socio.FechaEmision = dr["FECHA_EMISION"].ToString();
					socio.FechaVencimiento = dr["FECHA_VENCIMIENTO"].ToString();
					socio.NumCredencial = dr["NUM_CREDENCIAL"].ToString();
					socio.OtraProfesion = dr["OTRA_PROFESION"].ToString();
					socio.Telefono = dr["TELEFONO"].ToString();
					socio.PoseeCredencialSiss = dr["POSEE_CREDENCIAL_SISS"].ToString() == "1";
					socio.TipoInstaladorId = String.IsNullOrEmpty(dr["TIPO_INSTALADOR_ID"].ToString()) ? 0 : Convert.ToInt32(dr["TIPO_INSTALADOR_ID"].ToString());
					socio.TipoInstalador = dr["TIPO_INSTALADOR"].ToString();
					socio.ProfesionId = String.IsNullOrEmpty(dr["PROFESION_ID"].ToString()) ? 0 : Convert.ToInt32(dr["PROFESION_ID"].ToString());
					socio.Profesion = dr["PROFESION"].ToString();

					if (!String.IsNullOrEmpty(dr["CEDULA_ID"].ToString()))
					{
						socio.ArchivoCedula = new Archivo();
						socio.ArchivoCedula.Nombre = dr["CEDULA"].ToString();
						socio.ArchivoCedula.Id = dr["CEDULA_ID"].ToString();
					}

					if (!String.IsNullOrEmpty(dr["CERT_TITULO_ID"].ToString()))
					{
						socio.ArchivoCertificadoTitulo = new Archivo();
						socio.ArchivoCertificadoTitulo.Nombre = dr["CERT_TITULO"].ToString();
						socio.ArchivoCertificadoTitulo.Id = dr["CERT_TITULO_ID"].ToString();
					}

					if (!String.IsNullOrEmpty(dr["CREDENCIAL_SISS"].ToString()))
					{
						socio.ArchivoCredencialSISS = new Archivo();
						socio.ArchivoCredencialSISS.Nombre = dr["CREDENCIAL_SISS"].ToString();
						socio.ArchivoCredencialSISS.Id = dr["CREDENCIAL_SISS_ID"].ToString();
					}

					socios.Add(socio);
				}

				return socios;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void EliminarSocio(int socioID)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_CSO_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				IdParam.Value = socioID;

				oraParameters.Add(IdParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.eliminar_cos_contratista_socio");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        private static void ModificarDatosCategoria(int contratistaID, ContratistaDatosCategoriaEditar datosCategoriaEditar)
        {
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IdConParam = new OracleParameter("P_CON_ID", OracleType.Number);
            OracleParameter IdCatParam = new OracleParameter("P_CAT_ID", OracleType.Number);

            try
            {
                //Asignar Valores
                IdConParam.Value = contratistaID;
                IdCatParam.Value = datosCategoriaEditar.CatId;

                oraParameters.Add(IdConParam);
                oraParameters.Add(IdCatParam);

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.modificar_con_categoria");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void CambiarEstado(int ContratistaID, int EstadoID)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter ConIdParam = new OracleParameter("P_CON_ID", OracleType.Number);
				OracleParameter EstadoIdParam = new OracleParameter("P_ESTADO_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				ConIdParam.Value = ContratistaID;
				EstadoIdParam.Value = EstadoID;

				oraParameters.Add(ConIdParam);
				oraParameters.Add(EstadoIdParam);


				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.con_cambio_estado");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        private static BoletaGarantiaConfigResponse BoletaGarantiaConfig(int EmpresaID) {
            BoletaGarantiaConfigResponse response = new BoletaGarantiaConfigResponse();

            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[2];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);

            try
            {
                miParams[1].Value = EmpresaID;


                miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.boleta_config");
                while (miDrd.Read())
                {
                    DatosResultadoContratistaBusqueda Item = new DatosResultadoContratistaBusqueda();
                    response.EmpresaId = Convert.ToInt32(miDrd["EMPRESA_ID"]);
                    response.VigenciaMinimaMeses = Convert.ToInt32(miDrd["VIGENCIA_MIN"].ToString());
                    response.ValorPrimeraCategoria = Convert.ToInt32(miDrd["PC_VALOR"]);
                    response.ValorSegundaCategoria = Convert.ToInt32(miDrd["SC_VALOR"]);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<DatosResultadoContratistaBusqueda> Buscar(FiltrosContratistaBusqueda filtros)
        {
            List<DatosResultadoContratistaBusqueda> Resultado = new List<DatosResultadoContratistaBusqueda>();
            OracleDataReader miDrd = null;
            OracleParameter[] miParams = new OracleParameter[8];
            miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[1] = new OracleParameter("p_empresa_id", OracleType.Number);
            miParams[2] = new OracleParameter("p_rut", OracleType.Number);
            miParams[3] = new OracleParameter("p_nombre", OracleType.VarChar);
            miParams[4] = new OracleParameter("p_cat_id", OracleType.Number);
            miParams[5] = new OracleParameter("p_tpc_id", OracleType.Number);
            miParams[6] = new OracleParameter("p_id", OracleType.Number);
			miParams[7] = new OracleParameter("p_tiene_proy_envergadura", OracleType.Number);


			try
            {
                miParams[1].Value = filtros.EmpresaId;
                miParams[2].Value = filtros.Rut;
                miParams[3].Value = (String.IsNullOrEmpty(filtros.Nombre)) ? string.Empty : filtros.Nombre;
                miParams[4].Value = filtros.CategoriaId;
                miParams[5].Value = filtros.TipoId;
                miParams[6].Value = 0;
				miParams[7].Value = filtros.TieneProyEnvergadura ? 1 : 0;

				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.con_buscar");
                while (miDrd.Read())
                {
                    DatosResultadoContratistaBusqueda Item = new DatosResultadoContratistaBusqueda();
                    Item.Id = Convert.ToInt32(miDrd["ID"]);
                    Item.Rut = miDrd["RUT"].ToString();
                    Item.CatID = Convert.ToInt32(miDrd["CAT_ID"]);
                    Item.TpcID = Convert.ToInt32(miDrd["TPC_ID"]);
                    Item.Nombre = miDrd["NOMBRE"].ToString();
                    Item.Categoria = miDrd["CATEGORIA"].ToString();
                    Item.Tipo = miDrd["TIPO"].ToString();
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

	public class ContratistaDatos {
		public int Id = 0;
		public int EmpresaId = 0;
		public string Empresa;
		public string Timestamp;
		public int CatId = 0;
		public string Categoria;
		public int TpcId = 0;
		public string TipoPersona;
		public int Rut;
		public string Dv;
		public string Nombre;
		public string ApellidoPat;
		public string ApellidoMat;
		public string Nacionalidad;
		public string Email;
		public string Calle;
		public string NroMunicipal;
		public int Comuna;
		public int Ciudad;
		public string Telefono;
		public string Celular;
		public bool EsProfesional;
		public string Universidad;
		public int ProfesionId = 0;
		public string Profesion;
		public string NumCredencial;
		public string FechaEmision;
		public string FechaVencimiento;
		public int InstaladorId = 0;
		public string InstaladorTipo;
		public int GiroId = 0;
		public string GiroTipo;
		public string GiroOtro;
		
		public int EstadoId = 0;
		public string Estado;
		public string EstadoFecha;
		public string RechazoMotivo;
		public string EstadoObs;
		public string EstadoResponsableId;
		public string EstadoResponsable;

		public int RepreLegalRut;
		public string RepreLegalDv;
		public string RepreLegalNombre;
		public string RepreLegalApellidoPat;
		public string RepreLegalApellidoMat;
		public string RepreLegalTelefono;
		public string RepreLegalCelular;

		public int ContactoRut;
		public string ContactoDv;
		public string ContactoNombre;
		public string ContactoApellidoPat;
		public string ContactoApellidoMat;
		public string ContactoTelefono;
		public string ContactoCelular;
		public string ContactoEmail;

		public int BoleGaraTomadorRut;
		public string BoleGaraTomadorDv;
		public string BoleGaraTomadorNombre;
		public string BoleGaraNumDocumento;
		public string BoleGaraBanco;
		public string BoleGaraFechaEmision;
		public string BoleGaraFechaVencimiento;
		public int BoleGaraMonto;
		
		public Archivo ArchivoBoleta;
		public Archivo ArchivoCedula;
		public Archivo ArchivoCertificadoTitulo;
		public Archivo ArchivoCredencialSISS;
		public Archivo ArchivoCertificado;

		public List<LocalidadDatos> Localidades;
		public List<ContratistaDatosExperiencia> Experiencias;
		public List<ContratistaDatosSocio> Socios;
	}

	public class ContratistaDatosRequest
	{
		public string AccessToken;

		public ContratistaDatosRequest()
		{

		}
	}

	public class ContratistaDatosResponse
	{
		public Status Status;
		public ContratistaDatos Datos;

		public ContratistaDatosResponse()
		{

		}
	}

	public class RegistroContratistaRequest {
		public int Id;
		public int EmpresaId;
		public int CatId;
		public int TpcId;
		public int Rut;
		public string Dv;
		public string Nombre;
		public string ApellidoPat;
		public string ApellidoMat;
		public string Nacionalidad;
		public string Email;
		public string Calle;
		public string NroMunicipal;
		public int Comuna;
		public int Ciudad;
		public string Telefono;
		public string Celular;
		public bool EsProfesional;
		public string Universidad;
		public int ProfesionId;
		public string NumCredencial;
		public string FechaEmision;
		public string FechaVencimiento;
		public int InstaladorId;
		public int GiroId;
		public string GiroOtro;
		public int RepreLegalRut;
		public string RepreLegalDv;
		public string RepreLegalNombre;
		public string RepreLegalApellidoPat;
		public string RepreLegalApellidoMat;
		public string RepreLegalTelefono;
		public string RepreLegalCelular;
		public int ContactoRut;
		public string ContactoDv;
		public string ContactoNombre;
		public string ContactoApellidoPat;
		public string ContactoApellidoMat;
		public string ContactoTelefono;
		public string ContactoCelular;
		public string ContactoEmail;
		public string LocalidadesIds;

		public Archivo ArchivoCedula;
		public Archivo ArchivoCertificadoTitulo;
		public Archivo ArchivoCredencialSISS;
	}

	public class BoletaGarantiaConfigResponse
	{
		public Status Status;
		public int EmpresaId;
        public int VigenciaMinimaMeses;
        public int ValorPrimeraCategoria;
        public int ValorSegundaCategoria;

        public BoletaGarantiaConfigResponse()
		{

		}
	}

    public class RegistroContratistaResponse
    {
        public Status Status;
        public string AccessToken;
        public int Id;
        public RegistroContratistaResponse()
        {

        }
    }

    #region PROFESION
    public class Profesion
	{
		public int Id;
		public string Codigo;
		public int TipoId;
		public string Tipo;
		public string Descripcion;
		public bool Requerido;

		public Profesion()
		{
		}
	}

	public class ListarProfesionResponse
	{
		public Status Status;
		public List<Profesion> Profesiones;
		public ListarProfesionResponse()
		{

		}
	}
	#endregion

	#region ADJUNTO
	public class ContratistaAdjuntoConfig {
		public int Id;
		public int TipoId;
		public string Codigo;
		public string Descripcion;
		public bool Requerido;

		public ContratistaAdjuntoConfig()
		{
		}
	}

	public class ListarContratistaAdjuntoConfigResponse
	{
		public Status Status;
		public List<ContratistaAdjuntoConfig> Adjuntos;
		public ListarContratistaAdjuntoConfigResponse()
		{

		}
	}

    public class ContratistaAdjunto
    {
        public int Id;
        public int TipoId;
        public string Codigo;
        public string Descripcion;
        public bool Requerido;
        public Archivo Archivo;

        public ContratistaAdjunto()
        {
        }
    }

    public class ListarContratistaAdjuntoResponse
    {
        public Status Status;
        public List<ContratistaAdjunto> Adjuntos;
        public ListarContratistaAdjuntoResponse()
        {

        }
    }

    #endregion

    #region EXPERIENCIA
    public class ContratistaDatosExperiencia {
		public int Id = 0;
		public int ConId = 0;
		public int TexId = 0;
		public int ApasId = 0;
		public string Apas;
		public int InstalacionId = 0;
		public string Instalacion;
		public int Cantidad;
		public string Institucion;
		public string Empresa;
		public string Departamento;
		public string Cargo;
		public int NumMeses;
		public string RazonSocial;
		public Archivo ArchivoAdjunto;
		public ContratistaDatosExperiencia()
		{

		}
	}

	public class ContratistaDatosExperienciaEditar
	{
		public int Id = 0;
		public int TexId = 0;
		public int ApasId = 0;
		public int InstalacionId = 0;
		public int Cantidad;
		public string Institucion;
		public string Empresa;
		public string Departamento;
		public string Cargo;
		public int NumMeses;
		public string RazonSocial;
		public Archivo ArchivoAdjunto;
		public ContratistaDatosExperienciaEditar()
		{

		}
	}

	public class ContratistaExperienciaResponse
	{
		public Status Status;
		public int Id;
		public ContratistaExperienciaResponse()
		{

		}
	}
	#endregion

	#region SOCIO
	public class ContratistaDatosSocio
	{
		public int Id = 0;
		public int ConId = 0;
		public bool PoseeCredencialSiss;
		public int Rut;
		public string Dv;
		public string Nombre;
		public string ApellidoPat;
		public string ApellidoMat;
		public string Telefono;
		public string Celular;
		public int ProfesionId = 0;
		public string Profesion;
		public string OtraProfesion;
		public string NumCredencial;
		public string FechaEmision;
		public string FechaVencimiento;
		public int TipoInstaladorId;
		public string TipoInstalador;
		public Archivo ArchivoCedula;
		public Archivo ArchivoCertificadoTitulo;
		public Archivo ArchivoCredencialSISS;

		public ContratistaDatosSocio()
		{

		}
	}

	public class ContratistaDatosSocioEditar
	{
		public int Id = 0;
		public bool PoseeCredencialSiss;
		public int ProfesionId = 0;
		public string OtraProfesion;
		public string NumCredencial;
		public string FechaEmision;
		public string FechaVencimiento;
		public int TipoInstaladorId;
		public Archivo ArchivoCedula;
		public Archivo ArchivoCertificadoTitulo;
		public Archivo ArchivoCredencialSISS;

		public ContratistaDatosSocioEditar()
		{

		}
	}

	public class ContratistaSocioResponse
	{
		public Status Status;
		public int Id;
		public ContratistaSocioResponse()
		{

		}
	}
	#endregion

	#region EDITAR

	public class ContratistaEditarDatosRequest<T>
	{
		public string AccessToken;
		public T Datos;
		public ContratistaEditarDatosRequest()
		{

		}
	}

	public class ContratistaDatosNaturalEditar
	{
		public int Id = 0;
		public string Telefono;
		public string Email;
		public string Calle;
		public string NroMunicipal;
		public int Comuna;
		public int Ciudad;
		public string Celular;
        public string Nacionalidad;

        public string Localidades;
		public ContratistaDatosNaturalEditar()
		{

		}
	}

	public class ContratistaDatosJuridicaEditar
	{
		public int Id = 0;
		public string Calle;
		public string NroMunicipal;
		public string Nacionalidad;
		public int Comuna;
		public int Ciudad;

		public string RepreLegalTelefono;
		public string RepreLegalCelular;

		public int ContactoRut;
		public string ContactoDv;
		public string ContactoNombre;
		public string ContactoApellidoPat;
		public string ContactoApellidoMat;
		public string ContactoTelefono;
		public string ContactoCelular;
		public string ContactoEmail;

		public string Localidades;
		public ContratistaDatosJuridicaEditar()
		{

		}
	}

	public class ContratistaDatosJuridicaLegalEditar
	{
		public int Id = 0;
		public string Nombre;
		public int GiroId = 0;
		public string GiroOtro;

		public int RepreLegalRut;
		public string RepreLegalDv;
		public string RepreLegalNombre;
		public string RepreLegalApellidoPat;
		public string RepreLegalApellidoMat;

		public ContratistaDatosJuridicaLegalEditar()
		{

		}
	}

    public class ContratistaDatosNaturalLegalEditar
    {
        public int Id = 0;
        public bool EsProfesional;
        public string Universidad;
        public int ProfesionId;
        public string NumCredencial;
        public string FechaEmision;
        public string FechaVencimiento;
        public int InstaladorId;

        public Archivo ArchivoCedula;
        public Archivo ArchivoCertificadoTitulo;
        public Archivo ArchivoCredencialSISS;

        public ContratistaDatosNaturalLegalEditar()
        {

        }
    }

    public class ContratistaDatosProfesionEditar
	{
		public int Id = 0;
		public bool EsProfesional;
		public string Universidad;
		public string NumCredencial;
		public string FechaEmision;
		public string FechaVencimiento;
		public int InstaladorId;
		public int ProfesionId;

		public ContratistaDatosProfesionEditar()
		{

		}
	}

	public class ContratistaDatosBoletaEditar
	{
		public int Id = 0;
		public int BoleGaraTomadorRut;
		public string BoleGaraTomadorDv;
		public string BoleGaraTomadorNombre;
		public string BoleGaraNumDocumento;
		public string BoleGaraBanco;
		public string BoleGaraFechaEmision;
		public string BoleGaraFechaVencimiento;
		public int BoleGaraMonto;
		public Archivo ArchivoBoleta;

		public ContratistaDatosBoletaEditar()
		{

		}
	}

	public class ContratistaDatosEditarResponse
	{
		public int Id;
		public Status Status;

		public ContratistaDatosEditarResponse()
		{

		}
	}
	
	public class ContratistaDatosEliminar
	{
		public int Id = 0;

		public ContratistaDatosEliminar()
		{

		}
	}

    public class ContratistaDatosCategoriaEditar
    {
        public int CatId = 0;

        public ContratistaDatosCategoriaEditar()
        {

        }
    }

    public class ContratistaDatosEliminarResponse
	{
		public Status Status;

		public ContratistaDatosEliminarResponse()
		{

		}
	}

	public class ContratistaDatosAdjunto
	{
		public int ReferenciaID;
		public string Archivo;
		public string ArchivoID;
		public int TipoID;

		public ContratistaDatosAdjunto()
		{

		}
	}

	public class ContratistaDatosAdjuntoResponse
	{
		public Status Status;

		public ContratistaDatosAdjuntoResponse()
		{

		}
	}

	public class ContratistaCertificadoResponse
	{
		public Status Status;
		public byte[] bytes;

		public ContratistaCertificadoResponse()
		{

		}
	}
	#endregion

	#region LISTADOS

	public class FiltroContratistaListar
	{
		public string AccessToken;
		public int EmpresaId;
		public string Rut;
		public string Apellido;
		public int LocId;
		public int TpcId;
		public int PctId;

		public int PaginaTamano;
		public int PaginaNumero;

		public FiltroContratistaListar()
		{

		}
	}

	public class DatosContratistaListarResultado
	{
		public int Id;
		public string Nombre;
		public string APaterno;
		public string AMaterno;
		public string Rut;
		public string Direccion;
		public string Profesion;
		public string Universidad;
		public string Telefono;
		public string Email;
		public string Categoria;
		public string TipoPers;
		public string TipoProy;
		public DatosContratistaListarResultado()
		{
		}
	}

	public class FiltrosContratistaBusqueda
    {
        public int EmpresaId;
        public int Rut;
        public string Nombre;
        public int CategoriaId;
        public int TipoId;
		public bool TieneProyEnvergadura;

		public FiltrosContratistaBusqueda()
        {

        }
    }
    public class DatosResultadoContratistaBusqueda
    {
        public int Id;
        public string Rut;
        public string APaterno;
        public string AMaterno;
        public string Nombre;
        public int CatID;
        public string Categoria;
        public int TpcID;
        public string Tipo;

        public string AccessToken;

        public DatosResultadoContratistaBusqueda()
        {

        }
    }
    #endregion
}