using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using AguasAraucaniaSoporte;
using System.Data.OracleClient;
using System.Data;

/// <summary>
/// Descripción breve de Integracion
/// </summary>
public class Integracion
{
    public static string DBConexion = ConfigurationManager.ConnectionStrings["LOCAL"].ConnectionString;

    public Integracion()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

	public static ConsultaLeyMorenoDatosResponse ConsultaLeyMoreno(string Usuario, string Password, int EmpresaID, int ServicioID)
	{
		#region Declaration
		ConsultaLeyMorenoDatosResponse response = new ConsultaLeyMorenoDatosResponse();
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
			LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), HttpContext.Current.Request.UserHostAddress, "ConsultaLeyMoreno", Tool.GetParametros(HttpContext.Current.Request), 0);
			#endregion
			#region Login WS
			objUsuario = Tool.LoginWS(Usuario, Password);
			UsuarioID = objUsuario.UsuarioID;
			if (!objUsuario.isOK)
			{
				throw (new Exception(objUsuario.Mensaje));
			}
			#endregion

			response.Datos = ConsultaLeyMoreno(EmpresaID, ServicioID);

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


	private static DatosConsultaLeyMoreno ConsultaLeyMoreno(int EmpresaID, int ServicioID)
	{
		DatosConsultaLeyMoreno response = new DatosConsultaLeyMoreno();

		OracleDataReader dr = null;
		OracleParameter[] miParams = new OracleParameter[7];
		miParams[0] = new OracleParameter("p_empresa_id", OracleType.Number);
		miParams[1] = new OracleParameter("p_servicio_id", OracleType.Number);
		miParams[2] = new OracleParameter("p_tiene_beneficio", OracleType.Number);
		miParams[3] = new OracleParameter("p_deuda_vigente", OracleType.Number);
		miParams[4] = new OracleParameter("p_deuda_beneficiada", OracleType.Number);
		miParams[5] = new OracleParameter("p_deuda_no_beneficiada", OracleType.Number);
		miParams[6] = new OracleParameter("p_num_callcenter", OracleType.Number);
		
		try
		{
			miParams[0].Value = EmpresaID;
			miParams[1].Value = ServicioID;
			miParams[2].Direction = ParameterDirection.Output;
			miParams[3].Direction = ParameterDirection.Output;
			miParams[4].Direction = ParameterDirection.Output;
			miParams[5].Direction = ParameterDirection.Output;
			miParams[6].Direction = ParameterDirection.Output;

			UtilityDB.Execute_NonQuery(DBConexion, miParams, "INTEGRACION.GET_BENEFICIO_LEY_MORENO");
			if (miParams[2].Value != DBNull.Value)
			{
				response.TieneBeneficio = miParams[2].Value.ToString() != "0";
				response.DeudaVigente = Convert.ToInt32(miParams[3].Value);
				response.DeudaBeneficiada = Convert.ToInt32(miParams[4].Value);
				response.DeudaNoSubsidiada = Convert.ToInt32(miParams[5].Value);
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

	public class ConsultaLeyMorenoDatosResponse
	{
		public DatosConsultaLeyMoreno Datos;
		public Status Status;

		public ConsultaLeyMorenoDatosResponse()
		{

		}
	}


	public class DatosConsultaLeyMoreno
	{
		public bool TieneBeneficio;
		public int DeudaVigente;
		public int DeudaBeneficiada;
		public int DeudaNoSubsidiada;

		public DatosConsultaLeyMoreno()
		{

		}
	}
}