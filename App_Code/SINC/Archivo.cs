using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;
using System.IO;
using System.Configuration;

namespace SINC
{
	public class ArchivoSimple
	{
		private string id;
        public string Nombre;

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
		[JsonIgnore]
		public string decodeId
		{
			get
			{
				return id;
			}
		}

		public ArchivoSimple()
		{
		}
	}


	public class Archivo : ArchivoSimple
	{
        public int ConfigId;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string Archivo64;

        public Archivo()
        {
        }

    }

	public class ArchivoPlano : Archivo
	{
		public int TipoID;
		public string Tipo;

		public ArchivoPlano()
		{
		}
	}

	public class Adjunto
	{
		private static string RutaArchivoEncolados = ConfigurationManager.AppSettings["pathArchivosSINCEncolados"];

		public static AdjuntoResponse IngresarDatos(string Usuario, string Password, AdjuntoRequest<AdjuntoDatos> request)
		{
			#region Declaration
			AdjuntoResponse response = new AdjuntoResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AdjuntoIngresoDatos", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				if (!request.IsLegacy)
				{
					SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
					#region AccessToken
					accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
					#endregion
				}

				Insertar(request.Datos);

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

		public static AdjuntoResponse EditarDatos(string Usuario, string Password, AdjuntoRequest<AdjuntoDatosEditar> request)
		{
			#region Declaration
			AdjuntoResponse response = new AdjuntoResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AdjuntoEditarDatos", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				if (!request.IsLegacy)
				{
					SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
					#region AccessToken
					accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
					#endregion
				}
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

		public static AdjuntoResponse AgregarArchivoEncolado(string Usuario, string Password, AdjuntoRequest<AdjuntoArchivoEncolado> request)
		{
			#region Declaration
			AdjuntoResponse response = new AdjuntoResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AgregarArchivoEncolado", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				if (!String.IsNullOrEmpty(request.Datos.Archivo64))
				{
					response.Id = AgregarArchivoEncolado(request.Datos);
					File.WriteAllBytes(RutaArchivoEncolados + response.Id + Path.GetExtension(request.Datos.Nombre), System.Convert.FromBase64String(request.Datos.Archivo64));
				}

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

        public static AdjuntoArchivoEncoladoResponse ObtenerArchivoEncolado(string Usuario, string Password, AdjuntoRequest<AdjuntoArchivoEncolado> request)
        {
            #region Declaration
            AdjuntoArchivoEncoladoResponse response = new AdjuntoArchivoEncoladoResponse();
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
                LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ObtenerArchivoEncolado", Tool.GetParametros(HttpContext.Current.Request), 0);
                #endregion
                #region Login WS
                objUsuario = Tool.LoginWS(Usuario, Password);
                UsuarioID = objUsuario.UsuarioID;
                if (!objUsuario.isOK)
                {
                    throw (new Exception(objUsuario.Mensaje));
                }
				#endregion
				
                response = ObtenerArchivo(request.Datos.Id);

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

        public static AdjuntoResponse EliminarDatos(string Usuario, string Password, AdjuntoRequest<AdjuntoDatosEliminar> request)
		{
			#region Declaration
			AdjuntoResponse response = new AdjuntoResponse();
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
				LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "AdjuntoEliminarDatos", Tool.GetParametros(HttpContext.Current.Request), 0);
				#endregion
				#region Login WS
				objUsuario = Tool.LoginWS(Usuario, Password);
				UsuarioID = objUsuario.UsuarioID;
				if (!objUsuario.isOK)
				{
					throw (new Exception(objUsuario.Mensaje));
				}
				#endregion

				if (!request.IsLegacy)
				{
					SINC.AccessTokenValidationResponse accessTokenValidationResponse = new AccessTokenValidationResponse();
					#region AccessToken
					accessTokenValidationResponse = SINC.Login.AccessTokenValidation(request.AccessToken);
					#endregion
				}

				Eliminar(request.Datos);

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
		private static int Insertar(AdjuntoDatos request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_ADJ_ID", OracleType.Number);
			OracleParameter TadIdParam = new OracleParameter("P_ADJ_TAD_ID", OracleType.Number);
			OracleParameter ReferenciaIdParam = new OracleParameter("P_ADJ_REFERENCIA_ID", OracleType.Number);
			OracleParameter NombreParam = new OracleParameter("P_ADJ_NOMBRE", OracleType.VarChar);
			OracleParameter TipoDtpIdParam = new OracleParameter("P_ADJ_TIPO_DTP_ID", OracleType.Number);
			OracleParameter AwsIdParam = new OracleParameter("P_ADJ_AWS_ID", OracleType.Number);
			OracleParameter ChkIdParam = new OracleParameter("P_ADJ_CHK_ID", OracleType.Number);
			OracleParameter CamIdParam = new OracleParameter("P_ADJ_CAM_ID", OracleType.Number);
			OracleParameter CktIdParam = new OracleParameter("P_ADJ_CKT_ID", OracleType.Number);

            try
			{
				//Asignar Valores
				TadIdParam.Value = request.TadId;
				ReferenciaIdParam.Value = request.ReferenciaId;
				NombreParam.Value = request.Nombre;
				TipoDtpIdParam.Value = (request.TipoId == 0) ? OracleNumber.Null : (object)request.TipoId;
				AwsIdParam.Value = String.IsNullOrEmpty(request.AwsId) ? OracleNumber.Null : (object)request.AwsId;
				ChkIdParam.Value = (request.ChkId == 0) ? OracleNumber.Null : (object)request.ChkId;
				CamIdParam.Value = (request.CamId == 0) ? OracleNumber.Null : (object)request.CamId;
				CktIdParam.Value = (request.CktId == 0) ? OracleNumber.Null : (object)request.CktId;
               

                oraParameters.Add(IdParam);
				oraParameters.Add(TadIdParam);
				oraParameters.Add(ReferenciaIdParam);
				oraParameters.Add(NombreParam);
				oraParameters.Add(TipoDtpIdParam);
				oraParameters.Add(AwsIdParam);
				oraParameters.Add(ChkIdParam);
				oraParameters.Add(CamIdParam);
				oraParameters.Add(CktIdParam);
               
                IdParam.Direction = ParameterDirection.Output;
				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.adj_guardar");
				if (IdParam.Value != DBNull.Value)
				{
					return Convert.ToInt32(IdParam.Value.ToString());
				}

				return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static void Modificar(AdjuntoDatosEditar request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_ADJ_ID", OracleType.Number);
			OracleParameter NombreParam = new OracleParameter("P_ADJ_NOMBRE", OracleType.VarChar);
			OracleParameter AwsIdParam = new OracleParameter("P_ADJ_AWS_ID", OracleType.Number);

			try
			{
				//Asignar Valores
				IdParam.Value = request.Id;
				NombreParam.Value = request.Nombre;
				AwsIdParam.Value = String.IsNullOrEmpty(request.AwsId) ? OracleNumber.Null : (object)request.AwsId;

				oraParameters.Add(IdParam);
				oraParameters.Add(NombreParam);
				oraParameters.Add(AwsIdParam);

				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.adj_modificar");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static string AgregarArchivoEncolado(AdjuntoArchivoEncolado request)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
			OracleParameter IdParam = new OracleParameter("P_ID", OracleType.VarChar, 50);
			OracleParameter RefTablaParam = new OracleParameter("P_TABLA", OracleType.VarChar);
			OracleParameter RefColumnaParam = new OracleParameter("P_COLUMNA", OracleType.VarChar);
			OracleParameter ArchParam = new OracleParameter("P_NOMBRE", OracleType.VarChar);
			UTF8Encoding utf8 = new UTF8Encoding();

			try
			{
				//Asignar Valores
				//IdParam.Value = String.IsNullOrEmpty(request.Id) ? Guid.NewGuid().ToString("N") : request.Id;
				RefTablaParam.Value = request.RefTabla;
				RefColumnaParam.Value = request.RefColumna;
				ArchParam.Value = request.Nombre;

				oraParameters.Add(IdParam);
                oraParameters.Add(RefTablaParam);
                oraParameters.Add(RefColumnaParam);
                oraParameters.Add(ArchParam);

                IdParam.Direction = ParameterDirection.Output;
                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.ena_agregar_arch");

				return IdParam.Value.ToString();
            }
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static AdjuntoArchivoEncoladoResponse ObtenerArchivo(string id)
		{
			List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter cur = new OracleParameter("cur", OracleType.Cursor);
            OracleParameter IdParam = new OracleParameter("P_ID", OracleType.VarChar);
			OracleDataReader dr = null;
			UTF8Encoding utf8 = new UTF8Encoding();
            AdjuntoArchivoEncoladoResponse response = new AdjuntoArchivoEncoladoResponse();


            try
			{
                cur.Direction = ParameterDirection.Output;
                IdParam.Value = id;
				oraParameters.Add(cur);
                oraParameters.Add(IdParam);

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.ena_obtener_arch");
				if (dr.Read())
				{
					response.Id = dr["ENA_ARCHIVO_ID"].ToString();
					response.AwsId = dr["ENA_ARCHIVO_AWS_ID"].ToString();
					response.Nombre = dr["ENA_ARCHIVO_NOMBRE"].ToString();
					String rutaArchivo = RutaArchivoEncolados + response.Id + Path.GetExtension(response.Nombre);
					if (String.IsNullOrEmpty(response.AwsId) && File.Exists(rutaArchivo))
					{
						response.Archivo64 = Convert.ToBase64String(File.ReadAllBytes(rutaArchivo));
					}
				}

				return response;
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

        public static void Eliminar(AdjuntoDatosEliminar datosEliminar)
		{
			OracleParameter[] miParams = new OracleParameter[1];
			miParams[0] = new OracleParameter("P_ADJ_ID", OracleType.Number);
			miParams[0].Value = datosEliminar.Id;

			try
			{
				UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "METODOS_SINC.adj_eliminar");
			}
			catch (OracleException oraex)
			{
				//capture oracle code error        
				throw oraex;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}

	public class AdjuntoDatos
	{
		public int TadId;
		public int ReferenciaId;
		public string Nombre;
		public string Archivo64;
		public int TipoId;
		public string AwsId;
		public int ChkId;
		public int CamId;
		public int CktId;
        public string EnaId;

		public string RefTabla;
        public string RefColumna;

        public AdjuntoDatos()
        {
        }
    }


	public class AdjuntoDatosEditar
	{
		public int Id;
		public int ReferenciaId;
		public string Nombre;
		public string Archivo64;
		public string AwsId;

		public AdjuntoDatosEditar()
		{
		}
	}

    public class AdjuntoArchivoEncolado
    {
        public string Id;
        public string Nombre;
        public string RefTabla;
        public string RefColumna;
        public string Archivo64;

        public AdjuntoArchivoEncolado()
        {
        }
    }

    public class AdjuntoArchivoEncoladoResponse
    {
        public Status Status;
        public string Id;
        public string AwsId;
        public string Nombre;
        public string Archivo64;

        public AdjuntoArchivoEncoladoResponse()
        {
        }
    }

    public class AdjuntoResponse
	{
		public Status Status;
        public string Id;

        public AdjuntoResponse()
        {
        }
    }

    public class AdjuntoArchivoResponse
    {
        public Status Status;
        public string Archivo64;

        public AdjuntoArchivoResponse()
        {
        }
    }

    public class AdjuntoDatosEliminar
	{
		public string Id;
		public int ReferenciaId;
		public string AwsId;
		public AdjuntoDatosEliminar()
		{
		}
	}

	public class AdjuntoRequest<T>
	{
		public string AccessToken;
		public bool IsLegacy;
		public T Datos;
		public AdjuntoRequest()
		{

		}
	}
}