using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Web;

namespace SINC
{
    public class Parametro
    {
		public string Id;
		public string Codigo;
		public string Descripcion;
		public Parametro() { 
		
		}

		public static ListarParametroResponse Listar(string Usuario, string Password, int TipoID) {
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

                OracleParameter p_tipo = cmd.Parameters.Add("p_tipo_id", OracleType.Number);
                p_tipo.Direction = ParameterDirection.Input;
                p_tipo.Value = TipoID;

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

	public class ListarParametroResponse
	{
		public Status Status;
		public List<Parametro> Parametros;

        public ListarParametroResponse()
        {
			this.Status = new Status();
            this.Parametros = new List<Parametro>();
		}
    }
}