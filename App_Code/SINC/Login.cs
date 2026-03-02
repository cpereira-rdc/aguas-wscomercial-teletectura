using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Text;

namespace SINC
{
    public class Login
    {
        public static LoginResponse LoginProyectista(LoginRequest request)
        {
            LoginResponse response = new LoginResponse();

            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter PryIdParam = new OracleParameter("p_pry_id", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("p_rut", OracleType.Number);

            try
            {
                response.Status = new Status();
                response.Status.isOK = true;
                //Asignar Valores
                PryIdParam.Value = Convert.ToInt32(request.Password);
                RutParam.Value = Convert.ToInt32(request.Usuario);

                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(PryIdParam);
                oraParameters.Add(RutParam);

                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;


                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.login_pry");
                if (IsOkParam.Value != DBNull.Value)
                {
                    if (IsOkParam.Value.ToString() == "1")
                    {
                        response.AccessToken = GenerarAccessToken(request.Usuario, request.Password, request.EmpresaId);
                    }
                    else
                    {
                        response.Status.isOK = false;
                        response.Status.Mensaje = MensajeErrorParam.Value.ToString();
                    }
                }
                else
                {
                    response.Status.isOK = false;
                    response.Status.Mensaje = "La password es incorrecta.";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }

        public static LoginResponse LoginContratista(LoginRequest request)
        {
            LoginResponse response = new LoginResponse();

            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter ConIdParam = new OracleParameter("p_con_id", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("p_rut", OracleType.Number);
            OracleParameter EmpIdParam = new OracleParameter("p_emp_id", OracleType.Number);

            try
            {
                response.Status = new Status();
                response.Status.isOK = false;
                //Asignar Valores
                ConIdParam.Value = Convert.ToInt32(request.Password);
                RutParam.Value = Convert.ToInt32(request.Usuario);
                EmpIdParam.Value = Convert.ToInt32(request.EmpresaId);

                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(ConIdParam);
                oraParameters.Add(RutParam);
                oraParameters.Add(EmpIdParam);

                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.login_con");
                if (IsOkParam.Value != DBNull.Value)
                {
                    if (IsOkParam.Value.ToString() == "1")
                    {
                        response.Status.isOK = true;
                        response.AccessToken = GenerarAccessToken(request.Usuario, request.Password, request.EmpresaId);
                    }
                    else
                    {
                        response.Status.isOK = false;
                        response.Status.Mensaje = MensajeErrorParam.Value.ToString();
                    }
                }
                else
                {
                    response.Status.isOK = false;
                    response.Status.Mensaje = "La password es incorrecta.";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }

        public static LoginResponseIto LoginITO(LoginRequest request)
        {
            LoginResponseIto response = new LoginResponseIto();
            OracleDataReader dr = null;
            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter cur = new OracleParameter("cur", OracleType.Cursor);
            OracleParameter RutParam = new OracleParameter("p_rut", OracleType.VarChar);
            OracleParameter ClaParam = new OracleParameter("p_clave", OracleType.VarChar);

            try
            {
                response.Status = new Status();
                response.Status.isOK = false;
                //Asignar Valores
                RutParam.Value = request.Usuario;
                ClaParam.Value = request.Password;

                oraParameters.Add(cur);
                oraParameters.Add(RutParam);
                oraParameters.Add(ClaParam);

                cur.Direction = ParameterDirection.Output;

                dr = UtilityDB.Execute_Reader(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.ito_login");

                if (dr.Read())
                {
                    response.Status.isOK = true;
                    response.AccessToken = GenerarAccessToken(request.Usuario, request.Password, request.EmpresaId);

                    response.Nombre = dr["NOMBRE"].ToString();
                    response.Rut = Convert.ToInt32(dr["USUA_CODIGO"].ToString()).ToString("n0") + "-" + dr["USUA_DIGITO"].ToString();
                    response.Email = dr["EMAIL"].ToString();
                    response.EmpresaId = Convert.ToInt32(dr["EMPR_CODIGO"].ToString());
                    response.Empresa = dr["EMPR_DESC"].ToString();
                    response.Rol = dr["ROL"].ToString();
                }
                else
                {
                    response.Status.isOK = false;
                    response.Status.Mensaje = "La password es incorrecta.";
                }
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

            return response;
        }

        public static LoginResponse LoginSolicitud(LoginRequest request)
        {
            LoginResponse response = new LoginResponse();

            List<OracleParameter> oraParameters = new List<OracleParameter>();
            OracleParameter IsOkParam = new OracleParameter("p_is_ok", OracleType.Number);
            OracleParameter MensajeErrorParam = new OracleParameter("p_mensaje_error", OracleType.VarChar, 500);
            OracleParameter IdParam = new OracleParameter("p_id", OracleType.Number);
            OracleParameter RutParam = new OracleParameter("p_rut", OracleType.Number);

            try
            {
                response.Status = new Status();
                response.Status.isOK = false;
                //Asignar Valores
                IdParam.Value = Convert.ToInt32(request.Password);
                RutParam.Value = Convert.ToInt32(request.Usuario);

                oraParameters.Add(IsOkParam);
                oraParameters.Add(MensajeErrorParam);
                oraParameters.Add(IdParam);
                oraParameters.Add(RutParam);

                IsOkParam.Direction = ParameterDirection.Output;
                MensajeErrorParam.Direction = ParameterDirection.Output;

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, oraParameters.ToArray(), "METODOS_SINC.login_sol");
                if (IsOkParam.Value != DBNull.Value)
                {
                    if (IsOkParam.Value.ToString() == "1")
                    {
                        response.Status.isOK = true;
                        response.AccessToken = GenerarAccessToken(request.Usuario, request.Password, request.EmpresaId);
                    }
                    else
                    {
                        response.Status.isOK = false;
                        response.Status.Mensaje = MensajeErrorParam.Value.ToString();
                    }
                }
                else
                {
                    response.Status.isOK = false;
                    response.Status.Mensaje = "La password es incorrecta.";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }

        public static string GenerarAccessToken(string Usuario, string Password, int EmpresaID)
        {
            string key = Usuario + "|" + Password + "|" + DateTime.Now.AddHours(24).Ticks.ToString() + "|" + EmpresaID;
            return EncryptUtil.Encrypt(key);
        }

        public static AccessTokenValidationResponse AccessTokenValidation(int tipoId, string accessToken)
        {
            AccessTokenValidationResponse response = new AccessTokenValidationResponse();
            string decodedString = EncryptUtil.Decrypt(accessToken);
            string[] segmentos = decodedString.Split('|');
            if (segmentos.Length >= 3 && !expirado(segmentos[2]))
            {
                LoginResponse loginResponse = null;
                response.id = Convert.ToInt32(segmentos[1]);
                response.rut = Convert.ToInt32(segmentos[0]);
                LoginRequest loginRequest = new LoginRequest();
                loginRequest.Usuario = response.rut.ToString();
                loginRequest.Password = response.id.ToString();
                if (segmentos.Length > 3)
                {
                    loginRequest.EmpresaId = Convert.ToInt32(segmentos[3]);
                }

                if (tipoId == 1)
                {
                    loginResponse = SINC.Login.LoginProyectista(loginRequest);
                }
                else if (tipoId == 2)
                {
                    loginResponse = SINC.Login.LoginContratista(loginRequest);
                }

                if (null != loginResponse && !loginResponse.Status.isOK)
                {
                    throw (new Exception("AccessToken no valido."));
                }
            }
            else
            {
                throw (new Exception("AccessToken no valido."));
            }
            return response;
        }

        public static AccessTokenValidationResponse AccessTokenValidation(string referenciaId, string accessToken)
        {
            AccessTokenValidationResponse response = new AccessTokenValidationResponse();
            string decodedString = EncryptUtil.Decrypt(accessToken);
            string[] segmentos = decodedString.Split('|');
            if (segmentos.Length >= 3 && !expirado(segmentos[2]))
            {
                response.id = Convert.ToInt32(segmentos[1]);
                response.rut = Convert.ToInt32(segmentos[0]);

                if (referenciaId.ToString() != response.rut.ToString())
                {
                    throw (new Exception("AccessToken no valido."));
                }
            }
            else
            {
                throw (new Exception("AccessToken no valido."));
            }
            return response;
        }

        public static AccessTokenValidationResponse AccessTokenValidation(string accessToken)
        {
            AccessTokenValidationResponse response = new AccessTokenValidationResponse();
            string decodedString = EncryptUtil.Decrypt(accessToken);
            string[] segmentos = decodedString.Split('|');
            if (segmentos.Length >= 3 && !expirado(segmentos[2]))
            {
                //int id = Convert.ToInt32(segmentos[1]);
                response.rut = Convert.ToInt32(segmentos[0].Replace(",", "").Split('-')[0]);
            }
            else
            {
                throw (new Exception("AccessToken no valido."));
            }
            return response;
        }

        public static AccessTokenValidationItoResponse AccessTokenValidationIto(string accessToken)
        {
            AccessTokenValidationItoResponse response = new AccessTokenValidationItoResponse();
            string decodedString = EncryptUtil.Decrypt(accessToken);
            string[] segmentos = decodedString.Split('|');
            if (segmentos.Length >= 3 && !expirado(segmentos[2]))
            {
                response.rut = segmentos[0];
            }
            else
            {
                throw (new Exception("AccessToken no valido."));
            }
            return response;
        }

        private static bool expirado(string segmento)
        {
            var tokenFecha = new DateTime(Convert.ToInt64(segmento));
            return DateTime.Compare(tokenFecha, DateTime.Now) <= 0;
        }
    }

    public class LoginRequest {
        public string Usuario;
        public string Password;
        public int EmpresaId;

        public LoginRequest()
        {
        }

        public int UsuarioInt()
        {
            return Convert.ToInt32(Usuario.Replace(",", "").Split('-')[0]);
        }
    }

    public class LoginResponse {
        public Status Status;
		public string AccessToken;
        public LoginResponse()
        {
        }
    }

    public class LoginResponseIto: LoginResponse
    {
        public string Nombre;
        public string Rut;
        public string Email;
        public int EmpresaId;
        public string Empresa;
        public string Rol;
        public LoginResponseIto()
        {
        }
    }

    public class AccessTokenValidationResponse {
		public int id;
		public int rut;
	}

    public class AccessTokenValidationItoResponse
    {
        public string rut;
    }

}