using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data.OracleClient;
using System.Data;
using System.IO;
using System.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Net;
using System.Web.Configuration;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Xml.Serialization;
using RestSharp;
using System.Threading;


/// <summary>
/// Summary description for Comercial
/// </summary>
[WebService(Namespace = "http://www.aguasnuevas.cl/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Comercial : System.Web.Services.WebService
{

    #region SITIOS WEB ACTUALES

    [WebMethod(Description = "Metodo que permite Suscribir Despacho Electrónico")]
    public Suscripdespachoelectronico SuscripcionDespachoElectronico(string Usuario,
                                                                string Password,
                                                                string Empresa,
                                                                string IdServicio,
                                                                string Rut,
                                                                string Calle,
                                                                string Numero,
                                                                string Comuna,
                                                                string Ciudad,
                                                                string Correo,
                                                                string Nombre_Completo,
                                                                string Celular,
                                                                string Suscribe_Despacho)
    {
        #region Declaration
        OracleConnection myConnection = null;
        Suscripdespachoelectronico objResult = new Suscripdespachoelectronico();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "Suscripdespachoelectronico", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.SuscripcionDespachoElectronico";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_empresaid = cmd.Parameters.Add("p_empresaid", OracleType.VarChar, 255);
            p_empresaid.Direction = ParameterDirection.Input;
            p_empresaid.Value = Empresa;

            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.VarChar, 255);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = IdServicio;

            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            p_rut.Value = Rut;

            OracleParameter p_calle = cmd.Parameters.Add("p_calle", OracleType.VarChar, 255);
            p_calle.Direction = ParameterDirection.Input;
            p_calle.Value = Calle;

            OracleParameter p_numero = cmd.Parameters.Add("p_numero", OracleType.VarChar, 255);
            p_numero.Direction = ParameterDirection.Input;
            p_numero.Value = Numero;
            OracleParameter p_comuna = cmd.Parameters.Add("p_comuna", OracleType.VarChar, 255);
            p_comuna.Direction = ParameterDirection.Input;
            p_comuna.Value = Comuna;
            OracleParameter p_ciudad = cmd.Parameters.Add("p_ciudad", OracleType.VarChar, 255);
            p_ciudad.Direction = ParameterDirection.Input;
            p_ciudad.Value = Ciudad;
            OracleParameter p_correo = cmd.Parameters.Add("p_correo", OracleType.VarChar, 255);
            p_correo.Direction = ParameterDirection.Input;
            p_correo.Value = Correo;
            OracleParameter p_nombre_completo = cmd.Parameters.Add("p_nombre_completo", OracleType.VarChar, 255);
            p_nombre_completo.Direction = ParameterDirection.Input;
            p_nombre_completo.Value = Nombre_Completo;
            OracleParameter p_celular = cmd.Parameters.Add("p_celular", OracleType.VarChar, 255);
            p_celular.Direction = ParameterDirection.Input;
            p_celular.Value = Celular;
            OracleParameter p_suscribe_despacho = cmd.Parameters.Add("p_suscribe_despacho", OracleType.VarChar, 255);
            p_suscribe_despacho.Direction = ParameterDirection.Input;
            p_suscribe_despacho.Value = Suscribe_Despacho;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objResult
            objResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 108), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objResult;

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
                #region Set objResult
                objResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 108), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objResult;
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



    [WebMethod(Description = "Metodo que lee un cliente a partir del identificador y la empresa a la que pertenece.")]
    public LeerClienteResult LeerCliente(string Usuario,
                                         string Password,
                                         int EmpresaID,
                                         int ClienteID)
    {



        #region Declaration
        OracleConnection myConnection = null;
        LeerClienteResult objLeerClienteResult = new LeerClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Cliente objCliente;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {


            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.LEER_CLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_servicio = cmd.Parameters.Add("p_servicio", OracleType.VarChar, 255);
            p_servicio.Direction = ParameterDirection.Output;
            OracleParameter p_nombre_cliente = cmd.Parameters.Add("p_nombre_cliente", OracleType.VarChar, 255);
            p_nombre_cliente.Direction = ParameterDirection.Output;
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;
            OracleParameter p_localidad = cmd.Parameters.Add("p_localidad", OracleType.VarChar, 255);
            p_localidad.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objClient
            objCliente = new Cliente();
            objCliente.Rut = p_servicio.Value.ToString();
            objCliente.Nombre = HttpUtility.HtmlEncode(p_nombre_cliente.Value.ToString());
            objCliente.Localidad = HttpUtility.HtmlEncode(p_localidad.Value.ToString());
            objCliente.Direccion = HttpUtility.HtmlEncode(p_direccion.Value.ToString().Replace(":", ""));
            #endregion
            #region Set objLeerClienteResult
            objLeerClienteResult.Status = objStatus;
            objLeerClienteResult.Cliente = objCliente;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerClienteResult, 1), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objLeerClienteResult;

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
                #region Set objLeerClienteResult
                objLeerClienteResult.Status = objStatus;
                objLeerClienteResult.Cliente = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerClienteResult, 1), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }


            return objLeerClienteResult;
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

    [WebMethod(Description = "Metodo que lee un cliente a partir del identificador, la empresa a la que pertenece y el número de la casa.")]
    public LeerClientePorDirecciónResult LeerClientePorDirección(string Usuario,
                                                                 string Password,
                                                                 int EmpresaID,
                                                                 int LocalidadID,
                                                                 string NumeroCasa)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerClientePorDirecciónResult objLeerClientePorDirecciónResult = new LeerClientePorDirecciónResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrServicio = new ArrayList();
        Servicio objServicio;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerClientePorDirección", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.LEER_CLIENTE_DIRECCION";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_no_localidad = cmd.Parameters.Add("p_no_localidad", OracleType.Number);
            p_no_localidad.Direction = ParameterDirection.Input;
            p_no_localidad.Value = LocalidadID;
            OracleParameter p_no_casa = cmd.Parameters.Add("p_no_casa", OracleType.VarChar);
            p_no_casa.Direction = ParameterDirection.Input;
            p_no_casa.Value = NumeroCasa;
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
                objServicio = new Servicio();
                objServicio.ClienteID = Convert.ToInt32(dr["id_servicio"].ToString());
                objServicio.Direccion = HttpUtility.HtmlEncode(dr["direccion"].ToString());
                arrServicio.Add(objServicio);
            }
            #endregion
            #region Set objLeerClientePorDirecciónResult
            objLeerClientePorDirecciónResult.Status = objStatus;
            objLeerClientePorDirecciónResult.Servicios = (Servicio[])arrServicio.ToArray(typeof(Servicio));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerClientePorDirecciónResult, 2), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerClientePorDirecciónResult;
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
                #region Set objLeerClientePorDirecciónResult
                objLeerClientePorDirecciónResult.Status = objStatus;
                objLeerClientePorDirecciónResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerClientePorDirecciónResult, 2), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerClientePorDirecciónResult;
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

    [WebMethod(Description = "Metodo que recupera las localidades (ciudades) de una empresa.")]
    public LeerLocalidadesResult LeerLocalidades(string Usuario,
                                                 string Password,
                                                 int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerLocalidadesResult objLeerLocalidadesResult = new LeerLocalidadesResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrLocalidad = new ArrayList();
        Localidad objLocalidad;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerLocalidades", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.LEER_LOCALIDADES";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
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
                objLocalidad = new Localidad();
                objLocalidad.LocalidadID = Convert.ToInt32(dr["id_localidad"].ToString());
                objLocalidad.Nombre = dr["nombre_localidad"].ToString();
                arrLocalidad.Add(objLocalidad);
            }
            #endregion
            #region Set objLeerLocalidadesResult
            objLeerLocalidadesResult.Status = objStatus;
            objLeerLocalidadesResult.Localidades = (Localidad[])arrLocalidad.ToArray(typeof(Localidad));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerLocalidadesResult, 3), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerLocalidadesResult;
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
                #region Set objLeerLocalidadesResult
                objLeerLocalidadesResult.Status = objStatus;
                objLeerLocalidadesResult.Localidades = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerLocalidadesResult, 3), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerLocalidadesResult;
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

    [WebMethod(Description = "Metodo que recupera datos de la deuda de un cliente.")]
    public ComprobanteDePagoResult ComprobanteDePago(string Usuario,
                                                     string Password,
                                                     int EmpresaID,
                                                     int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ComprobanteDePagoResult objComprobanteDePagoResult = new ComprobanteDePagoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Deuda objDeuda;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ComprobanteDePago", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.COMPROBANTE_PAGO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_deuda_total = cmd.Parameters.Add("p_deuda_total", OracleType.Number);
            p_deuda_total.Direction = ParameterDirection.Output;
            OracleParameter p_documentos_vencidos = cmd.Parameters.Add("p_documentos_vencidos", OracleType.Number);
            p_documentos_vencidos.Direction = ParameterDirection.Output;
            OracleParameter p_saldo_anterior = cmd.Parameters.Add("p_saldo_anterior", OracleType.Number);
            p_saldo_anterior.Direction = ParameterDirection.Output;

            OracleParameter p_montobomberos = cmd.Parameters.Add("p_montobomberos", OracleType.Number);
            p_montobomberos.Direction = ParameterDirection.Output;
            OracleParameter p_cobranza = cmd.Parameters.Add("p_cobranza", OracleType.Number);
            p_cobranza.Direction = ParameterDirection.Output;


            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDeuda
            objDeuda = new Deuda();
            objDeuda.DeudaTotal = Convert.ToInt32(p_deuda_total.Value.ToString());
            objDeuda.DocumentoVencido = Convert.ToInt32(p_documentos_vencidos.Value.ToString());
            objDeuda.SaldoAnterior = Convert.ToInt32(p_saldo_anterior.Value.ToString());
            objDeuda.Cobranza = Convert.ToInt32(p_cobranza.Value.ToString());
            objDeuda.MontoBomberos = Convert.ToInt32(p_montobomberos.Value.ToString());


            #endregion
            #region Set objComprobanteDePagoResult
            objComprobanteDePagoResult.Status = objStatus;
            objComprobanteDePagoResult.Deuda = objDeuda;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objComprobanteDePagoResult, 4), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objComprobanteDePagoResult;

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
                #region Set objComprobanteDePagoResult
                objComprobanteDePagoResult.Status = objStatus;
                objComprobanteDePagoResult.Deuda = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objComprobanteDePagoResult, 4), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objComprobanteDePagoResult;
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


    [WebMethod(Description = "Metodo que recupera detalles de fechas importantes de un cliente")]
    public ConsultaDeFechasResult ConsultaDeFechas(string Usuario,
                                                 string Password,
                                                 int EmpresaID,
                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultaDeFechasResult objConsultaDeFechasResult = new ConsultaDeFechasResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        DetalleFechas objDetalleFechas;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDeFechas", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.CONSULTA_FECHAS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_fecha_ultima_lectura = cmd.Parameters.Add("p_fecha_ultima_lectura", OracleType.VarChar, 255);
            p_fecha_ultima_lectura.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_proxima_lectura = cmd.Parameters.Add("p_fecha_proxima_lectura", OracleType.VarChar, 255);
            p_fecha_proxima_lectura.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_ultima_facturacion = cmd.Parameters.Add("p_fecha_ultima_facturacion", OracleType.VarChar, 255);
            p_fecha_ultima_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_venc_ult_facturacion = cmd.Parameters.Add("p_fecha_venc_ult_facturacion", OracleType.VarChar, 255);
            p_fecha_venc_ult_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_notificacion = cmd.Parameters.Add("p_fecha_notificacion", OracleType.VarChar, 255);
            p_fecha_notificacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_corte = cmd.Parameters.Add("p_fecha_corte", OracleType.VarChar, 255);
            p_fecha_corte.Direction = ParameterDirection.Output;
            OracleParameter p_estado_corte = cmd.Parameters.Add("p_estado_corte", OracleType.VarChar, 255);
            p_estado_corte.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDetalleFechas
            objDetalleFechas = new DetalleFechas();
            objDetalleFechas.EstadoDeCorte = HttpUtility.HtmlEncode(p_estado_corte.Value.ToString());
            objDetalleFechas.FechaCorte = p_fecha_corte.Value.ToString();
            objDetalleFechas.FechaNotificacion = p_fecha_notificacion.Value.ToString();
            objDetalleFechas.FechaProximaLectura = p_fecha_proxima_lectura.Value.ToString();
            objDetalleFechas.FechaUltimaFacturacion = p_fecha_ultima_facturacion.Value.ToString();
            objDetalleFechas.FechaUltimaLectura = p_fecha_ultima_lectura.Value.ToString();
            objDetalleFechas.FechaVencimientoUltimaFacturacion = p_fecha_venc_ult_facturacion.Value.ToString();
            #endregion
            #region Set objConsultaDeFechasResult
            objConsultaDeFechasResult.Status = objStatus;
            objConsultaDeFechasResult.DetalleFechas = objDetalleFechas;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDeFechasResult, 5), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConsultaDeFechasResult;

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
                #region Set objConsultaDeFechasResult
                objConsultaDeFechasResult.Status = objStatus;
                objConsultaDeFechasResult.DetalleFechas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDeFechasResult, 5), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objConsultaDeFechasResult;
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



    [WebMethod(Description = "Metodo que recupera datos de Consumo de un cliente.")]
    public CartolaDeConsumosResult CartolaDeConsumos(string Usuario,
                                                     string Password,
                                                     int EmpresaID,
                                                     int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        CartolaDeConsumosResult objCartolaDeConsumosResult = new CartolaDeConsumosResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrConsumo = new ArrayList();
        Consumo objConsumo;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CartolaDeConsumos", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.CARTOLA_CONSUMOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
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
                objConsumo = new Consumo();
                objConsumo.FechaLectura = dr["fecha_lectura"].ToString();
                objConsumo.Valor = dr["consumo"].ToString();
                objConsumo.Lectura = HttpUtility.HtmlEncode(dr["lectura"].ToString());
                arrConsumo.Add(objConsumo);
            }
            #endregion
            #region Set objCartolaDeConsumosResult
            objCartolaDeConsumosResult.Status = objStatus;
            objCartolaDeConsumosResult.Consumos = (Consumo[])arrConsumo.ToArray(typeof(Consumo));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 7), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objCartolaDeConsumosResult;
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
                #region Set objCartolaDeConsumosResult
                objCartolaDeConsumosResult.Status = objStatus;
                objCartolaDeConsumosResult.Consumos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 7), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objCartolaDeConsumosResult;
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


    [WebMethod(Description = "Metodo que recupera datos de Consumo de un cliente.")]
    public CartolaDeConsumosResult CartolaDeConsumos20(string Usuario,
                                                     string Password,
                                                     int EmpresaID,
                                                     int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        CartolaDeConsumosResult objCartolaDeConsumosResult = new CartolaDeConsumosResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrConsumo = new ArrayList();
        Consumo objConsumo;

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CartolaDeConsumos", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.CARTOLA_CONSUMOS20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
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
                objConsumo = new Consumo();


                objConsumo.FechaLectura = string.Format(Convert.ToDateTime(dr["fecha_lectura"].ToString()).ToString("dd {0} MMMM {1} yyyy", CultureInfo.CreateSpecificCulture("es-ES")), "de", "del");

                //Convert.ToDateTime(dr["fecha_lectura"].ToString()).ToString("dd \de MMMM \del yyyy", CultureInfo.CreateSpecificCulture("es-ES")); //dr["fecha_lectura"].ToString();
                objConsumo.Valor = dr["consumo"].ToString();
                objConsumo.Lectura = dr["lectura"].ToString();
                arrConsumo.Add(objConsumo);
            }
            #endregion
            #region Set objCartolaDeConsumosResult
            objCartolaDeConsumosResult.Status = objStatus;
            objCartolaDeConsumosResult.Consumos = (Consumo[])arrConsumo.ToArray(typeof(Consumo));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 7), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objCartolaDeConsumosResult;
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
                #region Set objCartolaDeConsumosResult
                objCartolaDeConsumosResult.Status = objStatus;
                objCartolaDeConsumosResult.Consumos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 7), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objCartolaDeConsumosResult;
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

    [WebMethod(Description = "Metodo que recupera las localidades (ciudades) de una empresa.")]
    public LeerEmpresasResult LeerEmpresas(string Usuario,
                                           string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerEmpresasResult objLeerEmpresasResult = new LeerEmpresasResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrEmpresa = new ArrayList();
        Empresa objEmpresa;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerEmpresas", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.LEER_EMPRESAS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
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
            while (dr.Read())
            {
                objEmpresa = new Empresa();
                objEmpresa.EmpresaID = Convert.ToInt32(dr["empr_codigo"].ToString());
                objEmpresa.Nombre = dr["empr_desc"].ToString();
                arrEmpresa.Add(objEmpresa);
            }
            #endregion
            #region Set objLeerEmpresasResult
            objLeerEmpresasResult.Status = objStatus;
            objLeerEmpresasResult.Empresas = (Empresa[])arrEmpresa.ToArray(typeof(Empresa));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerEmpresasResult, 8), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerEmpresasResult;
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
                #region Set objLeerEmpresasResult
                objLeerEmpresasResult.Status = objStatus;
                objLeerEmpresasResult.Empresas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerEmpresasResult, 8), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerEmpresasResult;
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

    [WebMethod(Description = "Metodo que recupera los requerimientos ingresados por de un cliente")]
    public RequerimientosClienteResult RequerimientosCliente(string Usuario,
                                                             string Password,
                                                             string empresaId,
                                                             string servicioId,
                                                             string nroCliente,
                                                             DateTime fechaDesde,
                                                             string nroRequerimiento)
    {
        #region Declaration
        ArrayList arrRequerimientos = new ArrayList();
        RequerimientosClienteResult objRequerimientosClienteResult = new RequerimientosClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RequerimientosCliente", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion
            #region Set Parameter

            var r = new RequerimientosClienteRootObject();
            r.Request = new RequerimientosClienteRequest();
            r.Request.IDServicio = empresaId + "-" + servicioId;
            //r.Request.NroCliente = nroCliente;
            //r.Request.FechaDesde = fechaDesde.ToString("dd-MM-yyyy");
            r.Request.NroCliente = "";
            r.Request.FechaDesde = "";
            r.Request.NroRequerimiento = nroRequerimiento == null ? "" : nroRequerimiento;

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_CONSULTAR_REQUERIMIENTOWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string requerimientosClienteResponse = reader.ReadToEnd();

            var requerimientosCliente = Newtonsoft.Json.JsonConvert.DeserializeObject<RequerimientosClienteResponse>(requerimientosClienteResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (requerimientosCliente.IsOk != 1)
            {
                throw new System.Exception(requerimientosCliente.Descripcion);
            }
            #endregion
            #region Check tiene Registros
            if (requerimientosCliente.Mensaje == "")
            {
                throw (new Exception("No se encontraron registros"));
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set sintomasResult
            objRequerimientosClienteResult.Status = objStatus;
            XmlSerializer serializer = new XmlSerializer(typeof(List<RequerimientoCliente>));
            var xmlSintomas = "<ArrayOfRequerimientoCliente>" + requerimientosCliente.Casos.Replace("<Caso>", "<RequerimientoCliente>").Replace("</Caso>", "</RequerimientoCliente>").Replace("Tiporequerimiento", "TipoRequerimiento") + "</ArrayOfRequerimientoCliente>";
            var requerimientosRespuesta = new List<RequerimientoCliente>();
            using (var stringReader = new StringReader(xmlSintomas))
            {
                requerimientosRespuesta = (List<RequerimientoCliente>)serializer.Deserialize(stringReader);
            }

            objRequerimientosClienteResult.Requerimientos = requerimientosRespuesta;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRequerimientosClienteResult, 10), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRequerimientosClienteResult;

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
                #region Set objRequerimientosClienteResult
                objRequerimientosClienteResult.Status = objStatus;
                objRequerimientosClienteResult.Requerimientos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRequerimientosClienteResult, 10), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }


            return objRequerimientosClienteResult;
        }
        finally
        {
        }
    }

    [WebMethod(Description = "Metodo que recupera los Cortes de Suministro por Empresa")]
    public CorteSuministroResult CorteSuministro(string Usuario,
                                                 string Password,
                                                 int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrCortes = new ArrayList();
        CorteSuministroResult objCorteSuministroResult = new CorteSuministroResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Corte objCorte;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CorteSuministro", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SAR.CORTE_SUMINISTRO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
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
                objCorte = new Corte();
                objCorte.Importancia = dr["importancia"].ToString();
                objCorte.Encabezado = dr["encabezado"].ToString();
                objCorte.Glosa = dr["glosa"].ToString();
                objCorte.FechaInicio = dr["fecha_inicio"].ToString();
                objCorte.FechaFin = dr["fecha_fin"].ToString();
                arrCortes.Add(objCorte);
            }
            #endregion
            #region Set objCorteSuministroResult
            objCorteSuministroResult.Status = objStatus;
            objCorteSuministroResult.Cortes = (Corte[])arrCortes.ToArray(typeof(Corte));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objCorteSuministroResult, 11), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objCorteSuministroResult;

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
                #region Set objCorteSuministroResult
                objCorteSuministroResult.Status = objStatus;
                objCorteSuministroResult.Cortes = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objCorteSuministroResult, 11), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objCorteSuministroResult;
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


    [WebMethod(Description = "Metodo que recupera Otros Datos Comerciales de un cliente")]
    public ConsultaOtrosDatosResult ConsultaOtrosDatos(string Usuario,
                                                       string Password,
                                                       int EmpresaID,
                                                       int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ConsultaOtrosDatosResult objConsultaOtrosDatosResult = new ConsultaOtrosDatosResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Datos objDatos;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaOtrosDatos", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.OTROS_DATOS_COMERCIALES";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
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
            #region Set objDatos
            objDatos = new Datos();
            dr.Read();
            objDatos.Ruta = dr["ruta"].ToString();
            objDatos.Medidor = dr["medidor"].ToString();
            objDatos.Subsidio = dr["subsidio"].ToString();
            objDatos.Convenio = dr["convenio"].ToString();
            objDatos.GrupoFacturacion = dr["grupo_facturacion"].ToString();
            objDatos.LecturaActual = dr["lectura_actual"].ToString();
            objDatos.LecturaAnterior = dr["lectura_anterior"].ToString();
            objDatos.ClaveLectura = dr["clave_lectura"].ToString();
            objDatos.ConsumoPeriodo = dr["consumo_periodo"].ToString();
            objDatos.TipoCliente = dr["tipo_servicio"].ToString();
            objDatos.EstadoActivacion = dr["estado_activacion"].ToString();
            #endregion
            #region Set objConsultaOtrosDatosResult
            objConsultaOtrosDatosResult.Status = objStatus;
            objConsultaOtrosDatosResult.Datos = objDatos;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaOtrosDatosResult, 12), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaOtrosDatosResult;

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
                #region Set objConsultaOtrosDatosResult
                objConsultaOtrosDatosResult.Status = objStatus;
                objConsultaOtrosDatosResult.Datos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaOtrosDatosResult, 12), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion


            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objConsultaOtrosDatosResult;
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


    [WebMethod(Description = "Metodo que permite validar a un Cliente")]
    public ValidarClienteResult ValidarCliente(string Usuario,
                                               string Password,
                                               int EmpresaID,
                                               int ClienteCodigo,
                                               string ClienteClave)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ValidarClienteResult objValidarClienteResult = new ValidarClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ValidarCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.VALIDARCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteCodigo;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 255);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_usuario_nombre = cmd.Parameters.Add("p_usuario_nombre", OracleType.VarChar, 500);
            p_usuario_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set ValidarClienteResult
            objValidarClienteResult.Status = objStatus;
            objValidarClienteResult.Nombre = p_usuario_nombre.Value.ToString();
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarClienteResult, 13), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objValidarClienteResult;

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
                #region Set objValidarClienteResult
                objValidarClienteResult.Status = objStatus;
                objValidarClienteResult.Nombre = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarClienteResult, 13), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objValidarClienteResult;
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


    [WebMethod(Description = "Metodo que permite validar a un Cliente")]
    public ValidarClienteResult ValidarClienteNew(string Usuario,
                                                  string Password,
                                                  int EmpresaID,
                                                  int ClienteCodigo,
                                                  string ClienteClave)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ValidarClienteResult objValidarClienteResult = new ValidarClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ValidarCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.VALIDARCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteCodigo;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 255);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_usuario_nombre = cmd.Parameters.Add("p_usuario_nombre", OracleType.VarChar, 500);
            p_usuario_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set ValidarClienteResult
            objValidarClienteResult.Status = objStatus;
            objValidarClienteResult.Nombre = p_usuario_nombre.Value.ToString();
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarClienteResult, 13), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objValidarClienteResult;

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
                #region Set objValidarClienteResult
                objValidarClienteResult.Status = objStatus;
                objValidarClienteResult.Nombre = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarClienteResult, 13), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objValidarClienteResult;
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

    [WebMethod(Description = "Metodo que permite registrar a un Cliente")]
    public RegistroClienteResult RegistroCliente(string Usuario,
                                                 string Password,
                                                 int EmpresaID,
                                                 int ClienteID,
                                                 int ClienteRut,
                                                 string ClienteDV,
                                                 string ClienteClave,
                                                 string ClienteNombre,
                                                 string ClienteEmail,
                                                 string ClienteFono,
                                                 string ClienteDireccionCalle,
                                                 string ClienteDireccionNumero,
                                                 string ClienteDireccionDepto,
                                                 string ClienteDireccionComuna,
                                                 bool ClienteRecibeBoletaPorEmail,
                                                 bool ClienteRecibeInfoPorEmail)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            /*
			procedure IngresarCliente(
			p_usua_codigo in number, 
			p_usua_dv in varchar2, 
			p_usua_nombre in varchar2, 
			p_usua_clave in varchar2,
			p_usua_correo in varchar2, 
			p_usua_fono in varchar2, 
			p_usua_dire_calle in varchar2, 
			p_usua_dire_numero in number,
			p_usua_dire_depto in varchar2, 
			p_usua_dire_comuna in varchar2, 
			p_usua_reci_bole_correo in boolean,
			p_usua_reci_info_correo in boolean, 
			p_usua_empresa_codigo in number, 
			p_servicio_id in number,
			p_is_ok out number, 
			p_mensaje out varchar2) is*/



            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Input;
            p_usua_dv.Value = ClienteDV;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Input;
            p_usua_nombre.Value = ClienteNombre;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Input;
            p_usua_correo.Value = ClienteEmail;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Input;
            p_usua_fono.Value = ClienteFono;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Input;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.VarChar, 500);
            p_usua_dire_numero.Direction = ParameterDirection.Input;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Input;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Input;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;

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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objRegistroClienteResult;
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


    [WebMethod(Description = "Metodo que permite registrar a un Cliente")]
    public RegistroClienteResult RegistroClienteNew(string Usuario,
                                                    string Password,
                                                    int EmpresaID,
                                                    string ClienteID,
                                                    int ClienteRut,
                                                    string ClienteDV,
                                                    string ClienteClave,
                                                    string ClienteNombre,
                                                    string ClienteEmail,
                                                    string ClienteFono,
                                                    string ClienteCelular,
                                                    string ClienteDireccionCalle,
                                                    string ClienteDireccionNumero,
                                                    string ClienteDireccionDepto,
                                                    string ClienteDireccionComuna,
                                                    bool ClienteRecibeBoletaPorEmail,
                                                    bool ClienteRecibeInfoPorEmail,
                                                    int NumeroMedidor,
                                                    int NumeroUltBoleta,
                                                    string Sexo,
                                                    string ClienteDireccion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            /*
			procedure IngresarCliente(
			p_usua_codigo in number, 
			p_usua_dv in varchar2, 
			p_usua_nombre in varchar2, 
			p_usua_clave in varchar2,
			p_usua_correo in varchar2, 
			p_usua_fono in varchar2, 
			p_usua_dire_calle in varchar2, 
			p_usua_dire_numero in number,
			p_usua_dire_depto in varchar2, 
			p_usua_dire_comuna in varchar2, 
			p_usua_reci_bole_correo in boolean,
			p_usua_reci_info_correo in boolean, 
			p_usua_empresa_codigo in number, 
			p_servicio_id in number,
			p_is_ok out number, 
			p_mensaje out varchar2) is*/



            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Input;
            p_usua_dv.Value = ClienteDV;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Input;
            p_usua_nombre.Value = ClienteNombre;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Input;
            p_usua_correo.Value = ClienteEmail;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Input;
            p_usua_fono.Value = ClienteFono;
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            p_usua_celular.Direction = ParameterDirection.Input;
            p_usua_celular.Value = ClienteCelular;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Input;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.VarChar, 500);
            p_usua_dire_numero.Direction = ParameterDirection.Input;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Input;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Input;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 10);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            p_no_medidor.Direction = ParameterDirection.Input;
            p_no_medidor.Value = NumeroMedidor;
            OracleParameter p_no_ult_boleta = cmd.Parameters.Add("p_no_ult_boleta", OracleType.Number);
            p_no_ult_boleta.Direction = ParameterDirection.Input;
            p_no_ult_boleta.Value = NumeroUltBoleta;
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            p_usua_sexo.Direction = ParameterDirection.Input;
            p_usua_sexo.Value = Sexo;
            OracleParameter p_usua_cliente_direccion = cmd.Parameters.Add("p_usua_cliente_direccion", OracleType.VarChar, 100);
            p_usua_cliente_direccion.Direction = ParameterDirection.Input;
            p_usua_cliente_direccion.Value = ClienteDireccion;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;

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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
                return objRegistroClienteResult;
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


    [WebMethod(Description = "Metodo que permite Consultar los datos de registro de un Cliente")]
    public ConsultaDatosRegistroClienteResult ConsultaDatosRegistroCliente(string Usuario,
                                                                           string Password,
                                                                           int EmpresaID,
                                                                           int ClienteCodigo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultaDatosRegistroClienteResult objConsultaDatosRegistroClienteResult = new ConsultaDatosRegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        RegistroCliente objRegistroCliente;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDatosRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.VALIDARRUT";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteCodigo;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Output;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Output;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Output;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.Number);
            p_usua_dire_numero.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Output;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.VarChar, 1);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Output;
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.VarChar, 1);
            p_usua_reci_info_correo.Direction = ParameterDirection.Output;
            OracleParameter p_empresa_codigo = cmd.Parameters.Add("p_empresa_codigo", OracleType.Number);
            p_empresa_codigo.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objRegistroCliente
            objRegistroCliente = new RegistroCliente();
            objRegistroCliente.ClienteRut = Convert.ToInt32(p_usua_codigo.Value.ToString());
            objRegistroCliente.ClienteDV = p_usua_dv.Value.ToString();
            objRegistroCliente.ClienteClave = p_usua_clave.Value.ToString();
            objRegistroCliente.ClienteNombre = p_usua_nombre.Value.ToString();
            objRegistroCliente.ClienteEmail = p_usua_correo.Value.ToString();
            objRegistroCliente.ClienteFono = p_usua_fono.Value.ToString();
            objRegistroCliente.ClienteDireccionCalle = p_usua_dire_calle.Value.ToString();
            objRegistroCliente.ClienteDireccionNumero = Convert.ToInt32(p_usua_dire_numero.Value.ToString());
            objRegistroCliente.ClienteDireccionDepto = p_usua_dire_depto.Value.ToString();
            objRegistroCliente.ClienteDireccionComuna = p_usua_dire_comuna.Value.ToString();
            if (p_usua_reci_bole_correo.Value.ToString() == "S")
            {
                objRegistroCliente.ClienteRecibeBoletaPorEmail = true;
            }
            else
            {
                objRegistroCliente.ClienteRecibeBoletaPorEmail = false;
            }

            if (p_usua_reci_info_correo.Value.ToString() == "S")
            {
                objRegistroCliente.ClienteRecibeInfoPorEmail = true;
            }
            else
            {
                objRegistroCliente.ClienteRecibeInfoPorEmail = false;
            }
            #endregion
            #region Set objConsultaDatosRegistroClienteResult
            objConsultaDatosRegistroClienteResult.Status = objStatus;
            objConsultaDatosRegistroClienteResult.RegistroCliente = objRegistroCliente;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteResult, 15), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConsultaDatosRegistroClienteResult;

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
                #region Set objConsultaDatosRegistroClienteResult
                objConsultaDatosRegistroClienteResult.Status = objStatus;
                objConsultaDatosRegistroClienteResult.RegistroCliente = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteResult, 15), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objConsultaDatosRegistroClienteResult;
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


    [WebMethod(Description = "Metodo que permite Consultar los datos de registro de un Cliente")]
    public ConsultaDatosRegistroClienteNewResult ConsultaDatosRegistroClienteNew(string Usuario,
                                                                                 string Password,
                                                                                 int EmpresaID,
                                                                                 int ClienteCodigo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultaDatosRegistroClienteNewResult objConsultaDatosRegistroClienteNewResult = new ConsultaDatosRegistroClienteNewResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        RegistroClienteNew objRegistroClienteNew;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDatosRegistroClienteNew", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.VALIDARRUTNEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteCodigo;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Output;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Output;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Output;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Output;
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            p_usua_celular.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.Number);
            p_usua_dire_numero.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Output;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Output;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.VarChar, 1);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Output;
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.VarChar, 1);
            p_usua_reci_info_correo.Direction = ParameterDirection.Output;
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 255);
            p_usua_sexo.Direction = ParameterDirection.Output;
            OracleParameter p_empresa_codigo = cmd.Parameters.Add("p_empresa_codigo", OracleType.Number);
            p_empresa_codigo.Direction = ParameterDirection.Output;
            OracleParameter p_estado = cmd.Parameters.Add("p_estado", OracleType.VarChar, 1);
            p_estado.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objRegistroClienteNew
            objRegistroClienteNew = new RegistroClienteNew();
            objRegistroClienteNew.ClienteRut = Convert.ToInt32(p_usua_codigo.Value.ToString());
            objRegistroClienteNew.ClienteDV = p_usua_dv.Value.ToString();
            objRegistroClienteNew.ClienteClave = p_usua_clave.Value.ToString();
            objRegistroClienteNew.ClienteNombre = p_usua_nombre.Value.ToString();
            objRegistroClienteNew.ClienteEmail = p_usua_correo.Value.ToString();
            objRegistroClienteNew.ClienteFono = p_usua_fono.Value.ToString();
            objRegistroClienteNew.ClienteDireccionCalle = p_usua_dire_calle.Value.ToString();
            objRegistroClienteNew.ClienteDireccionNumero = Convert.ToInt32(p_usua_dire_numero.Value.ToString());
            objRegistroClienteNew.ClienteDireccionDepto = p_usua_dire_depto.Value.ToString();
            objRegistroClienteNew.ClienteDireccionComuna = p_usua_dire_comuna.Value.ToString();
            objRegistroClienteNew.ClienteCelular = p_usua_celular.Value.ToString();
            objRegistroClienteNew.ClienteSexo = p_usua_sexo.Value.ToString();
            objRegistroClienteNew.ClienteEstado = p_estado.Value.ToString();
            if (p_usua_reci_bole_correo.Value.ToString() == "S")
            {
                objRegistroClienteNew.ClienteRecibeBoletaPorEmail = true;
            }
            else
            {
                objRegistroClienteNew.ClienteRecibeBoletaPorEmail = false;
            }

            if (p_usua_reci_info_correo.Value.ToString() == "S")
            {
                objRegistroClienteNew.ClienteRecibeInfoPorEmail = true;
            }
            else
            {
                objRegistroClienteNew.ClienteRecibeInfoPorEmail = false;
            }
            #endregion
            #region Set objConsultaDatosRegistroClienteNewResult
            objConsultaDatosRegistroClienteNewResult.Status = objStatus;
            objConsultaDatosRegistroClienteNewResult.RegistroClienteNew = objRegistroClienteNew;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteNewResult, 51), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConsultaDatosRegistroClienteNewResult;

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
                #region Set objConsultaDatosRegistroClienteNewResult
                objConsultaDatosRegistroClienteNewResult.Status = objStatus;
                objConsultaDatosRegistroClienteNewResult.RegistroClienteNew = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteNewResult, 51), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }

            return objConsultaDatosRegistroClienteNewResult;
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

    [WebMethod(Description = "Metodo que permite modificar los datos del registro de un Cliente")]
    public ModificarRegistroClienteResult ModificarRegistroCliente(string Usuario,
                                                                   string Password,
                                                                   int EmpresaID,
                                                                   int ClienteRut,
                                                                   string ClienteDV,
                                                                   string ClienteClave,
                                                                   string ClienteNombre,
                                                                   string ClienteEmail,
                                                                   string ClienteFono,
                                                                   string ClienteDireccionCalle,
                                                                   int ClienteDireccionNumero,
                                                                   string ClienteDireccionDepto,
                                                                   string ClienteDireccionComuna,
                                                                   bool ClienteRecibeBoletaPorEmail,
                                                                   bool ClienteRecibeInfoPorEmail)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificarRegistroClienteResult objModificarRegistroClienteResult = new ModificarRegistroClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICARCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Input;
            p_usua_dv.Value = ClienteDV;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Input;
            p_usua_nombre.Value = ClienteNombre;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Input;
            p_usua_correo.Value = ClienteEmail;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Input;
            p_usua_fono.Value = ClienteFono;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Input;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.Number);
            p_usua_dire_numero.Direction = ParameterDirection.Input;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Input;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Input;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objModificarRegistroClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificarRegistroClienteResult;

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
                #region Set objModificarRegistroClienteResult
                objModificarRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificarRegistroClienteResult;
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


    [WebMethod(Description = "Metodo que permite modificar los datos del registro de un Cliente")]
    public ModificarRegistroClienteResult ModificarRegistroClienteNew(string Usuario,
                                                                      string Password,
                                                                      int EmpresaID,
                                                                      int ClienteRut,
                                                                      string ClienteDV,
                                                                      string ClienteClave,
                                                                      string ClienteNombre,
                                                                      string ClienteEmail,
                                                                      string ClienteFono,
                                                                      string ClienteDireccionCalle,
                                                                      int ClienteDireccionNumero,
                                                                      string ClienteDireccionDepto,
                                                                      string ClienteDireccionComuna,
                                                                      bool ClienteRecibeBoletaPorEmail,
                                                                      bool ClienteRecibeInfoPorEmail,
                                                                      string ClienteCelular,
                                                                      string ClienteSexo,
                                                                      string ClienteDireccion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificarRegistroClienteResult objModificarRegistroClienteResult = new ModificarRegistroClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICARCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            p_usua_dv.Direction = ParameterDirection.Input;
            p_usua_dv.Value = ClienteDV;
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            p_usua_nombre.Direction = ParameterDirection.Input;
            p_usua_nombre.Value = ClienteNombre;
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            p_usua_clave.Direction = ParameterDirection.Input;
            p_usua_clave.Value = ClienteClave;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            p_usua_correo.Direction = ParameterDirection.Input;
            p_usua_correo.Value = ClienteEmail;
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            p_usua_fono.Direction = ParameterDirection.Input;
            p_usua_fono.Value = ClienteFono;
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            p_usua_dire_calle.Direction = ParameterDirection.Input;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.Number);
            p_usua_dire_numero.Direction = ParameterDirection.Input;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            p_usua_dire_depto.Direction = ParameterDirection.Input;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            p_usua_dire_comuna.Direction = ParameterDirection.Input;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            p_usua_reci_bole_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            p_usua_celular.Direction = ParameterDirection.Input;
            p_usua_celular.Value = ClienteCelular;
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            p_usua_sexo.Direction = ParameterDirection.Input;
            p_usua_sexo.Value = ClienteSexo;
            OracleParameter p_usua_cliente_direccion = cmd.Parameters.Add("p_usua_cliente_direccion", OracleType.VarChar, 100);
            p_usua_cliente_direccion.Direction = ParameterDirection.Input;
            p_usua_cliente_direccion.Value = ClienteDireccion;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objModificarRegistroClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificarRegistroClienteResult;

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
                #region Set objModificarRegistroClienteResult
                objModificarRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificarRegistroClienteResult;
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


    [WebMethod(Description = "Metodo que permite ingresar un requerimiento en el SAR")]
    public IngresarRequerimientoResult IngresarRequerimiento(string Usuario,
                                                             string Password,
                                                             int empresaId,
                                                             int servicioId,
                                                             string nroCliente,
                                                             int sintomaId,
                                                             int complementoSintomaId,
                                                             string comentario,
                                                             int canal,
                                                             int medioIngreso,
                                                             int fuenteRequerimiento,
                                                             string lecturaInformada,
                                                             string fechaLectura,
                                                             string adjuntoB64,
                                                             string nombreAdjunto,
                                                             string extensionAdjunto,
                                                             bool hallazgo)
    {
        #region Declaration
        IngresarRequerimientoResult objIngresarRequerimientoResult = new IngresarRequerimientoResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarRequerimiento", Tool.GetParametros(Context.Request), 0);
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

            var r = new RequerimientoRootObject();
            r.Request = new RequerimientoRequest[1];
            r.Request[0] = new RequerimientoRequest();
            r.Request[0].IDServicio = empresaId + "-" + servicioId.ToString();
            r.Request[0].Nrocliente = nroCliente;
            r.Request[0].Sintoma = sintomaId.ToString();
            r.Request[0].ComplementoSintoma = complementoSintomaId.ToString();
            r.Request[0].AdjuntoB64 = adjuntoB64;
            r.Request[0].NombreAdjunto = nombreAdjunto != null ? nombreAdjunto : "";
            r.Request[0].ExtensionAdjunto = extensionAdjunto != null ? extensionAdjunto : "";
            r.Request[0].ComentariosCasos = comentario != null ? comentario : " ";
            r.Request[0].Canal = canal.ToString();//9;
            r.Request[0].Hallazgo = hallazgo;//false;
            r.Request[0].MedioIngreso = medioIngreso.ToString();// 2;
            r.Request[0].FuenteRequerimiento = fuenteRequerimiento.ToString();//1;
            r.Request[0].LecturaInformada = lecturaInformada != null ? lecturaInformada : "";//"0";
            r.Request[0].FechaLectura = fechaLectura != null ? fechaLectura : "";

            string jsonPar = JsonConvert.SerializeObject(r);

            File.WriteAllText(Server.MapPath("log_REQUEST_reg_" + DateTime.Now.Ticks.ToString() + ".txt"), jsonPar);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_CREACION_REQUERIMIENTOWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string ingresarRequerimientoResponse = reader.ReadToEnd();

            File.WriteAllText(Server.MapPath("log_RESPONSE_reg_" + DateTime.Now.Ticks.ToString() + ".txt"), ingresarRequerimientoResponse);

            var ingresoRequerimiento = Newtonsoft.Json.JsonConvert.DeserializeObject<IngresarRequerimientoResponse[]>(ingresarRequerimientoResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (ingresoRequerimiento[0].IsOK != 1)
            {
                throw new System.Exception(ingresoRequerimiento[0].detallecreacionrequerimiento);
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = ingresoRequerimiento[0].Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objIngresarRequerimientoResult
            objIngresarRequerimientoResult.Status = objStatus;
            objIngresarRequerimientoResult.N_CASO = ingresoRequerimiento[0].N_CASO;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 17), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarRequerimientoResult;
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
                #region Set objIngresarRequerimientoResult
                objIngresarRequerimientoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 17), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
  File.WriteAllText(Server.MapPath("log_RESPONSE_reg_" + DateTime.Now.Ticks.ToString() + ".txt"), ex.Message.ToString());
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarRequerimientoResult;
        }
        finally
        {
        }
    }


    [WebMethod(Description = "Metodo que permite ingresar un requerimiento en el SAC con mas de un archivo")]
    public IngresarRequerimientoResult IngresarRequerimientoArchivos(string Usuario,
                                                                     string Password,
                                                                     int empresaId,
                                                                     int servicioId,
                                                                     string nroCliente,
                                                                     int sintomaId,
                                                                     int complementoSintomaId,
                                                                     string comentario,
                                                                     int canal,
                                                                     int medioIngreso,
                                                                     int fuenteRequerimiento,
                                                                     ArchivosRequest[] archivosBase64,
                                                                     string lecturaInformada,
                                                                     string fechaLectura ,
                                                                     bool hallazgo )
    {
        #region Declaration
        IngresarRequerimientoResult objIngresarRequerimientoResult = new IngresarRequerimientoResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarRequerimiento", Tool.GetParametros(Context.Request), 0);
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

            var r = new RequerimientoArchivosRootObject();
            r.Request = new RequerimientoArchivosRequest[1];
            r.Request[0] = new RequerimientoArchivosRequest();
            r.Request[0].IDServicio = empresaId + "-" + servicioId.ToString();
            r.Request[0].Nrocliente = nroCliente;
            r.Request[0].Sintoma = sintomaId.ToString();
            r.Request[0].ComplementoSintoma = complementoSintomaId.ToString();
            r.Request[0].ComentariosCasos = comentario != null ? comentario : " ";
            r.Request[0].Canal = canal.ToString();//9;
            r.Request[0].Hallazgo = hallazgo;//false;
            r.Request[0].MedioIngreso = medioIngreso.ToString();// 2;
            r.Request[0].FuenteRequerimiento = fuenteRequerimiento.ToString();//1;
            r.Request[0].LecturaInformada = lecturaInformada != null ? lecturaInformada : "";//"0";
            r.Request[0].FechaLectura = fechaLectura != null ? fechaLectura : "";
            r.Request[0].ArchivosBase64 = archivosBase64;

            string jsonPar = JsonConvert.SerializeObject(r);

            //File.WriteAllText(Server.MapPath("log_REQUEST_reg_" + DateTime.Now.Ticks.ToString() + ".txt"), jsonPar);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_CREACION_REQUERIMIENTOWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string ingresarRequerimientoResponse = reader.ReadToEnd();

            //File.WriteAllText(Server.MapPath("log_RESPONSE_reg_" + DateTime.Now.Ticks.ToString() + ".txt"), ingresarRequerimientoResponse);

            var ingresoRequerimiento = Newtonsoft.Json.JsonConvert.DeserializeObject<IngresarRequerimientoResponse[]>(ingresarRequerimientoResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (ingresoRequerimiento[0].IsOK != 1)
            {
                throw new System.Exception(ingresoRequerimiento[0].detallecreacionrequerimiento);
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = ingresoRequerimiento[0].Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objIngresarRequerimientoResult
            objIngresarRequerimientoResult.Status = objStatus;
            objIngresarRequerimientoResult.N_CASO = ingresoRequerimiento[0].N_CASO;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 17), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarRequerimientoResult;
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
                #region Set objIngresarRequerimientoResult
                objIngresarRequerimientoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 17), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarRequerimientoResult;
        }
        finally
        {
        }
    }


    [WebMethod(Description = "Metodo que permite ingresar el complemento de un requerimiento")]
    public IngresarComplementoRequerimientoResult IngresarComplementoRequerimiento(string Usuario,
                                                                         string Password,
                                                                         string NroRequerimiento,
                                                                         string AdjuntoB64,
                                                                         string NombreAdjunto,
                                                                         string ExtensionAdjunto,
                                                                         string ComentariosCasos
        )
    {
        #region Declaration
        IngresarComplementoRequerimientoResult objIngresarRequerimientoResult = new IngresarComplementoRequerimientoResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarComplementoRequerimiento", Tool.GetParametros(Context.Request), 0);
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

            var r = new IngresoRequerimientoRootObject();
            r.Request = new IngresoRequerimientoRequest[1];
            r.Request[0] = new IngresoRequerimientoRequest();
            r.Request[0].NroRequerimiento = NroRequerimiento;
            r.Request[0].AdjuntoB64 = AdjuntoB64;
            r.Request[0].NombreAdjunto = NombreAdjunto;
            r.Request[0].ExtensionAdjunto = ExtensionAdjunto;
            r.Request[0].ComentariosCasos = ComentariosCasos;

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_COMPLEMENTAR_REQUERIMIENTOWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string ingresarRequerimientoResponse = reader.ReadToEnd();

            var ingresoRequerimiento = Newtonsoft.Json.JsonConvert.DeserializeObject<List<IngresarComplementoRequerimientoResponse>>(ingresarRequerimientoResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (ingresoRequerimiento[0].IsOK != 1)
            {
                throw new System.Exception(ingresoRequerimiento[0].Descripcion);
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = ingresoRequerimiento[0].Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objIngresarRequerimientoResult
            objIngresarRequerimientoResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 98), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarRequerimientoResult;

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
                #region Set objIngresarRequerimientoResult
                objIngresarRequerimientoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 98), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarRequerimientoResult;
        }
        finally
        {
        }
    }

    [WebMethod(Description = "Metodo que permite ingresar una emergencia en el SAR")]
    public IngresarEmergenciaResult IngresarEmergencia(string Usuario,
                                                       string Password,
                                                       int EmpresaID,
                                                       int ClienteID,
                                                       string Direccion,
                                                       string Descripcion,
                                                       string Email,
                                                       string Nombre,
                                                       string Fono,
                                                       string Relacionado,
                                                       int TipoEmergenciaID,
                                                       int SubTipoEmergenciaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresarEmergenciaResult objIngresarEmergenciaResult = new IngresarEmergenciaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarEmergencia", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SAR.INGRESO_EMERGENCIA";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Input;
            p_direccion.Value = Direccion;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_descripcion = cmd.Parameters.Add("p_descripcion", OracleType.VarChar, 500);
            p_descripcion.Direction = ParameterDirection.Input;
            p_descripcion.Value = Descripcion;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 255);
            p_email.Direction = ParameterDirection.Input;
            p_email.Value = Email;
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 255);
            p_nombre.Direction = ParameterDirection.Input;
            p_nombre.Value = Nombre;
            OracleParameter p_fono = cmd.Parameters.Add("p_fono", OracleType.VarChar, 255);
            p_fono.Direction = ParameterDirection.Input;
            p_fono.Value = Fono;
            OracleParameter p_relacionado = cmd.Parameters.Add("p_relacionado", OracleType.VarChar, 500);
            p_relacionado.Direction = ParameterDirection.Input;
            p_relacionado.Value = Relacionado;

            OracleParameter p_id_tipo_emergencia = cmd.Parameters.Add("p_id_tipo_emergencia", OracleType.Number);
            p_id_tipo_emergencia.Direction = ParameterDirection.Input;
            p_id_tipo_emergencia.Value = TipoEmergenciaID;

            OracleParameter p_id_subtipo_emergencia = cmd.Parameters.Add("p_id_subtipo_emergencia", OracleType.Number);
            p_id_subtipo_emergencia.Direction = ParameterDirection.Input;
            p_id_subtipo_emergencia.Value = SubTipoEmergenciaID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje_error.Value.ToString();
            #endregion
            #region Set objIngresarEmergenciaResult
            objIngresarEmergenciaResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarEmergenciaResult, 44), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarEmergenciaResult;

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
                #region Set objIngresarEmergenciaResult
                objIngresarEmergenciaResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarEmergenciaResult, 44), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarEmergenciaResult;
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



    [WebMethod(Description = "Metodo que recupera los Pagos Historicos de un cliente")]
    public ConsultaHistoricoPagosResult ConsultaHistoricoPagos(string Usuario,
                                                               string Password,
                                                               int EmpresaID,
                                                               int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrPagos = new ArrayList();
        ConsultaHistoricoPagosResult objConsultaHistoricoPagosResult = new ConsultaHistoricoPagosResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Pago objPago;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaHistoricoPagos", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.HISTORICOPAGOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objPago = new Pago();
                objPago.FechaPago = dr["fecha_pago"].ToString();
                objPago.Descripcion = dr["descripcion"].ToString();
                objPago.Monto = Convert.ToInt32(dr["monto"].ToString());
                arrPagos.Add(objPago);
            }
            #endregion
            #region Set objConsultaHistoricoPagosResult
            objConsultaHistoricoPagosResult.Status = objStatus;
            objConsultaHistoricoPagosResult.Pagos = (Pago[])arrPagos.ToArray(typeof(Pago));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaHistoricoPagosResult, 18), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaHistoricoPagosResult;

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
                #region Set objConsultaHistoricoPagosResult
                objConsultaHistoricoPagosResult.Status = objStatus;
                objConsultaHistoricoPagosResult.Pagos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaHistoricoPagosResult, 18), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaHistoricoPagosResult;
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



    [WebMethod(Description = "Metodo que recupera las ultimas boletas")]
    public RecuperarUltimasBoletasResult RecuperarUltimasBoletas(string Usuario,
                                                                 string Password,
                                                                 int EmpresaID,
                                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RecuperarUltimasBoletasResult objRecuperarUltimasBoletasResult = new RecuperarUltimasBoletasResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Documento objDocumento;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RecuperarUltimasBoletas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.RECUPERAULTIMASBOLETAS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_url_doc1 = cmd.Parameters.Add("p_url_doc1", OracleType.VarChar, 2000);
            p_url_doc1.Direction = ParameterDirection.Output;
            OracleParameter p_url_doc2 = cmd.Parameters.Add("p_url_doc2", OracleType.VarChar, 2000);
            p_url_doc2.Direction = ParameterDirection.Output;
            OracleParameter p_url_doc3 = cmd.Parameters.Add("p_url_doc3", OracleType.VarChar, 2000);
            p_url_doc3.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDocumento
            objDocumento = new Documento();
            objDocumento.WebAddress1 = p_url_doc1.Value.ToString();
            objDocumento.WebAddress2 = p_url_doc2.Value.ToString();
            objDocumento.WebAddress3 = p_url_doc3.Value.ToString();
            #endregion
            #region Set objRecuperarUltimasBoletasResult
            objRecuperarUltimasBoletasResult.Status = objStatus;
            objRecuperarUltimasBoletasResult.Documentos = objDocumento;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimasBoletasResult, 19), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRecuperarUltimasBoletasResult;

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
                #region Set objRecuperarUltimasBoletasResult
                objRecuperarUltimasBoletasResult.Status = objStatus;
                objRecuperarUltimasBoletasResult.Documentos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimasBoletasResult, 19), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRecuperarUltimasBoletasResult;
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



    [WebMethod(Description = "Metodo que recupera las ultimas boletas nuevo")]
    public RecuperarUltimasBoletasNewResult RecuperarUltimasBoletasNew(string Usuario,
                                                                       string Password,
                                                                       int EmpresaID,
                                                                       int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrWebAddress = new ArrayList();
        RecuperarUltimasBoletasNewResult objRecuperarUltimasBoletasNewResult = new RecuperarUltimasBoletasNewResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        DocumentoNew objDocumentoNew;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RecuperarUltimasBoletasNew", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.RECUPERAULTIMASBOLETASNEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_cur_docs = cmd.Parameters.Add("cur_docs", OracleType.Cursor);
            p_cur_docs.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objDocumentoNew = new DocumentoNew();
                objDocumentoNew.WebAddress = dr["url"].ToString();
                arrWebAddress.Add(objDocumentoNew);
            }
            #endregion
            #region Set objRecuperarUltimasBoletasNewResult
            objRecuperarUltimasBoletasNewResult.Status = objStatus;
            objRecuperarUltimasBoletasNewResult.DocumentosNew = (DocumentoNew[])arrWebAddress.ToArray(typeof(DocumentoNew));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimasBoletasNewResult, 53), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRecuperarUltimasBoletasNewResult;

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
                #region Set objRecuperarUltimasBoletasNewResult
                objRecuperarUltimasBoletasNewResult.Status = objStatus;
                objRecuperarUltimasBoletasNewResult.DocumentosNew = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimasBoletasNewResult, 53), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRecuperarUltimasBoletasNewResult;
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

    [WebMethod(Description = "Método que recupera los últimos RILES")]
    public RecuperarUltimosRielesResult RecuperarUltimosRieles(string Usuario,
                                                                    string Password,
                                                                    int EmpresaID,
                                                                    int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrWebAddress = new ArrayList();
        RecuperarUltimosRielesResult objRecuperarUltimosRielesResult = new RecuperarUltimosRielesResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        DocumentoRiles objDocumentoNew;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RecuperarUltimosRieles", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.RECUPERAULTIMOSRILES";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_cur_docs = cmd.Parameters.Add("cur_docs", OracleType.Cursor);
            p_cur_docs.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objDocumentoNew = new DocumentoRiles();
                objDocumentoNew.Mes = dr["MES"].ToString();
                objDocumentoNew.SharePointQuery = dr["SHAREPOINT_QUERY"].ToString();
                arrWebAddress.Add(objDocumentoNew);
            }
            #endregion
            #region Set objRecuperarUltimasBoletasNewResult
            objRecuperarUltimosRielesResult.Status = objStatus;
            objRecuperarUltimosRielesResult.DocumentosRiles = (DocumentoRiles[])arrWebAddress.ToArray(typeof(DocumentoRiles));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimosRielesResult, objRecuperarUltimosRielesResult.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRecuperarUltimosRielesResult;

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
                #region Set objRecuperarUltimasBoletasNewResult
                objRecuperarUltimosRielesResult.Status = objStatus;
                objRecuperarUltimosRielesResult.DocumentosRiles = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperarUltimosRielesResult, objRecuperarUltimosRielesResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRecuperarUltimosRielesResult;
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

    [WebMethod(Description = "Metodo que permite Modificar la clave de un Cliente")]
    public ModificaClaveClienteResult ModificaClaveCliente(string Usuario,
                                                           string Password,
                                                           int ClienteID,
                                                           string ClienteClaveOld,
                                                           string ClienteClaveNew)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificaClaveClienteResult objModificaClaveClienteResult = new ModificaClaveClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificaClaveCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICACLAVECLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_usua_clave_old = cmd.Parameters.Add("p_usua_clave_old", OracleType.VarChar, 255);
            p_usua_clave_old.Direction = ParameterDirection.Input;
            p_usua_clave_old.Value = ClienteClaveOld;

            OracleParameter p_usua_clave_new = cmd.Parameters.Add("p_usua_clave_new", OracleType.VarChar, 255);
            p_usua_clave_new.Direction = ParameterDirection.Input;
            p_usua_clave_new.Value = ClienteClaveNew;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificaClaveClienteResult
            objModificaClaveClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaClaveClienteResult, 20), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificaClaveClienteResult;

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
                #region Set objModificaClaveClienteResult
                objModificaClaveClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaClaveClienteResult, 20), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificaClaveClienteResult;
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


    [WebMethod(Description = "Metodo que permite Modificar la clave de un Cliente")]
    public ModificaClaveClienteResult ModificaClaveClienteNew(string Usuario,
                                                              string Password,
                                                              int ClienteID,
                                                              string ClienteClaveOld,
                                                              string ClienteClaveNew,
                                                              int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificaClaveClienteResult objModificaClaveClienteResult = new ModificaClaveClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificaClaveCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICACLAVECLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_usua_clave_old = cmd.Parameters.Add("p_usua_clave_old", OracleType.VarChar, 255);
            p_usua_clave_old.Direction = ParameterDirection.Input;
            p_usua_clave_old.Value = ClienteClaveOld;

            OracleParameter p_usua_clave_new = cmd.Parameters.Add("p_usua_clave_new", OracleType.VarChar, 255);
            p_usua_clave_new.Direction = ParameterDirection.Input;
            p_usua_clave_new.Value = ClienteClaveNew;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificaClaveClienteResult
            objModificaClaveClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaClaveClienteResult, 20), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificaClaveClienteResult;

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
                #region Set objModificaClaveClienteResult
                objModificaClaveClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaClaveClienteResult, 20), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificaClaveClienteResult;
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


    [WebMethod(Description = "Método que permite Ingresar un Servicio a un Cliente")]
    public IngresarServicioClienteResult IngresarServicioCliente(string Usuario,
                                                                 string Password,
                                                                 int EmpresaID,
                                                                 int ClienteID,
                                                                 int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresarServicioClienteResult objIngresarServicioClienteResult = new IngresarServicioClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESASERVICIOCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;

            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objIngresarServicioClienteResult
            objIngresarServicioClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarServicioClienteResult, 21), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarServicioClienteResult;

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
                #region Set objIngresarServicioClienteResult
                objIngresarServicioClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarServicioClienteResult, 21), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarServicioClienteResult;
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


    [WebMethod(Description = "Metodo que permite Ingresar un Servicio a un Cliente")]
    public IngresarServicioClienteResult IngresarServicioClienteNew(string Usuario,
                                                                    string Password,
                                                                    int EmpresaID,
                                                                    int ClienteID,
                                                                    int UltNoDoc,
                                                                    int NoMedidor,
                                                                    int ServicioID,
                                                                    string RecibeBoletaCorreo,
                                                                    string RecibeInfoCorreo,
                                                                    int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresarServicioClienteResult objIngresarServicioClienteResult = new IngresarServicioClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESASERVICIOCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;

            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_ult_no_doc = cmd.Parameters.Add("p_ult_no_doc", OracleType.Number);
            p_ult_no_doc.Direction = ParameterDirection.Input;
            p_ult_no_doc.Value = UltNoDoc;

            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            p_no_medidor.Direction = ParameterDirection.Input;
            p_no_medidor.Value = NoMedidor;

            OracleParameter p_serv_recibe_bole_correo = cmd.Parameters.Add("p_serv_recibe_bole_correo", OracleType.VarChar, 1);
            p_serv_recibe_bole_correo.Direction = ParameterDirection.Input;
            p_serv_recibe_bole_correo.Value = RecibeBoletaCorreo;

            OracleParameter p_serv_recibe_info_correo = cmd.Parameters.Add("p_serv_recibe_info_correo", OracleType.VarChar, 1);
            p_serv_recibe_info_correo.Direction = ParameterDirection.Input;
            p_serv_recibe_info_correo.Value = RecibeInfoCorreo;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objIngresarServicioClienteResult
            objIngresarServicioClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarServicioClienteResult, 21), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarServicioClienteResult;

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
                #region Set objIngresarServicioClienteResult
                objIngresarServicioClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarServicioClienteResult, 21), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarServicioClienteResult;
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



    [WebMethod(Description = "Metodo que permite Eliminar un Servicio a un Cliente")]
    public EliminarServicioClienteResult EliminarServicioCliente(string Usuario,
                                                                 string Password,
                                                                 int EmpresaID,
                                                                 int ClienteID,
                                                                 int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EliminarServicioClienteResult objEliminarServicioClienteResult = new EliminarServicioClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EliminarServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.ELIMINASERVICIOCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;

            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objEliminarServicioClienteResult
            objEliminarServicioClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarServicioClienteResult, 22), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objEliminarServicioClienteResult;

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
                #region Set objEliminarServicioClienteResult
                objEliminarServicioClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarServicioClienteResult, 22), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEliminarServicioClienteResult;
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


    [WebMethod(Description = "Metodo que permite Eliminar un Servicio a un Cliente")]
    public EliminarServicioClienteResult EliminarServicioClienteNew(string Usuario,
                                                                    string Password,
                                                                    int EmpresaID,
                                                                    int ClienteID,
                                                                    int ServicioID,
                                                                    int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EliminarServicioClienteResult objEliminarServicioClienteResult = new EliminarServicioClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EliminarServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.ELIMINASERVICIOCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;

            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objEliminarServicioClienteResult
            objEliminarServicioClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarServicioClienteResult, 22), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objEliminarServicioClienteResult;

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
                #region Set objEliminarServicioClienteResult
                objEliminarServicioClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarServicioClienteResult, 22), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEliminarServicioClienteResult;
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



    [WebMethod(Description = "Metodo que permite Ingresar una Consulta de un Cliente")]
    public IngresarConsultaClienteResult IngresarConsultaCliente(string Usuario,
                                                                 string Password,
                                                                 string ClienteNombre,
                                                                 string ClienteEmail,
                                                                 string ClienteCiudad,
                                                                 string ClienteDireccion,
                                                                 string ClienteFono,
                                                                 string ClienteAsunto,
                                                                 string ClienteMensaje,
                                                                 int EmpresaID,
                                                                 int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresarConsultaClienteResult objIngresarConsultaClienteResult = new IngresarConsultaClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarConsultaCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCONSULTACLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_nombre_cliente = cmd.Parameters.Add("p_nombre_cliente", OracleType.VarChar, 500);
            p_nombre_cliente.Direction = ParameterDirection.Input;
            p_nombre_cliente.Value = ClienteNombre;

            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 500);
            p_email.Direction = ParameterDirection.Input;
            p_email.Value = ClienteEmail;

            OracleParameter p_ciudad = cmd.Parameters.Add("p_ciudad", OracleType.VarChar, 500);
            p_ciudad.Direction = ParameterDirection.Input;
            p_ciudad.Value = ClienteCiudad;

            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 500);
            p_direccion.Direction = ParameterDirection.Input;
            p_direccion.Value = ClienteDireccion;

            OracleParameter p_fono = cmd.Parameters.Add("p_fono", OracleType.VarChar, 500);
            p_fono.Direction = ParameterDirection.Input;
            p_fono.Value = ClienteFono;

            OracleParameter p_asunto = cmd.Parameters.Add("p_asunto", OracleType.VarChar, 500);
            p_asunto.Direction = ParameterDirection.Input;
            p_asunto.Value = ClienteAsunto;

            OracleParameter p_mensaje_cliente = cmd.Parameters.Add("p_mensaje_cliente", OracleType.VarChar, 4000);
            p_mensaje_cliente.Direction = ParameterDirection.Input;
            p_mensaje_cliente.Value = ClienteMensaje;

            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;

            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objIngresarConsultaClienteResult
            objIngresarConsultaClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarConsultaClienteResult, 23), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarConsultaClienteResult;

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
                #region Set objIngresarConsultaClienteResult
                objIngresarConsultaClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarConsultaClienteResult, 23), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarConsultaClienteResult;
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


    [WebMethod(Description = "Metodo que permite Ingresar una Consulta de un Cliente")]
    public IngresarConsultaClienteResult IngresarConsultaClienteNew(string Usuario,
                                                                    string Password,
                                                                    string ClienteNombre,
                                                                    string ClienteEmail,
                                                                    string ClienteCiudad,
                                                                    string ClienteDireccion,
                                                                    string ClienteFono,
                                                                    string ClienteAsunto,
                                                                    string ClienteMensaje,
                                                                    int EmpresaID,
                                                                    int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresarConsultaClienteResult objIngresarConsultaClienteResult = new IngresarConsultaClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresarConsultaCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCONSULTACLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_nombre_cliente = cmd.Parameters.Add("p_nombre_cliente", OracleType.VarChar, 500);
            p_nombre_cliente.Direction = ParameterDirection.Input;
            p_nombre_cliente.Value = ClienteNombre;

            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 500);
            p_email.Direction = ParameterDirection.Input;
            p_email.Value = ClienteEmail;

            OracleParameter p_ciudad = cmd.Parameters.Add("p_ciudad", OracleType.VarChar, 500);
            p_ciudad.Direction = ParameterDirection.Input;
            p_ciudad.Value = ClienteCiudad;

            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 500);
            p_direccion.Direction = ParameterDirection.Input;
            p_direccion.Value = ClienteDireccion;

            OracleParameter p_fono = cmd.Parameters.Add("p_fono", OracleType.VarChar, 500);
            p_fono.Direction = ParameterDirection.Input;
            p_fono.Value = ClienteFono;

            OracleParameter p_asunto = cmd.Parameters.Add("p_asunto", OracleType.VarChar, 500);
            p_asunto.Direction = ParameterDirection.Input;
            p_asunto.Value = ClienteAsunto;

            OracleParameter p_mensaje_cliente = cmd.Parameters.Add("p_mensaje_cliente", OracleType.VarChar, 4000);
            p_mensaje_cliente.Direction = ParameterDirection.Input;
            p_mensaje_cliente.Value = ClienteMensaje;

            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;

            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objIngresarConsultaClienteResult
            objIngresarConsultaClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarConsultaClienteResult, 23), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarConsultaClienteResult;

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
                #region Set objIngresarConsultaClienteResult
                objIngresarConsultaClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarConsultaClienteResult, 23), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresarConsultaClienteResult;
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



    [WebMethod(Description = "Metodo que recupera los Servicios de un cliente")]
    public ConsultaServiciosClienteResult ConsultaServiciosCliente(string Usuario,
                                                                   string Password,
                                                                   int EmpresaID,
                                                                   int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrServicios = new ArrayList();
        ServicioID objServicioID;
        ConsultaServiciosClienteResult objConsultaServiciosClienteResult = new ConsultaServiciosClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaServiciosCliente", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.LISTARSERVICIOSCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objServicioID = new ServicioID();
                objServicioID.ID = dr["usua_num_cliente"].ToString();
                arrServicios.Add(objServicioID);
            }
            #endregion
            #region Set objConsultaServiciosClienteResult
            objConsultaServiciosClienteResult.Status = objStatus;
            objConsultaServiciosClienteResult.Servicios = (ServicioID[])arrServicios.ToArray(typeof(ServicioID));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaServiciosClienteResult, 24), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaServiciosClienteResult;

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
                #region Set objConsultaServiciosClienteResult
                objConsultaServiciosClienteResult.Status = objStatus;
                objConsultaServiciosClienteResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaServiciosClienteResult, 24), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaServiciosClienteResult;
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

    [WebMethod(Description = "Metodo que recupera los Servicios de un cliente")]
    public ConsultaServiciosClienteNewResult ConsultaServiciosClienteNew(string Usuario,
                                                                         string Password,
                                                                         int EmpresaID,
                                                                         int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrServicios = new ArrayList();
        ServicioIDNew objServicioIDNew;
        ConsultaServiciosClienteNewResult objConsultaServiciosClienteNewResult = new ConsultaServiciosClienteNewResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaServiciosClienteNew", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.LISTARSERVICIOSCLIENTENEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objServicioIDNew = new ServicioIDNew();
                objServicioIDNew.ID = dr["usua_num_cliente"].ToString();
                objServicioIDNew.RecibeBoletaPapel = dr["serv_recibe_bole_correo"].ToString();
                objServicioIDNew.RecibeInfoCorreo = dr["serv_recibe_info_correo"].ToString();
                objServicioIDNew.TieneRiles = dr["tiene_riles"].ToString();
                arrServicios.Add(objServicioIDNew);
            }
            #endregion
            #region Set objConsultaServiciosClienteNewResult
            objConsultaServiciosClienteNewResult.Status = objStatus;
            objConsultaServiciosClienteNewResult.Servicios = (ServicioIDNew[])arrServicios.ToArray(typeof(ServicioIDNew));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaServiciosClienteNewResult, 52), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaServiciosClienteNewResult;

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
                #region Set objConsultaServiciosClienteNewResult
                objConsultaServiciosClienteNewResult.Status = objStatus;
                objConsultaServiciosClienteNewResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaServiciosClienteNewResult, 52), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaServiciosClienteNewResult;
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



    [WebMethod(Description = "Método que recupera los Clientes Registrados")]
    public ConsultaClientesRegistradosResult ConsultaClientesRegistrados(string Usuario,
                                                                         string Password,
                                                                         int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ClienteRegistrado objClienteRegistrado;
        ArrayList arrClienteRegistrado = new ArrayList();
        ConsultaClientesRegistradosResult objConsultaClientesRegistradosResult = new ConsultaClientesRegistradosResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaClientesRegistrados", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.LISTARCLIENTESREGISTRADOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objClienteRegistrado = new ClienteRegistrado();
                objClienteRegistrado.Nombre = dr["usua_nombre"].ToString();
                objClienteRegistrado.Email = dr["usua_correo"].ToString();
                arrClienteRegistrado.Add(objClienteRegistrado);
            }
            #endregion
            #region Set objConsultaClientesRegistradosResult
            objConsultaClientesRegistradosResult.Status = objStatus;
            objConsultaClientesRegistradosResult.ClientesRegistrados = (ClienteRegistrado[])arrClienteRegistrado.ToArray(typeof(ClienteRegistrado));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            //Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaClientesRegistradosResult, 25), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            Tool.ActualizarLog(LogID, " ", Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaClientesRegistradosResult;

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
                #region Set objConsultaClientesRegistradosResult
                objConsultaClientesRegistradosResult.Status = objStatus;
                objConsultaClientesRegistradosResult.ClientesRegistrados = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaClientesRegistradosResult, 25), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaClientesRegistradosResult;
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



    [WebMethod(Description = "Metodo que recupera los Clientes Registrados")]
    public ConsultaClientesRegistradosResult ConsultaClientesRegistradosNew(string Usuario,
                                                                            string Password,
                                                                            int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ClienteRegistrado objClienteRegistrado;
        ArrayList arrClienteRegistrado = new ArrayList();
        ConsultaClientesRegistradosResult objConsultaClientesRegistradosResult = new ConsultaClientesRegistradosResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaClientesRegistrados", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.LISTARCLIENTESREGISTRADOSNEW";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objClienteRegistrado = new ClienteRegistrado();
                objClienteRegistrado.Nombre = dr["usua_nombre"].ToString();
                objClienteRegistrado.Email = dr["usua_correo"].ToString();
                objClienteRegistrado.ClienteEstado = dr["usua_estado"].ToString();
                arrClienteRegistrado.Add(objClienteRegistrado);
            }
            #endregion
            #region Set objConsultaClientesRegistradosResult
            objConsultaClientesRegistradosResult.Status = objStatus;
            objConsultaClientesRegistradosResult.ClientesRegistrados = (ClienteRegistrado[])arrClienteRegistrado.ToArray(typeof(ClienteRegistrado));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            //Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaClientesRegistradosResult, 25), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            Tool.ActualizarLog(LogID, " ", Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaClientesRegistradosResult;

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
                #region Set objConsultaClientesRegistradosResult
                objConsultaClientesRegistradosResult.Status = objStatus;
                objConsultaClientesRegistradosResult.ClientesRegistrados = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaClientesRegistradosResult, 25), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaClientesRegistradosResult;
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

    [WebMethod(Description = "Metodo que recupera los Tipos de Requerimientos")]
    public ConsultaTiposRequerimientosResult ConsultaTiposRequerimientos(string Usuario,
                                                                         string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        TipoRequerimiento objRequerimiento;
        ArrayList arrRequerimiento = new ArrayList();
        ConsultaTiposRequerimientosResult objConsultaTiposRequerimientosResult = new ConsultaTiposRequerimientosResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaTiposRequerimientos", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SAR.LISTAR_TIPOS_REQUERIMIENTOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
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
            while (dr.Read())
            {
                objRequerimiento = new TipoRequerimiento();
                objRequerimiento.ID = dr["id_tipo_requerimiento"].ToString();
                objRequerimiento.Descripcion = dr["descripcion"].ToString();
                arrRequerimiento.Add(objRequerimiento);
            }
            #endregion
            #region Set objConsultaTiposRequerimientosResult
            objConsultaTiposRequerimientosResult.Status = objStatus;
            objConsultaTiposRequerimientosResult.Requerimientos = (TipoRequerimiento[])arrRequerimiento.ToArray(typeof(TipoRequerimiento));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaTiposRequerimientosResult, 26), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaTiposRequerimientosResult;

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
                #region Set objConsultaTiposRequerimientosResult
                objConsultaTiposRequerimientosResult.Status = objStatus;
                objConsultaTiposRequerimientosResult.Requerimientos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaTiposRequerimientosResult, 26), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaTiposRequerimientosResult;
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

    [WebMethod(Description = "Metodo que recupera los datos de la ficha comercial de un cliente")]
    public FichaComercialResult FichaComercial(string Usuario,
                                                 string Password,
                                                 int EmpresaID,
                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        FichaComercialResult objFichaComercialResult = new FichaComercialResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        FichaComercial objFichaComercial;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "FichaComercial", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.FichaComercial";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;


            OracleParameter p_saldo_anterior = cmd.Parameters.Add("p_saldo_anterior", OracleType.Number);
            p_saldo_anterior.Direction = ParameterDirection.Output;
            OracleParameter p_saldo_actual = cmd.Parameters.Add("p_saldo_actual", OracleType.Number);
            p_saldo_actual.Direction = ParameterDirection.Output;

            OracleParameter p_deuda_total = cmd.Parameters.Add("p_deuda_total", OracleType.Number);
            p_deuda_total.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_facturacion = cmd.Parameters.Add("p_fecha_facturacion", OracleType.DateTime);
            p_fecha_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_prox_lectura = cmd.Parameters.Add("p_fecha_prox_lectura", OracleType.DateTime);
            p_fecha_prox_lectura.Direction = ParameterDirection.Output;
            OracleParameter p_consumo_del_periodo = cmd.Parameters.Add("p_consumo_del_periodo", OracleType.Number);
            p_consumo_del_periodo.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_actual = cmd.Parameters.Add("p_lectura_actual", OracleType.Number);
            p_lectura_actual.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_anterior = cmd.Parameters.Add("p_lectura_anterior", OracleType.Number);
            p_lectura_anterior.Direction = ParameterDirection.Output;

            OracleParameter p_estado_corte = cmd.Parameters.Add("p_estado_corte", OracleType.VarChar, 255);
            p_estado_corte.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_notificacion = cmd.Parameters.Add("p_fecha_notificacion", OracleType.DateTime);
            p_fecha_notificacion.Direction = ParameterDirection.Output;
            OracleParameter p_corte_a_partir_de = cmd.Parameters.Add("p_corte_a_partir_de", OracleType.VarChar, 255);
            p_corte_a_partir_de.Direction = ParameterDirection.Output;
            OracleParameter p_localidad = cmd.Parameters.Add("p_localidad", OracleType.VarChar, 255);
            p_localidad.Direction = ParameterDirection.Output;
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 255);
            p_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_convenio = cmd.Parameters.Add("p_tiene_convenio", OracleType.Number);
            p_tiene_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_subsidio = cmd.Parameters.Add("p_tiene_subsidio", OracleType.Number);
            p_tiene_subsidio.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_termino_subsidio = cmd.Parameters.Add("p_fecha_termino_subsidio", OracleType.DateTime);
            p_fecha_termino_subsidio.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objFichaComercial = new FichaComercial();

            objFichaComercial.SaldoAnterior = p_saldo_anterior.Value.ToString();
            objFichaComercial.SaldoActual = p_saldo_actual.Value.ToString();
            objFichaComercial.DeudaTotal = p_deuda_total.Value.ToString();
            objFichaComercial.FechaFacturacion = p_fecha_facturacion.Value.ToString();
            objFichaComercial.FechaVencimiento = p_fecha_vencimiento.Value.ToString();
            objFichaComercial.FechaProximaLectura = p_fecha_prox_lectura.Value.ToString();
            objFichaComercial.ConsumoPeriodo = p_consumo_del_periodo.Value.ToString();
            objFichaComercial.LecturaActual = p_lectura_actual.Value.ToString();
            objFichaComercial.LecturaAnterior = p_lectura_anterior.Value.ToString();
            objFichaComercial.EstadoCorte = HttpUtility.HtmlEncode(p_estado_corte.Value.ToString());
            objFichaComercial.FechaNotificacion = p_fecha_notificacion.Value.ToString();
            objFichaComercial.CorteaPartirDe = HttpUtility.HtmlEncode(p_corte_a_partir_de.Value.ToString());
            objFichaComercial.Localidad = HttpUtility.HtmlEncode(p_localidad.Value.ToString());
            objFichaComercial.Direccion = p_direccion.Value.ToString();
            objFichaComercial.Nombre = p_nombre.Value.ToString();
            objFichaComercial.TieneConvenio = p_tiene_convenio.Value.ToString();
            objFichaComercial.TieneSubsidio = p_tiene_subsidio.Value.ToString();
            objFichaComercial.FechaTerminoSubsidio = p_fecha_termino_subsidio.Value.ToString();

            #endregion
            #region Set objFichaComercialResult
            objFichaComercialResult.Status = objStatus;
            objFichaComercialResult.FichaComercial = objFichaComercial;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 28), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objFichaComercialResult;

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
                #region Set objFichaComercialResult
                objFichaComercialResult.Status = objStatus;
                objFichaComercialResult.FichaComercial = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 28), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objFichaComercialResult;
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
    [WebMethod(Description = "Metodo que recupera los datos de un comprobante de pago")]
    public IngresoComprobantePagoResult IngresoComprobantePago(string Usuario,
                                                               string Password,
                                                                int EmpresaID,
                                                                int ClienteID,
                                                                int Monto)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresoComprobantePagoResult objIngresoComprobantePagoResult = new IngresoComprobantePagoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        IngresoComprobantePago objIngresoComprobantePago;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresoComprobantePago", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.IngresoComprobantePago";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_monto = cmd.Parameters.Add("p_monto", OracleType.Number);
            p_monto.Direction = ParameterDirection.InputOutput;
            p_monto.Value = Monto;
            OracleParameter p_no_comprobante = cmd.Parameters.Add("p_no_comprobante", OracleType.Number);
            p_no_comprobante.Direction = ParameterDirection.Output;
            OracleParameter p_nombre_cliente = cmd.Parameters.Add("p_nombre_cliente", OracleType.VarChar, 255);
            p_nombre_cliente.Direction = ParameterDirection.Output;
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;
            OracleParameter p_ciudad = cmd.Parameters.Add("p_ciudad", OracleType.VarChar, 255);
            p_ciudad.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_facturacion = cmd.Parameters.Add("p_fecha_facturacion", OracleType.DateTime);
            p_fecha_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_emision = cmd.Parameters.Add("p_fecha_emision", OracleType.DateTime);
            p_fecha_emision.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_vigencia = cmd.Parameters.Add("p_fecha_vigencia", OracleType.DateTime);
            p_fecha_vigencia.Direction = ParameterDirection.Output;
            OracleParameter p_codigo_barra = cmd.Parameters.Add("p_codigo_barra", OracleType.VarChar, 255);
            p_codigo_barra.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objIngresoComprobantePago = new IngresoComprobantePago();

            objIngresoComprobantePago.NumComprobante = p_no_comprobante.Value.ToString();
            objIngresoComprobantePago.NombreCliente = HttpUtility.HtmlEncode(p_nombre_cliente.Value.ToString());
            objIngresoComprobantePago.Direccion = HttpUtility.HtmlEncode(p_direccion.Value.ToString());
            objIngresoComprobantePago.Ciudad = HttpUtility.HtmlEncode(p_ciudad.Value.ToString());
            objIngresoComprobantePago.FechaFacturacion = p_fecha_facturacion.Value.ToString();
            objIngresoComprobantePago.FechaVencimiento = p_fecha_vencimiento.Value.ToString();
            objIngresoComprobantePago.FechaEmision = p_fecha_emision.Value.ToString();
            objIngresoComprobantePago.FechaVigencia = p_fecha_vigencia.Value.ToString();
            objIngresoComprobantePago.CodigoBarra = HttpUtility.HtmlEncode(p_codigo_barra.Value.ToString());
            #endregion
            #region Set objFichaComercialResult
            objIngresoComprobantePagoResult.Status = objStatus;
            objIngresoComprobantePagoResult.IngresoComprobantePago = objIngresoComprobantePago;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoComprobantePagoResult, 29), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresoComprobantePagoResult;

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
                #region Set obj
                objIngresoComprobantePagoResult.Status = objStatus;
                objIngresoComprobantePagoResult.IngresoComprobantePago = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoComprobantePagoResult, 29), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresoComprobantePagoResult;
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

    [WebMethod(Description = "Metodo que recupera los datos del estado de convenio de un cliente")]
    public EstadoConvenioResult EstadoConvenio(string Usuario,
                                               string Password,
                                               int EmpresaID,
                                               int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EstadoConvenioResult objEstadoConvenioResult = new EstadoConvenioResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        EstadoConvenio objEstadoConvenio;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EstadoConvenio", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.EstadoConvenio";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;

            OracleParameter p_validacion = cmd.Parameters.Add("p_mensaje_validacion", OracleType.VarChar, 255);
            p_validacion.Direction = ParameterDirection.Output;
            OracleParameter p_no_convenio = cmd.Parameters.Add("p_no_convenio", OracleType.Number);
            p_no_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_saldo_convenio = cmd.Parameters.Add("p_saldo_convenio", OracleType.Number);
            p_saldo_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_monto_cuota = cmd.Parameters.Add("p_monto_cuota", OracleType.Number);
            p_monto_cuota.Direction = ParameterDirection.Output;
            OracleParameter p_cuotas_emitidas = cmd.Parameters.Add("p_cuotas_emitidas", OracleType.Number);
            p_cuotas_emitidas.Direction = ParameterDirection.Output;
            OracleParameter p_monto_convenido = cmd.Parameters.Add("p_monto_convenido", OracleType.Number);
            p_monto_convenido.Direction = ParameterDirection.Output;
            OracleParameter p_monto_pie = cmd.Parameters.Add("p_monto_pie", OracleType.Number);
            p_monto_pie.Direction = ParameterDirection.Output;
            OracleParameter p_cuotas_convenidas = cmd.Parameters.Add("p_cuotas_convenidas", OracleType.Number);
            p_cuotas_convenidas.Direction = ParameterDirection.Output;

            OracleParameter p_fecha_convenio = cmd.Parameters.Add("p_fecha_convenio", OracleType.DateTime);
            p_fecha_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_convenio = cmd.Parameters.Add("p_tiene_convenio", OracleType.Number);
            p_tiene_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            OracleParameter p_cod_barra = cmd.Parameters.Add("p_cod_barra", OracleType.VarChar, 255);
            p_cod_barra.Direction = ParameterDirection.Output;
            OracleParameter p_nombre_convenio = cmd.Parameters.Add("p_nombre_convenio", OracleType.VarChar, 255);
            p_nombre_convenio.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objEstadoConvenio = new EstadoConvenio();

            objEstadoConvenio.Validacion = p_validacion.Value.ToString();
            objEstadoConvenio.NumConvenio = p_no_convenio.Value.ToString();
            objEstadoConvenio.SaldoConvenio = p_saldo_convenio.Value.ToString();
            objEstadoConvenio.MontoCuota = p_monto_cuota.Value.ToString();
            objEstadoConvenio.CuotasEmitidas = p_cuotas_emitidas.Value.ToString();
            objEstadoConvenio.MontoConvenido = p_monto_convenido.Value.ToString();
            objEstadoConvenio.MontoPie = p_monto_pie.Value.ToString();
            objEstadoConvenio.CuotasConvenidas = p_cuotas_convenidas.Value.ToString();
            objEstadoConvenio.FechaConvenio = p_fecha_convenio.Value.ToString();
            objEstadoConvenio.TieneConvenio = p_tiene_convenio.Value.ToString();
            objEstadoConvenio.CodBarra = p_cod_barra.Value.ToString();
            objEstadoConvenio.NombreConvenio = p_nombre_convenio.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objEstadoConvenioResult.Status = objStatus;
            objEstadoConvenioResult.EstadoConvenio = objEstadoConvenio;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoConvenioResult, 30), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objEstadoConvenioResult;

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
                #region Set obj
                objEstadoConvenioResult.Status = objStatus;
                objEstadoConvenioResult.EstadoConvenio = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoConvenioResult, 30), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEstadoConvenioResult;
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
    [WebMethod(Description = "Metodo que recupera los datos de la orden de reposición")]
    public HorarioReposicionResult HorarioReposicion(string Usuario,
                                                    string Password,
                                                    int EmpresaID,
                                                    int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        HorarioReposicionResult objHorarioReposicionResult = new HorarioReposicionResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        HorarioReposicion objHorarioReposicion;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "HorarioReposicion", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.HORARIOREPOSICION";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;

            OracleParameter p_fecha_orden_reposicion = cmd.Parameters.Add("p_fecha_orden_reposicion", OracleType.DateTime);
            p_fecha_orden_reposicion.Direction = ParameterDirection.Output;
            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 255);
            p_respuesta.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objHorarioReposicion = new HorarioReposicion();

            objHorarioReposicion.FechaOrdenReposicion = p_fecha_orden_reposicion.Value.ToString();
            objHorarioReposicion.Respuesta = p_respuesta.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objHorarioReposicionResult.Status = objStatus;
            objHorarioReposicionResult.HorarioReposicion = objHorarioReposicion;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objHorarioReposicionResult, 31), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objHorarioReposicionResult;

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
                #region Set obj
                objHorarioReposicionResult.Status = objStatus;
                objHorarioReposicionResult.HorarioReposicion = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objHorarioReposicionResult, 31), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objHorarioReposicionResult;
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

    [WebMethod(Description = "Metodo que recupera los datos de ingreso de un mandato para no generar boleta impresa")]
    public MandatoNoGenerarImpresoResult MandatoNoGenerarImpreso(string Usuario,
                                                                string Password,
                                                                int EmpresaID,
                                                                int ClienteID,
                                                                int UsuaCodigo,
                                                                int NumMedidor,
                                                                int NumUltBoleta)
    {
        #region Declaration
        OracleConnection myConnection = null;
        MandatoNoGenerarImpresoResult objMandatoNoGenerarImpresoResult = new MandatoNoGenerarImpresoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        MandatoNoGenerarImpreso objMandatoNoGenerarImpreso;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "MandatoNoGenerarImpreso", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.MandatoNoGenerarImpreso";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_num_medidor = cmd.Parameters.Add("p_num_medidor", OracleType.Number);
            p_num_medidor.Direction = ParameterDirection.Input;

            if (NumMedidor == null)
                p_num_medidor.Value = 0;
            else
                p_num_medidor.Value = NumMedidor;

            OracleParameter p_num_ult_boleta = cmd.Parameters.Add("p_num_ult_boleta", OracleType.Number);
            p_num_ult_boleta.Direction = ParameterDirection.Input;
            if (NumUltBoleta == null)
                p_num_ult_boleta.Value = 0;
            else
                p_num_ult_boleta.Value = NumUltBoleta;

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 255);
            p_respuesta.Direction = ParameterDirection.Output;
            OracleParameter p_id = cmd.Parameters.Add("p_id", OracleType.Number);
            p_id.Direction = ParameterDirection.Output;


            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objMandatoNoGenerarImpreso = new MandatoNoGenerarImpreso();

            objMandatoNoGenerarImpreso.MandatoID = p_id.Value.ToString();
            objMandatoNoGenerarImpreso.Respuesta = p_respuesta.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objMandatoNoGenerarImpresoResult.Status = objStatus;
            objMandatoNoGenerarImpresoResult.MandatoNoGenerarImpreso = objMandatoNoGenerarImpreso;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objMandatoNoGenerarImpresoResult, 32), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objMandatoNoGenerarImpresoResult;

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
                #region Set obj
                objMandatoNoGenerarImpresoResult.Status = objStatus;
                objMandatoNoGenerarImpresoResult.MandatoNoGenerarImpreso = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objMandatoNoGenerarImpresoResult, 32), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objMandatoNoGenerarImpresoResult;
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



    [WebMethod(Description = "Metodo valida la solicitud de desplazamiento de pago")]
    public ConsultaDesplazamientoPagoResult ConsultaDesplazamientoPago(string Usuario,
                                                                       string Password,
                                                                       int EmpresaID,
                                                                       int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultaDesplazamientoPagoResult objConsultaDesplazamientoPagoResult = new ConsultaDesplazamientoPagoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        ConsultaDesplazamientoPago objConsultaDesplazamientoPago;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDesplazamientoPago", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.ConsultaDesplazamientoPago";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;

            OracleParameter p_fecha_desplazamiento = cmd.Parameters.Add("p_fecha_desplazamiento", OracleType.DateTime);
            p_fecha_desplazamiento.Direction = ParameterDirection.Output;
            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 255);
            p_respuesta.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objConsultaDesplazamientoPago = new ConsultaDesplazamientoPago();

            objConsultaDesplazamientoPago.FechaDesplazamiento = p_fecha_desplazamiento.Value.ToString();
            objConsultaDesplazamientoPago.Respuesta = HttpUtility.HtmlEncode(p_respuesta.Value.ToString());
            #endregion
            #region Set objFichaComercialResult
            objConsultaDesplazamientoPagoResult.Status = objStatus;
            objConsultaDesplazamientoPagoResult.ConsultaDesplazamientoPago = objConsultaDesplazamientoPago;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDesplazamientoPagoResult, 33), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConsultaDesplazamientoPagoResult;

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
                #region Set obj
                objConsultaDesplazamientoPagoResult.Status = objStatus;
                objConsultaDesplazamientoPagoResult.ConsultaDesplazamientoPago = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDesplazamientoPagoResult, 33), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaDesplazamientoPagoResult;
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
    [WebMethod(Description = "Metodo ingreso desplazamiento de pago")]
    public IngresoDesplazamientoPagoResult IngresoDesplazamientoPago(string Usuario,
                                                                       string Password,
                                                                       int EmpresaID,
                                                                       int ClienteID,
                                                                       DateTime FechaDesplazamiento,
                                                                       int CodigoUsuario)
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresoDesplazamientoPagoResult objIngresoDesplazamientoPagoResult = new IngresoDesplazamientoPagoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        IngresoDesplazamientoPago objIngresoDesplazamientoPago;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "IngresoDesplazamientoPago", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.IngresoDesplazamientoPago";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_fecha_desplazamiento = cmd.Parameters.Add("p_fecha_desplazamiento", OracleType.DateTime);
            p_fecha_desplazamiento.Direction = ParameterDirection.Input;
            p_fecha_desplazamiento.Value = FechaDesplazamiento;
            OracleParameter p_cod_usua = cmd.Parameters.Add("p_cod_usua", OracleType.Number);
            p_cod_usua.Direction = ParameterDirection.Input;
            p_cod_usua.Value = CodigoUsuario;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            //if (p_is_ok.Value.ToString() == "0")
            //{
            throw new System.Exception(p_mensaje_error.Value.ToString());
            //}
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objIngresoDesplazamientoPago = new IngresoDesplazamientoPago();

            #endregion
            #region Set objFichaComercialResult
            objIngresoDesplazamientoPagoResult.Status = objStatus;
            objIngresoDesplazamientoPagoResult.IngresoDesplazamientoPago = objIngresoDesplazamientoPago;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoDesplazamientoPagoResult, 34), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresoDesplazamientoPagoResult;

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
                #region Set obj
                objIngresoDesplazamientoPagoResult.Status = objStatus;
                objIngresoDesplazamientoPagoResult.IngresoDesplazamientoPago = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoDesplazamientoPagoResult, 34), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objIngresoDesplazamientoPagoResult;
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
    [WebMethod(Description = "Metodo que recupera los Tipos de Emergencia")]
    public ListarTipoEmergenciaResult ListarTipoEmergencia(string Usuario,
                                                           string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        TipoEmergencia objEmergencia;
        ArrayList arrEmergencia = new ArrayList();
        ListarTipoEmergenciaResult objListarTipoEmergenciaResult = new ListarTipoEmergenciaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListarTiposEmergencias", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SAR.ListarTiposEmergencias";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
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
            while (dr.Read())
            {
                objEmergencia = new TipoEmergencia();
                objEmergencia.ID = dr["id_tipo_emergencia"].ToString();
                objEmergencia.Descripcion = dr["descripcion"].ToString();
                arrEmergencia.Add(objEmergencia);
            }
            #endregion
            #region Set objConsultaTiposRequerimientosResult
            objListarTipoEmergenciaResult.Status = objStatus;
            objListarTipoEmergenciaResult.Emergencia = (TipoEmergencia[])arrEmergencia.ToArray(typeof(TipoEmergencia));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarTipoEmergenciaResult, 35), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListarTipoEmergenciaResult;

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
                #region Set objConsultaTiposRequerimientosResult
                objListarTipoEmergenciaResult.Status = objStatus;
                objListarTipoEmergenciaResult.Emergencia = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarTipoEmergenciaResult, 35), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objListarTipoEmergenciaResult;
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

    [WebMethod(Description = "Metodo que recupera los Subtipos de Emergencia")]
    public ListarSubtipoEmergenciaResult ListarSubtipoEmergencia(string Usuario,
                                                           string Password,
                                                           int TìpoEmergencia)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        SubtipoEmergencia objEmergencia;
        ArrayList arrEmergencia = new ArrayList();
        ListarSubtipoEmergenciaResult objListarSubtipoEmergenciaResult = new ListarSubtipoEmergenciaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListarSubtiposEmergencias", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SAR.ListarSubtiposEmergencias";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;

            OracleParameter p_id_tipo_emergencia = cmd.Parameters.Add("p_id_tipo_emergencia", OracleType.Number);
            p_id_tipo_emergencia.Direction = ParameterDirection.Input;
            p_id_tipo_emergencia.Value = TìpoEmergencia;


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
                objEmergencia = new SubtipoEmergencia();
                objEmergencia.ID = dr["id_subtipo_requerimiento"].ToString();
                objEmergencia.Descripcion = dr["descripcion"].ToString();
                arrEmergencia.Add(objEmergencia);
            }
            #endregion
            #region Set objConsultaTiposRequerimientosResult
            objListarSubtipoEmergenciaResult.Status = objStatus;
            objListarSubtipoEmergenciaResult.SubtipoEmergencia = (SubtipoEmergencia[])arrEmergencia.ToArray(typeof(SubtipoEmergencia));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarSubtipoEmergenciaResult, 36), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListarSubtipoEmergenciaResult;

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
                #region Set objConsultaTiposRequerimientosResult
                objListarSubtipoEmergenciaResult.Status = objStatus;
                objListarSubtipoEmergenciaResult.SubtipoEmergencia = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarSubtipoEmergenciaResult, 36), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objListarSubtipoEmergenciaResult;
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

    [WebMethod(Description = "Metodo que valida si el cliente puede informar lectura, en caso de que pueda, se realiza la inserción al SAR")]
    public LecturaValidaResult LecturaInformadaValidar(string Usuario,
                                                        string Password,
                                                        int EmpresaID,
                                                        string ServicioID,
                                                        int Lectura,
                                                        string Descripcion)
    {

        #region Declaration
        LecturaValidaResult objLecturaValidaResult = new LecturaValidaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LecturaInformadaValidar", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion

            var request = new LecturaValidaRequest();
            request.Descripcion = Descripcion;
            request.Lectura = Lectura;
            request.IdEmpresa = EmpresaID;
            request.IdServicio = ServicioID;

            string jsonPar = JsonConvert.SerializeObject(request);
            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #region Llama Servicio
            RestRequest Request = null;
            IRestResponse Response;

            var urlServicio = WebConfigurationManager.AppSettings["URLServicioLectura"].ToString();
            var Client = new RestClient(urlServicio);
            Request = new RestRequest("ValidaLectura", Method.POST) { RequestFormat = DataFormat.Json };
            Request.AddParameter("application/json", jsonPar, ParameterType.RequestBody);

            Response = EjecutarRequest(Request, Client);

            var objResponse = JsonConvert.DeserializeObject<LecturaValidaResponse>(Response.Content);
            #endregion

            if (objResponse.IsOk != "1")
            {
                throw new Exception(objResponse.Respuesta);
            }
            else if (objResponse.IsOk == "1" && objResponse.b_permite == "0")
            {
                throw new Exception(objResponse.Respuesta);
            }

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = objResponse.Respuesta;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Set objFichaComercialResult
            objLecturaValidaResult.Status = objStatus;
            objLecturaValidaResult.Permite = objResponse.b_permite;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaValidaResult, objLecturaValidaResult.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objLecturaValidaResult;
        }
        catch (Exception ex)
        {
            try
            {
                #region Set objStatus
                objStatus = new Status();
                objStatus.isOK = false;
                objStatus.Mensaje = ex.Message;
                objStatus.TokenSoporte = Token;
                #endregion
                #region Set objFichaComercialResult
                objLecturaValidaResult.Status = objStatus;
                objLecturaValidaResult.Permite = "";
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaValidaResult, objLecturaValidaResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLecturaValidaResult;
        }
    }

    [WebMethod(Description = "Metodo de ingreso de lectura informada")]
    public LecturaInformadaPorClienteResult LecturaInformadaPorCliente(string Usuario,
                                                                           string Password,
                                                                           int EmpresaID,
                                                                           string ServicioID,
                                                                           int rut,
                                                                           string rutDV,
                                                                           int Lectura,
                                                                           string fecha,
                                                                           string Descripcion,
                                                                           string numReq,
                                                                           int Canal)
    {
        #region Declaration
        LecturaInformadaPorClienteResult objLecturaInformadaPorClienteResult = new LecturaInformadaPorClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        LecturaInformadaPorCliente objLecturaInformadaPorCliente;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LecturaInformadaPorCliente", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion
            #region Set Parameter

            //var r = new LecturaRootObject();
            //r.Lectura = new LecturaRequest();
            //r.Lectura.Fecha = fecha;
            //r.Lectura.Descripcion = Descripcion;
            //r.Lectura.Medicion = Lectura;
            //r.Servicio = new ServicioRequest();
            //r.Servicio.ServicioID = EmpresaID.ToString() + "-" + ServicioID;
            //r.Empresa = new EmpresaRequest();
            //r.Empresa.ID = EmpresaID.ToString();
            //r.RutUsuarioCrm = rut.ToString();
            //r.DvUsuarioCrm = rutDV == null ? "" : rutDV;
            //r.Canal = 7;
            //r.Origen = "SitiosWeb";
            //r.NumReq = numReq;

            var request = new LecturaInformadaRequest();

            request.IdEmpresa = EmpresaID;
            request.IdServicio = ServicioID;
            request.Lectura = Lectura;
            request.FechaLect_terreno = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            request.FechaIngresoLectura = request.FechaLect_terreno;
            request.Origen = "Origen";
            request.ProcesoOrigen = numReq;
            request.BLectRefact = 0;
            request.MSJValidacion = Descripcion;
            request.LecturaProporcional = "0";
            request.URLRespaldo = "";
            request.Coordenada_x = "1";
            request.Coordenada_y = "-1";
            request.Descripcion = Descripcion;
            request.Canal = Canal == 0 ? 7 : Canal;
            request.Rut = rut;
            request.Dv = rutDV == null ? "" : rutDV;

            string jsonPar = JsonConvert.SerializeObject(request, Formatting.Indented);
            //File.WriteAllText(Server.MapPath("log_REQUEST_lect_" + DateTime.Now.Ticks.ToString() + ".txt"), jsonPar);
            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            RestRequest Request = null;
            IRestResponse Response;

            var urlServicio = WebConfigurationManager.AppSettings["URLServicioLectura"].ToString();
            var Client = new RestClient(urlServicio);
            Request = new RestRequest("LecturaInformada", Method.POST) { RequestFormat = DataFormat.Json };
            Request.AddHeader("token", Token);
            Request.AddParameter("Application/Json", jsonPar, ParameterType.RequestBody);

            Response = EjecutarRequest(Request, Client);

            var objResponse = JsonConvert.DeserializeObject<LecturaInformadaResponse>(Response.Content);
            #endregion
            #region Check isOK
            if (objResponse.IsOK != 1)
            {
                throw new Exception(objResponse.Mensaje);
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = objResponse.Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objLecturaInformadaPorCliente = new LecturaInformadaPorCliente();
            //objLecturaInformadaPorCliente.Respuesta = objResponse.Respuesta;
            //objLecturaInformadaPorCliente.CoordinaInspeccion = objResponse.Descripcion;
            objLecturaInformadaPorCliente.Respuesta = objResponse.Mensaje;
            #endregion
            #region Set objFichaComercialResult
            objLecturaInformadaPorClienteResult.Status = objStatus;
            objLecturaInformadaPorClienteResult.LecturaInformadaPorCliente = objLecturaInformadaPorCliente;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaInformadaPorClienteResult, objLecturaInformadaPorClienteResult.GetType()), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objLecturaInformadaPorClienteResult;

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
                #region Set objFichaComercialResult
                objLecturaInformadaPorClienteResult.Status = objStatus;
                objLecturaInformadaPorClienteResult.LecturaInformadaPorCliente = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaInformadaPorClienteResult, objLecturaInformadaPorClienteResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLecturaInformadaPorClienteResult;
        }
    }

    public static IRestResponse EjecutarRequest(RestRequest Request, RestClient Client)
    {
        int RequestNumeroDeIntentosLocal = 3;
        IRestResponse Response = null;
        bool isOK = false;
        while (RequestNumeroDeIntentosLocal > 0 && isOK == false)
        {
            try
            {
                Response = Client.Execute(Request);
                if (Response.StatusCode.ToString() != "OK")
                {
                    throw new Exception(Response.StatusCode.ToString());
                }

                isOK = true;
            }
            catch (Exception ex)
            {
                RequestNumeroDeIntentosLocal--;
                if (RequestNumeroDeIntentosLocal == 0)
                {
                    throw;
                }
                Thread.Sleep(1000 * 1);
            }
        }
        return Response;
    }

    [WebMethod(Description = "Metodo que ingresa una solicitud de cambio de nombre en el SAR")]
    public SolicitudCambioNombreResult SolicitudCambioNombre(string Usuario,
                                                                       string Password,
                                                                       int UsuaCodigo,
                                                                       int EmpresaID,
                                                                       int ClienteID,
                                                                       string InfoServicio,
                                                                       string IdRequerimiento,
                                                                       string Rut,
                                                                       string DvRut,
                                                                       string Nombre,
                                                                       string ApellidoPaterno,
                                                                       string ApellidoMaterno,
                                                                       string RazonSocial,
                                                                       string Giro,
                                                                       string DireccionEmpresa,
                                                                       string DireccionCalle,
                                                                       string DireccionNumero,
                                                                       string Descripcion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        SolicitudCambioNombreResult objSolicitudCambioNombreResult = new SolicitudCambioNombreResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudCambioNombre", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion



            #region Llamada a Servicio

            #region Set Parameter

            var r = new SolicitudCambioNombreRootObject();
            r.Servicio = new SolicitudCambioNombreServicio()
            {
                InfoServicio = InfoServicio,
                DireccionEmpresa = DireccionEmpresa,
                ServicioID = EmpresaID + "-" + ClienteID
            };

            r.Empresa = new SolicitudCambioNombreEmpresa()
            {
                ID = EmpresaID.ToString(),
                Rut = Rut,
                DvRut = DvRut,
                Giro = Giro,
                RazonSocial = RazonSocial
            };

            r.Cliente = new SolicitudCambioNombreCliente()
            {
                Rut = Rut,
                DvRut = DvRut,
                Nombre = Nombre,
                ApellidoPaterno = ApellidoPaterno,
                ApellidoMaterno = ApellidoMaterno,
                Direccion = new SolicitudCambioNombreDireccion()
                {
                    Calle = DireccionCalle,
                    NumeroMunicipal = DireccionNumero,
                    Piso = "",
                    Departamento = "",
                    InfoAdicional = "",
                    Comuna = new SolicitudCambioNombreComuna()
                    {
                        ID = ""
                    },
                    Ciudad = new SolicitudCambioNombreCiudad()
                    {
                        ID = ""
                    }
                }
            };

            r.Ejecutivo = new SolicitudCambioNombreEjecutivo()
            {
                Rut = "",
                DvRut = ""
            };

            r.Requerimiento = new SolicitudCambioNombreRequerimiento();
            r.Requerimiento.ID = IdRequerimiento;
            r.MedioIngreso = "6"; // Sitio web

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            RestRequest Request = null;
            IRestResponse Response;

            var urlServicio = WebConfigurationManager.AppSettings["URLServicioSGC2"].ToString();
            var Client = new RestClient(urlServicio);
            Request = new RestRequest("Servicio", Method.PUT) { RequestFormat = DataFormat.Json };
            Request.AddHeader("token", Token);
            Request.AddParameter("Application/Json", jsonPar, ParameterType.RequestBody);

            Response = EjecutarRequest(Request, Client);

            var objResponse = JsonConvert.DeserializeObject<LecturaResponse>(Response.Content);
            #endregion
            #region Check isOK
            if (objResponse.IsOK != 1)
            {
                throw new System.Exception(objResponse.Descripcion);
            }
            #endregion
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = objResponse.Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercialResult
            objSolicitudCambioNombreResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objSolicitudCambioNombreResult, 38), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objSolicitudCambioNombreResult;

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
                #region Set objFichaComercialResult
                objSolicitudCambioNombreResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objSolicitudCambioNombreResult, 38), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objSolicitudCambioNombreResult;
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

    [WebMethod(Description = "Método de Validación de Actualización de Datos de Cliente")]
    public Status ValidacionActualizacionDatosCliente(string Usuario,
                                        string Password,
                                        int EmpresaID,
                                        int ServicioID,
                                        string InfoServicio,
                                        string IdRequerimiento,
                                        int Rut,
                                        string DvRut,
                                        string MedioIngreso)
    {
        #region Declaration
        OracleConnection myConnection = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus = null;

        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudCambioNombre", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion

            #region Llamada a Servicio

            #region Set Parameter

            var r = new ValidacionActualizacionDatosClienteRootObject();
            r.Servicio = new ValidacionActualizacionDatosClienteServicio()
            {
                InfoServicio = InfoServicio,
                ServicioID = EmpresaID + "-" + ServicioID
            };

            r.Empresa = new ValidacionActualizacionDatosClienteEmpresa()
            {
                ID = EmpresaID.ToString()
            };

            r.Cliente = new ValidacionActualizacionDatosClienteCliente()
            {
                Rut = Rut.ToString(),
                DvRut = DvRut
            };

            r.Requerimiento = new ValidacionActualizacionDatosClienteRequerimiento();
            r.Requerimiento.ID = IdRequerimiento;
            r.MedioIngreso = MedioIngreso;

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion

            #region Llama Servicio

            JObject json = new JObject();

            RestRequest Request = null;
            IRestResponse Response;

            var urlServicio = WebConfigurationManager.AppSettings["URLServicioSGC2"].ToString();
            var Client = new RestClient(urlServicio);
            Request = new RestRequest("ActualizaDatosCliente", Method.PUT) { RequestFormat = DataFormat.Json };
            Request.AddHeader("token", Token);
            Request.AddParameter("Application/Json", jsonPar, ParameterType.RequestBody);

            Response = EjecutarRequest(Request, Client);

            var objResponse = JsonConvert.DeserializeObject<LecturaResponse>(Response.Content);
            #endregion
            #region Check isOK
            if (objResponse.IsOK != 1)
            {
                throw new System.Exception(objResponse.Descripcion);
            }
            #endregion
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.Mensaje = objResponse.Mensaje;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, typeof(Status)), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objStatus;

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

                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, typeof(Status)), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objStatus;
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

    [WebMethod(Description = "Metodo que ingresa una solicitud de certificado de deuda en el SAR")]
    public SolicitudCertificadoDeudaResult SolicitudCertificadoDeuda(string Usuario,
                                                                       string Password,
                                                                       int UsuaCodigo,
                                                                       int EmpresaID,
                                                                       int ClienteID,
                                                                       string NombreSolicitante,
                                                                       string Telefono,
                                                                       string Descripcion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        SolicitudCertificadoDeudaResult objSolicitudCertificadoDeudaResult = new SolicitudCertificadoDeudaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LecturaInformadaPorCliente", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SAR.solicitud_certificado_deuda";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_nombre_solicitante = cmd.Parameters.Add("p_nombre_solicitante", OracleType.VarChar, 255);
            p_nombre_solicitante.Direction = ParameterDirection.Input;
            p_nombre_solicitante.Value = NombreSolicitante;
            OracleParameter p_telefono = cmd.Parameters.Add("p_telefono", OracleType.VarChar, 255);
            p_telefono.Direction = ParameterDirection.Input;
            p_telefono.Value = Telefono;
            OracleParameter p_descripcion = cmd.Parameters.Add("p_descripcion", OracleType.VarChar, 255);
            p_descripcion.Direction = ParameterDirection.Input;
            p_descripcion.Value = Descripcion;

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 255);
            p_respuesta.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercialResult
            objSolicitudCertificadoDeudaResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objSolicitudCertificadoDeudaResult, 39), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objSolicitudCertificadoDeudaResult;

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
                #region Set objFichaComercialResult
                objSolicitudCertificadoDeudaResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objSolicitudCertificadoDeudaResult, 39), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objSolicitudCertificadoDeudaResult;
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

    [WebMethod(Description = "Metodo que lee los servicios asociados a los cuarteles GIS")]
    public ListaServicioPorCuartelResult ListaServicioPorCuartel(string Usuario,
                                                                string Password,
                                                                string Comuna,
                                                                string Cuartel,
                                                                int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ListaServicioPorCuartel objServicioPorCuartel;
        CantNoServicios objCantNoServicios = new CantNoServicios();
        FichaComercialResult objFichaComercialResult = new FichaComercialResult();
        ArrayList arrServicioPorCuartel = new ArrayList();
        ListaServicioPorCuartelResult objServicioPorCuartelResult = new ListaServicioPorCuartelResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ServiciosPorCuartel", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_GIS.ServiciosPorCuartel";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_comuna = cmd.Parameters.Add("p_comuna", OracleType.VarChar, 255);
            p_comuna.Direction = ParameterDirection.Input;
            p_comuna.Value = Comuna;
            OracleParameter p_cuarteles = cmd.Parameters.Add("p_cuarteles", OracleType.VarChar, 255);
            p_cuarteles.Direction = ParameterDirection.Input;
            p_cuarteles.Value = Cuartel;

            OracleParameter p_no_servicios = cmd.Parameters.Add("p_no_servicios", OracleType.Number);
            p_no_servicios.Direction = ParameterDirection.Output;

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
                objServicioPorCuartel = new ListaServicioPorCuartel();
                objServicioPorCuartel.NumServicio = dr["id_servicio"].ToString();

                arrServicioPorCuartel.Add(objServicioPorCuartel);
            }
            #endregion
            #region Set objConsultaTiposRequerimientosResult

            objServicioPorCuartelResult.CantNoServicios = objCantNoServicios;
            objServicioPorCuartelResult.Status = objStatus;
            objServicioPorCuartelResult.CantNoServicios.NoServicios = p_no_servicios.Value.ToString();
            objServicioPorCuartelResult.ListaServicioPorCuartel = (ListaServicioPorCuartel[])arrServicioPorCuartel.ToArray(typeof(ListaServicioPorCuartel));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioPorCuartelResult, 40), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objServicioPorCuartelResult;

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
                #region Set objConsultaTiposRequerimientosResult
                objServicioPorCuartelResult.Status = objStatus;
                objServicioPorCuartelResult.ListaServicioPorCuartel = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioPorCuartelResult, 40), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objServicioPorCuartelResult;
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

    [WebMethod(Description = "Metodo que lee las direcciones de correo de los servicios asociados a los cuarteles GIS")]
    public ListaServicioPorCuartelNResult ListaServicioPorCuartelN(string Usuario,
                                                                   string Password,
                                                                   string Comuna,
                                                                   string Cuartel,
                                                                   int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ListaServicioPorCuartelN objServicioPorCuartelN;
        CantNoServiciosN objCantNoServiciosN = new CantNoServiciosN();
        FichaComercialResult objFichaComercialResult = new FichaComercialResult();
        ArrayList arrServicioPorCuartelN = new ArrayList();
        ListaServicioPorCuartelNResult objServicioPorCuartelNResult = new ListaServicioPorCuartelNResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ServiciosPorCuartel", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_GIS_N.ServiciosPorCuartel";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_comuna = cmd.Parameters.Add("p_comuna", OracleType.VarChar, 255);
            p_comuna.Direction = ParameterDirection.Input;
            p_comuna.Value = Comuna;
            OracleParameter p_cuarteles = cmd.Parameters.Add("p_cuarteles", OracleType.VarChar, 255);
            p_cuarteles.Direction = ParameterDirection.Input;
            p_cuarteles.Value = Cuartel;

            OracleParameter p_no_servicios = cmd.Parameters.Add("p_no_servicios", OracleType.Number);
            p_no_servicios.Direction = ParameterDirection.Output;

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
                objServicioPorCuartelN = new ListaServicioPorCuartelN();
                objServicioPorCuartelN.Correo = dr["usua_correo"].ToString();
                objServicioPorCuartelN.NumServicio = dr["id_servicio"].ToString();
                objServicioPorCuartelN.Cuartel = dr["cuartel"].ToString();

                arrServicioPorCuartelN.Add(objServicioPorCuartelN);
            }
            #endregion
            #region Set objConsultaTiposRequerimientosResult

            objServicioPorCuartelNResult.CantNoServiciosN = objCantNoServiciosN;
            objServicioPorCuartelNResult.Status = objStatus;
            objServicioPorCuartelNResult.CantNoServiciosN.NoServicios = p_no_servicios.Value.ToString();
            objServicioPorCuartelNResult.ListaServicioPorCuartelN = (ListaServicioPorCuartelN[])arrServicioPorCuartelN.ToArray(typeof(ListaServicioPorCuartelN));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioPorCuartelNResult, 43), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objServicioPorCuartelNResult;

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
                #region Set objConsultaTiposRequerimientosResult
                objServicioPorCuartelNResult.Status = objStatus;
                objServicioPorCuartelNResult.ListaServicioPorCuartelN = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioPorCuartelNResult, 43), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objServicioPorCuartelNResult;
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


    [WebMethod(Description = "Metodo que cambia a estado inactivo un cliente registrado")]
    public EliminarClienteResult EliminarCliente(string Usuario,
                                                 string Password,
                                                 int UsuaCodigo,
                                                 int EmpresaID,
                                                 int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EliminarClienteResult objEliminarClienteResult = new EliminarClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EliminarCliente", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.EliminarCliente";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;

            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objEliminarClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarClienteResult, 41), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objEliminarClienteResult;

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
                #region Set objResult
                objEliminarClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEliminarClienteResult, 41), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEliminarClienteResult;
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

    [WebMethod(Description = "Metodo que anula no generar documento impreso")]
    public AnulaNoGenerarImpresoResult AnulaNoGenerarImpreso(string Usuario,
                                                             string Password,
                                                             int EmpresaID,
                                                             int ClienteID,
                                                             int UsuaCodigo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        AnulaNoGenerarImpresoResult objAnulaNoGenerarImpresoResult = new AnulaNoGenerarImpresoResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        AnulaNoGenerarImpreso objAnulaNoGenerarImpreso;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "AnularNoGenerarImpreso", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.AnularNoGenerarImpreso";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 255);
            p_respuesta.Direction = ParameterDirection.Output;
            OracleParameter p_id = cmd.Parameters.Add("p_id", OracleType.Number);
            p_id.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objAnulaNoGenerarImpreso = new AnulaNoGenerarImpreso();

            objAnulaNoGenerarImpreso.MandatoID = p_id.Value.ToString();
            objAnulaNoGenerarImpreso.Respuesta = p_respuesta.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objAnulaNoGenerarImpresoResult.Status = objStatus;
            objAnulaNoGenerarImpresoResult.AnulaNoGenerarImpreso = objAnulaNoGenerarImpreso;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objAnulaNoGenerarImpresoResult, 42), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objAnulaNoGenerarImpresoResult;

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
                #region Set objResult
                objAnulaNoGenerarImpresoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objAnulaNoGenerarImpresoResult, 42), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
                return objAnulaNoGenerarImpresoResult;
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

    [WebMethod(Description = "Metodo que permite confirmar mail a cliente registrado")]
    public ConfirmaEmailResult ConfirmaEmail(string Usuario,
                                             string Password,
                                                int UsuaCodigo,
                                             string CodigoConfirmacion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConfirmaEmailResult objConfirmaEmailResult = new ConfirmaEmailResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        string v_confirm;

        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        int largo;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConfirmaEmail", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.ConfirmaEmail";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;

            OracleParameter p_codigo_confirmacion = cmd.Parameters.Add("p_codigo_confirmacion", OracleType.VarChar, 255);
            p_codigo_confirmacion.Direction = ParameterDirection.Input;
            p_codigo_confirmacion.Value = CodigoConfirmacion;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;



            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
                Server.Transfer("error.aspx");


            }
            else
            {

                largo = CodigoConfirmacion.Length;
                v_confirm = CodigoConfirmacion.Substring(largo - 1);

                if (v_confirm == "I")
                {
                    Server.Transfer("correcto.aspx?action=1");
                }
                else
                {

                    Server.Transfer("correcto.aspx?action=2");
                }
            }

            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objConfirmaEmailResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaEmailResult, 45), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConfirmaEmailResult;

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
                #region Set objResult
                objConfirmaEmailResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaEmailResult, 45), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConfirmaEmailResult;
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

    [WebMethod(Description = "Metodo que recupera los cortes publicados por localidad y empresa")]
    public ConsultaCortesPublicadosResult ConsultaCortesPublicados(string Usuario,
                                                                   string Password,
                                                                   int EmpresaID,
                                                                   int LocalidadID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrCortes = new ArrayList();
        CorteID objCorteID;
        ConsultaCortesPublicadosResult objConsultaCortesPublicadosResult = new ConsultaCortesPublicadosResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaCortesPublicados", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "SITIOWEB.CORTE_FAS.SP_CORTE_PUBLICADO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_localidad_id = cmd.Parameters.Add("p_localidad_id", OracleType.Number);
            p_localidad_id.Direction = ParameterDirection.Input;
            p_localidad_id.Value = LocalidadID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objCorteID = new CorteID();
                objCorteID.cor_id = Convert.ToInt32(dr["cor_id"].ToString());
                objCorteID.imagen = dr["imagen"].ToString();
                objCorteID.cod_localidad = dr["cod_localidad"].ToString();
                objCorteID.localidad = dr["localidad"].ToString();
                objCorteID.sector_afectado = dr["sector_afectado"].ToString();
                objCorteID.inicio = dr["inicio"].ToString();
                objCorteID.termino = dr["termino"].ToString();
                objCorteID.motivo = dr["motivo"].ToString();
                objCorteID.estado = dr["estado"].ToString();
                objCorteID.info_adicional = Convert.ToInt32(dr["info_adicional"].ToString());
                objCorteID.cor_gis_idpm = Convert.ToInt32(dr["cor_gis_idpm"].ToString());
                objCorteID.cor_tipo = dr["cor_tipo"].ToString();
                objCorteID.ruta_gis = dr["ruta_gis"].ToString();
                objCorteID.puntoreparto = dr["puntoreparto"].ToString();
                objCorteID.des_evento = dr["des_evento"].ToString();
                arrCortes.Add(objCorteID);
            }
            #endregion
            #region Set objConsultaCortesPublicadosResult
            objConsultaCortesPublicadosResult.Status = objStatus;
            objConsultaCortesPublicadosResult.Servicios = (CorteID[])arrCortes.ToArray(typeof(CorteID));
            #endregion
            #region Actualizar Log
            //Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            //Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaCortesPublicadosResult, 46), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaCortesPublicadosResult;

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
                #region Set objConsultaCortesPublicadosResult
                objConsultaCortesPublicadosResult.Status = objStatus;
                objConsultaCortesPublicadosResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaCortesPublicadosResult, 46), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaCortesPublicadosResult;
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

    [WebMethod(Description = "Metodo que recupera la información adicional de los cortes programados")]
    public ConsultaInfoAdicionalCortesResult ConsultaInfoAdicionalCortes(string Usuario,
                                                                         string Password,
                                                                         int CorteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrInfoAdicional = new ArrayList();
        InfoAdicionalID objInfoAdicionalID;
        ConsultaInfoAdicionalCortesResult objConsultaInfoAdicionalCortesResult = new ConsultaInfoAdicionalCortesResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaInfoAdicionalCortes", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "CORTE_FAS.SP_CORTE_PUB_INFO_ADICIONAL";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cor_id = cmd.Parameters.Add("p_cor_id", OracleType.Number);
            p_cor_id.Direction = ParameterDirection.Input;
            p_cor_id.Value = CorteID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objInfoAdicionalID = new InfoAdicionalID();
                objInfoAdicionalID.puntos_reparto = dr["puntos_reparto"].ToString();
                objInfoAdicionalID.avance = dr["avance"].ToString();
                objInfoAdicionalID.Info_adicional = dr["info_adicional"].ToString();				
                objInfoAdicionalID.fecha_info_adicional = dr["fecha_info_adicional"].ToString();
                arrInfoAdicional.Add(objInfoAdicionalID);
            }
            #endregion
            #region Set objConsultaInfoAdicionalCortesResult
            objConsultaInfoAdicionalCortesResult.Status = objStatus;
            objConsultaInfoAdicionalCortesResult.Servicios = (InfoAdicionalID[])arrInfoAdicional.ToArray(typeof(InfoAdicionalID));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaInfoAdicionalCortesResult, 47), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaInfoAdicionalCortesResult;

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
                #region Set objConsultaInfoAdicionalCortesResult
                objConsultaInfoAdicionalCortesResult.Status = objStatus;
                objConsultaInfoAdicionalCortesResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaInfoAdicionalCortesResult, 47), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaInfoAdicionalCortesResult;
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

    [WebMethod(Description = "Metodo que verifica si un servicio fue validado con número de medidor y/o con númeor de boleta")]
    public ServicioValidadoSGCResult ServicioValidadoSGC(string Usuario,
                                                         string Password,
                                                         int EmpresaID,
                                                         string ClienteID,
                                                         int UsuaCodigo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ServicioValidadoSGCResult objServicioValidadoSGCResult = new ServicioValidadoSGCResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        ServicioValidadoSGC objServicioValidadoSGC;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ServicioValidadoSGC", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.ServicioValidadoSGC";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 255);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;

            OracleParameter p_validado = cmd.Parameters.Add("p_validado", OracleType.VarChar, 255);
            p_validado.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objServicioValidadoSGC = new ServicioValidadoSGC();

            objServicioValidadoSGC.Validado = p_validado.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objServicioValidadoSGCResult.Status = objStatus;
            objServicioValidadoSGCResult.ServicioValidadoSGC = objServicioValidadoSGC;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioValidadoSGCResult, 48), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objServicioValidadoSGCResult;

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
                #region Set obj
                objServicioValidadoSGCResult.Status = objStatus;
                objServicioValidadoSGCResult.ServicioValidadoSGC = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objServicioValidadoSGCResult, 48), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objServicioValidadoSGCResult;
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

    [WebMethod(Description = "Metodo que permite confirmar suscripción o cancelación de mandato")]
    public ConfirmaMandatoResult ConfirmaMandato(string Usuario,
                                                 string Password,
                                                 int MandatoID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConfirmaMandatoResult objConfirmaMandatoResult = new ConfirmaMandatoResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConfirmaMandato", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.ConfirmaMandato";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_mandato = cmd.Parameters.Add("p_id_mandato", OracleType.Number);
            p_id_mandato.Direction = ParameterDirection.Input;
            p_id_mandato.Value = MandatoID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objConfirmaMandatoResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaMandatoResult, 49), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConfirmaMandatoResult;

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
                #region Set objResult
                objConfirmaMandatoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaMandatoResult, 49), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConfirmaMandatoResult;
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

    [WebMethod(Description = "Metodo que devuelve la dirección SGC de un servicio")]
    public DireccionSGCResult DireccionGC(string Usuario,
                                          string Password,
                                             int EmpresaID,
                                             int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        DireccionSGCResult objDireccionSGCResult = new DireccionSGCResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        DireccionSGC objDireccionSGC;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "DireccionSGC", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.DireccionSGC";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 255);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;

            OracleParameter p_comuna = cmd.Parameters.Add("p_comuna", OracleType.VarChar, 255);
            p_comuna.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objDireccionSGC = new DireccionSGC();
            objDireccionSGC.Direccion = p_direccion.Value.ToString();
            objDireccionSGC.Comuna = p_comuna.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objDireccionSGCResult.Status = objStatus;
            objDireccionSGCResult.DireccionSGC = objDireccionSGC;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objDireccionSGCResult, 50), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objDireccionSGCResult;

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
                #region Set obj
                objDireccionSGCResult.Status = objStatus;
                objDireccionSGCResult.DireccionSGC = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objDireccionSGCResult, 50), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objDireccionSGCResult;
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

    [WebMethod(Description = "Metodo que devuelve el horario de reposición de un servicio")]
    public ObtieneHorarioReposicionResult ObtieneFechaReposicion(string Usuario,
                                                                 string Password,
                                                                 int EmpresaID,
                                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ObtieneHorarioReposicionResult objObtieneHorarioReposicionResult = new ObtieneHorarioReposicionResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        ObtieneHorarioReposicion objObtieneHorarioReposicion;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ObtieneFechaReposicion", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.ObtieneFechaReposicion";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;

            OracleParameter p_mensaje_corte = cmd.Parameters.Add("p_mensaje_corte", OracleType.VarChar, 255);
            p_mensaje_corte.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objObtieneHorarioReposicion = new ObtieneHorarioReposicion();
            objObtieneHorarioReposicion.MensajeCorte = p_mensaje_corte.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objObtieneHorarioReposicionResult.Status = objStatus;
            objObtieneHorarioReposicionResult.ObtieneHorarioReposicion = objObtieneHorarioReposicion;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objObtieneHorarioReposicionResult, 66), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objObtieneHorarioReposicionResult;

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
                #region Set obj
                objObtieneHorarioReposicionResult.Status = objStatus;
                objObtieneHorarioReposicionResult.ObtieneHorarioReposicion = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objObtieneHorarioReposicionResult, 66), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objObtieneHorarioReposicionResult;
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



    [WebMethod(Description = "Método que recupera las localidades para FAS.")]
    public LeerLocalidadesResult LeerLocalidadesFAS(string Usuario,
                                                    string Password,
                                                    int EmpresaID
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerLocalidadesResult objLeerLocalidadesResult = new LeerLocalidadesResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrLocalidad = new ArrayList();
        Localidad objLocalidad;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerLocalidades", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "CORTE.LISTAR_LOCALIDAD_BY_EPS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            p_empresa.Value = EmpresaID;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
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
                objLocalidad = new Localidad();
                objLocalidad.LocalidadID = Convert.ToInt32(dr["id"].ToString());
                objLocalidad.Nombre = dr["descripcion"].ToString();
                arrLocalidad.Add(objLocalidad);
            }
            #endregion
            #region Set objLeerLocalidadesResult
            objLeerLocalidadesResult.Status = objStatus;
            objLeerLocalidadesResult.Localidades = (Localidad[])arrLocalidad.ToArray(typeof(Localidad));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerLocalidadesResult, 3), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerLocalidadesResult;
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
                #region Set objLeerLocalidadesResult
                objLeerLocalidadesResult.Status = objStatus;
                objLeerLocalidadesResult.Localidades = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerLocalidadesResult, 3), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerLocalidadesResult;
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

    [WebMethod(Description = "Método que recupera las comunas CRM.")]
    public LeerComunasCRMResult LeerComunasCRM(string Usuario,
                                                    string Password,
                                                    int EmpresaID
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerComunasCRMResult objLeerComunasCRMResult = new LeerComunasCRMResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        List<ComunaCRM> arrComuna = new List<ComunaCRM>();
        ComunaCRM objComuna;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerComunasCRM", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "UTILITY20.LISTAR_COMUNA_CRM";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            p_empresa.Value = EmpresaID;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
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
                objComuna = new ComunaCRM();
                objComuna.ID = Convert.ToInt32(dr["id"].ToString());
                objComuna.Nombre = dr["descripcion"].ToString();
                arrComuna.Add(objComuna);
            }
            #endregion
            #region Set objLeerLocalidadesResult
            objLeerComunasCRMResult.Status = objStatus;
            objLeerComunasCRMResult.Comunas = arrComuna.ToArray();
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerComunasCRMResult, typeof(LeerComunasCRMResult)), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerComunasCRMResult;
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
                #region Set objLeerLocalidadesResult
                objLeerComunasCRMResult.Status = objStatus;
                objLeerComunasCRMResult.Comunas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerComunasCRMResult, typeof(LeerComunasCRMResult)), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerComunasCRMResult;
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


    [WebMethod(Description = "Método que recupera las ciudades CRM.")]
    public LeerCiudadesCMRResult LeerCiudadesCRM(string Usuario,
                                                    string Password,
                                                    int EmpresaID
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerCiudadesCMRResult objLeerCiudadesCMRResult = new LeerCiudadesCMRResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        List<CiudadCRM> arrCiudad = new List<CiudadCRM>();
        CiudadCRM objCiudadCRM;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerCiudadesCRM", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "UTILITY20.LISTAR_CIUDAD_CRM";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            p_empresa.Value = EmpresaID;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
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
                objCiudadCRM = new CiudadCRM();
                objCiudadCRM.ID = Convert.ToInt32(dr["id"].ToString());
                objCiudadCRM.Nombre = dr["descripcion"].ToString();
                arrCiudad.Add(objCiudadCRM);
            }
            #endregion
            #region Set objLeerLocalidadesResult
            objLeerCiudadesCMRResult.Status = objStatus;
            objLeerCiudadesCMRResult.Ciudades = arrCiudad.ToArray();
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerCiudadesCMRResult, typeof(LeerCiudadesCMRResult)), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerCiudadesCMRResult;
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
                #region Set objLeerLocalidadesResult
                objLeerCiudadesCMRResult.Status = objStatus;
                objLeerCiudadesCMRResult.Ciudades = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerCiudadesCMRResult, typeof(LeerCiudadesCMRResult)), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerCiudadesCMRResult;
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


    [WebMethod(Description = "Método que permite Modificar los datos de un Servicio")]
    public ModificaServicioClienteResult ModificaServicioCliente(string Usuario,
                                                                 string Password,
                                                                    int ClienteID,
                                                                 string EmpresaID,
                                                                 string ServicioID,
                                                                 string RecibeBoletaCorreo,
                                                                 string RecibeInfoCorreo
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificaServicioClienteResult objModificaServicioClienteResult = new ModificaServicioClienteResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificaServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICARSERVICIOCLIENTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteID;

            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.VarChar, 255);
            p_usua_empresa_codigo.Direction = ParameterDirection.Input;
            p_usua_empresa_codigo.Value = EmpresaID;

            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 255);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;

            OracleParameter p_serv_recibe_bole_correo = cmd.Parameters.Add("p_serv_recibe_bole_correo", OracleType.VarChar, 255);
            p_serv_recibe_bole_correo.Direction = ParameterDirection.Input;
            p_serv_recibe_bole_correo.Value = RecibeBoletaCorreo;

            OracleParameter p_serv_recibe_info_correo = cmd.Parameters.Add("p_serv_recibe_info_correo", OracleType.VarChar, 255);
            p_serv_recibe_info_correo.Direction = ParameterDirection.Input;
            p_serv_recibe_info_correo.Value = RecibeInfoCorreo;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificaServicioClienteResult
            objModificaServicioClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaServicioClienteResult, 54), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificaServicioClienteResult;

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
                #region Set objModificaServicioClienteResult
                objModificaServicioClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaServicioClienteResult, 54), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificaServicioClienteResult;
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


    [WebMethod(Description = "Metodo que permite Modificar los datos de un Servicio")]
    public ObtieneHexadecimalinsertos ObtieneImagenInsertos(string Usuario,
                                                            string Password,
                                                            int EmpresaID,
                                                            int Parametro)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ObtieneHexadecimalinsertos objHexadecimalImg = new ObtieneHexadecimalinsertos();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        OracleDataReader dr = null;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrObtieneHexa = new ArrayList();
        ObtieneHexadecimal ObtieneHexa;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificaServicioCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.obtieneimginserto";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.VarChar, 255);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_parametro = cmd.Parameters.Add("p_id_parametro", OracleType.VarChar, 255);
            p_id_parametro.Direction = ParameterDirection.Input;
            p_id_parametro.Value = Parametro;
            OracleParameter p_nombre_archivo = cmd.Parameters.Add("p_nombre_archivo", OracleType.VarChar, 255);
            p_nombre_archivo.Direction = ParameterDirection.Output;
            OracleParameter p_extencion = cmd.Parameters.Add("p_extencion", OracleType.VarChar, 255);
            p_extencion.Direction = ParameterDirection.Output;
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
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
                ObtieneHexa = new ObtieneHexadecimal();
                ObtieneHexa.hexadecimal = dr["IMAGEN"].ToString();
                ObtieneHexa.nombre = p_nombre_archivo.Value.ToString();
                ObtieneHexa.extencion = p_extencion.Value.ToString();
                arrObtieneHexa.Add(ObtieneHexa);
            }
            #endregion
            #region Set objHexadecimalImg
            objHexadecimalImg.Status = objStatus;
            objHexadecimalImg.ObtieneHexadecimal = (ObtieneHexadecimal[])arrObtieneHexa.ToArray(typeof(ObtieneHexadecimal));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objHexadecimalImg, 67), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objHexadecimalImg;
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
                #region Set objHexadecimalImg
                objHexadecimalImg.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objHexadecimalImg, 67), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objHexadecimalImg;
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

    #endregion

    #region  METODOS SITIOS WEB 2.0

    #region METODOS EXISTENTES MODIFICADOS SITIOS WEB

    #region FICHA COMERCIAL 2.0
    [WebMethod(Description = "Metodo que recupera los datos de la ficha comercial de un cliente")]
    public FichaComercialdosResult FichaComercial20(string Usuario,
                                                 string Password,
                                                 int EmpresaID,
                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        FichaComercialdosResult objFichaComercialResult = new FichaComercialdosResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        FichaComercial20 objFichaComercial;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "FichaComercial", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.FichaComercial20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_numero_documento = cmd.Parameters.Add("p_numero_documento", OracleType.Number);
            p_numero_documento.Direction = ParameterDirection.Output;

            OracleParameter p_saldo_anterior = cmd.Parameters.Add("p_saldo_anterior", OracleType.VarChar, 255);
            p_saldo_anterior.Direction = ParameterDirection.Output;
            OracleParameter p_saldo_actual = cmd.Parameters.Add("p_saldo_actual", OracleType.VarChar, 255);
            p_saldo_actual.Direction = ParameterDirection.Output;

            OracleParameter p_deuda_total = cmd.Parameters.Add("p_deuda_total", OracleType.VarChar, 255);
            p_deuda_total.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_lec_actual = cmd.Parameters.Add("p_fecha_lectura_actual", OracleType.DateTime);
            p_fecha_lec_actual.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_facturacion = cmd.Parameters.Add("p_fecha_facturacion", OracleType.DateTime);
            p_fecha_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_prox_lectura = cmd.Parameters.Add("p_fecha_prox_lectura", OracleType.DateTime);
            p_fecha_prox_lectura.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_prox_fact = cmd.Parameters.Add("p_fecha_prox_fact", OracleType.DateTime);
            p_fecha_prox_fact.Direction = ParameterDirection.Output;

            OracleParameter p_consumo_del_periodo = cmd.Parameters.Add("p_consumo_del_periodo", OracleType.Number);
            p_consumo_del_periodo.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_actual = cmd.Parameters.Add("p_lectura_actual", OracleType.Number);
            p_lectura_actual.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_anterior = cmd.Parameters.Add("p_lectura_anterior", OracleType.Number);
            p_lectura_anterior.Direction = ParameterDirection.Output;

            OracleParameter p_estado_corte = cmd.Parameters.Add("p_estado_corte", OracleType.VarChar, 255);
            p_estado_corte.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_notificacion = cmd.Parameters.Add("p_fecha_notificacion", OracleType.DateTime);
            p_fecha_notificacion.Direction = ParameterDirection.Output;
            OracleParameter p_corte_a_partir_de = cmd.Parameters.Add("p_corte_a_partir_de", OracleType.VarChar, 255);
            p_corte_a_partir_de.Direction = ParameterDirection.Output;
            OracleParameter p_localidad = cmd.Parameters.Add("p_localidad", OracleType.VarChar, 255);
            p_localidad.Direction = ParameterDirection.Output;
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 255);
            p_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_convenio = cmd.Parameters.Add("p_tiene_convenio", OracleType.Number);
            p_tiene_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_subsidio = cmd.Parameters.Add("p_tiene_subsidio", OracleType.Number);
            p_tiene_subsidio.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_termino_subsidio = cmd.Parameters.Add("p_fecha_termino_subsidio", OracleType.DateTime);
            p_fecha_termino_subsidio.Direction = ParameterDirection.Output;

            OracleParameter p_monto_subsidio = cmd.Parameters.Add("p_monto_subsidio", OracleType.Number);
            p_monto_subsidio.Direction = ParameterDirection.Output;
            OracleParameter p_monto_convenio = cmd.Parameters.Add("p_monto_convenio", OracleType.Number);
            p_monto_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_req_abierto = cmd.Parameters.Add("p_tiene_req_abierto", OracleType.Number);
            p_tiene_req_abierto.Direction = ParameterDirection.Output;
            OracleParameter p_rut= cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objFichaComercial = new FichaComercial20();

            objFichaComercial.NumeroDocumento = p_numero_documento.Value.ToString();
            objFichaComercial.SaldoAnterior = p_saldo_anterior.Value.ToString();
            objFichaComercial.SaldoActual = p_saldo_actual.Value.ToString();
            objFichaComercial.DeudaTotal = p_deuda_total.Value.ToString();
            objFichaComercial.FechaFacturacion = p_fecha_facturacion.Value.ToString();
            objFichaComercial.FechaLecturaActual = p_fecha_lec_actual.Value.ToString();
            objFichaComercial.FechaVencimiento = p_fecha_vencimiento.Value.ToString();
            objFichaComercial.FechaProximaLectura = p_fecha_prox_lectura.Value.ToString();
            objFichaComercial.FechaProximaFacturacion = p_fecha_prox_fact.Value.ToString();
            objFichaComercial.ConsumoPeriodo = p_consumo_del_periodo.Value.ToString();
            objFichaComercial.LecturaActual = p_lectura_actual.Value.ToString();
            objFichaComercial.LecturaAnterior = p_lectura_anterior.Value.ToString();
            objFichaComercial.EstadoCorte = p_estado_corte.Value.ToString();
            objFichaComercial.FechaNotificacion = p_fecha_notificacion.Value.ToString();
            objFichaComercial.CorteaPartirDe = p_corte_a_partir_de.Value.ToString();
            objFichaComercial.Localidad = p_localidad.Value.ToString();
            objFichaComercial.Direccion = p_direccion.Value.ToString();
            objFichaComercial.Nombre = p_nombre.Value.ToString();
            objFichaComercial.TieneConvenio = p_tiene_convenio.Value.ToString();
            objFichaComercial.TieneSubsidio = p_tiene_subsidio.Value.ToString();
            objFichaComercial.FechaTerminoSubsidio = p_fecha_termino_subsidio.Value.ToString();
            objFichaComercial.MontoConvenio = p_monto_convenio.Value.ToString();
            objFichaComercial.MontoSubsidio = p_monto_subsidio.Value.ToString();
            objFichaComercial.TieneRequerimientoAbierto = p_tiene_req_abierto.Value.ToString();
            objFichaComercial.Rut = p_rut.Value.ToString();

            #endregion
            #region Set objFichaComercialResult
            objFichaComercialResult.Status = objStatus;
            objFichaComercialResult.FichaComercial = objFichaComercial;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 87), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objFichaComercialResult;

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
                #region Set objFichaComercialResult
                objFichaComercialResult.Status = objStatus;
                objFichaComercialResult.FichaComercial = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 87), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objFichaComercialResult;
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
    #endregion



    #region  Registro clientes 2.0

    [WebMethod(Description = "Metodo que permite registrar a un Cliente para Sitios web 2.0")]
    public RegistroClienteResult RegistroCliente20(string Usuario,
                                                    string Password,
                                                    int EmpresaID,
                                                    string ClienteID,
                                                    int ClienteRut,
                                                    string ClienteDV,
                                                    string ClienteClave,
                                                    string ClienteNombre,
                                                    string ClienteEmail,
                                                    string ClienteFono,
                                                    string ClienteCelular,
                                                    string ClienteDireccionCalle,
                                                    string ClienteDireccionNumero,
                                                    string ClienteDireccionDepto,
                                                    string ClienteDireccionComuna,
                                                    string ClienteDireccionCiudad,
                                                    int ClienteDireccionComunaId,
                                                    int ClienteDireccionCiudadId,
                                                    bool ClienteRecibeBoletaPorEmail,
                                                    bool ClienteRecibeInfoPorEmail,
                                                    int NumeroMedidor,
                                                    int NumeroUltBoleta,
                                                    string Sexo,
                                                    string ClienteDireccion,
                                                    string ApellidoPaterno,
                                                    string ApellidoMaterno,
                                                    int EsEmpresa,
                                                    string ClienteRazonSocial,
                                                    string ClienteGiro,
                                                    string ClienteConEmpNombre,
                                                    string ClienteConEmpApellidoPaterno,
                                                    string ClienteConEmpApellidoMaterno,
                                                    int ClienteConEmpRut,
                                                    string ClienteConEmpDV,
                                                    string ClienteConEmpEmail,
                                                    string ClienteConEmpFono,
                                                    string ClienteConEmpCelular,
                                                    int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCLIENTE20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 10);
            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            OracleParameter p_no_ult_boleta = cmd.Parameters.Add("p_no_ult_boleta", OracleType.Number);
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            OracleParameter p_usua_cliente_direccion = cmd.Parameters.Add("p_usua_cliente_direccion", OracleType.VarChar, 100);
            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            OracleParameter p_es_empresa = cmd.Parameters.Add("p_es_empresa", OracleType.Int32);
            OracleParameter p_usua_razon_social = cmd.Parameters.Add("p_usua_razon_social", OracleType.VarChar, 100);
            OracleParameter p_usua_giro = cmd.Parameters.Add("p_usua_giro", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad = cmd.Parameters.Add("p_usua_dire_ciudad", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad_id = cmd.Parameters.Add("p_usua_dire_ciudad_id", OracleType.Int32);
            OracleParameter p_usua_dire_comuna_id = cmd.Parameters.Add("p_usua_dire_comuna_id", OracleType.Int32);
            OracleParameter p_usua_rep_nombre = cmd.Parameters.Add("p_usua_rep_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_pat = cmd.Parameters.Add("p_usua_rep_apellido_pat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_mat = cmd.Parameters.Add("p_usua_rep_apellido_mat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_rut = cmd.Parameters.Add("p_usua_rep_rut", OracleType.Int32);
            OracleParameter p_usua_rep_dv = cmd.Parameters.Add("p_usua_rep_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_rep_correo = cmd.Parameters.Add("p_usua_rep_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_rep_fono = cmd.Parameters.Add("p_usua_rep_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_rep_celular = cmd.Parameters.Add("p_usua_rep_celular", OracleType.VarChar, 10);
            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);

            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            p_usua_dv.Value = ClienteDV;
            p_usua_nombre.Value = ClienteNombre;
            p_usua_clave.Value = ClienteClave;
            p_usua_correo.Value = EsEmpresa == 0 ? ClienteEmail : ClienteConEmpEmail;
            p_usua_fono.Value = ClienteFono;
            p_usua_celular.Value = ClienteCelular;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }


            p_usua_empresa_codigo.Value = EmpresaID;
            p_servicio_id.Value = ClienteID;
            p_no_medidor.Value = NumeroMedidor;
            p_no_ult_boleta.Value = NumeroUltBoleta;
            p_usua_sexo.Value = Sexo;
            p_usua_cliente_direccion.Value = ClienteDireccion;
            p_ap_paterno.Value = ApellidoPaterno;
            p_ap_materno.Value = ApellidoMaterno;
            p_es_empresa.Value = EsEmpresa;
            p_usua_razon_social.Value = ClienteRazonSocial;
            p_usua_giro.Value = ClienteGiro;
            p_usua_dire_ciudad.Value = ClienteDireccionCiudad;

            p_usua_dire_ciudad_id.Value = ClienteDireccionCiudadId;
            p_usua_dire_comuna_id.Value = ClienteDireccionComunaId;
            p_usua_rep_nombre.Value = ClienteConEmpNombre;
            p_usua_rep_apellido_pat.Value = ClienteConEmpApellidoPaterno;
            p_usua_rep_apellido_mat.Value = ClienteConEmpApellidoMaterno;
            p_usua_rep_rut.Value = ClienteConEmpRut;
            p_usua_rep_dv.Value = ClienteConEmpDV;
            p_usua_rep_correo.Value = ClienteConEmpEmail;
            p_usua_rep_fono.Value = ClienteConEmpFono;
            p_usua_rep_celular.Value = ClienteConEmpCelular;

            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion

            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion

            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion

            string CRMMensaje = "";
            bool CRMHayError = false;

            if (EsEmpresa == 0)
            {
                #region Llamada a Servicio Persona Natural
                #region Set Parameter

                var r = new RegistroClienteRootObject();
                r.Request = new List<RegistroClienteRequest>();
                var registroClienteRequest = new RegistroClienteRequest();
                registroClienteRequest.RUT = ClienteRut.ToString();
                registroClienteRequest.DV = ClienteDV;
                registroClienteRequest.NombresCliente = ClienteNombre;
                registroClienteRequest.ApellidoPaterno = ApellidoPaterno;
                registroClienteRequest.ApellidoMaterno = ApellidoMaterno;
                registroClienteRequest.TelefonoNumero1 = ClienteFono;
                registroClienteRequest.TelefonoNumero2 = ClienteCelular;
                registroClienteRequest.CorreoElectronico = ClienteEmail;
                registroClienteRequest.Calle = ClienteDireccion;
                registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();
                registroClienteRequest.Departamento = "";
                registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal;
                registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;
                registroClienteRequest.Comuna = ClienteDireccionComunaId.ToString();
                registroClienteRequest.Ciudad = ClienteDireccionCiudadId.ToString();
                registroClienteRequest.RegistroWeb = "SI";
                registroClienteRequest.CodigoCanalIngresoCliente = "7";

                r.Request.Add(registroClienteRequest);

                jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
                var servicio = urlServicio + "/SGC_CREACION_CONTACT";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                jsonResponse = reader.ReadToEnd();

                var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteResponse[]>(jsonResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    CRMHayError = true;
                }
                #endregion
                CRMMensaje = registro[0].Mensaje;
                #endregion
            }
            else
            {
                #region Llamada a Servicio Empresa
                #region Set Parameter

                var r = new RegistroClienteEmpresaRootObject();
                r.Request = new List<RegistroClienteEmpresaRequest>();
                var registroClienteRequest = new RegistroClienteEmpresaRequest();
                registroClienteRequest.ApellidoMaternoRep = ApellidoMaterno;
                registroClienteRequest.ApellidoPaternoRep = ApellidoPaterno;
                registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();
                registroClienteRequest.Calle = ClienteDireccion;
                registroClienteRequest.Ciudad = ClienteDireccionCiudadId.ToString();
                registroClienteRequest.Comuna = ClienteDireccionComunaId.ToString();
                //registroClienteRequest.CorreoElectronico = ClienteEmail;
                registroClienteRequest.Departamento = ClienteDireccionDepto;
                registroClienteRequest.DvEmpresa = ClienteDV;
                registroClienteRequest.GiroEmpresa = ClienteGiro;
                registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal; ;

                registroClienteRequest.NombreRep = ClienteConEmpNombre;
                registroClienteRequest.ApellidoMaternoRep = ClienteConEmpApellidoMaterno;
                registroClienteRequest.ApellidoPaternoRep = ClienteConEmpApellidoPaterno;
                registroClienteRequest.CorreoElectronicoRep = ClienteConEmpEmail;
                registroClienteRequest.RutNormalizadoRep = ClienteConEmpRut.ToString("n0") + "-" + ClienteConEmpDV;
                registroClienteRequest.RUTRep = ClienteConEmpRut.ToString();
                registroClienteRequest.DVRep = ClienteConEmpDV;
                registroClienteRequest.Telefono1Rep = ClienteConEmpFono;
                registroClienteRequest.Telefono2Rep = ClienteConEmpCelular;

                registroClienteRequest.RazonSocial = ClienteNombre;
                registroClienteRequest.RutEmpresa = ClienteRut.ToString();
                registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;

                registroClienteRequest.Telefono1 = ClienteFono;
                registroClienteRequest.Telefono2 = ClienteCelular;

                registroClienteRequest.RegistradoWeb = "SI";

                r.Request.Add(registroClienteRequest);

                jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
                var servicio = urlServicio + "/SGC_CREACION_ACCOUNT";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                jsonResponse = reader.ReadToEnd();

                var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteEmpresaResponse[]>(jsonResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    CRMHayError = true;
                }

                #endregion
                CRMMensaje = registro[0].Mensaje;
                #endregion
            }

            #region Es Necesario Actualizar ?
            if (CRMMensaje.ToLower().Contains("existe cliente"))
            {
                string jsonRequestEdicion = "";
                CRMActualizarCliente(ClienteRut,
                    ClienteDV,
                    ClienteNombre,
                    ClienteEmail,
                    ClienteFono,
                    ClienteDireccion,
                    ClienteDireccionNumero,
                    ClienteDireccionDepto,
                    ClienteCelular,
                    ApellidoPaterno,
                    ApellidoMaterno,
                    EsEmpresa,
                    ClienteGiro,
                    ClienteConEmpNombre,
                    ClienteConEmpApellidoPaterno,
                    ClienteConEmpApellidoMaterno,
                    ClienteConEmpRut,
                    ClienteConEmpDV,
                    ClienteConEmpFono,
                    ClienteConEmpCelular,
                    ClienteConEmpEmail,
                    objStatus,
                    ref jsonRequestEdicion,
                    ref jsonResponse,
                    false);

            }
            #endregion
            else if (CRMHayError)
            {
                throw new System.Exception(CRMMensaje);
            }

            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;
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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistroClienteResult;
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

            if (!String.IsNullOrEmpty(jsonRequest))
            {
                Tool.ClienteCRMLog(ClienteRut, jsonRequest, jsonResponse, false);
            }
        }
    }

    #endregion

    #region Consulta datos registro clientes 2.0

    [WebMethod(Description = "Metodo que permite Consultar los datos de registro de un Cliente  para Sitios web 2.0")]
    public ConsultaDatosRegistroClientedos ConsultaDatosRegistroCliente20(string Usuario,
                                                                                 string Password,
                                                                                 int EmpresaID,
                                                                                 int ClienteCodigo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ConsultaDatosRegistroClientedos objConsultaDatosRegistroClienteN20Result = new ConsultaDatosRegistroClientedos();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        RegistroCliente20 objRegistroClienteNew;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDatosRegistroCliente20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.VALIDARRUT20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            cur.Direction = ParameterDirection.Output;
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteCodigo;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objRegistroClienteNew
            objRegistroClienteNew = new RegistroCliente20();

            #endregion

            if (dr.Read())
            {
                objRegistroClienteNew.ClienteRut = Convert.ToInt32(dr["usua_codigo"].ToString());
                objRegistroClienteNew.ClienteDV = dr["usua_dv"].ToString();
                objRegistroClienteNew.ClienteClave = dr["usua_clave"].ToString();
                objRegistroClienteNew.ClienteNombre = dr["usua_nombre"].ToString();
                objRegistroClienteNew.ClienteEmail = dr["usua_correo"].ToString();
                objRegistroClienteNew.ClienteFono = dr["usua_fono"].ToString();
                objRegistroClienteNew.ClienteDireccionCalle = dr["usua_dire_calle"].ToString();
                objRegistroClienteNew.ClienteDireccionNumero =dr["usua_dire_numero"].ToString();
                objRegistroClienteNew.ClienteDireccionDepto = dr["usua_dire_depto"].ToString();
                objRegistroClienteNew.ClienteDireccionComuna = dr["usua_dire_comuna"].ToString();
                objRegistroClienteNew.ClienteDireccionCiudad = dr["usua_dire_ciudad"].ToString();
                objRegistroClienteNew.ClienteCelular = dr["usua_celular"].ToString();
                objRegistroClienteNew.ClienteSexo = dr["usua_sexo"].ToString();
                objRegistroClienteNew.ClienteEstado = dr["usua_estado"].ToString();
                objRegistroClienteNew.ApellidoPaterno = dr["usua_apellido_pat"].ToString();
                objRegistroClienteNew.ApellidoMaterno = dr["usua_apellido_mat"].ToString();
                objRegistroClienteNew.ClienteEsEmpresa = (Convert.ToInt32(dr["usua_es_empresa"]) == 1);
                objRegistroClienteNew.ClienteGiro = dr["usua_giro"].ToString();
                if (dr["usua_reci_bole_correo"].ToString() == "S")
                {
                    objRegistroClienteNew.ClienteRecibeBoletaPorEmail = true;
                }
                else
                {
                    objRegistroClienteNew.ClienteRecibeBoletaPorEmail = false;
                }

                if (dr["usua_reci_info_correo"].ToString() == "S")
                {
                    objRegistroClienteNew.ClienteRecibeInfoPorEmail = true;
                }
                else
                {
                    objRegistroClienteNew.ClienteRecibeInfoPorEmail = false;
                }
                objRegistroClienteNew.ClienteRazonSocial = dr["usua_razon_social"].ToString();
                objRegistroClienteNew.ContactoNombre = dr["usua_rep_nombre"].ToString();
                objRegistroClienteNew.ContactoApellidoPaterno = dr["usua_rep_apellido_pat"].ToString();
                objRegistroClienteNew.ContactoApellidoMaterno = dr["usua_rep_apellido_mat"].ToString();
                objRegistroClienteNew.ContactoRut = dr["usua_rep_rut"].ToString();
                objRegistroClienteNew.ContactoDv = dr["usua_rep_dv"].ToString();
                objRegistroClienteNew.ContactoFono = dr["usua_rep_fono"].ToString();
                objRegistroClienteNew.ContactoCelular = dr["usua_rep_celular"].ToString();
                objRegistroClienteNew.ContactoCorreo = dr["usua_rep_correo"].ToString();

            }

            #region Set objConsultaDatosRegistroClienteN20Result
            objConsultaDatosRegistroClienteN20Result.Status = objStatus;
            objConsultaDatosRegistroClienteN20Result.RegistroCliente20 = objRegistroClienteNew;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteN20Result, 55), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConsultaDatosRegistroClienteN20Result;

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
                #region Set objConsultaDatosRegistroClienteN20Result
                objConsultaDatosRegistroClienteN20Result.Status = objStatus;
                objConsultaDatosRegistroClienteN20Result.RegistroCliente20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosRegistroClienteN20Result, 55), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaDatosRegistroClienteN20Result;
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
    #endregion


    #region Modifica Registro de Clientes

    [WebMethod(Description = "Método que permite modificar los datos del registro de un Cliente para sitios web 2.0")]
    public ModificarRegistroClienteResult ModificarRegistroCliente20(string Usuario,
                                                                      string Password,
                                                                      int EmpresaID,
                                                                      int ClienteRut,
                                                                      string ClienteDV,
                                                                      string ClienteClave,
                                                                      string ClienteNombre,
                                                                      string ClienteEmail,
                                                                      string ClienteFono,
                                                                      string ClienteDireccionCalle,
                                                                      string ClienteDireccionNumero,
                                                                      string ClienteDireccionDepto,
                                                                      string ClienteDireccionComuna,
                                                                      bool ClienteRecibeBoletaPorEmail,
                                                                      bool ClienteRecibeInfoPorEmail,
                                                                      string ClienteCelular,
                                                                      string ClienteSexo,
                                                                      string ApellidoPaterno,
                                                                      string ApellidoMaterno,
                                                                      int EsEmpresa,
                                                                      string ClienteGiro,
                                                                      string ContactoNombre,
                                                                      string ContactoApellidoPaterno,
                                                                      string ContactoApellidoMaterno,
                                                                      string ContactoFono,
                                                                      string ContactoCorreo,
                                                                      string ClienteCiudad,
                                                                      int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificarRegistroClienteResult objModificarRegistroClienteResult = new ModificarRegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICARCLIENTE20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.Number);
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            OracleParameter p_es_empresa = cmd.Parameters.Add("p_es_empresa", OracleType.Int32);
            OracleParameter p_usua_giro = cmd.Parameters.Add("p_usua_giro", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_nombre = cmd.Parameters.Add("p_usua_rep_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_pat = cmd.Parameters.Add("p_usua_rep_apellido_pat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_mat = cmd.Parameters.Add("p_usua_rep_apellido_mat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_correo = cmd.Parameters.Add("p_usua_rep_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_rep_fono = cmd.Parameters.Add("p_usua_rep_fono", OracleType.VarChar, 20);



            p_usua_codigo.Value = ClienteRut;
            p_usua_dv.Value = ClienteDV;
            p_usua_nombre.Value = ClienteNombre;
            p_usua_clave.Value = ClienteClave;
            p_usua_correo.Value = ClienteEmail;
            p_usua_fono.Value = ClienteFono;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }
            p_usua_empresa_codigo.Value = EmpresaID;
            p_usua_celular.Value = ClienteCelular;
            p_usua_sexo.Value = ClienteSexo;
            //p_usua_cliente_direccion.Value = ClienteDireccion;
            p_ap_paterno.Value = ApellidoPaterno;
            p_ap_materno.Value = ApellidoMaterno;
            p_es_empresa.Value = EsEmpresa;
            p_usua_giro.Value = ClienteGiro;

            p_usua_rep_nombre.Value = ContactoNombre;
            p_usua_rep_apellido_pat.Value = ContactoApellidoPaterno;
            p_usua_rep_apellido_mat.Value = ContactoApellidoMaterno;
            p_usua_rep_correo.Value = ContactoCorreo;
            p_usua_rep_fono.Value = ContactoFono;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Value = Canal;
            OracleParameter p_usua_dire_ciudad = cmd.Parameters.Add("p_usua_dire_ciudad", OracleType.VarChar, 255);
            p_usua_dire_ciudad.Value = ClienteCiudad;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion

            if (objStatus.isOK == true && String.IsNullOrEmpty(objStatus.Mensaje))
            {
                CRMActualizarCliente(ClienteRut,
                    ClienteDV,
                    ClienteNombre,
                    ClienteEmail,
                    ClienteFono,
                    ClienteDireccionCalle,
                    ClienteDireccionNumero,
                    ClienteDireccionDepto,
                    ClienteCelular,
                    ApellidoPaterno,
                    ApellidoMaterno,
                    EsEmpresa,
                    ClienteGiro,
                    ContactoNombre,
                    ContactoApellidoPaterno,
                    ContactoApellidoMaterno,
                    0,
                    "",
                    ContactoFono,
                    "",
                    ContactoCorreo,
                    objStatus,
                    ref jsonRequest,
                    ref jsonResponse,
                    true);
            }
            #region Set objModificarRegistroClienteResult
            objModificarRegistroClienteResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificarRegistroClienteResult;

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
                #region Set objModificarRegistroClienteResult
                objModificarRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarRegistroClienteResult, 16), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificarRegistroClienteResult;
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

            if (!String.IsNullOrEmpty(jsonRequest))
            {
                Tool.ClienteCRMLog(ClienteRut, jsonRequest, jsonResponse, true);
            }
        }
    }

    private static void CRMActualizarCliente(int ClienteRut,
        string ClienteDV,
        string ClienteNombre,
        string ClienteEmail,
        string ClienteFono,
        string ClienteDireccionCalle,
        string ClienteDireccionNumero,
        string ClienteDireccionDepto,
        string ClienteCelular,
        string ApellidoPaterno,
        string ApellidoMaterno,
        int EsEmpresa,
        string ClienteGiro,
        string ContactoNombre,
        string ContactoApellidoPaterno,
        string ContactoApellidoMaterno,
        int ContactoRut,
        string ContactoDV,
        string ContactoFono,
        string ContactoCelular,
        string ContactoCorreo,
        Status objStatus,
        ref string jsonRequest,
        ref string jsonResponse,
        bool EsActualizacion)
    {
        if (EsEmpresa == 0)
        {
            #region Llamada a Servicio Persona Natural
            #region Set Parameter

            var r = new RegistroClienteRootObject();
            r.Request = new List<RegistroClienteRequest>();
            var registroClienteRequest = new RegistroClienteRequest();
            registroClienteRequest.RUT = ClienteRut.ToString();
            registroClienteRequest.DV = ClienteDV;
            registroClienteRequest.NombresCliente = ClienteNombre;
            registroClienteRequest.ApellidoPaterno = ApellidoPaterno;
            registroClienteRequest.ApellidoMaterno = ApellidoMaterno;
            registroClienteRequest.TelefonoNumero1 = ClienteFono;
            registroClienteRequest.TelefonoNumero2 = ClienteCelular;
            registroClienteRequest.CorreoElectronico = ClienteEmail;
            registroClienteRequest.Calle = ClienteDireccionCalle;
            registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();
            //registroClienteRequest.Departamento = "";
            registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal;
            registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;
            //registroClienteRequest.Comuna = ClienteDireccionComuna;
            //registroClienteRequest.Ciudad = ClienteDireccionCiudad;
            registroClienteRequest.RegistroWeb = "SI";
            registroClienteRequest.CodigoCanalIngresoCliente = "7";

            r.Request.Add(registroClienteRequest);

            jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
            var servicio = urlServicio + "/SGC_ACTUALIZACION_CONTACT";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            jsonResponse = reader.ReadToEnd();

            var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteResponse[]>(jsonResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion

            if (EsActualizacion)
            {
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    throw new System.Exception(registro[0].Mensaje);
                }
                #endregion
                objStatus.Mensaje = registro[0].Mensaje;
            }
            #endregion
        }
        else
        {
            #region Llamada a Servicio Empresa
            #region Set Parameter

            var r = new RegistroClienteEmpresaRootObject();
            r.Request = new List<RegistroClienteEmpresaRequest>();
            var registroClienteRequest = new RegistroClienteEmpresaRequest();
            registroClienteRequest.ApellidoMaternoRep = ApellidoMaterno;
            registroClienteRequest.ApellidoPaternoRep = ApellidoPaterno;
            registroClienteRequest.Calle = ClienteDireccionCalle;
            //registroClienteRequest.Ciudad = ClienteDireccionCiudad;
            //registroClienteRequest.Comuna = ClienteDireccionComuna;
            registroClienteRequest.CorreoElectronico = ClienteEmail;
            //registroClienteRequest.CorreoElectronicoRep = "";
            registroClienteRequest.Departamento = ClienteDireccionDepto;
            registroClienteRequest.DvEmpresa = ClienteDV;
            registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();

            registroClienteRequest.GiroEmpresa = ClienteGiro;
            registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal;
            registroClienteRequest.RazonSocial = ClienteNombre;
            registroClienteRequest.RutEmpresa = ClienteRut.ToString();
            registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;
            registroClienteRequest.NombreRep = ContactoNombre;
            registroClienteRequest.Telefono1Rep = ContactoFono;
            registroClienteRequest.CorreoElectronicoRep = ContactoCorreo;
            registroClienteRequest.ApellidoMaternoRep = ContactoApellidoMaterno;
            registroClienteRequest.ApellidoPaternoRep = ContactoApellidoPaterno;
            if (EsActualizacion == false)
            {
                registroClienteRequest.RutNormalizadoRep = ContactoRut.ToString("n0") + "-" + ContactoDV;
                registroClienteRequest.RUTRep = ContactoRut.ToString();
                registroClienteRequest.Telefono2 = ContactoCelular;
            }
            //registroClienteRequest.Telefono2Rep = "";

            registroClienteRequest.RegistradoWeb = "SI";

            r.Request.Add(registroClienteRequest);

            jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
            var servicio = urlServicio + "/SGC_ACTUALIZACION_ACCOUNT";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            jsonResponse = reader.ReadToEnd();

            var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteEmpresaResponse[]>(jsonResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            if (EsActualizacion)
            {
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    throw new System.Exception(registro[0].Mensaje);
                }
                #endregion
                objStatus.Mensaje = registro[0].Mensaje;
            }
            #endregion
        }
    }



    #endregion

    #region Confirma Email 2.0
    [WebMethod(Description = "Metodo que permite confirmar mail a cliente registrado")]
    public ConfirmaEmailResult ConfirmaEmail20(string Usuario,
                                               string Password,
                                                  int UsuaCodigo,
                                               string CodigoConfirmacion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConfirmaEmailResult objConfirmaEmailResult = new ConfirmaEmailResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        string v_confirm;

        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        int largo;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConfirmaEmail", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.ConfirmaEmail20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;

            OracleParameter p_codigo_confirmacion = cmd.Parameters.Add("p_codigo_confirmacion", OracleType.VarChar, 255);
            p_codigo_confirmacion.Direction = ParameterDirection.Input;
            p_codigo_confirmacion.Value = CodigoConfirmacion;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;



            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
                Server.Transfer("error.aspx");


            }
            else
            {

                largo = CodigoConfirmacion.Length;
                v_confirm = CodigoConfirmacion.Substring(largo - 1);

                if (v_confirm == "I")
                {
                    Server.Transfer("correcto.aspx?action=1");
                }
                else
                {

                    Server.Transfer("correcto.aspx?action=2");
                }
            }

            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objConfirmaEmailResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaEmailResult, 45), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objConfirmaEmailResult;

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
                #region Set objResult
                objConfirmaEmailResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConfirmaEmailResult, 45), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConfirmaEmailResult;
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



    #endregion

    #region  Cartola de Facturacion
    [WebMethod(Description = "Metodo que recupera datos de la facturación de un cliente")]
    public CartolaDeFacturacionResult CartolaDeFacturacion(string Usuario,
                                                           string Password,
                                                           int EmpresaID,
                                                           int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        CartolaDeFacturacionResult objCartolaDeFacturacionResult = new CartolaDeFacturacionResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrCartola = new ArrayList();
        Cartola objCartola;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CartolaDeFacturacion", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.CARTOLA_FACTURACION";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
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
                objCartola = new Cartola();
                objCartola.Fecha = dr["fecha"].ToString();
                objCartola.Abono = dr["abono"].ToString();
                objCartola.Cargo = dr["cargo"].ToString();
                objCartola.Movimiento = dr["movimiento"].ToString();
                objCartola.Saldo = dr["saldo"].ToString();
                arrCartola.Add(objCartola);
            }
            #endregion
            #region Set objCartolaDeFacturacionResult
            objCartolaDeFacturacionResult.Status = objStatus;
            objCartolaDeFacturacionResult.Cartolas = (Cartola[])arrCartola.ToArray(typeof(Cartola));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeFacturacionResult, 6), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objCartolaDeFacturacionResult;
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
                #region Set objCartolaDeFacturacionResult
                objCartolaDeFacturacionResult.Status = objStatus;
                objCartolaDeFacturacionResult.Cartolas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeFacturacionResult, 6), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objCartolaDeFacturacionResult;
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



    #endregion

    #region  Lee Empresas
    [WebMethod(Description = "Método que recupera las localidades (ciudades) de una empresa.")]
    public LeerEmpresasResult LeerEmpresas20(string Usuario,
                                           string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeerEmpresasResult objLeerEmpresasResult = new LeerEmpresasResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrEmpresa = new ArrayList();
        Empresa objEmpresa;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerEmpresas", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.LEER_EMPRESAS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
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
            while (dr.Read())
            {
                objEmpresa = new Empresa();
                objEmpresa.EmpresaID = Convert.ToInt32(dr["empr_codigo"].ToString());
                objEmpresa.Nombre = dr["empr_desc"].ToString();
                arrEmpresa.Add(objEmpresa);
            }
            #endregion
            #region Set objLeerEmpresasResult
            objLeerEmpresasResult.Status = objStatus;
            objLeerEmpresasResult.Empresas = (Empresa[])arrEmpresa.ToArray(typeof(Empresa));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerEmpresasResult, 8), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeerEmpresasResult;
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
                #region Set objLeerEmpresasResult
                objLeerEmpresasResult.Status = objStatus;
                objLeerEmpresasResult.Empresas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeerEmpresasResult, 8), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeerEmpresasResult;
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

    #endregion

    #region Estado Subsidios
    [WebMethod(Description = "Metodo que recupera las localidades (ciudades) de una empresa.")]
    public EstadoSubsidio EstadoSubsidio20(string Usuario,
                                           string Password,
                                           int EmpresaID,
                                           int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EstadoSubsidio objEstadoSubsidio = new EstadoSubsidio();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrEmpresa = new ArrayList();
        EstadoSubsidio20 objEstadoSubsidioarr;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeerEmpresas", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.ESTADOSUBSIDIOS20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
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
                objEstadoSubsidioarr = new EstadoSubsidio20();
                objEstadoSubsidioarr.Beneficiario = dr["beneficiario"].ToString();
                objEstadoSubsidioarr.FechadeInicio = dr["fecha_inicio"].ToString();
                objEstadoSubsidioarr.FechadeTermino = dr["fecha_fin"].ToString();
                objEstadoSubsidioarr.Beneficio = dr["nom_beneficio"].ToString();
                objEstadoSubsidioarr.Estado = dr["estado"].ToString();
                arrEmpresa.Add(objEstadoSubsidioarr);
            }
            #endregion
            #region Set objLeerEmpresasResult
            objEstadoSubsidio.Status = objStatus;
            objEstadoSubsidio.EstadoSubsidio20 = (EstadoSubsidio20[])arrEmpresa.ToArray(typeof(EstadoSubsidio20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoSubsidio, 89), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objEstadoSubsidio;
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
                #region Set objLeerEmpresasResult
                objEstadoSubsidio.Status = objStatus;
                objEstadoSubsidio.EstadoSubsidio20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoSubsidio, 89), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEstadoSubsidio;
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
    #endregion

    #region CONSUMOS
    [WebMethod(Description = "Metodo que recupera los cortes publicados por localidad y empresa")]
    public Consumos Consumos20(string Usuario,
                               string Password,
                               int EmpresaID,
                               int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrConsumos = new ArrayList();
        Consumos20 objConsumos;
        Consumos objConsumosResult = new Consumos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "Consumos", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.SP_CONSUMOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objConsumos = new Consumos20();
                objConsumos.ConsumoFacturadoCantidad = dr["consumo_fact_ap"].ToString();
                objConsumos.ConsumoFacturadoMonto = dr["monto_fact"].ToString();
                objConsumos.ConsumoPuntaCantidad = dr["CONSUMO_FACT_AP_PUNTA"].ToString();
                objConsumos.ConsumoPuntaMonto = dr["monto_fact_punta"].ToString();
                objConsumos.SobreConsumoCantidad = dr["sobreconsumo_ap"].ToString();
                objConsumos.SobreConsumoMonto = dr["monto_sobreconsumo"].ToString();
                objConsumos.LimiteSobreconsumo = dr["lim_sobreconsumo"].ToString();
                objConsumos.PoromedioSobreonsumo = dr["PROMEDIO_CONSUMO"].ToString();

                arrConsumos.Add(objConsumos);
            }
            #endregion
            #region Set objConsultaCortesPublicadosResult
            objConsumosResult.Status = objStatus;
            objConsumosResult.consumos20 = (Consumos20[])arrConsumos.ToArray(typeof(Consumos20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsumosResult, 90), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsumosResult;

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
                #region Set objConsultaCortesPublicadosResult
                objConsumosResult.Status = objStatus;
                objConsumosResult.consumos20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsumosResult, 90), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsumosResult;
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

    #endregion

    #region METODOS NUEVOS

    #region METODOS SITIOS WEB 2.0


    #region  DATOS FACTURACION

    [WebMethod(Description = "Metodo que permite Consultar los datos de  facturación un Cliente  para Sitios web 2.0")]
    public DatosFacturaciondos DatosFacturacion20(string Usuario,
                                          string Password,
                                          int EmpresaID,
                                          int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        DatosFacturaciondos objDatosFacturaciondosResult = new DatosFacturaciondos();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        DatosFacturacion20 objDatosFacturacion;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDatosRegistroCliente20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.DATOSFACTURACION20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            #region Parametros Entrada
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            #endregion
            #region Parametros Salida

            OracleParameter p_total_a_pagar = cmd.Parameters.Add("p_total_a_pagar", OracleType.VarChar, 500);
            p_total_a_pagar.Direction = ParameterDirection.Output;
            OracleParameter p_monto_vcto = cmd.Parameters.Add("p_fecha_vcto", OracleType.VarChar, 500);
            p_monto_vcto.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_emision = cmd.Parameters.Add("p_fecha_emision", OracleType.VarChar, 500);
            p_fecha_emision.Direction = ParameterDirection.Output;
            OracleParameter p_factor_cobro = cmd.Parameters.Add("p_factor_cobro_ap", OracleType.VarChar, 500);
            p_factor_cobro.Direction = ParameterDirection.Output;
            OracleParameter p_numero_medidor = cmd.Parameters.Add("p_numero_medidor", OracleType.VarChar, 500);
            p_numero_medidor.Direction = ParameterDirection.Output;
            OracleParameter p_diametro_medidor = cmd.Parameters.Add("p_diametro_medidor", OracleType.VarChar, 500);
            p_diametro_medidor.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set DatosFacturacion20
            objDatosFacturacion = new DatosFacturacion20();
            objDatosFacturacion.TotalAPagar = p_total_a_pagar.Value.ToString();
            objDatosFacturacion.MontoVcto = p_monto_vcto.Value.ToString();
            objDatosFacturacion.FechaEmision = p_fecha_emision.Value.ToString();
            objDatosFacturacion.FactorCobro = p_factor_cobro.Value.ToString();
            objDatosFacturacion.NumeroMedidor = p_numero_medidor.Value.ToString();
            objDatosFacturacion.DiametroMedidor = p_diametro_medidor.Value.ToString();

            #endregion
            #region Set objDatosFacturaciondosResult
            objDatosFacturaciondosResult.Status = objStatus;
            objDatosFacturaciondosResult.DatosFacturacion20 = objDatosFacturacion;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objDatosFacturaciondosResult, 56), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objDatosFacturaciondosResult;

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
                #region Set objDatosFacturaciondosResult
                objDatosFacturaciondosResult.Status = objStatus;
                objDatosFacturaciondosResult.DatosFacturacion20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objDatosFacturaciondosResult, 56), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objDatosFacturaciondosResult;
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
    #region LISTADO SERVICIOS ASOCIADOS

    [WebMethod(Description = "Metodo que permite Consultar los Servicios Asociados a a un dispositivo para Sitios web 2.0")]
    public ListarServicioCliente ListaServiciosAsociadosQR(string Usuario,
                                                string Password,
                                                int EmpresaID,
                                                string IdDispositivo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListarServicioCliente objListaServicioClienteQRResult = new ListarServicioCliente();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrservCliente = new ArrayList();
        ListaServicioClienteQR objListaServicioCliente;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListaServicioClienteQR", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.ListarServiciosClienteQR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_dispositivo = cmd.Parameters.Add("p_id_dispositivo", OracleType.VarChar, 255);
            p_id_dispositivo.Direction = ParameterDirection.Input;
            p_id_dispositivo.Value = IdDispositivo;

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
                throw new System.Exception("111 : " + p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Check tiene Registros
            if (!dr.HasRows)
            {
                throw (new Exception("El dispositivo no tiene asociado ningún número de servicio"));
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
                objListaServicioCliente = new ListaServicioClienteQR();
                objListaServicioCliente.IDServicio = dr["dnc_num_cliente"].ToString();
                arrservCliente.Add(objListaServicioCliente);
            }
            #endregion
            #region Set objLeeComunasResult
            objListaServicioClienteQRResult.Status = objStatus;
            objListaServicioClienteQRResult.ListarServicioClienteQR = (ListaServicioClienteQR[])arrservCliente.ToArray(typeof(ListaServicioClienteQR));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListaServicioClienteQRResult, 103), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListaServicioClienteQRResult;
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
                #region Set objLeeComunasResult
                objListaServicioClienteQRResult.Status = objStatus;
                objListaServicioClienteQRResult.ListarServicioClienteQR = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objListaServicioClienteQRResult, 103), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objListaServicioClienteQRResult;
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

    #endregion

    #region REGISTRA SERVICIO CLIENTE QR

    [WebMethod(Description = "Metodo que permita Registrar un dispositivo asociado a un ID de Servicio")]
    public RegistrarServiciosClienteQR RegistraServicioClienteQR(string Usuario,
                                                                 string Password,
                                                                 string IdDispositivo,
                                                                    int IdEmpresa,
                                                                 string IdServicio)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistrarServiciosClienteQR objRegistrarServiciosClienteQR = new RegistrarServiciosClienteQR();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistrarServiciosClienteQR", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.RegistrarServiciosClienteQR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            #region Parametros Entrada

            OracleParameter p_id_dispositivo = cmd.Parameters.Add("p_id_dispositivo", OracleType.VarChar, 255);
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.VarChar, 255);

            p_id_dispositivo.Direction = ParameterDirection.Input;
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_servicio.Direction = ParameterDirection.Input;

            p_id_dispositivo.Value = IdDispositivo;
            p_id_empresa.Value = IdEmpresa;
            p_id_servicio.Value = IdServicio;


            #region Parametros Salida


            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarEmailCliente
            objRegistrarServiciosClienteQR.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarServiciosClienteQR, 104), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistrarServiciosClienteQR;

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
                #region Set objModificarEmailCliente
                objRegistrarServiciosClienteQR.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarServiciosClienteQR, 104), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistrarServiciosClienteQR;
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

    #endregion
    #endregion


    #endregion

    #region LEER COMUNAS

    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public LeeComunas LeeComunas20(string Usuario,
                                            string Password,
                                            int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LeeComunas objLeeComunasResult = new LeeComunas();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        LeeComunas20 objLeeComunas;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.LEECOMUNAS20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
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
                objLeeComunas = new LeeComunas20();
                objLeeComunas.Descripcion = dr["nom_comuna"].ToString();
                arrComunas.Add(objLeeComunas);
            }
            #endregion
            #region Set objLeeComunasResult
            objLeeComunasResult.Status = objStatus;
            objLeeComunasResult.LeeComunas20 = (LeeComunas20[])arrComunas.ToArray(typeof(LeeComunas20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeeComunasResult, 57), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLeeComunasResult;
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
                #region Set objLeeComunasResult
                objLeeComunasResult.Status = objStatus;
                objLeeComunasResult.LeeComunas20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLeeComunasResult, 57), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLeeComunasResult;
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

    #endregion

    #region MODIFICA EMAIL CLIENTE

    [WebMethod(Description = "Metodo que permita modificar el correo electrónico de un cliente  para Sitios web 2.0")]
    public ModificarEmailClientedos ModificarEmailCliente20(string Usuario,
                                                  string Password,
                                                  int EmpresaID,
                                                  int ClienteRut,
                                                  string Correo,
                                                  int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificarEmailClientedos objModificarEmailCliente = new ModificarEmailClientedos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaDatosRegistroCliente20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICAREMAILCLIENTE20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            #region Parametros Entrada
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = ClienteRut;
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 255);
            p_usua_correo.Direction = ParameterDirection.Input;
            p_usua_correo.Value = Correo;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_id_empresa = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            #endregion
            #region Parametros Salida


            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarEmailCliente
            objModificarEmailCliente.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarEmailCliente, 58), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificarEmailCliente;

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
                #region Set objModificarEmailCliente
                objModificarEmailCliente.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificarEmailCliente, 58), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objModificarEmailCliente;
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

    #endregion

    #region MODIFICA ENVIO ONLINE

    [WebMethod(Description = "Metodo que permite anular suscripcion de envio de boleta online para sitios web 2.0")]
    public ModificaEnvioDocOnlinedos ModificaEnvioDocOnline(string Usuario,
                                                                     string Password,
                                                                     int EmpresaID,
                                                                     int ClienteID,
                                                                     string ServicioID,
                                                                     int EnvioBoletaOnline,
                                                                     int EnvioInfoAdicional,
                                                                     int Canal
                                                                     )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificaEnvioDocOnlinedos objodificaEnvioDocOnlineResult = new ModificaEnvioDocOnlinedos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "objodificaEnvioDocOnlineResult", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICAENVIODOCONLINE20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion

            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.VarChar, 20);
            OracleParameter p_serv_recibe_bole_correo = cmd.Parameters.Add("p_serv_recibe_bole_correo", OracleType.Number);
            OracleParameter p_serv_recibe_info_correo = cmd.Parameters.Add("p_serv_recibe_info_correo", OracleType.Number);
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);


            p_usua_codigo.Direction = ParameterDirection.Input;
            p_empresa.Direction = ParameterDirection.Input;
            p_canal.Direction = ParameterDirection.Input;

            p_serv_recibe_bole_correo.Direction = ParameterDirection.Input;
            p_serv_recibe_info_correo.Direction = ParameterDirection.Input;
            p_id_servicio.Direction = ParameterDirection.Input;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_id_servicio.Value = ServicioID;
            p_usua_codigo.Value = ClienteID;
            p_empresa.Value = EmpresaID;
            p_serv_recibe_bole_correo.Value = EnvioBoletaOnline;
            p_serv_recibe_info_correo.Value = EnvioInfoAdicional;

            p_canal.Value = Canal;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objodificaEnvioDocOnlineResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objodificaEnvioDocOnlineResult, 65), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objodificaEnvioDocOnlineResult;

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
                #region Set objDesuscribirBoletaOnlineResult
                objodificaEnvioDocOnlineResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objodificaEnvioDocOnlineResult, 65), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objodificaEnvioDocOnlineResult;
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

    #endregion

    #region  METODOS CONVENIO

    #region SOLICITUD CREAR CONVENIO
    [WebMethod(Description = "Método que permite solicitar la creación de un convenio - Sitios web 2.0")]
    public SolicitudCrearConvenio SolicitudCrearConvenio20(string Usuario,
                                            string Password,
                                            int EmpresaID,
                                            int ServicioID,
                                            int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        SolicitudCrearConvenio objResult = new SolicitudCrearConvenio();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudCrearConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.solicitud_crear_convenio";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;


            OracleParameter p_crear_convenio = cmd.Parameters.Add("p_crear_convenio", OracleType.Number);
            p_crear_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_id_tipo_convenio = cmd.Parameters.Add("p_id_tipo_convenio", OracleType.Number);
            p_id_tipo_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_pedir_pie = cmd.Parameters.Add("p_pedir_pie", OracleType.Number);
            p_pedir_pie.Direction = ParameterDirection.Output;
            OracleParameter p_total_deuda_conv = cmd.Parameters.Add("p_total_deuda_conv", OracleType.Number);
            p_total_deuda_conv.Direction = ParameterDirection.Output;
            OracleParameter p_pie_minimo = cmd.Parameters.Add("p_pie_minimo", OracleType.Number);
            p_pie_minimo.Direction = ParameterDirection.Output;
            OracleParameter p_pie_maximo = cmd.Parameters.Add("p_pie_maximo", OracleType.Number);
            p_pie_maximo.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_vencida = cmd.Parameters.Add("p_deuda_vencida", OracleType.Number);
            p_deuda_vencida.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_no_vencida = cmd.Parameters.Add("p_deuda_no_vencida", OracleType.Number);
            p_deuda_no_vencida.Direction = ParameterDirection.Output;
            OracleParameter p_antiguedad = cmd.Parameters.Add("p_antiguedad", OracleType.Number);
            p_antiguedad.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_convenida = cmd.Parameters.Add("p_deuda_convenida", OracleType.Number);
            p_deuda_convenida.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_cobranza = cmd.Parameters.Add("p_deuda_cobranza", OracleType.Number);
            p_deuda_cobranza.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;


            #endregion
            #region Ejecuta Query
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Set objResult
            objResult.Status = objStatus;
            SolicitudCrearConvenio20 objSolicitudCrearConvenio = new SolicitudCrearConvenio20();
            objSolicitudCrearConvenio.Antiguedad = Convert.ToInt32(p_antiguedad.Value.ToString());
            objSolicitudCrearConvenio.CrearConvenio = Convert.ToInt32(p_crear_convenio.Value.ToString());
            objSolicitudCrearConvenio.DeudaCobranza = Convert.ToInt64(p_deuda_cobranza.Value.ToString());
            objSolicitudCrearConvenio.DeudaConvenida = Convert.ToInt64(p_deuda_convenida.Value.ToString());
            objSolicitudCrearConvenio.DeudaNoVencida = Convert.ToInt64(p_deuda_no_vencida.Value.ToString());
            objSolicitudCrearConvenio.DeudaVencida = Convert.ToInt64(p_deuda_vencida.Value.ToString());
            objSolicitudCrearConvenio.IDTipoConvenio = Convert.ToInt32(p_id_tipo_convenio.Value.ToString());
            objSolicitudCrearConvenio.PedirPie = Convert.ToInt32(p_pedir_pie.Value.ToString());
            objSolicitudCrearConvenio.PieMaximo = Convert.ToInt64(p_pie_maximo.Value.ToString());
            objSolicitudCrearConvenio.PieMinimo = Convert.ToInt64(p_pie_minimo.Value.ToString());
            objSolicitudCrearConvenio.TotalDeudaConv = Convert.ToInt64(p_total_deuda_conv.Value.ToString());
            objResult.SolicitudCrearConvenio20 = objSolicitudCrearConvenio;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 91), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objResult;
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
                #region Set objResult
                objResult.Status = objStatus;
                objResult.SolicitudCrearConvenio20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 91), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objResult;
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
    #endregion



    #region SOLICITUD CREAR CONVENIO CYR
    [WebMethod(Description = "Método que permite solicitar la creación de un convenio - Sitios web 2.0")]
    public SolicitudCrearConvenio SolicitudCrearConvenio20CYR(string Usuario,
                                            string Password,
                                            int EmpresaID,
                                            int ServicioID,
                                            int Canal,
                                            string IdTipoConvenio
                                          )
    {
        #region Declaration
        OracleConnection myConnection = null;
        SolicitudCrearConvenio objResult = new SolicitudCrearConvenio();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudCrearConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.solicitud_crear_convenio_CYR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;


            OracleParameter p_id_tipo_convenio_in = cmd.Parameters.Add("p_id_tipo_convenio_in", OracleType.Number);
            p_id_tipo_convenio_in.Direction = ParameterDirection.Input;
            p_id_tipo_convenio_in.Value = IdTipoConvenio;






            OracleParameter p_crear_convenio = cmd.Parameters.Add("p_crear_convenio", OracleType.Number);
            p_crear_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_id_tipo_convenio = cmd.Parameters.Add("p_id_tipo_convenio", OracleType.Number);
            p_id_tipo_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_pedir_pie = cmd.Parameters.Add("p_pedir_pie", OracleType.Number);
            p_pedir_pie.Direction = ParameterDirection.Output;
            OracleParameter p_total_deuda_conv = cmd.Parameters.Add("p_total_deuda_conv", OracleType.Number);
            p_total_deuda_conv.Direction = ParameterDirection.Output;
            OracleParameter p_pie_minimo = cmd.Parameters.Add("p_pie_minimo", OracleType.Number);
            p_pie_minimo.Direction = ParameterDirection.Output;
            OracleParameter p_pie_maximo = cmd.Parameters.Add("p_pie_maximo", OracleType.Number);
            p_pie_maximo.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_vencida = cmd.Parameters.Add("p_deuda_vencida", OracleType.Number);
            p_deuda_vencida.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_no_vencida = cmd.Parameters.Add("p_deuda_no_vencida", OracleType.Number);
            p_deuda_no_vencida.Direction = ParameterDirection.Output;
            OracleParameter p_antiguedad = cmd.Parameters.Add("p_antiguedad", OracleType.Number);
            p_antiguedad.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_convenida = cmd.Parameters.Add("p_deuda_convenida", OracleType.Number);
            p_deuda_convenida.Direction = ParameterDirection.Output;
            OracleParameter p_deuda_cobranza = cmd.Parameters.Add("p_deuda_cobranza", OracleType.Number);
            p_deuda_cobranza.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;


            #endregion
            #region Ejecuta Query
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Set objResult
            objResult.Status = objStatus;
            SolicitudCrearConvenio20 objSolicitudCrearConvenio = new SolicitudCrearConvenio20();
            objSolicitudCrearConvenio.Antiguedad = Convert.ToInt32(p_antiguedad.Value.ToString());
            objSolicitudCrearConvenio.CrearConvenio = Convert.ToInt32(p_crear_convenio.Value.ToString());
            objSolicitudCrearConvenio.DeudaCobranza = Convert.ToInt64(p_deuda_cobranza.Value.ToString());
            objSolicitudCrearConvenio.DeudaConvenida = Convert.ToInt64(p_deuda_convenida.Value.ToString());
            objSolicitudCrearConvenio.DeudaNoVencida = Convert.ToInt64(p_deuda_no_vencida.Value.ToString());
            objSolicitudCrearConvenio.DeudaVencida = Convert.ToInt64(p_deuda_vencida.Value.ToString());
            objSolicitudCrearConvenio.IDTipoConvenio = Convert.ToInt32(p_id_tipo_convenio.Value.ToString());
            objSolicitudCrearConvenio.PedirPie = Convert.ToInt32(p_pedir_pie.Value.ToString());
            objSolicitudCrearConvenio.PieMaximo = Convert.ToInt64(p_pie_maximo.Value.ToString());
            objSolicitudCrearConvenio.PieMinimo = Convert.ToInt64(p_pie_minimo.Value.ToString());
            objSolicitudCrearConvenio.TotalDeudaConv = Convert.ToInt64(p_total_deuda_conv.Value.ToString());
            objResult.SolicitudCrearConvenio20 = objSolicitudCrearConvenio;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 91), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objResult;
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
                #region Set objResult
                objResult.Status = objStatus;
                objResult.SolicitudCrearConvenio20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 91), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objResult;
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
    #endregion

    #region SOLICITUD TIPO CONVENIO CYR
    [WebMethod(Description = "Método que permite solicitar el tipode convenio - Sitios web 2.0")]
    public ConsultaTiposConvenioResult SolicitudTipoConvenio20CYR(string Usuario,
                                            string Password,
                                            int EmpresaID,
                                            int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrTipo = new ArrayList();
        TipoID objTipoID;
        ConsultaTiposConvenioResult objConsultaTiposConvenioResult = new ConsultaTiposConvenioResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudTipoConvenio20CYR", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "SITIOWEB_2.METODOS_SGC20_CONVENIO.consulta_tipo_convenio";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objTipoID = new TipoID();
                objTipoID.id_tipo_convenio = Convert.ToInt32(dr["id_tipo_convenio"].ToString());
                objTipoID.nom_tipo_convenio = dr["nom_tipo_convenio"].ToString();

                arrTipo.Add(objTipoID);
            }
            #endregion
            #region Set objConsultaTipoConvenioResult
            objConsultaTiposConvenioResult.Status = objStatus;
            objConsultaTiposConvenioResult.Servicios = (TipoID[])arrTipo.ToArray(typeof(TipoID));
            #endregion
            #region Actualizar Log

            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaTiposConvenioResult;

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
                #region Set objConsultaTipoConvenioResult
                objConsultaTiposConvenioResult.Status = objStatus;
                objConsultaTiposConvenioResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaTiposConvenioResult, objConsultaTiposConvenioResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaTiposConvenioResult;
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
    #endregion

    #region SOLICITUD TIPO CONVENIO 
    [WebMethod(Description = "Método que permite solicitar el tipode convenio - Sitios web 2.0")]
    public ConsultaTiposConvenioTextoResult SolicitudTipoConvenioTexto20(string Usuario,
                                            string Password,
                                            int EmpresaID,
                                            int ServicioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrTipo = new ArrayList();
        TipoID_Texto objTipoID;
        ConsultaTiposConvenioTextoResult objConsultaTiposConvenioResult = new ConsultaTiposConvenioTextoResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "SolicitudTipoConvenioTexto20", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "SITIOWEB_2.METODOS_SGC20_CONVENIO.consulta_tipo_convenio_texto";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ServicioID;
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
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
                objTipoID = new TipoID_Texto();
                objTipoID.id_tipo_convenio = Convert.ToInt32(dr["id_tipo_convenio"].ToString());
                objTipoID.nom_tipo_convenio = dr["nom_tipo_convenio"].ToString();
                objTipoID.texto_convenio = dr["texto_convenio"].ToString();
                arrTipo.Add(objTipoID);
            }
            #endregion
            #region Set objConsultaTipoConvenioTextoResult
            objConsultaTiposConvenioResult.Status = objStatus;
            objConsultaTiposConvenioResult.Servicios = (TipoID_Texto[])arrTipo.ToArray(typeof(TipoID_Texto));
            #endregion
            #region Actualizar Log

            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaTiposConvenioResult;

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
                #region Set objConsultaTipoConvenioTextoResult
                objConsultaTiposConvenioResult.Status = objStatus;
                objConsultaTiposConvenioResult.Servicios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaTiposConvenioResult, objConsultaTiposConvenioResult.GetType()), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultaTiposConvenioResult;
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
    #endregion

    #region VALIDA PIE CONVENIO
    [WebMethod(Description = "Método que permite validar el monto del pie de un convenio - Sitios web 2.0")]
    public ValidaPieConvenio ValidaPieConvenio20(string Usuario,
                                            string Password,
                                            int EmpresaID,
                                            int ServicioID,
                                            long PieMinimoUS,
                                            long PieMinimoDF,
                                            long PieMaximoDF,
                                            int TipoConvenio,
                                            long DeudaTotal
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ValidaPieConvenio objResult = new ValidaPieConvenio();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ValidaPieConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.valida_pie_convenio";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_pie_minimo_us = cmd.Parameters.Add("p_pie_minimo_us", OracleType.Number);
            p_pie_minimo_us.Direction = ParameterDirection.Input;
            p_pie_minimo_us.Value = PieMinimoUS;
            OracleParameter p_pie_minimo_df = cmd.Parameters.Add("p_pie_minimo_df", OracleType.Number);
            p_pie_minimo_df.Direction = ParameterDirection.Input;
            p_pie_minimo_df.Value = PieMinimoDF;
            OracleParameter p_pie_maximo_df = cmd.Parameters.Add("p_pie_maximo_df", OracleType.Number);
            p_pie_maximo_df.Direction = ParameterDirection.Input;
            p_pie_maximo_df.Value = PieMaximoDF;
            OracleParameter p_tipo_convenio = cmd.Parameters.Add("p_tipo_convenio", OracleType.Number);
            p_tipo_convenio.Direction = ParameterDirection.Input;
            p_tipo_convenio.Value = TipoConvenio;
            OracleParameter p_deuda_total = cmd.Parameters.Add("p_deuda_total", OracleType.Number);
            p_deuda_total.Direction = ParameterDirection.Input;
            p_deuda_total.Value = DeudaTotal;


            OracleParameter p_opcion_monto_1 = cmd.Parameters.Add("p_opcion_monto_1", OracleType.Number);
            p_opcion_monto_1.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_1 = cmd.Parameters.Add("p_opcion_cuotas_1", OracleType.Number);
            p_opcion_cuotas_1.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_monto_2 = cmd.Parameters.Add("p_opcion_monto_2", OracleType.Number);
            p_opcion_monto_2.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_2 = cmd.Parameters.Add("p_opcion_cuotas_2", OracleType.Number);
            p_opcion_cuotas_2.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_monto_3 = cmd.Parameters.Add("p_opcion_monto_3", OracleType.Number);
            p_opcion_monto_3.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_3 = cmd.Parameters.Add("p_opcion_cuotas_3", OracleType.Number);
            p_opcion_cuotas_3.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_monto_4 = cmd.Parameters.Add("p_opcion_monto_4", OracleType.Number);
            p_opcion_monto_4.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_4 = cmd.Parameters.Add("p_opcion_cuotas_4", OracleType.Number);
            p_opcion_cuotas_4.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_monto_5 = cmd.Parameters.Add("p_opcion_monto_5", OracleType.Number);
            p_opcion_monto_5.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_5 = cmd.Parameters.Add("p_opcion_cuotas_5", OracleType.Number);
            p_opcion_cuotas_5.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_monto_6 = cmd.Parameters.Add("p_opcion_monto_6", OracleType.Number);
            p_opcion_monto_6.Direction = ParameterDirection.Output;
            OracleParameter p_opcion_cuotas_6 = cmd.Parameters.Add("p_opcion_cuotas_6", OracleType.Number);
            p_opcion_cuotas_6.Direction = ParameterDirection.Output;
            OracleParameter p_no_opciones = cmd.Parameters.Add("p_no_opciones", OracleType.Number);
            p_no_opciones.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Query
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Set objResult
            objResult.Status = objStatus;
            ValidaPieConvenio20 objValidaPieConvenio = new ValidaPieConvenio20();
            objValidaPieConvenio.NumeroOpciones = Convert.ToInt32(p_no_opciones.Value.ToString());
            objValidaPieConvenio.OpcionCuotas1 = Convert.ToInt32(p_opcion_cuotas_1.Value.ToString());
            objValidaPieConvenio.OpcionCuotas2 = Convert.ToInt32(p_opcion_cuotas_2.Value.ToString());
            objValidaPieConvenio.OpcionCuotas3 = Convert.ToInt32(p_opcion_cuotas_3.Value.ToString());
            objValidaPieConvenio.OpcionCuotas4 = Convert.ToInt32(p_opcion_cuotas_4.Value.ToString());
            objValidaPieConvenio.OpcionCuotas5 = Convert.ToInt32(p_opcion_cuotas_5.Value.ToString());
            objValidaPieConvenio.OpcionCuotas6 = Convert.ToInt32(p_opcion_cuotas_6.Value.ToString());
            objValidaPieConvenio.OpcionMonto1 = Convert.ToInt64(p_opcion_monto_1.Value.ToString());
            objValidaPieConvenio.OpcionMonto2 = Convert.ToInt64(p_opcion_monto_2.Value.ToString());
            objValidaPieConvenio.OpcionMonto3 = Convert.ToInt64(p_opcion_monto_3.Value.ToString());
            objValidaPieConvenio.OpcionMonto4 = Convert.ToInt64(p_opcion_monto_4.Value.ToString());
            objValidaPieConvenio.OpcionMonto5 = Convert.ToInt64(p_opcion_monto_5.Value.ToString());
            objValidaPieConvenio.OpcionMonto6 = Convert.ToInt64(p_opcion_monto_6.Value.ToString());

            objResult.ValidaPieConvenio20 = objValidaPieConvenio;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 92), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objResult;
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
                #region Set objResult
                objResult.Status = objStatus;
                objResult.ValidaPieConvenio20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 92), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objResult;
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
    #endregion

    #region CREAR CONVENIO
    [WebMethod(Description = "Método que permite crear un convenio - Sitios web 2.0")]
    public Convenio CrearConvenio20(string Usuario,
                                    string Password,
                                    int EmpresaID,
                                    int ServicioID,
                                    int IDTipoConvenio,
                                    long MontoPie,
                                    long MontoCuota,
                                    int NumeroCuotas,
                                    long TotalDeudaConvenida,
                                    long DeudaVencida,
                                    long DeudaNoVencida,
                                    int Antiguedad,
                                    long DeudaConvenida,
                                    string RutSerie,
                                    string RutFechaVencimiento,
                                    int Canal
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        Convenio objResult = new Convenio();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CrearConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.crea_convenio_web";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;
            OracleParameter p_id_tipo_convenio = cmd.Parameters.Add("p_id_tipo_convenio", OracleType.Number);
            p_id_tipo_convenio.Direction = ParameterDirection.Input;
            p_id_tipo_convenio.Value = IDTipoConvenio;
            OracleParameter p_monto_pie = cmd.Parameters.Add("p_monto_pie", OracleType.Number);
            p_monto_pie.Direction = ParameterDirection.Input;
            p_monto_pie.Value = MontoPie;
            OracleParameter p_monto_cuota = cmd.Parameters.Add("p_monto_cuota", OracleType.Number);
            p_monto_cuota.Direction = ParameterDirection.Input;
            p_monto_cuota.Value = MontoCuota;
            OracleParameter p_no_cuotas = cmd.Parameters.Add("p_no_cuotas", OracleType.Number);
            p_no_cuotas.Direction = ParameterDirection.Input;
            p_no_cuotas.Value = NumeroCuotas;
            OracleParameter p_total_deuda_conv = cmd.Parameters.Add("p_total_deuda_conv", OracleType.Number);
            p_total_deuda_conv.Direction = ParameterDirection.Input;
            p_total_deuda_conv.Value = TotalDeudaConvenida;
            OracleParameter p_deuda_vencida = cmd.Parameters.Add("p_deuda_vencida", OracleType.Number);
            p_deuda_vencida.Direction = ParameterDirection.Input;
            p_deuda_vencida.Value = DeudaVencida;
            OracleParameter p_deuda_no_vencida = cmd.Parameters.Add("p_deuda_no_vencida", OracleType.Number);
            p_deuda_no_vencida.Direction = ParameterDirection.Input;
            p_deuda_no_vencida.Value = DeudaNoVencida;
            OracleParameter p_antiguedad = cmd.Parameters.Add("p_antiguedad", OracleType.Number);
            p_antiguedad.Direction = ParameterDirection.Input;
            p_antiguedad.Value = Antiguedad;
            OracleParameter p_deuda_convenida = cmd.Parameters.Add("p_deuda_convenida", OracleType.Number);
            p_deuda_convenida.Direction = ParameterDirection.Input;
            p_deuda_convenida.Value = DeudaConvenida;
            OracleParameter p_numero_serie_ci = cmd.Parameters.Add("p_numero_serie_ci", OracleType.VarChar);
            p_numero_serie_ci.Direction = ParameterDirection.Input;
            p_numero_serie_ci.Value = RutSerie;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Input;
            p_fecha_vencimiento.Value = RutFechaVencimiento;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Number);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;


            OracleParameter p_id_convenio = cmd.Parameters.Add("p_id_convenio", OracleType.Number);
            p_id_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_recordset = cmd.Parameters.Add("p_recordset", OracleType.Cursor);
            p_recordset.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Query
            OracleDataReader dr = cmd.ExecuteReader();

            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            if (dr.Read())
            {
                objResult.CompCB = dr["cod_barra"].ToString();
                objResult.CompFechaValida = dr["fecha_valida"].ToString();
                objResult.CompNumero = dr["num_comprobante"].ToString();
                objResult.Monto = dr["monto_pie"].ToString();
                objResult.Nombre = dr["titulo"].ToString();
                objResult.Numero = dr["id_convenio"].ToString();
            }

            #region Set objStatus
            objResult.Status = new Status();
            objResult.Status.isOK = true;
            objResult.Status.TokenSoporte = Token;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 94), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objResult;
        }
        catch (Exception ex)
        {
            try
            {
                #region Set objStatus
                objResult.Status = new Status();
                objResult.Status.isOK = false;
                objResult.Status.Mensaje = ex.Message.ToString();
                objResult.Status.TokenSoporte = Token;
                #endregion

                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 94), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objResult;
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
    #endregion


    #region CREAR CONVENIO CYR
    [WebMethod(Description = "Método que permite crear un convenio - Sitios web 2.0")]
    public Convenio CrearConvenio20_CYR(string Usuario,
                                    string Password,
                                    int EmpresaID,
                                    int ServicioID,
                                    int IDTipoConvenio,
                                    long MontoPie,
                                    long MontoCuota,
                                    int NumeroCuotas,
                                    long TotalDeudaConvenida,
                                    long DeudaVencida,
                                    long DeudaNoVencida,
                                    int Antiguedad,
                                    long DeudaConvenida,
                                    string RutSerie,
                                    string RutFechaVencimiento,
                                    int Canal,
                                    string cliente_nom_ap,
                                    string rut,
                                    string telefono

        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        Convenio objResult = new Convenio();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CrearConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.crea_convenio_web_CYR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;
            OracleParameter p_id_tipo_convenio = cmd.Parameters.Add("p_id_tipo_convenio", OracleType.Number);
            p_id_tipo_convenio.Direction = ParameterDirection.Input;
            p_id_tipo_convenio.Value = IDTipoConvenio;
            OracleParameter p_monto_pie = cmd.Parameters.Add("p_monto_pie", OracleType.Number);
            p_monto_pie.Direction = ParameterDirection.Input;
            p_monto_pie.Value = MontoPie;
            OracleParameter p_monto_cuota = cmd.Parameters.Add("p_monto_cuota", OracleType.Number);
            p_monto_cuota.Direction = ParameterDirection.Input;
            p_monto_cuota.Value = MontoCuota;
            OracleParameter p_no_cuotas = cmd.Parameters.Add("p_no_cuotas", OracleType.Number);
            p_no_cuotas.Direction = ParameterDirection.Input;
            p_no_cuotas.Value = NumeroCuotas;
            OracleParameter p_total_deuda_conv = cmd.Parameters.Add("p_total_deuda_conv", OracleType.Number);
            p_total_deuda_conv.Direction = ParameterDirection.Input;
            p_total_deuda_conv.Value = TotalDeudaConvenida;
            OracleParameter p_deuda_vencida = cmd.Parameters.Add("p_deuda_vencida", OracleType.Number);
            p_deuda_vencida.Direction = ParameterDirection.Input;
            p_deuda_vencida.Value = DeudaVencida;
            OracleParameter p_deuda_no_vencida = cmd.Parameters.Add("p_deuda_no_vencida", OracleType.Number);
            p_deuda_no_vencida.Direction = ParameterDirection.Input;
            p_deuda_no_vencida.Value = DeudaNoVencida;
            OracleParameter p_antiguedad = cmd.Parameters.Add("p_antiguedad", OracleType.Number);
            p_antiguedad.Direction = ParameterDirection.Input;
            p_antiguedad.Value = Antiguedad;
            OracleParameter p_deuda_convenida = cmd.Parameters.Add("p_deuda_convenida", OracleType.Number);
            p_deuda_convenida.Direction = ParameterDirection.Input;
            p_deuda_convenida.Value = DeudaConvenida;
            OracleParameter p_numero_serie_ci = cmd.Parameters.Add("p_numero_serie_ci", OracleType.VarChar);
            p_numero_serie_ci.Direction = ParameterDirection.Input;
            p_numero_serie_ci.Value = RutSerie;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Input;
            p_fecha_vencimiento.Value = RutFechaVencimiento;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Number);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;




            OracleParameter p_cliente_nom_ap = cmd.Parameters.Add("p_nombre_apellido", OracleType.VarChar);
            p_cliente_nom_ap.Direction = ParameterDirection.Input;
            p_cliente_nom_ap.Value = cliente_nom_ap;


            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.Number);
            p_rut.Direction = ParameterDirection.Input;
            p_rut.Value = rut;


            OracleParameter p_telefono = cmd.Parameters.Add("p_telefono", OracleType.Number);
            p_telefono.Direction = ParameterDirection.Input;
            p_telefono.Value = telefono;



            OracleParameter p_id_convenio = cmd.Parameters.Add("p_id_convenio", OracleType.Number);
            p_id_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_recordset = cmd.Parameters.Add("p_recordset", OracleType.Cursor);
            p_recordset.Direction = ParameterDirection.Output;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Query
            OracleDataReader dr = cmd.ExecuteReader();

            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            if (dr.Read())
            {
                objResult.CompCB = dr["cod_barra"].ToString();
                objResult.CompFechaValida = dr["fecha_valida"].ToString();
                objResult.CompNumero = dr["num_comprobante"].ToString();
                objResult.Monto = dr["monto_pie"].ToString();
                objResult.Nombre = dr["titulo"].ToString();
                objResult.Numero = dr["id_convenio"].ToString();
            }

            #region Set objStatus
            objResult.Status = new Status();
            objResult.Status.isOK = true;
            objResult.Status.TokenSoporte = Token;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 94), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objResult;
        }
        catch (Exception ex)
        {
            try
            {
                #region Set objStatus
                objResult.Status = new Status();
                objResult.Status.isOK = false;
                objResult.Status.Mensaje = ex.Message.ToString();
                objResult.Status.TokenSoporte = Token;
                #endregion

                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objResult, 94), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objResult;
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
    #endregion


    #region ELIMINAR CONVENIO
    [WebMethod(Description = "Método que permite eliminar un convenio - Sitios web 2.0")]
    public Status EliminarConvenio20(string Usuario,
                                    string Password,
                                    int EmpresaID,
                                    int ConvenioID,
                                    int Canal
        )
    {
        #region Declaration
        OracleConnection myConnection = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus = null;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EliminarConvenio20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.eliminar_convenio_web";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_convenio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ConvenioID;

            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);
            p_canal.Direction = ParameterDirection.Input;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Query
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() != "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, 9), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objStatus;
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

                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, 9), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objStatus;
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
    #endregion


    #region CONSLTA CONVENIO MATICO consulta_convenio_matico
    [WebMethod(Description = "Metodo convenios desde Aguamatico")]
    public DatosConveniosResult ConsultaConvenioMatico(string Usuario,
                                                       string Password,
                                                       int EmpresaID,
                                                       int IdServicio)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrConvenio = new ArrayList();
        DatoConvenio objConvenio;
        DatosConveniosResult objConveniosResult = new DatosConveniosResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus = null;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "Consumos", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.consulta_convenio_matico";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            OracleParameter p_fecha_convenio = cmd.Parameters.Add("p_fecha_convenio", OracleType.VarChar, 255);
            OracleParameter p_id_convenio = cmd.Parameters.Add("p_id_convenio", OracleType.Number);
            OracleParameter p_monto_pie = cmd.Parameters.Add("p_monto_pie", OracleType.Number);
            OracleParameter p_monto_convenido = cmd.Parameters.Add("p_monto_convenido", OracleType.Number);
            OracleParameter p_n_cuotas_emitidas = cmd.Parameters.Add("p_n_cuotas_emitidas", OracleType.Number);
            OracleParameter p_no_cuotas = cmd.Parameters.Add("p_no_cuotas", OracleType.Number);
            OracleParameter p_estado = cmd.Parameters.Add("p_estado", OracleType.VarChar, 255);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);


            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_servicio.Direction = ParameterDirection.Input;
            p_fecha_convenio.Direction = ParameterDirection.Output;
            p_id_convenio.Direction = ParameterDirection.Output;
            p_monto_pie.Direction = ParameterDirection.Output;
            p_monto_convenido.Direction = ParameterDirection.Output;
            p_n_cuotas_emitidas.Direction = ParameterDirection.Output;
            p_no_cuotas.Direction = ParameterDirection.Output;
            p_estado.Direction = ParameterDirection.Output;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;



            p_id_empresa.Value = EmpresaID;
            p_id_servicio.Value = IdServicio;

            #endregion
            #region Ejecuta nonquery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set DatoConvenio
            objConvenio = new DatoConvenio();
            objConvenio.FechaConvenio = p_fecha_convenio.Value.ToString();
            objConvenio.IdConvenio = p_id_convenio.Value.ToString();
            objConvenio.MontoPie = p_monto_pie.Value.ToString();
            objConvenio.MontoConvenido = p_monto_convenido.Value.ToString();
            objConvenio.NoCuotasEmitidas = p_n_cuotas_emitidas.Value.ToString();
            objConvenio.NoCuotas = p_no_cuotas.Value.ToString();
            objConvenio.Estado = p_estado.Value.ToString();
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set DatosConveniosResult
            objConveniosResult.Status = objStatus;
            objConveniosResult.DatosConvenios = objConvenio;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConveniosResult, 100), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objConveniosResult;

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
                #region Set objConveniosResult
                objConveniosResult.Status = objStatus;
                objConveniosResult.DatosConvenios = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConveniosResult, 100), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConveniosResult;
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

    #endregion


    #region ELIMINAR CONVENIO MATICO
    [WebMethod(Description = "Método que permite eliminar un convenio desde Aguamatico - Sitios web 2.0")]
    public Status EliminarConveniomatico(string Usuario,
                                    string Password,
                                    int EmpresaID,
                                    int ConvenioID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus = null;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "EliminarConvenio20matico", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20_CONVENIO.elimina_convenio_matico";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            OracleParameter p_id_convenio = cmd.Parameters.Add("p_id_convenio", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);



            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_convenio.Direction = ParameterDirection.Input;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_id_empresa.Value = EmpresaID;
            p_id_convenio.Value = ConvenioID;


            #endregion
            #region Ejecuta Query
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, 9), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion

            return objStatus;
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

                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, 9), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objStatus;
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
    #endregion





    #endregion

    #endregion

    #region  METODOS SINC

    #region Localidades SINC

    [WebMethod(Description = "Metodo que permite Consultar los Localidades sinc para Sitios web 2.0")]
    public LocalidadesSINCdos LocalidadesSINC20(string Usuario,
                                            string Password,
                                            int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        LocalidadesSINCdos objLocalidadesSINCResult = new LocalidadesSINCdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        LocalidadesSINC20 objLocalidadesSinc;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.LOCALIDADESSINC";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            p_empresa.Value = EmpresaID;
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
            while (dr.Read())
            {
                objLocalidadesSinc = new LocalidadesSINC20();
                objLocalidadesSinc.ID = dr["ID"].ToString();
                objLocalidadesSinc.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objLocalidadesSinc);
            }
            #endregion
            #region Set objLeeComunasResult
            objLocalidadesSINCResult.Status = objStatus;
            objLocalidadesSINCResult.LocalidadesSINC20 = (LocalidadesSINC20[])arrComunas.ToArray(typeof(LocalidadesSINC20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLocalidadesSINCResult, 59), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objLocalidadesSINCResult;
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
                #region Set objLeeComunasResult
                objLocalidadesSINCResult.Status = objStatus;
                objLocalidadesSINCResult.LocalidadesSINC20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objLocalidadesSINCResult, 59), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objLocalidadesSINCResult;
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


    #endregion

    #region LISTAR TIPOS DE CLIENTES SINC

    [WebMethod(Description = "Metodo retorna tipos de clientes existentes en SINC para Sitios web 2.0")]
    public TipoClientesSINCdos TiposDeClienteSINC20(string Usuario,
                                                    string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        TipoClientesSINCdos objTipoClientesSINCResult = new TipoClientesSINCdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        TipoClientesSINC20 objTipoClientesSINC;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "TipoClientesSINC20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.TIPOCLIENTE";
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
            while (dr.Read())
            {
                objTipoClientesSINC = new TipoClientesSINC20();
                objTipoClientesSINC.ID = dr["ID"].ToString();
                objTipoClientesSINC.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objTipoClientesSINC);
            }
            #endregion
            #region Set objLeeComunasResult
            objTipoClientesSINCResult.Status = objStatus;
            objTipoClientesSINCResult.TipoClientesSINC20 = (TipoClientesSINC20[])arrComunas.ToArray(typeof(TipoClientesSINC20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objTipoClientesSINCResult, 60), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objTipoClientesSINCResult;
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
                #region Set objLeeComunasResult
                objTipoClientesSINCResult.Status = objStatus;
                objTipoClientesSINCResult.TipoClientesSINC20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objTipoClientesSINCResult, 60), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objTipoClientesSINCResult;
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

    #endregion

    #region LISTAR SOLICITUDES

    [WebMethod(Description = "Metodo retorna Listado de solicitudes existentes en SINC para Sitios web 2.0 (DEPRECATED)")]
    public ListarSolicitudesSINCdos ListarSolicitudesSINC(string Usuario,
                                                              string Password,
                                                              int EmpresaID,
                                                              string Rut,
                                                              string NroSolicitud,
                                                              int TipoSolicitud,
                                                              int EstadoSolicitud,
                                                              string FechaInicio,
                                                              string FechaTermino,
                                                              int NumeroPagina,
                                                              int TamanoPagina
                                                            )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListarSolicitudesSINCdos objListarSolicitudesSINCResult = new ListarSolicitudesSINCdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Statuslist objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListarSolicitudesSINC20 objListarSolicitudesSINC;
        int Total_Pagina = 0;
        int v_id_tipo;
        string ruta_archivo;
        string ruta_archivo_val;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "TipoClientesSINC20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.LISTADOSOLICITUDES";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;

            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            p_empresa.Value = EmpresaID;

            OracleParameter p_n_solicitud = cmd.Parameters.Add("p_n_solicitud", OracleType.VarChar, 255);
            p_n_solicitud.Direction = ParameterDirection.Input;
            p_n_solicitud.Value = NroSolicitud;

            OracleParameter p_tipo_solicitud = cmd.Parameters.Add("p_tipo_solicitud", OracleType.Number);
            p_tipo_solicitud.Direction = ParameterDirection.Input;
            p_tipo_solicitud.Value = TipoSolicitud;

            OracleParameter p_estado = cmd.Parameters.Add("p_estado", OracleType.Number);
            p_estado.Direction = ParameterDirection.Input;
            p_estado.Value = EstadoSolicitud;

            OracleParameter p_fecha_inicio = cmd.Parameters.Add("p_fecha_inicio", OracleType.VarChar, 255);
            p_fecha_inicio.Direction = ParameterDirection.Input;
            p_fecha_inicio.Value = FechaInicio;

            OracleParameter p_fecha_fin = cmd.Parameters.Add("p_fecha_fin", OracleType.VarChar, 255);
            p_fecha_fin.Direction = ParameterDirection.Input;
            p_fecha_fin.Value = FechaTermino;

            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            p_rut.Value = Rut;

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
                objListarSolicitudesSINC = new ListarSolicitudesSINC20();
                objListarSolicitudesSINC.ID = dr["ID"].ToString();
                objListarSolicitudesSINC.NroSolicitud = dr["N_SOLICITUD"].ToString();
                objListarSolicitudesSINC.TipoSolicitud = dr["TIPO_SOLICITUD"].ToString();
                objListarSolicitudesSINC.Estado = dr["ESTADO"].ToString();
                objListarSolicitudesSINC.FechaRecepcion = dr["FECHA_RECEPCION"].ToString();
                objListarSolicitudesSINC.FechaPlazo = dr["FECHA_PLAZO"].ToString();
                objListarSolicitudesSINC.RutPropietario = dr["RUT_PROPIETARIO"].ToString();

                if (File.Exists(ConfigurationManager.AppSettings["pahtArchivosSINCValidacion"] + dr["DESCARGA"].ToString() + ".pdf"))
                {

                    objListarSolicitudesSINC.Archivo = ConfigurationManager.AppSettings["pahtArchivosSINC"] + dr["DESCARGA"].ToString() + ".pdf";
                }
                else
                {
                    objListarSolicitudesSINC.Archivo = "";
                }

                Total_Pagina = Convert.ToInt32(dr["TOTAL_PAGINAS"].ToString());

                arrComunas.Add(objListarSolicitudesSINC);
            }
            #endregion
            #region Set objLeeComunasResult
            objStatus.CantidadPaginas = Total_Pagina;
            objListarSolicitudesSINCResult.Status = objStatus;
            objListarSolicitudesSINCResult.ListarSolicitudesSINC20 = (ListarSolicitudesSINC20[])arrComunas.ToArray(typeof(ListarSolicitudesSINC20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarSolicitudesSINCResult, 61), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListarSolicitudesSINCResult;
        }
        catch (Exception ex)
        {
            try
            {
                #region Set objStatus
                objStatus = new Statuslist();
                objStatus.isOK = false;
                objStatus.Mensaje = ex.Message.ToString();
                objStatus.TokenSoporte = Token;
                #endregion
                #region Set objLeeComunasResult
                objListarSolicitudesSINCResult.Status = objStatus;
                objListarSolicitudesSINCResult.ListarSolicitudesSINC20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarSolicitudesSINCResult, 61), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objListarSolicitudesSINCResult;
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

    #endregion

    #region LISTAR PARAMETROS

    [WebMethod(Description = "Metodo retorna parametros del SINC para Sitios web 2.0")]
    public SINC.ListarParametroResponse ListarParametrosSINC(string Usuario, string Password, int TipoID)
    {
        return SINC.Parametro.Listar(Usuario, Password, TipoID);
    }
    #endregion

    #region LISTAR INGENIERO PROYECTISTA

    [WebMethod(Description = "Metodo retorna Ingenieros Proyectistas existentes en SINC para Sitios web 2.0")]
    public ListarIngenierosProyectistasSINCdos ListarIngenierosProyectistasSINC(string Usuario,
                                                            string Password,
                                                            int EmpresaID,
                                                            string Rut,
                                                            string Apellido,
                                                            int LocalidadID,
                                                            int NumeroPagina,
                                                            int TamanoPagina
                                                            )
    {
        return SINC.Proyectista.Listar(Usuario, 
            Password,
            EmpresaID,
            Rut,
            Apellido,
            LocalidadID,
            NumeroPagina,
            TamanoPagina);
    }

    #endregion

    #region LISTAR TIPOS DE SOLICITUDES SINC

    [WebMethod(Description = "Metodo retorna tipos de clientes existentes en SINC para Sitios web 2.0")]
    public TiposDeSolicitudSINCdos TiposDeSolicitudSINC(string Usuario,
                                                        string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        TiposDeSolicitudSINCdos objTiposDeSolicitudSINCResult = new TiposDeSolicitudSINCdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        TiposDeSolicitudSINC20 objTiposDeSolicitudSINC;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "TipoClientesSINC20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.TIPO_SOLICITUD";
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
            while (dr.Read())
            {
                objTiposDeSolicitudSINC = new TiposDeSolicitudSINC20();
                objTiposDeSolicitudSINC.ID = dr["ID"].ToString();
                objTiposDeSolicitudSINC.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objTiposDeSolicitudSINC);
            }
            #endregion
            #region Set objLeeComunasResult
            objTiposDeSolicitudSINCResult.Status = objStatus;
            objTiposDeSolicitudSINCResult.TiposDeSolicitudSINC20 = (TiposDeSolicitudSINC20[])arrComunas.ToArray(typeof(TiposDeSolicitudSINC20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objTiposDeSolicitudSINCResult, 63), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objTiposDeSolicitudSINCResult;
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
                #region Set objLeeComunasResult
                objTiposDeSolicitudSINCResult.Status = objStatus;
                objTiposDeSolicitudSINCResult.TiposDeSolicitudSINC20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objTiposDeSolicitudSINCResult, 63), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objTiposDeSolicitudSINCResult;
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

    #endregion

    #region LISTAR ESTADO DE SOLICITUDES SINC

    [WebMethod(Description = "Metodo retorna estado de solicitudes existentes en SINC para Sitios web 2.0")]
    public EstadoSolicitudSINCdos EstadosSolicitudSINC(string Usuario,
                                                         string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        EstadoSolicitudSINCdos objEstadoSolicitudSINCResult = new EstadoSolicitudSINCdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        EstadoSolicitudSINC20 objEstadoSolicitudSINC;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "TipoClientesSINC20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.ESTADO_SOLICITUD";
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
            while (dr.Read())
            {
                objEstadoSolicitudSINC = new EstadoSolicitudSINC20();
                objEstadoSolicitudSINC.ID = dr["ID"].ToString();
                objEstadoSolicitudSINC.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objEstadoSolicitudSINC);
            }
            #endregion
            #region Set objLeeComunasResult
            objEstadoSolicitudSINCResult.Status = objStatus;
            objEstadoSolicitudSINCResult.EstadoSolicitudSINC20 = (EstadoSolicitudSINC20[])arrComunas.ToArray(typeof(EstadoSolicitudSINC20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoSolicitudSINCResult, 64), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objEstadoSolicitudSINCResult;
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
                #region Set objLeeComunasResult
                objEstadoSolicitudSINCResult.Status = objStatus;
                objEstadoSolicitudSINCResult.EstadoSolicitudSINC20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objEstadoSolicitudSINCResult, 64), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objEstadoSolicitudSINCResult;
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

    #endregion

    #region METODOS SINC CONTRATISTA

    [WebMethod(Description = "Metodo que permite listar las profesiones del Proyectista para sitios web 2.0")]
    public SINC.ListarProfesionResponse ListarProfesionProyectistaSINC(string Usuario, string Password)
    {
        return SINC.Proyectista.ListarProfesiones(Usuario, Password);
    }
   
    [WebMethod(Description = "Metodo que permite listar las profesiones del Contratista para sitios web 2.0")]
    public SINC.ListarProfesionResponse ListarProfesionContratistaSINC(string Usuario, string Password)
    {
        return SINC.Contratista.ListarProfesion(Usuario, Password);
    }
   
    [WebMethod(Description = "Metodo que permite listar las profesiones del socio del Contratista para sitios web 2.0")]
    public SINC.ListarProfesionResponse ListarProfesionSocioContratistaSINC(string Usuario, string Password)
    {
        return SINC.Contratista.ListarSocioProfesion(Usuario, Password);
    }

    [WebMethod(Description = "Metodo que permite listar la config. de adjuntos del Contratista para sitios web 2.0")]
    public SINC.ListarContratistaAdjuntoConfigResponse AdjuntosConfigContratistaSINC(string Usuario, string Password, int CatId, int TpcId)
    {
        return SINC.Contratista.ListarAdjuntosConfig(Usuario, Password, CatId, TpcId);
    }

    [WebMethod(Description = "Metodo que permite listar los adjuntos del Contratista para sitios web 2.0")]
    public SINC.ListarContratistaAdjuntoResponse AdjuntosContratistaSINC(string Usuario, string Password, int ContratistaId)
    {
        return SINC.Contratista.ListarAdjuntos(Usuario, Password, ContratistaId);
    }

    [WebMethod(Description = "Metodo que permite obtener la configuracion de la boleta de garantia para sitios web 2.0")]
    public SINC.BoletaGarantiaConfigResponse BoletaGarantiaConfigSINC(string Usuario, string Password, int EmpresaId)
    {
        return SINC.Contratista.BoletaGarantiaConfig(Usuario, Password, EmpresaId);
    }

    [WebMethod(Description = "Metodo que permite registrar Contratista para sitios web 2.0")]
    public SINC.RegistroContratistaResponse RegistrarContratistaSINC(string Usuario, string Password, SINC.RegistroContratistaRequest request)
    {
        //SINC.RegistroContratistaRequest request = new SINC.RegistroContratistaRequest();
        //request.ApellidoMat = "ApellidoMat";
        //request.ApellidoPat = "ApellidoPat";
        //request.Calle = "Calle";
        //request.CatId = 2;
        //request.Celular = "Celular";
        //request.Ciudad = 0;
        //request.Comuna = 0;
        //request.ContactoApellidoMat = "ContactoApellidoMat";
        //request.ContactoApellidoPat = "ContactoApellidoPat";
        //request.ContactoCelular = "ContactoCelular";
        //request.ContactoDv = "1";
        //request.ContactoEmail = "ContactoEmail";
        //request.ContactoNombre = "ContactoNombre";
        //request.ContactoRut = 1;
        //request.ContactoTelefono = "ContactoTelefono";
        //request.Dv = "1";
        //request.Email = "Email";
        //request.EmpresaId = 9;
        //request.EsProfesional = true;
        //request.FechaEmision = "10/10/2021";
        //request.FechaVencimiento = "10/10/2022";
        //request.GiroId = 0;
        //request.GiroOtro = "";
        ////request.Id = "ApellidoMat";
        //request.InstaladorId = 1;
        //request.Nacionalidad = "Nacionalidad";
        //request.Nombre = "Nombre";
        //request.NroMunicipal = "NroMunicipal";
        //request.NumCredencial = "NumCredencial";
        //request.ProfesionId = 0;
        //request.RepreLegalApellidoMat = "RepreLegalApellidoMat";
        //request.RepreLegalApellidoPat = "RepreLegalApellidoPat";
        //request.RepreLegalCelular = "RepreLegalCelular";
        //request.RepreLegalDv = "1";
        //request.RepreLegalNombre = "RepreLegalNombre";
        //request.RepreLegalRut = 0;
        //request.RepreLegalTelefono = "RepreLegalTelefono";
        //request.Rut = 1;
        //request.Telefono = "Telefono";
        //request.TpcId = 2;
        //request.Universidad = "Universidad";
        //request.LocalidadesIds = "9$120,9$130,9$140";

        return SINC.Contratista.Registrar(Usuario, Password, request);
    }


    [WebMethod(Description = "Metodo hacer login a un contratista SINC para sitios web 2.0")]
    public SINC.LoginResponse LoginContratistaSINC(string Usuario, string Password, SINC.LoginRequest request)
    {
        //SINC.LoginRequest request = new SINC.LoginRequest();
        //request.Usuario = "21006654";
        //request.Password = "342";
        return SINC.Contratista.Login(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo para obtener los datos de un contratista SINC para sitios web 2.0")]
    public SINC.ContratistaDatosResponse DatosContratistaSINC(string Usuario, string Password, SINC.ContratistaDatosRequest request)
    {
        //SINC.ContratistaDatosRequest request = new SINC.ContratistaDatosRequest();
        //request.AccessToken = "MTE1ODgwNzV8MTg2fDYzNzczOTk2MzU1NzgwMTY4NA==";
        return SINC.Contratista.ObtenerDatos(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Persona Natural para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosNaturalSINC(string Usuario,
                                                                          string Password,
                                                                          SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosNaturalEditar> request
                                                                         )
    {
        return SINC.Contratista.EditarDatosNatural(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Persona Juridica para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosJuridicaSINC(string Usuario,
                                                                        string Password,
                                                                        SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosJuridicaEditar> request
                                                                       )
    {
        return SINC.Contratista.EditarDatosJuridica(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Persona Juridica Legal para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosJuridicaLegalSINC(string Usuario,
                                                                       string Password,
                                                                       SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosJuridicaLegalEditar> request
                                                                      )
    {
        return SINC.Contratista.EditarDatosJuridicaLegal(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Persona Natural Legal para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosNaturalLegalSINC(string Usuario,
                                                                       string Password,
                                                                       SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosNaturalLegalEditar> request
                                                                      )
    {
        return SINC.Contratista.EditarDatosNaturalLegal(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Profesion para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosProfesionSINC(string Usuario,
                                                                       string Password,
                                                                       SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosProfesionEditar> request
                                                                      )
    {
        return SINC.Contratista.EditarDatosProfesion(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Boleta Garantia para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosBoletaSINC(string Usuario,
                                                                      string Password,
                                                                      SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosBoletaEditar> request
                                                                     )
    {
        return SINC.Contratista.EditarDatosBoleta(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar Contratista Categoria para sitios web 2.0")]
    public SINC.ContratistaDatosEditarResponse EditarContratistaDatosCategoriaSINC(string Usuario,
                                                                      string Password,
                                                                      SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosCategoriaEditar> request
                                                                     )
    {
        return SINC.Contratista.EditarDatosCategoria(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite ingresar un campo adjunto a un contratista o entidades relacionadas - sistema SINC")]
    public SINC.ContratistaDatosAdjuntoResponse AgregarAdjuntoContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosAdjunto> request)
    {  
        return SINC.Contratista.AgregarDatosAdjunto(Usuario, Password, request);
    }
    
    #endregion

    #region CONTRATISTA EXPERIENCIA
    [WebMethod(Description = "Metodo que permite agregar experiencia a un Contratista para sitios web 2.0")]
    public SINC.ContratistaExperienciaResponse AgregarExperienciaContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosExperiencia> request)
    {
        //SINC.ContratistaSocioRequest request = new SINC.ContratistaSocioRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.AgregarExperiencia(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar experiencia para sitios web 2.0")]
    public SINC.ContratistaExperienciaResponse ModificarExperienciaContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosExperienciaEditar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.ModificarExperiencia(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite eliminar experiencia de un contratista para sitios web 2.0")]
    public SINC.ContratistaDatosEliminarResponse EliminarExperienciaContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosEliminar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.EliminarDatosExperiencia(Usuario, Password, request);
    }
    #endregion

    #region SOCIO CONTRATISTA
    [WebMethod(Description = "Metodo que permite registrar socio de un contratista para sitios web 2.0")]
    public SINC.ContratistaSocioResponse AgregarSocioContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosSocio> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.AgregarSocio(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar socio de un contratista para sitios web 2.0")]
    public SINC.ContratistaSocioResponse ModificarSocioContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosSocioEditar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.ModificarSocio(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite eliminar socio de un contratista para sitios web 2.0")]
    public SINC.ContratistaDatosEliminarResponse EliminarSocioContratistaSINC(string Usuario, string Password, SINC.ContratistaEditarDatosRequest<SINC.ContratistaDatosEliminar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Contratista.EliminarDatosSocio(Usuario, Password, request);
    }
    #endregion

    #region SINC ADJUNTOS
    [WebMethod(Description = "Metodo que permite ingresar un adjunto - sistema SINC")]
    public SINC.AdjuntoResponse IngresarAdjuntoSINC(string Usuario, string Password, SINC.AdjuntoRequest<SINC.AdjuntoDatos> request)
    {
        //SINC.AdjuntoRequest<SINC.AdjuntoDatos> request = new SINC.AdjuntoRequest<SINC.AdjuntoDatos>
        //{
        //    AccessToken = "40LzHQReH1Xigxr/u6UXRAyQOrRmdapSrx8ia1YVQHLdOvZbBPC8+hydsC2Cfqpi",
        //    Datos = new SINC.AdjuntoDatos()
        //    {
        //        ReferenciaId = 1123,
        //        Nombre = "imagen.jpg",
        //        TipoId = 4
        //    }
        //};

        return SINC.Adjunto.IngresarDatos(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite modificar un adjunto - sistema SINC")]
    public SINC.AdjuntoResponse ModificarAdjuntoSINC(string Usuario, string Password, SINC.AdjuntoRequest<SINC.AdjuntoDatosEditar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Adjunto.EditarDatos(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite encolar un adjunto - sistema SINC")]
    public SINC.AdjuntoResponse AgregarArchivoEncoladoSINC(string Usuario, string Password, SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado> request)
    {
        //SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado> request = new SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado>();
        ////request.Datos.Id = 1;
        //request.Datos = new SINC.AdjuntoArchivoEncolado();
        //request.Datos.Nombre = "respaldo_sp_envia_noti_qa.txt";
        //request.Datos.RefTabla = "ADJUNTO";
        //request.Datos.Archivo64 = System.Convert.ToBase64String(File.ReadAllBytes("C:\\Users\\perei\\OneDrive\\Documents\\respaldo_sp_envia_noti_qa.txt"));

        return SINC.Adjunto.AgregarArchivoEncolado(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite obtener un adjunto encolado - sistema SINC")]
    public SINC.AdjuntoArchivoEncoladoResponse ObtenerArchivoEncoladoSINC(string Usuario, string Password, SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado> request)
    {
        //SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado> request = new SINC.AdjuntoRequest<SINC.AdjuntoArchivoEncolado>();
        //request.Datos = new SINC.AdjuntoArchivoEncolado();
        //request.Datos.Id = "-2";
    
        return SINC.Adjunto.ObtenerArchivoEncolado(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite eliminar un adjunto - sistema SINC")]
    public SINC.AdjuntoResponse EliminarAdjuntoSINC(string Usuario, string Password, SINC.AdjuntoRequest<SINC.AdjuntoDatosEliminar> request)
    {
        //SINC.ContratistaExperienciaRequest request = new SINC.ContratistaExperienciaRequest();
        //request.Cantidad = 20;
        //request.ApasDtpId = 1;
        //request.InstalacionDtpId = 1;
        //request.TexId = 1;
        //request.Institucion = "Institucion";
        //request.ConId = 8;

        return SINC.Adjunto.EliminarDatos(Usuario, Password, request);
    }

    #endregion

    #region INGENIERO PROYECTISTA

    [WebMethod(Description = "Metodo que permite registrar Ingeniero Proyectista para sitios web 2.0")]
    public RegistrarIngenieroProyectistados RegistrarIngenieroProyectistaSINC(string Usuario,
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
                                                                        )
    {

        return SINC.Proyectista.Registro(Usuario,
                                            Password,
                                            EmpresaID,
                                            Nombre,
                                            Universidad,
                                            ApellidoPaterno,
                                            Rut,
                                            DigitoRut,
                                            ApellidoMaterno,
                                            Telefono,
                                            Direccion,
                                            Email,
                                            Localidades,
                                            Calle,
                                            NumeroMunicipal,
                                            Ciudad,
                                            Comuna,
                                            Nacionalidad,
                                            Celular,
                                            EsProfesional,
                                            NumCredencial,
                                            FechaEmision,
                                            FechaVencimiento,
                                            TipoID,
                                            ProfesionID);
    }
    [WebMethod(Description = "Metodo que permite modificar Ingeniero Proyectista para sitios web 2.0")]
    public SINC.ProyectistaEditarResponse EditarIngenieroProyectistaSINC(string Usuario,
                                                                         string Password,
                                                                         SINC.ProyectistaEditarRequest request
                                                                       )
    {
        return SINC.Proyectista.Editar(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo para obtener los datos de un proyectista SINC para sitios web 2.0")]
    public SINC.ProyectistaDatosResponse DatosProyectistaSINC(string Usuario, string Password, SINC.ProyectistaDatosRequest request)
    {
        //SINC.ProyectistaDatosRequest request = new SINC.ProyectistaDatosRequest();
        //request.AccessToken = "S5IN0zm8Q0HYewwCq1BCd4/6isVZVfC0SqjK/omzLBg=";
        return SINC.Proyectista.ObtenerDatos(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo hacer login a un proyectista SINC para sitios web 2.0")]
    public SINC.LoginResponse LoginProyectistaSINC(string Usuario, string Password, SINC.LoginRequest request)
    {
        //SINC.LoginRequest request = new SINC.LoginRequest();
        //request.Usuario = "5377821";
        //request.Password = "4135";
        return SINC.Proyectista.Login(Usuario, Password, request);
    }

    [WebMethod(Description = "Metodo que permite ingresar un campo adjunto a un proyectista - sistema SINC")]
    public SINC.ProyectistaDatosAdjuntoResponse AgregarAdjuntoProyectistaSINC(string Usuario, string Password, SINC.ProyectistaEditarDatosRequest<SINC.ProyectistaDatosAdjunto> request)
    {
        return SINC.Proyectista.AgregarDatosAdjunto(Usuario, Password, request);
    }

    #endregion

    #region INGRESO SOLICITUD FACTIBILIDAD SINC

    [WebMethod(Description = "Metodo que permite ingresar solicitud de factibilidad VENPRO para sitios web 2.0")]
    public RegistrarSolicitudFactibilidaddos RegistrarSolicitudFactibilidadSINC(string Usuario,
                                                                       string Password,
                                                                       string EmpresaID,
                                                                       string NombreProyecto,
                                                                       string TipoClienteSFA,
                                                                       string ClienteIDSFA,
                                                                       string RolSFA,
                                                                        string TipoANP,
                                                                        int PropietarioEsEmpresa,
                                                                        string PropietarioRazonSocial,
                                                                        string PropietarioGiro,
                                                                        string PropietarioRut,
                                                                        string PropietarioDV,
                                                                        string PropietarioTelefono,
                                                                        string PropietarioCalle,
                                                                        string PropietarioNumero,
                                                                        string PropietarioCiudad,
                                                                        string PropietarioComuna,
                                                                        string PropietarioNombresContacto,
                                                                        string PropietarioApellidoPaternoContacto,
                                                                        string PropietarioApellidoMaternoContacto,
                                                                        string PropietarioEmailContacto,
                                                                        string PropietarioRutContacto,
                                                                        string PropietarioDvContacto,
                                                                        string PropietarioCelularContacto,
                                                                        string PropietarioFonoFijoContacto,
                                                                        int SolicitanteEsEmpresa,
                                                                        string SolicitanteRazonSocial,
                                                                        string SolicitanteGiro,
                                                                        string SolicitanteRut,
                                                                        string SolicitanteDV,
                                                                        string SolicitanteTelefono,
                                                                        string SolicitanteCalle,
                                                                        string SolicitanteNumero,
                                                                        string SolicitanteCiudad,
                                                                        string SolicitanteComuna,
                                                                        string SolicitanteNombresContacto,
                                                                        string SolicitanteApellidoPaternoContacto,
                                                                        string SolicitanteApellidoMaternoContacto,
                                                                        string SolicitanteEmailContacto,
                                                                        string SolicitanteRutContacto,
                                                                        string SolicitanteDvContacto,
                                                                        string SolicitanteCelularContacto,
                                                                        string SolicitanteFonoFijoContacto,
                                                                       string CalleDFA,
                                                                       string NumeroDFA,
                                                                       string LocalidadDFA,
                                                                       string SuperficieDFA,
                                                                       string CalleUnoDFA,
                                                                       string CalleDosDFA,
                                                                       string CalleTresDFA,
                                                                       string CalleCuatroDFA,
                                                                       string BajoCota,
                                                                       string TieneArranqueAP,
                                                                       string TieneUnionDomiciliaria,
                                                                       string TieneFuentePropia,
                                                                       string TieneMedicionFP,
                                                                       string CapacidadFP,
                                                                       string TieneSolucionParticular,
                                                                       string TieneMedicionSP,
                                                                       string CapacidadSP,
                                                                       string DescripcionEdificacion,
                                                                       string ConsumoEstimadoAP,
                                                                       string ConsumoConexionAP,
                                                                       string CaudalInstaladoAP,
                                                                       string CaudalAS,
                                                                       string VolumenMaximoAS,
                                                                       string Vivienda,
                                                                       string CantidadVivienda,
                                                                       string NroDormitoriosVivienda,
                                                                       string NroBanosVivienda,
                                                                       string SuperficieVivienda,
                                                                       string Loteo,
                                                                       string CantidadLoteo,
                                                                       string NroDormitoriosLoteo,
                                                                       string NroBanosLoteo,
                                                                       string SuperficieLoteo,
                                                                       string Condominio,
                                                                       string CantidadCondominio,
                                                                       string NroDormitoriosCondominio,
                                                                       string NroBanosCondominio,
                                                                       string SuperficieCondominio,
                                                                       string Edificios,
                                                                       string CantidadEdificios,
                                                                       string NroDormitoriosEdificios,
                                                                       string NroBanosEdificios,
                                                                       string SuperficieEdificios,
                                                                       string EstablecimientoEducacional,
                                                                       string NroAlumnosExternosES,
                                                                       string NroAlumnosMedioES,
                                                                       string NroAlumnosInternosES,
                                                                       string AlmuerzoES,
                                                                       string Otros,
                                                                       string TipoIndicarOtros,
                                                                       string NroTrabajadoresOtros,
                                                                       string SuperficieOtros,
                                                                       string DescripcionGeneralAAE,
                                                                       string UsaAguaPPAAE,
                                                                       string GeneraRilesAAE,
                                                                       string ConsumoAPAAE,
                                                                       string CodigoUnoCIIUAAE,
                                                                       string CodigoDosCIIUAAE,
                                                                       string CodigoTresCIIUAAE,
                                                                       string CodigoCuatroCIIUAAE,
                                                                       string CodigoCincoCIIUAAE,
                                                                       string CodigoSeisCIIUAAE,
                                                                       string ActMinerasAAE,
                                                                       string ActPesquerasAAE,
                                                                       string ActCombustiblesAAE,
                                                                       string ActAgricolasAAE,
                                                                       string ActForestalesAAE,
                                                                       string ActContruccionAAE,
                                                                       string CRAceitesGrasasAAE,
                                                                       string CRDesechosBiologicosAAE,
                                                                       string CRCombustiblesAAE,
                                                                       string CRMetalesPesadosAAE,
                                                                       string CROtrosAAE,
                                                                       string CoordenadaX,
                                                                       string CoordenadaY,
                                                                       string Interseccion)
    {



        #region Declaration
        OracleConnection myConnection = null;
        RegistrarSolicitudFactibilidaddos objRegistrarSolicitudFactibilidadResult = new RegistrarSolicitudFactibilidaddos();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        ArrayList arrfact = new ArrayList();
        RegistrarSolicitudFactibilidad20 RegistrarSolicitudFactibilidad20;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistrarSolicitudFactibilidad", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login WS
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion

            #region solicitud
            #region Set Parameter
            // TODO: cambiar
            var rSolicitud = new SolicitudFactibilidadRootObject();

            rSolicitud.EmpresaID = System.Convert.ToInt32(EmpresaID);
            rSolicitud.NombreProyecto = NombreProyecto;
            rSolicitud.TipoClienteSFA = TipoClienteSFA;
            rSolicitud.ClienteIDSFA = ClienteIDSFA;
            rSolicitud.RolSFA = RolSFA;
            rSolicitud.TipoANP = TipoANP;
            rSolicitud.PropietarioEsEmpresa = PropietarioEsEmpresa;
            rSolicitud.PropietarioRazonSocial = PropietarioRazonSocial;
            rSolicitud.PropietarioGiro = PropietarioGiro;
            rSolicitud.PropietarioRut = Convert.ToInt32(PropietarioRut);
            rSolicitud.PropietarioDV = PropietarioDV.ToUpper();
            rSolicitud.PropietarioTelefono = PropietarioTelefono;
            rSolicitud.PropietarioCalle = PropietarioCalle;
            rSolicitud.PropietarioNumero = PropietarioNumero;
            rSolicitud.PropietarioCiudad = PropietarioCiudad;
            rSolicitud.PropietarioComuna = PropietarioComuna;
            rSolicitud.PropietarioNombresContacto = PropietarioNombresContacto;
            rSolicitud.PropietarioApellidoPaternoContacto = PropietarioApellidoPaternoContacto;
            rSolicitud.PropietarioApellidoMaternoContacto = PropietarioApellidoMaternoContacto;
            rSolicitud.PropietarioEmailContacto = PropietarioEmailContacto;
            rSolicitud.PropietarioRutContacto = PropietarioRutContacto != "" ? System.Convert.ToInt32(PropietarioRutContacto) : System.Convert.ToInt32(PropietarioRut);
            rSolicitud.PropietarioDvContacto = PropietarioDvContacto.ToUpper();
            rSolicitud.PropietarioCelularContacto = PropietarioCelularContacto;
            rSolicitud.PropietarioFonoFijoContacto = PropietarioFonoFijoContacto;
            rSolicitud.SolicitanteEsEmpresa = SolicitanteEsEmpresa;
            rSolicitud.SolicitanteRazonSocial = SolicitanteRazonSocial;
            rSolicitud.SolicitanteGiro = SolicitanteGiro;
            rSolicitud.SolicitanteRut = Convert.ToInt32(SolicitanteRut);
            rSolicitud.SolicitanteDV = SolicitanteDV.ToUpper();
            rSolicitud.SolicitanteTelefono = SolicitanteTelefono;
            rSolicitud.SolicitanteCalle = SolicitanteCalle;
            rSolicitud.SolicitanteNumero = SolicitanteNumero;
            rSolicitud.SolicitanteCiudad = SolicitanteCiudad;
            rSolicitud.SolicitanteComuna = SolicitanteComuna;
            rSolicitud.SolicitanteNombresContacto = SolicitanteNombresContacto;
            rSolicitud.SolicitanteApellidoPaternoContacto = SolicitanteApellidoPaternoContacto;
            rSolicitud.SolicitanteApellidoMaternoContacto = SolicitanteApellidoMaternoContacto;
            rSolicitud.SolicitanteEmailContacto = SolicitanteEmailContacto;
            rSolicitud.SolicitanteRutContacto = SolicitanteRutContacto != "" ? System.Convert.ToInt32(SolicitanteRutContacto) : System.Convert.ToInt32(SolicitanteRut);
            rSolicitud.SolicitanteDvContacto = SolicitanteDvContacto.ToUpper();
            rSolicitud.SolicitanteCelularContacto = SolicitanteCelularContacto;
            rSolicitud.SolicitanteFonoFijoContacto = SolicitanteFonoFijoContacto;
            rSolicitud.CalleDFA = CalleDFA;
            rSolicitud.NumeroDFA = NumeroDFA;
            rSolicitud.LocalidadDFA = LocalidadDFA.Replace("%20", " ");
            rSolicitud.SuperficieDFA = !String.IsNullOrEmpty(SuperficieDFA) ? System.Convert.ToInt32(SuperficieDFA) : (int?)null;
            rSolicitud.CalleUnoDFA = CalleUnoDFA;
            rSolicitud.CalleDosDFA = CalleDosDFA;
            rSolicitud.CalleTresDFA = CalleTresDFA;
            rSolicitud.CalleCuatroDFA = CalleCuatroDFA;
            rSolicitud.BajoCota = BajoCota;
            rSolicitud.TieneArranqueAP = TieneArranqueAP;
            rSolicitud.TieneUnionDomiciliaria = TieneUnionDomiciliaria;
            rSolicitud.TieneFuentePropia = TieneFuentePropia;
            rSolicitud.TieneMedicionFP = TieneMedicionFP;
            rSolicitud.CapacidadFP = CapacidadFP;
            rSolicitud.TieneSolucionParticular = TieneSolucionParticular;
            rSolicitud.TieneMedicionSP = TieneMedicionSP;
            rSolicitud.CapacidadSP = CapacidadSP;
            rSolicitud.DescripcionEdificacion = DescripcionEdificacion;
            rSolicitud.ConsumoEstimadoAP = ConsumoEstimadoAP;
            rSolicitud.ConsumoConexionAP = ConsumoConexionAP;
            rSolicitud.CaudalInstaladoAP = CaudalInstaladoAP;
            rSolicitud.CaudalAS = CaudalAS;
            rSolicitud.VolumenMaximoAS = VolumenMaximoAS;

            rSolicitud.Vivienda = !String.IsNullOrEmpty(Vivienda) ? System.Convert.ToInt32(Vivienda) : (int?)null;
            rSolicitud.CantidadVivienda = !String.IsNullOrEmpty(CantidadVivienda) ? System.Convert.ToInt32(CantidadVivienda) : (int?)null;
            rSolicitud.NroDormitoriosVivienda = !String.IsNullOrEmpty(NroDormitoriosVivienda) ? System.Convert.ToInt32(NroDormitoriosVivienda) : (int?)null;
            rSolicitud.NroDeptoVivienda = null;
            rSolicitud.NroBanosVivienda = !String.IsNullOrEmpty(NroBanosVivienda) ? System.Convert.ToInt32(NroBanosVivienda) : (int?)null;
            rSolicitud.SuperficieVivienda = !String.IsNullOrEmpty(SuperficieVivienda) ? System.Convert.ToInt32(SuperficieVivienda) : (int?)null;
            rSolicitud.Loteo = !String.IsNullOrEmpty(Loteo) ? System.Convert.ToInt32(Loteo) : (int?)null;
            rSolicitud.CantidadLoteo = !String.IsNullOrEmpty(CantidadLoteo) ? System.Convert.ToInt32(CantidadLoteo) : (int?)null;
            rSolicitud.NroDormitoriosLoteo = !String.IsNullOrEmpty(NroDormitoriosLoteo) ? System.Convert.ToInt32(NroDormitoriosLoteo) : (int?)null;
            rSolicitud.NroDeptoLoteo = null;
            rSolicitud.NroBanosLoteo = !String.IsNullOrEmpty(NroBanosLoteo) ? System.Convert.ToInt32(NroBanosLoteo) : (int?)null;
            rSolicitud.SuperficieLoteo = !String.IsNullOrEmpty(SuperficieLoteo) ? System.Convert.ToInt32(SuperficieLoteo) : (int?)null;
            rSolicitud.Condominio = !String.IsNullOrEmpty(Condominio) ? System.Convert.ToInt32(Condominio) : (int?)null;
            rSolicitud.CantidadCondominio = !String.IsNullOrEmpty(CantidadCondominio) ? System.Convert.ToInt32(CantidadCondominio) : (int?)null;
            rSolicitud.NroDormitoriosCondominio = !String.IsNullOrEmpty(NroDormitoriosCondominio) ? System.Convert.ToInt32(NroDormitoriosCondominio) : (int?)null;
            rSolicitud.NroDeptoCondominio = null;
            rSolicitud.NroBanosCondominio = !String.IsNullOrEmpty(NroBanosCondominio) ? System.Convert.ToInt32(NroBanosCondominio) : (int?)null;
            rSolicitud.SuperficieCondominio = !String.IsNullOrEmpty(SuperficieCondominio) ? System.Convert.ToInt32(SuperficieCondominio) : (int?)null;
            rSolicitud.Edificios = !String.IsNullOrEmpty(Edificios) ? System.Convert.ToInt32(Edificios) : (int?)null;
            rSolicitud.CantidadEdificios = !String.IsNullOrEmpty(CantidadEdificios) ? System.Convert.ToInt32(CantidadEdificios) : (int?)null;
            rSolicitud.NroDormitoriosEdificios = !String.IsNullOrEmpty(NroDormitoriosEdificios) ? System.Convert.ToInt32(NroDormitoriosEdificios) : (int?)null;
            rSolicitud.NroDeptoEdificios = null;
            rSolicitud.NroBanosEdificios = !String.IsNullOrEmpty(NroBanosEdificios) ? System.Convert.ToInt32(NroBanosEdificios) : (int?)null;
            rSolicitud.SuperficieEdificios = !String.IsNullOrEmpty(SuperficieEdificios) ? System.Convert.ToInt32(SuperficieEdificios) : (int?)null;
            rSolicitud.EstablecimientoEducacional = !String.IsNullOrEmpty(EstablecimientoEducacional) ? System.Convert.ToInt32(EstablecimientoEducacional) : (int?)null;
            rSolicitud.NroAlumnosExternosES = !String.IsNullOrEmpty(NroAlumnosExternosES) ? System.Convert.ToInt32(NroAlumnosExternosES) : (int?)null;
            rSolicitud.NroAlumnosMedioES = !String.IsNullOrEmpty(NroAlumnosMedioES) ? System.Convert.ToInt32(NroAlumnosMedioES) : (int?)null;
            rSolicitud.NroAlumnosInternosES = !String.IsNullOrEmpty(NroAlumnosInternosES) ? System.Convert.ToInt32(NroAlumnosInternosES) : (int?)null;
            rSolicitud.AlmuerzoES = !String.IsNullOrEmpty(AlmuerzoES) ? System.Convert.ToInt32(AlmuerzoES) : (int?)null;
            rSolicitud.Otros = !String.IsNullOrEmpty(Otros) ? System.Convert.ToInt32(Otros) : (int?)null;
            rSolicitud.TipoIndicarOtros = TipoIndicarOtros;
            rSolicitud.NroTrabajadoresOtros = !String.IsNullOrEmpty(NroTrabajadoresOtros) ? System.Convert.ToInt32(NroTrabajadoresOtros) : (int?)null;
            rSolicitud.SuperficieOtros = !String.IsNullOrEmpty(SuperficieOtros) ? System.Convert.ToInt32(SuperficieOtros) : (int?)null;
            rSolicitud.DescripcionGeneralAAE = DescripcionGeneralAAE;
            rSolicitud.UsaAguaPPAAE = UsaAguaPPAAE;
            rSolicitud.GeneraRilesAAE = GeneraRilesAAE;
            rSolicitud.ConsumoAPAAE = !String.IsNullOrEmpty(ConsumoAPAAE) ? System.Convert.ToInt32(ConsumoAPAAE) : (int?)null;
            rSolicitud.CodigoUnoCIIUAAE = CodigoUnoCIIUAAE;
            rSolicitud.CodigoDosCIIUAAE = CodigoDosCIIUAAE;
            rSolicitud.CodigoTresCIIUAAE = CodigoTresCIIUAAE;
            rSolicitud.CodigoCuatroCIIUAAE = CodigoCuatroCIIUAAE;
            rSolicitud.CodigoCincoCIIUAAE = CodigoCincoCIIUAAE;
            rSolicitud.CodigoSeisCIIUAAE = CodigoSeisCIIUAAE;
            rSolicitud.ActMinerasAAE = !String.IsNullOrEmpty(ActMinerasAAE) ? System.Convert.ToInt32(ActMinerasAAE) : (int?)null;
            rSolicitud.ActPesquerasAAE = !String.IsNullOrEmpty(ActPesquerasAAE) ? System.Convert.ToInt32(ActPesquerasAAE) : (int?)null;
            rSolicitud.ActCombustiblesAAE = !String.IsNullOrEmpty(ActCombustiblesAAE) ? System.Convert.ToInt32(ActCombustiblesAAE) : (int?)null;
            rSolicitud.ActAgricolasAAE = !String.IsNullOrEmpty(ActAgricolasAAE) ? System.Convert.ToInt32(ActAgricolasAAE) : (int?)null;
            rSolicitud.ActForestalesAAE = !String.IsNullOrEmpty(ActForestalesAAE) ? System.Convert.ToInt32(ActForestalesAAE) : (int?)null;
            rSolicitud.ActContruccionAAE = !String.IsNullOrEmpty(ActContruccionAAE) ? System.Convert.ToInt32(ActContruccionAAE) : (int?)null;
            rSolicitud.CRAceitesGrasasAAE = !String.IsNullOrEmpty(CRAceitesGrasasAAE) ? System.Convert.ToInt32(CRAceitesGrasasAAE) : (int?)null;
            rSolicitud.CRDesechosBiologicosAAE = !String.IsNullOrEmpty(CRDesechosBiologicosAAE) ? System.Convert.ToInt32(CRDesechosBiologicosAAE) : (int?)null;
            rSolicitud.CRCombustiblesAAE = !String.IsNullOrEmpty(CRCombustiblesAAE) ? System.Convert.ToInt32(CRCombustiblesAAE) : (int?)null;
            rSolicitud.CRMetalesPesadosAAE = !String.IsNullOrEmpty(CRMetalesPesadosAAE) ? System.Convert.ToInt32(CRMetalesPesadosAAE) : (int?)null;
            rSolicitud.CROtrosAAE = !String.IsNullOrEmpty(CROtrosAAE) ? System.Convert.ToInt32(CROtrosAAE) : (int?)null;
            rSolicitud.CoordenadaX = !String.IsNullOrEmpty(CoordenadaX) ? CoordenadaX : null;
            rSolicitud.CoordenadaY = !String.IsNullOrEmpty(CoordenadaY) ? CoordenadaY : null;
            rSolicitud.Interseccion = !String.IsNullOrEmpty(Interseccion) ? Interseccion : null;

            string jsonParSolicitud = JsonConvert.SerializeObject(rSolicitud);
            // log para debug
            //File.WriteAllText(Server.MapPath("log_REQUEST_ingSolSINC_" + DateTime.Now.Ticks.ToString() + ".txt"), jsonParSolicitud);

            byte[] dataIRSolicitud = UTF8Encoding.UTF8.GetBytes(jsonParSolicitud);

            #endregion
            #region Llama Servicio
            HttpWebRequest requestReq;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioUtah"].ToString();
            var servicio = urlServicio + "/Solicitud";
            requestReq = WebRequest.Create(servicio) as HttpWebRequest;
            requestReq.Timeout = 10 * 1000;
            requestReq.Method = "POST";
            requestReq.ContentLength = dataIRSolicitud.Length;
            requestReq.ContentType = "application/json";

            Stream postStreamSol = requestReq.GetRequestStream();
            postStreamSol.Write(dataIRSolicitud, 0, dataIRSolicitud.Length);

            HttpWebResponse responseSol = requestReq.GetResponse() as HttpWebResponse;
            StreamReader readerSol = new StreamReader(responseSol.GetResponseStream());
            string ingresarSolicitudResponse = readerSol.ReadToEnd();

            //File.WriteAllText(Server.MapPath("log_RESPONSE_ingSolSINC_" + DateTime.Now.Ticks.ToString() + ".txt"), ingresarSolicitudResponse);

            var ingresoSolicitud = Newtonsoft.Json.JsonConvert.DeserializeObject<SolicitudFactibilidadResponse>(ingresarSolicitudResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (ingresoSolicitud.IsOK != 1)
            {
                throw new System.Exception(ingresoSolicitud.Mensaje);
            }
            #endregion
            #endregion


            #region Servicio Ingreso requerimiento
            //#region Set Parameter
            //// TODO: cambiar
            //var r = new RequerimientoRootObject();
            //r.Request = new RequerimientoRequest[1];

            //r.Request[0].IDServicio = EmpresaID + "-" + ClienteIDSFA.ToString();
            //r.Request[0].Nrocliente = ClienteIDSFA;
            //r.Request[0].Sintoma = "9";
            //r.Request[0].ComplementoSintoma = "9";
            //r.Request[0].AdjuntoB64 = "";
            //r.Request[0].NombreAdjunto = "";
            //r.Request[0].ExtensionAdjunto = "";
            //r.Request[0].ComentariosCasos = " ";
            //r.Request[0].Canal = "9";
            //r.Request[0].Hallazgo = false;
            //r.Request[0].MedioIngreso = "2";
            //r.Request[0].FuenteRequerimiento = "1";
            //r.Request[0].LecturaInformada = "";//"0";
            //r.Request[0].FechaLectura = "";

            //string jsonPar = JsonConvert.SerializeObject(r);

            //byte[] dataIR = UTF8Encoding.UTF8.GetBytes(jsonPar);

            //#endregion
            //#region Llama Servicio

            //HttpWebRequest request;
            //var urlServicioRequerimiento = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            //var servicioRequerimiento = urlServicioRequerimiento + "/SGC_CREACION_REQUERIMIENTOWEB";
            //request = WebRequest.Create(servicioRequerimiento) as HttpWebRequest;
            //request.Timeout = 120 * 1000;
            //request.Method = "POST";
            //request.ContentLength = dataIR.Length;
            //request.ContentType = "application/json";

            //Stream postStream = request.GetRequestStream();
            //postStream.Write(dataIR, 0, dataIR.Length);

            //HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //StreamReader reader = new StreamReader(response.GetResponseStream());
            //string ingresarRequerimientoResponse = reader.ReadToEnd();

            //var ingresoRequerimiento = Newtonsoft.Json.JsonConvert.DeserializeObject<IngresarRequerimientoResponse>(ingresarRequerimientoResponse, new JsonSerializerSettings
            //{
            //    NullValueHandling = NullValueHandling.Ignore
            //});
            //#endregion
            //#region Check isOK
            //if (ingresoRequerimiento.IsOK != 1)
            //{
            //    throw new System.Exception(ingresoRequerimiento.detallecreacionrequerimiento);
            //}
            //#endregion
            //#endregion
            //#region Servicio Actualización

            //#region Set Parameter

            //var rAc = new ActualizaFactibilidadRootObject();
            //rAc.Request = new List<ActualizaFactibilidadRequest>();
            //// TODO: agregar parámetros
            //var actFact = new ActualizaFactibilidadRequest()
            //{
            //    NumeroRequerimiento = ingresoRequerimiento.N_CASO,
            //    NumeroFactibilidad = ingresoSolicitud.Numero_Solicitud,
            //    EstadoSolicitudFactibilidad = "Digitada"
            //};

            //string jsonParAc = JsonConvert.SerializeObject(rAc);

            //byte[] dataAc = UTF8Encoding.UTF8.GetBytes(jsonParAc);

            //#endregion
            //#region Llama Servicio

            //HttpWebRequest requestAc;
            //var servicioAc = urlServicio + "/SINC_ACTUALIZACION_SOLFACTIBILIDAD";
            //requestAc = WebRequest.Create(servicio) as HttpWebRequest;
            //requestAc.Timeout = 10 * 1000;
            //requestAc.Method = "POST";
            //requestAc.ContentLength = dataAc.Length;
            //requestAc.ContentType = "application/json";

            //Stream postStreamAc = requestAc.GetRequestStream();
            //postStream.Write(dataAc, 0, dataAc.Length);

            //HttpWebResponse responseAc = requestAc.GetResponse() as HttpWebResponse;
            //StreamReader readerAc = new StreamReader(response.GetResponseStream());
            //string actualizarFactResponse = reader.ReadToEnd();

            //var actualizarFact = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ActualizaFactibilidadResponse>>(actualizarFactResponse, new JsonSerializerSettings
            //{
            //    NullValueHandling = NullValueHandling.Ignore
            //});
            //#endregion
            //#endregion
            #endregion

            #region Set objStatus
            objStatus = new Status();
            RegistrarSolicitudFactibilidad20 = new RegistrarSolicitudFactibilidad20();
            RegistrarSolicitudFactibilidad20.IDSolicitud = ingresoSolicitud.ID_Solicitud;//p_id_solicitud.Value.ToString();
            RegistrarSolicitudFactibilidad20.NumeroSolicitud = ingresoSolicitud.Numero_Solicitud;//p_num_solicitud.Value.ToString();

            arrfact.Add(RegistrarSolicitudFactibilidad20);


            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = ingresoSolicitud.Mensaje;
            #endregion
            #region Set objModificarRegistroClienteResult
            objRegistrarSolicitudFactibilidadResult.Status = objStatus;
            objRegistrarSolicitudFactibilidadResult.RegistrarSolicitudFactibilidad20 = (RegistrarSolicitudFactibilidad20[])arrfact.ToArray(typeof(RegistrarSolicitudFactibilidad20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarSolicitudFactibilidadResult, 83), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistrarSolicitudFactibilidadResult;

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
                #region Set objDesuscribirBoletaOnlineResult
                objRegistrarSolicitudFactibilidadResult.Status = objStatus;
                objRegistrarSolicitudFactibilidadResult.RegistrarSolicitudFactibilidad20 = null;

                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarSolicitudFactibilidadResult, 83), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistrarSolicitudFactibilidadResult;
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

    #endregion

    #region IngresarArchivosSolicitudSINC

    [WebMethod(Description = "Metodo que permite ingresar archivos adjuntos a solicitudes SINC para sitios web 2.0")]
    public IngresoArchivosSolicitud IngresarArchivosSolicitudSINC(string Usuario,
                                                                string Password,
                                                                int Rut,
                                                                string IDSolicitud,
                                                                string NombreArchivo,
                                                                string Archivo)
    {
        return SINC.ArchivoAdjunto.Ingresar(Usuario,
                                            Password,
                                            Rut,
                                            IDSolicitud,
                                            NombreArchivo,
                                            Archivo);
    }

    #endregion

    #region DATOS SOLICITANTE SINC

    [WebMethod(Description = "Metodo que retorna  consulta respuesta requerimiento en VENPRO para Sitios web 2.0")]
    public datossolicitantesincdos DatosSolicitanteSINC(string Usuario,
                                                        string Password,
                                                        string Rut)
    {
        #region Declaration
        OracleConnection myConnection = null;
        datossolicitantesincdos objdatossolicitantesincResult = new datossolicitantesincdos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        datossolicitante20 objdatossolicitante;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "DATOSSOLICITANTESINC20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SINC.DATOSSOLICITANTE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion

            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.Number);
            p_rut.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;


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
                objdatossolicitante = new datossolicitante20();


                objdatossolicitante.id = dr["ID"].ToString();
                objdatossolicitante.rut = dr["RUT"].ToString();
                objdatossolicitante.nombre = dr["NOMBRE"].ToString();
                objdatossolicitante.email = dr["EMAIL"].ToString();
                objdatossolicitante.telefono = dr["TELEFONO"].ToString();
                objdatossolicitante.direccion = dr["DIRECCION"].ToString();
                objdatossolicitante.telefono_celular = dr["TELEFONO_CELULAR"].ToString();

                arrComunas.Add(objdatossolicitante);
            }
            #endregion
            #region Set objListadoDocumentosResult
            objdatossolicitantesincResult.Status = objStatus;
            objdatossolicitantesincResult.datossolicitante20 = (datossolicitante20[])arrComunas.ToArray(typeof(datossolicitante20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objdatossolicitantesincResult, 80), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objdatossolicitantesincResult;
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
                #region Set objLeeComunasResult
                objdatossolicitantesincResult.Status = objStatus;
                objdatossolicitantesincResult.datossolicitante20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objdatossolicitantesincResult, 80), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objdatossolicitantesincResult;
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

    #endregion

    #region CONSULTA SINTOMAS
    [WebMethod(Description = "Método que recupera los síntomas")]
    public SintomasResult ConsultaSintomas(string Usuario,
                                            string Password,
                                            string sintomaId)
    {
        #region Declaration
        SintomasResult sintomasResult = new SintomasResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaSintomas", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion
            #region Set Parameter

            //var r = new SintomaRootObject();
            //r.Request = new SintomaRequest();
            //r.Request.Sintoma = sintomaId;

            var r = new SintomaRequest();
            r.Sintoma = sintomaId;

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes(jsonPar);

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_CONSULTA_SINTOMASWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string sintomasResponse = reader.ReadToEnd();

            var sintomas = Newtonsoft.Json.JsonConvert.DeserializeObject<SintomasResponse>(sintomasResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion

            #region Check isOK
            if (sintomas.IsOk != 1)
            {
                throw new System.Exception(sintomas.Descripcion);
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set sintomasResult
            sintomasResult.Status = objStatus;
            XmlSerializer serializer = new XmlSerializer(typeof(List<Sintoma>));
            var xmlSintomas = "<ArrayOfSintoma>" + sintomas.Sintomas + "</ArrayOfSintoma>";

            using (var stringReader = new StringReader(xmlSintomas))
            {
                sintomasResult.Sintomas = (List<Sintoma>)serializer.Deserialize(stringReader);
            }
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(sintomasResult, 95), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            #endregion
            return sintomasResult;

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
                #region Set sintomasResult
                sintomasResult.Status = objStatus;
                sintomasResult.Sintomas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(sintomasResult, 95), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return sintomasResult;
        }
        finally
        {
        }
    }

    #endregion

    #region CONSULTA COMPLEMENTOS SINTOMAS
    [WebMethod(Description = "Metodo que recupera los complementos de síntomas")]
    public ComplementosSintomaResult ConsultaComplementosSintoma(string Usuario,
                                            string Password,
                                            string sintomaId)
    {
        #region Declaration
        ComplementosSintomaResult complementosSintomaResult = new ComplementosSintomaResult();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConsultaComplementosSintoma", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion
            #region Set Parameter

            var r = new SintomaRootObject();
            r.Request = new SintomaRequest();
            r.Request.Sintoma = sintomaId;

            string jsonPar = JsonConvert.SerializeObject(r);

            byte[] data = UTF8Encoding.UTF8.GetBytes("{\"Sintoma\":" + sintomaId.ToString() + "}");

            #endregion
            #region Llama Servicio

            JObject json = new JObject();

            HttpWebRequest request;
            var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracion"].ToString();
            var servicio = urlServicio + "/SGC_CONSULTA_COMPLEMENTOSSINTOMASWEB";
            request = WebRequest.Create(servicio) as HttpWebRequest;
            request.Timeout = 120 * 1000;
            request.Method = "POST";
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            Stream postStream = request.GetRequestStream();
            postStream.Write(data, 0, data.Length);

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string sintomasResponse = reader.ReadToEnd();

            var complementosSintoma = Newtonsoft.Json.JsonConvert.DeserializeObject<ComplementosSintomaResponse>(sintomasResponse, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            #endregion
            #region Check isOK
            if (complementosSintoma.IsOk != 1)
            {
                throw new System.Exception(complementosSintoma.Descripcion);
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set sintomasResult
            complementosSintomaResult.Status = objStatus;
            XmlSerializer serializer = new XmlSerializer(typeof(List<Com_Sintoma>));
            var xmlSintomas = "<ArrayOfCom_Sintoma>" + complementosSintoma.ComplementoSintomas + "</ArrayOfCom_Sintoma>";

            using (var stringReader = new StringReader(xmlSintomas))
            {
                complementosSintomaResult.Com_Sintomas = (List<Com_Sintoma>)serializer.Deserialize(stringReader);
            }
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(complementosSintomaResult, 97), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            #endregion
            return complementosSintomaResult;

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
                #region Set complementosSintomaResult
                complementosSintomaResult.Status = objStatus;
                complementosSintomaResult.Com_Sintomas = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(complementosSintomaResult, 97), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return complementosSintomaResult;
        }
        finally
        {
        }
    }
    #endregion

    #region SOLICITUDES
    [WebMethod(Description = "Metodo hacer login usando una solicitud SINC para sitios web 2.0")]
    public SINC.LoginResponse LoginSolicitudSINC(string Usuario, string Password, SINC.LoginRequest request)
    {
        //SINC.LoginRequest request = new SINC.LoginRequest();
        //request.Usuario = "19514142";
        //request.Password = "1796728";
        return SINC.Solicitud.SolicitudLogin(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite buscar solicitudes para sitios web 2.0")]
    public SINC.DatosPaginaResponse<SINC.DatosSolicitudResultado> BuscarSolicictudSINC(string Usuario, string Password, SINC.FiltroSolicitudBusqueda filtros)
    {
        //SINC.FiltroSolicitudBusqueda filtros = new SINC.FiltroSolicitudBusqueda() { AccessToken = "13uTLV64AwLaM5i0CvjBnJOPaizfkEJWKWFVqFJvRJk=", EmpresaId = 9, Rut = 1, TipoId = -1, EstadoId = -1, PaginaNumero = 1, PaginaTamano = 100 };
        return SINC.Solicitud.Buscar(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite obtener una solicitud para sitios web 2.0")]
    public SINC.DatoResponse<SINC.DatosSolicitud> DatosSolicictudSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //SINC.FiltroBusqueda filtros = new SINC.FiltroBusqueda() { Id= 178710 };
        return SINC.Solicitud.DatosSolicitud(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite obtener los planos de una solicitud para sitios web 2.0")]
    public SINC.DatosResponse<SINC.ArchivoPlano> PlanosSolicictudSINC(string Usuario, string Password, SINC.FiltroBusqueda filtro)
    {
        //SINC.FiltroBusqueda filtros = new SINC.FiltroBusqueda() { Id= 178650 };
        return SINC.Solicitud.SolicitudPlanos(Usuario, Password, filtro);
    }
    [WebMethod(Description = "Metodo que permite buscar Contratista para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosResultadoContratistaBusqueda> BuscarContratistaSINC(string Usuario, string Password, SINC.FiltrosContratistaBusqueda filtros)
    {
        //SINC.FiltrosContratistaBusqueda filtros = new SINC.FiltrosContratistaBusqueda() { CategoriaId = 1, EmpresaId = 1 } ;
        return SINC.Contratista.Buscar(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite listar Contratista para sitios web 2.0")]
    public SINC.DatosPaginaResponse<SINC.DatosContratistaListarResultado> ListarContratistaSINC(string Usuario, string Password, SINC.FiltroContratistaListar filtros)
    {
        return SINC.Contratista.Listar(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar Proyectista para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosResultadoProyectistaBusqueda> BuscarProyectistaSINC(string Usuario, string Password, SINC.FiltrosProyectistaBusqueda filtros)
    {
        //SINC.FiltrosProyectistaBusqueda filtros = new SINC.FiltrosProyectistaBusqueda();
        //filtros.EmpresaId = 9;
        //filtros.Rut = 19345605;
        return SINC.Proyectista.Buscar(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite listar tipo proyecto para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosTipo> ListarTipoProyectoSINC(string Usuario, string Password)
    {
        return SINC.Solicitud.ListarTipoProyecto(Usuario, Password);
    }
    [WebMethod(Description = "Metodo que permite listar tipo proyecto para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosTipo> ListarSolicitanteLocalidadesSINC(string Usuario, string Password, int Rut, int EmpresaId)
    {
        return SINC.Solicitud.ListarSolicitanteLocalidades(Usuario, Password, Rut, EmpresaId);
    }
    [WebMethod(Description = "Metodo que permite buscar factibilidad para sitios web 2.0")]
    public SINC.DatoResponse<SINC.DatosResultadoFactibilidad> BuscarFactibilidadSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //SINC.FiltroBusqueda filtros = new SINC.FiltroBusqueda() { Numero = "F-2019-0014" };
        return SINC.Solicitud.BuscarFactibilidad(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar revision de proyecto para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosResultadoRevision> BuscarRevisionSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //SINC.FiltroBusqueda filtros = new SINC.FiltroBusqueda() { EmpresaId = 12, Numero = "32777" };
        return SINC.Solicitud.BuscarRevision(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.DatosResultadoProyecto> BuscarProyectoSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //var filtros = new SINC.FiltroBusqueda() { Id = 123 };
        return SINC.Solicitud.BuscarProyecto(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar obra para sitios web 2.0")]
    public SINC.DatoResponse<SINC.DatosResultadoObra> BuscarObraSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //SINC.FiltroBusqueda filtros = new SINC.FiltroBusqueda() { Id= 22359 };
        return SINC.Solicitud.BuscarObra(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar solicitante para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitanteDatos> BuscarSolicitanteSINC(string Usuario, string Password, SINC.FiltrosSolicitanteBusqueda filtros)
    {
        //SINC.FiltrosSolicitanteBusqueda filtros = new SINC.FiltrosSolicitanteBusqueda() { Rut = 19514142 };
        return SINC.Solicitud.BuscarSolicitante(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite obtener la config. de adjuntos de una solicitud - sistema SINC")]
    public SINC.ListarSolicitudAdjuntoConfigResponse AdjuntosConfigSolicitudSINC(string Usuario, string Password, int empresaId, int tipoId, int SolId)
    {
        return SINC.Solicitud.ListarSolicitudAdjuntosConfig(Usuario, Password, empresaId, tipoId, SolId);
    }
    [WebMethod(Description = "Metodo que permite obtener los adjuntos de una solicitud - sistema SINC")]
    public SINC.ListarSolicitudAdjuntosResponse AdjuntosSolicitudSINC(string Usuario, string Password, int empresaId, int SolId)
    {
        return SINC.Solicitud.ListarSolicitudAdjuntos(Usuario, Password, empresaId, SolId);
    }
    [WebMethod(Description = "Metodo que permite obtener la config. de adjuntos de un motivo de reconsideracion - sistema SINC")]
    public SINC.ListarMotivoAdjuntoConfigResponse AdjuntosConfigMotivoReconsideracionSINC(string Usuario, string Password, int empresaId, int tipoId, int solId)
    {
        return SINC.Solicitud.ListarMotivoAdjuntosConfig(Usuario, Password, empresaId, tipoId, solId);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Ingreso y Revision de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarIngresoRevisionProyectoSINC(string Usuario, string Password, SINC.SolicitudIngresoRevisionProyectoRequest request)
    {
        //SINC.SolicitudIngresoRevisionProyectoRequest request = new SINC.SolicitudIngresoRevisionProyectoRequest() { EmpresaId = 9, Comentario = "Comentario", ProyectistaId = 3919, ProyectoNombre = "PÚBLICO AP", ProyectoTipoId = 2, FactibilidadId = 71223 };
        //request.Solicitante = new SINC.SolicitanteDatos() { EsEmpresa = false, Rut = 19049890, Dv = "5", Email= "victor@gmail.com", Nombre = "Victor", ApellidoMat = "", ApellidoPat = "Vivallo", Calle = "1", NroMunicipal = "123", ComunaId = 580, CiudadId = 440 };

        return SINC.Solicitud.IngresoRevisionProyecto(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar solicitud de Ingreso y Revision de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarIngresoRevisionProyectoSINC(string Usuario, string Password, SINC.SolicitudIngresoRevisionProyectoRequest request)
    {
        //SINC.SolicitudIngresoRevisionProyectoRequest request = new SINC.SolicitudIngresoRevisionProyectoRequest() { EmpresaId = 9, Comentario = "Comentario", ProyectistaId = 3919, ProyectoNombre = "PÚBLICO AP", ProyectoTipoId = 2, FactibilidadId = 71223 };
        //request.Solicitante = new SINC.SolicitanteDatos() { EsEmpresa = false, Rut = 19049890, Dv = "5", Email= "victor@gmail.com", Nombre = "Victor", ApellidoMat = "", ApellidoPat = "Vivallo", Calle = "1", NroMunicipal = "123", ComunaId = 580, CiudadId = 440 };

        return SINC.Solicitud.IngresoRevisionProyecto(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Revision de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarRevisionProyectoSINC(string Usuario, string Password, SINC.SolicitudRevisionProyectoRequest request)
    {
        return SINC.Solicitud.RevisionProyecto(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar de Revision de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarRevisionProyectoSINC(string Usuario, string Password, SINC.SolicitudRevisionProyectoRequest request)
    {
        return SINC.Solicitud.RevisionProyecto(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Reconsideracion de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarReconsideracionProyectoSINC(string Usuario, string Password, SINC.SolicitudReconsideracionProyectoRequest request)
    {
        return SINC.Solicitud.ReconsideracionProyecto(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar solicitud de Reconsideracion de Proyecto para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarReconsideracionProyectoSINC(string Usuario, string Password, SINC.SolicitudReconsideracionProyectoRequest request)
    {
        return SINC.Solicitud.ReconsideracionProyecto(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Factibilidad para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarFactibilidadSINC(string Usuario, string Password, SINC.SolicitudFactibilidadRequest request)
    {
        return SINC.Solicitud.Factibilidad(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar solicitud de Factibilidad para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarFactibilidadSINC(string Usuario, string Password, SINC.SolicitudFactibilidadRequest request)
    {
        return SINC.Solicitud.Factibilidad(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Asignacion ITO para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarAsignacionITOSINC(string Usuario, string Password, SINC.SolicitudAsignacionITORequest request)
    {
        return SINC.Solicitud.AsignacionITO(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar solicitud de Asignacion ITO para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarAsignacionITOSINC(string Usuario, string Password, SINC.SolicitudAsignacionITORequest request)
    {
        return SINC.Solicitud.AsignacionITO(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite ingresar solicitud de Recepcion de Obra para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudRegistrarRecepcionObraSINC(string Usuario, string Password, SINC.SolicitudRecepcionObraRequest request)
    {
        return SINC.Solicitud.RecepcionObra(Usuario, Password, request, false);
    }
    [WebMethod(Description = "Metodo que permite modificar solicitud de Recepcion de Obra para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudResponse> SolicitudModificarRecepcionObraSINC(string Usuario, string Password, SINC.SolicitudRecepcionObraRequest request)
    {
        return SINC.Solicitud.RecepcionObra(Usuario, Password, request, true);
    }
    [WebMethod(Description = "Metodo que permite buscar proyectista para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosProyectistaRevision> ProyectistaRevisionesSINC(string Usuario, string Password, SINC.FiltroBusqueda filtros)
    {
        //SINC.FiltrosSolicitanteBusqueda filtros = new SINC.FiltrosSolicitanteBusqueda() { Rut = "7637535" };
        return SINC.Solicitud.ProyectistaRevisiones(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite registrar inspeccion para sitios web 2.0")]
    public SINC.DatoResponse<SINC.InspeccionObraResponse> InspeccionRegistroSINC(string Usuario, string Password, SINC.InspeccionObraRegistroRequest request)
    {
        return SINC.Solicitud.InspeccionObraRegistro(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite modificar inspeccion para sitios web 2.0")]
    public SINC.DatoResponse<SINC.InspeccionObraResponse> InspeccionModificarSINC(string Usuario, string Password, SINC.InspeccionObraModificarRequest request)
    {
        return SINC.Solicitud.InspeccionObraModificar(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite reagendar inspeccion para sitios web 2.0")]
    public SINC.DatoResponse<SINC.InspeccionObraResponse> InspeccionReagendarSINC(string Usuario, string Password, SINC.InspeccionObraReagendarRequest request)
    {
        return SINC.Solicitud.InspeccionObraReagendar(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite dejar la obra para recepcion para sitios web 2.0")]
    public SINC.DatoResponse ObraParaRecepcionSINC(string Usuario, string Password, SINC.ParaRecepcionObraRequest request)
    {
        return SINC.Ito.ObraParaRecepcion(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite las fecha se inspecciones sitios web 2.0")]
    public SINC.DatosResponse<string> InspeccionFechasSINC(string Usuario, string Password)
    {
        return SINC.Solicitud.InspeccionFechas(Usuario, Password, false);
    }
    [WebMethod(Description = "Metodo que permite las fecha se inspecciones sitios web 2.0")]
    public SINC.DatosResponse<string> InspeccionFechasDesdeHoySINC(string Usuario, string Password)
    {
        return SINC.Solicitud.InspeccionFechas(Usuario, Password, true);
    }
    [WebMethod(Description = "Metodo que permite registrar sol. de corte para sitios web 2.0")]
    public SINC.DatoResponse<SINC.SolicitudCorteRegistroResponse> SolicitudCorteRegistroSINC(string Usuario, string Password, SINC.SolicitudCorteRegistroRequest request)
    {
        return SINC.Solicitud.SolicitudCorteRegistro(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite ingresar un campo adjunto a una solicitud de corte - sistema SINC")]
    public SINC.DatoResponse AgregarAdjuntoSolicitudCorteSINC(string Usuario, string Password, SINC.SolicitudCorteDatosAdjunto request)
    {
        return SINC.Solicitud.SolicitudCorteAgregarAdjunto(Usuario, Password, request);
    }
    #endregion

    #region ITO
    [WebMethod(Description = "Login usando por un ito SINC para sitios web 2.0")]
    public SINC.LoginResponseIto LoginItoSINC(string Usuario, string Password, SINC.LoginRequest request)
    {
        //SINC.LoginRequest request = new SINC.LoginRequest();
        //request.Usuario = "8150782-1";
        //request.Password = "8150782";
        return SINC.Ito.ITOLogin(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite buscar obras de un Ito para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosListarObraResultado> ListarObrasItoSINC(string Usuario, string Password, SINC.FiltroObraBusqueda filtros)
    {
        //SINC.FiltroObraBusqueda filtros = new SINC.FiltroObraBusqueda() { AccessToken= "ODE1MDc4Mi0xfDgxNTA3ODJ8NjM3ODQ3ODAzMTAxNjk1ODIz", EmpresaId = 9, Rut= 11988432, Desde="05/04/2021", Hasta="05/05/2021" };
        return SINC.Ito.ListarObras(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite buscar inspecciones para un Ito para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosListarInsResultado> ListarInspeccionesItoSINC(string Usuario, string Password, SINC.FiltroInsBusqueda filtros)
    {
        return SINC.Ito.ListarIns(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que permite aprobar/rechazar una inspeccion de un Ito para sitios web 2.0")]
    public SINC.DatoResponse AprobarInspeccionItoSINC(string Usuario, string Password, SINC.AprobarInsRequest request)
    {
        return SINC.Ito.AprobarIns(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que permite agregar un comentario a una inspeccion de un Ito para sitios web 2.0")]
    public SINC.DatoResponse ComentarioInspeccionItoSINC(string Usuario, string Password, SINC.ComentarioInsRequest request)
    {
        return SINC.Ito.ComentarioIns(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que buscar los adjuntos de una inspeccion de un Ito para sitios web 2.0")]
    public SINC.DatosResponse<SINC.DatosListarInsAdjuntoResultado> ListarAdjuntoInspeccionItoSINC(string Usuario, string Password, SINC.FiltroInsAdjuntoBusqueda filtros)
    {
        return SINC.Ito.ListarAdjuntos(Usuario, Password, filtros);
    }
    [WebMethod(Description = "Metodo que agregar un adjunto a una inspeccion de un Ito para sitios web 2.0")]
    public SINC.DatoResponse AgregarAdjuntoInspeccionItoSINC(string Usuario, string Password, SINC.AgregarAdjuntoRequest request)
    {
        return SINC.Ito.AgregarAdjunto(Usuario, Password, request);
    }
    [WebMethod(Description = "Metodo que elimina un adjunto de una inspeccion de un Ito para sitios web 2.0")]
    public SINC.DatoResponse EliminarAdjuntoInspeccionItoSINC(string Usuario, string Password, SINC.EliminarAdjuntoRequest request)
    {
        return SINC.Ito.EliminarAdjunto(Usuario, Password, request);
    }
    #endregion

    #endregion

    #region METODOS VENPRO

    #region VALIDAR PROVEEDOR VENPRO

    [WebMethod(Description = "Metodo que permite Validar proveedor para VENPRO para sitios web 2.0")]
    public ValidarProveedordos ValidarProveedorVENPRO(string Usuario,
                                                                     string Password,
                                                                     string Rut,
                                                                     string Clave
                                                                     )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ValidarProveedordos objValidarProveedorResult = new ValidarProveedordos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.SP_VALIDARPROVEEDOR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 20);
            OracleParameter p_clave = cmd.Parameters.Add("p_clave", OracleType.VarChar, 20);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

            p_rut.Direction = ParameterDirection.Input;
            p_clave.Direction = ParameterDirection.Input;

            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_clave.Value = Clave;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objValidarProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarProveedorResult, 73), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objValidarProveedorResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDesuscribirBoletaOnlineResult
            objValidarProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objValidarProveedorResult, 73), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objValidarProveedorResult;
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

    #endregion

    #region LISTADO EMPRESAS VENPRO

    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public ListadoEmpresasVenpro EmpresasVENPRO20(string Usuario,
                                                  string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListadoEmpresasVenpro obListadoEmpresasResult = new ListadoEmpresasVenpro();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListadoEmpresasVenpro20 objListadoEmpresas;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.LIST_DROP_EMP";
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
            while (dr.Read())
            {
                objListadoEmpresas = new ListadoEmpresasVenpro20();
                objListadoEmpresas.ID = dr["ID"].ToString();
                objListadoEmpresas.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objListadoEmpresas);
            }
            #endregion
            #region Set objLeeComunasResult
            obListadoEmpresasResult.Status = objStatus;
            obListadoEmpresasResult.ListadoEmpresasVenpro20 = (ListadoEmpresasVenpro20[])arrComunas.ToArray(typeof(ListadoEmpresasVenpro20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(obListadoEmpresasResult, 68), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return obListadoEmpresasResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            obListadoEmpresasResult.Status = objStatus;
            obListadoEmpresasResult.ListadoEmpresasVenpro20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(obListadoEmpresasResult, 68), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return obListadoEmpresasResult;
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

    #endregion

    #region 	EstadosDeRequerimientoVENPRO
    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public ListadoEstReqVenpro EstadosDeRequerimientoVENPRO(string Usuario,
                                                             string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListadoEstReqVenpro objListadoEstReqVenResult = new ListadoEstReqVenpro();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListadoEstReqVenpro20 objListadoEstReqVenpro;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.get_estado_requerimientos";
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
            while (dr.Read())
            {
                objListadoEstReqVenpro = new ListadoEstReqVenpro20();
                objListadoEstReqVenpro.ID = dr["ID"].ToString();
                objListadoEstReqVenpro.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objListadoEstReqVenpro);
            }
            #endregion
            #region Set objLeeComunasResult
            objListadoEstReqVenResult.Status = objStatus;
            objListadoEstReqVenResult.ListadoEstReqVenpro20 = (ListadoEstReqVenpro20[])arrComunas.ToArray(typeof(ListadoEstReqVenpro20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoEstReqVenResult, 69), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListadoEstReqVenResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objListadoEstReqVenResult.Status = objStatus;
            objListadoEstReqVenResult.ListadoEstReqVenpro20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoEstReqVenResult, 69), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objListadoEstReqVenResult;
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

    #endregion

    #region  	TiposDeRequerimientoVENPRO

    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public ListadoTipoReqVenpro TiposDeRequerimientoVENPRO20(string Usuario,
                                                             string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListadoTipoReqVenpro objListadoTipoReqVenproResult = new ListadoTipoReqVenpro();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListadoTipoReqVenpro20 objListadoTipoReqVenpro;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.GET_TIPO_REQUERIMIENTOS";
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
            while (dr.Read())
            {
                objListadoTipoReqVenpro = new ListadoTipoReqVenpro20();
                objListadoTipoReqVenpro.ID = dr["ID"].ToString();
                objListadoTipoReqVenpro.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objListadoTipoReqVenpro);
            }
            #endregion
            #region Set objLeeComunasResult
            objListadoTipoReqVenproResult.Status = objStatus;
            objListadoTipoReqVenproResult.ListadoTipoReqVenpro20 = (ListadoTipoReqVenpro20[])arrComunas.ToArray(typeof(ListadoTipoReqVenpro20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoTipoReqVenproResult, 70), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListadoTipoReqVenproResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objListadoTipoReqVenproResult.Status = objStatus;
            objListadoTipoReqVenproResult.ListadoTipoReqVenpro20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoTipoReqVenproResult, 70), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objListadoTipoReqVenproResult;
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

    #endregion

    #region  ListarCalendarioDePagoVENPRO

    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public ListCalendarioPagoVenpro ListarCalendarioDePagoVENPRO(string Usuario,
                                                                 string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListCalendarioPagoVenpro objListCalendarioPagoVenproResult = new ListCalendarioPagoVenpro();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListCalendarioPagoVenpro20 objListCalendarioPagoVenpro20;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.LISTAR_CALENDARIO_PAGOS";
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
            while (dr.Read())
            {
                objListCalendarioPagoVenpro20 = new ListCalendarioPagoVenpro20();
                objListCalendarioPagoVenpro20.FECHA_ESTIMADA = dr["fecha_pago_estimada"].ToString();
                arrComunas.Add(objListCalendarioPagoVenpro20);
            }
            #endregion
            #region Set objLeeComunasResult
            objListCalendarioPagoVenproResult.Status = objStatus;
            objListCalendarioPagoVenproResult.ListCalendarioPagoVenpro20 = (ListCalendarioPagoVenpro20[])arrComunas.ToArray(typeof(ListCalendarioPagoVenpro20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListCalendarioPagoVenproResult, 71), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListCalendarioPagoVenproResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objListCalendarioPagoVenproResult.Status = objStatus;
            objListCalendarioPagoVenproResult.ListCalendarioPagoVenpro20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListCalendarioPagoVenproResult, 71), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objListCalendarioPagoVenproResult;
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

    #endregion

    #region  ConsultarDatosEmpresaVENPRO

    [WebMethod(Description = "Metodo que permite Consultar los datos Comunas existentes para Sitios web 2.0")]
    public ConsultaDatosEmpVenpro ConsultarDatosEmpresaVENPRO(string Usuario,
                                                              string Password,
                                                              string Rut)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultaDatosEmpVenpro objConsultaDatosEmpVenproResult = new ConsultaDatosEmpVenpro();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ConsultaDatosEmpVenpro20 objConsultaDatosEmpVenpro20;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "LeeComunas", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.CONSULTA_DATOS_EMPRESA";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;

            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            p_rut.Value = Rut;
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

                objConsultaDatosEmpVenpro20 = new ConsultaDatosEmpVenpro20();
                objConsultaDatosEmpVenpro20.rut = dr["RUT"].ToString();
                objConsultaDatosEmpVenpro20.nombre = dr["NOMBRE"].ToString();
                objConsultaDatosEmpVenpro20.direccion = dr["DIRECCION"].ToString();
                objConsultaDatosEmpVenpro20.fono = dr["FONO"].ToString();
                objConsultaDatosEmpVenpro20.mail = dr["MAIL"].ToString();
                objConsultaDatosEmpVenpro20.formapago = dr["FORMAPAGO"].ToString();
                objConsultaDatosEmpVenpro20.cuentacorriente = dr["CUENTACORRIENTE"].ToString();
                objConsultaDatosEmpVenpro20.banco = dr["BANCO"].ToString();
                arrComunas.Add(objConsultaDatosEmpVenpro20);

            }
            #endregion
            #region Set objLeeComunasResult
            objConsultaDatosEmpVenproResult.Status = objStatus;
            objConsultaDatosEmpVenproResult.ConsultaDatosEmpVenpro20 = (ConsultaDatosEmpVenpro20[])arrComunas.ToArray(typeof(ConsultaDatosEmpVenpro20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosEmpVenproResult, 72), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaDatosEmpVenproResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objConsultaDatosEmpVenproResult.Status = objStatus;
            objConsultaDatosEmpVenproResult.ConsultaDatosEmpVenpro20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaDatosEmpVenproResult, 72), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objConsultaDatosEmpVenproResult;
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

    #endregion

    #region REGISTRAR PROVEEDOR VENPRO

    [WebMethod(Description = "Metodo que permite ingresar cliente VENPRO para sitios web 2.0")]
    public IngresoProveedordos RegistrarProveedorVENPRO(string Usuario,
                                                        string Password,
                                                        string Rut,
                                                        string Clave,
                                                        string Nombre,
                                                        string Apellidos,
                                                        string Email,
                                                        string Factura
                                                          )
    {
        #region Declaration
        OracleConnection myConnection = null;
        IngresoProveedordos objIngresoProveedorResult = new IngresoProveedordos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.SP_ING_PROVEEDOR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 20);
            OracleParameter p_clave = cmd.Parameters.Add("p_clave", OracleType.VarChar, 20);
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 20);
            OracleParameter p_apellido = cmd.Parameters.Add("p_apellido", OracleType.VarChar, 20);
            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 20);
            OracleParameter p_factura = cmd.Parameters.Add("p_factura", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

            p_rut.Direction = ParameterDirection.Input;
            p_clave.Direction = ParameterDirection.Input;
            p_nombre.Direction = ParameterDirection.Input;
            p_apellido.Direction = ParameterDirection.Input;
            p_email.Direction = ParameterDirection.Input;
            p_factura.Direction = ParameterDirection.Input;


            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_clave.Value = Clave;
            p_nombre.Value = Nombre;
            p_apellido.Value = Apellidos;
            p_email.Value = Email;
            p_factura.Value = Factura;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objIngresoProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoProveedorResult, 74), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresoProveedorResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDesuscribirBoletaOnlineResult
            objIngresoProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresoProveedorResult, 74), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objIngresoProveedorResult;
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

    #endregion

    #region MODIFICA PROVEEDOR VENPRO

    [WebMethod(Description = "Metodo que permite modificar cliente VENPRO para sitios web 2.0")]
    public ModificaProveedordos ModificarDatosUsuarioVENPRO(string Usuario,
                                                             string Password,
                                                             string Rut,
                                                             string Clave,
                                                             string Nombre,
                                                             string Apellidos,
                                                             string Email
                                                          )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ModificaProveedordos objModificaProveedorResult = new ModificaProveedordos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.SP_MODIFICAR_PROVEEDOR";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.Number);
            OracleParameter p_password = cmd.Parameters.Add("p_password", OracleType.VarChar, 20);
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 20);
            OracleParameter p_apellido = cmd.Parameters.Add("p_apellido", OracleType.VarChar, 20);
            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 255);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

            p_rut.Direction = ParameterDirection.Input;
            p_nombre.Direction = ParameterDirection.Input;
            p_password.Direction = ParameterDirection.Input;
            p_apellido.Direction = ParameterDirection.Input;
            p_email.Direction = ParameterDirection.Input;


            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_password.Value = Clave;
            p_nombre.Value = Nombre;
            p_apellido.Value = Apellidos;
            p_email.Value = Email;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objModificaProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaProveedorResult, 75), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificaProveedorResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDesuscribirBoletaOnlineResult
            objModificaProveedorResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaProveedorResult, 75), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objModificaProveedorResult;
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

    #endregion

    #region LISTADO DOCUMETONOS VENPRO

    [WebMethod(Description = "Metodo que retorna listado de documentos existentes en VENPRO para Sitios web 2.0")]
    public ListadoDocumentosVenprodos ListarDocumentosDePagoVENPRO(string Usuario,
                                                                string Password,
                                                                string Rut,
                                                                string NroFactura,
                                                                string Empresa,
                                                                string Estado,
                                                                string FechaInicio,
                                                                string FechaTermino,
                                                                string NumeroPagina,
                                                                string TamanoPagina
                                                            )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListadoDocumentosVenprodos objListadoDocumentosResult = new ListadoDocumentosVenprodos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Statuslist objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListadoDocumentos20 objListadoDocumentos;
        int Total_Pagina = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListadoDocumentosVENPRO20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.LISTADODOCUMENTOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion


            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            OracleParameter p_doc = cmd.Parameters.Add("p_doc", OracleType.Number);
            p_doc.Direction = ParameterDirection.Input;
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            OracleParameter p_estado = cmd.Parameters.Add("p_estado", OracleType.VarChar, 255);
            p_estado.Direction = ParameterDirection.Input;
            OracleParameter p_finicio = cmd.Parameters.Add("p_finicio", OracleType.VarChar, 255);
            p_finicio.Direction = ParameterDirection.Input;
            OracleParameter p_ftermino = cmd.Parameters.Add("p_ftermino", OracleType.VarChar);
            p_ftermino.Direction = ParameterDirection.Input;
            OracleParameter p_tamano_pagina = cmd.Parameters.Add("p_tamano_pagina", OracleType.Number);
            p_tamano_pagina.Direction = ParameterDirection.Input;
            OracleParameter p_numero_pagina = cmd.Parameters.Add("p_numero_pagina", OracleType.Number);
            p_numero_pagina.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_doc.Value = NroFactura;
            p_empresa.Value = Empresa;
            p_estado.Value = Estado;
            p_finicio.Value = FechaInicio;
            p_ftermino.Value = FechaTermino;
            p_tamano_pagina.Value = TamanoPagina;
            p_numero_pagina.Value = NumeroPagina;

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
                objListadoDocumentos = new ListadoDocumentos20();
                objListadoDocumentos.Empresa = dr["empresa"].ToString();
                objListadoDocumentos.NroDocumento = dr["no_doc"].ToString();
                objListadoDocumentos.MontoDocumento = dr["monto_doc"].ToString();
                objListadoDocumentos.TipoDocumento = dr["tipo_doc"].ToString();
                objListadoDocumentos.EstadoDocumento = dr["estado_doc"].ToString();
                objListadoDocumentos.FechaEmision = dr["emision"].ToString();
                objListadoDocumentos.FechaRecepcion = dr["fecha_recepcion"].ToString();
                objListadoDocumentos.FechaPago = dr["fecha_pago"].ToString();
                Total_Pagina = Convert.ToInt32(dr["Total_paginas"].ToString());

                arrComunas.Add(objListadoDocumentos);
            }
            #endregion
            #region Set objListadoDocumentosResult
            objStatus.CantidadPaginas = Total_Pagina;
            objListadoDocumentosResult.Statuslist = objStatus;
            objListadoDocumentosResult.ListadoDocumentos20 = (ListadoDocumentos20[])arrComunas.ToArray(typeof(ListadoDocumentos20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoDocumentosResult, 76), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListadoDocumentosResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Statuslist();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objListadoDocumentosResult.Statuslist = objStatus;
            objListadoDocumentosResult.ListadoDocumentos20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoDocumentosResult, 76), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objListadoDocumentosResult;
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

    #endregion

    #region LISTADO REQUEERIMIENTOS VENPRO

    [WebMethod(Description = "Metodo que retorna listado de documentos existentes en VENPRO para Sitios web 2.0")]
    public ListadoRequerimientosVenprodos ListarRequerimientosVENPRO(string Usuario,
                                                                     string Password,
                                                                     string Rut,
                                                                     string Id,
                                                                     string Empresa,
                                                                        int EstadoRequerimiento,
                                                                     string FechaInicio,
                                                                     string FechaTermino,
                                                                     string NumeroPagina,
                                                                     string TamanoPagina
                                                                   )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListadoRequerimientosVenprodos objListadoRequerimientosResult = new ListadoRequerimientosVenprodos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Statuslist objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ListadoRequerimientos20 objListadoDocumentos;
        int Total_Pagina = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListadoRequerimientosVENPRO20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.LISTADOREQUERIMIENTOS";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion





            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id = cmd.Parameters.Add("p_id", OracleType.VarChar, 255);
            p_id.Direction = ParameterDirection.Input;
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;

            OracleParameter p_estado = cmd.Parameters.Add("p_estado", OracleType.Number);
            p_empresa.Direction = ParameterDirection.Input;
            OracleParameter p_finicio = cmd.Parameters.Add("p_fecha_inicio", OracleType.VarChar, 255);
            p_finicio.Direction = ParameterDirection.Input;
            OracleParameter p_ftermino = cmd.Parameters.Add("p_fecha_termino", OracleType.VarChar);
            p_ftermino.Direction = ParameterDirection.Input;
            OracleParameter p_tamano_pagina = cmd.Parameters.Add("p_tamano_pagina", OracleType.Number);
            p_tamano_pagina.Direction = ParameterDirection.Input;
            OracleParameter p_numero_pagina = cmd.Parameters.Add("p_numero_pagina", OracleType.Number);
            p_numero_pagina.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_id.Value = Id;
            p_empresa.Value = Empresa;
            p_estado.Value = EstadoRequerimiento;
            p_finicio.Value = FechaInicio;
            p_ftermino.Value = FechaTermino;
            p_tamano_pagina.Value = TamanoPagina;
            p_numero_pagina.Value = NumeroPagina;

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
                objListadoDocumentos = new ListadoRequerimientos20();
                objListadoDocumentos.empresa = dr["empresa"].ToString();
                objListadoDocumentos.Id = dr["ID"].ToString();
                objListadoDocumentos.fecha_ingreso = dr["fecha_ingreso"].ToString();
                objListadoDocumentos.fecha_respuesta = dr["fecha_respuesta"].ToString();
                objListadoDocumentos.estado = dr["estado"].ToString();
                objListadoDocumentos.tipo = dr["tipo"].ToString();
                Total_Pagina = Convert.ToInt32(dr["Total_paginas"].ToString());

                arrComunas.Add(objListadoDocumentos);
            }
            #endregion
            #region Set objListadoDocumentosResult
            objStatus.CantidadPaginas = Total_Pagina;
            objListadoRequerimientosResult.Statuslist = objStatus;
            objListadoRequerimientosResult.ListadoDocumentos20 = (ListadoRequerimientos20[])arrComunas.ToArray(typeof(ListadoRequerimientos20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoRequerimientosResult, 77), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListadoRequerimientosResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Statuslist();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objListadoRequerimientosResult.Statuslist = objStatus;
            objListadoRequerimientosResult.ListadoDocumentos20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objListadoRequerimientosResult, 77), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objListadoRequerimientosResult;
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

    #endregion

    #region OBTIENE  PROVEEDOR REGISTRADO

    [WebMethod(Description = "Metodo que retorna datos del proveedor existentes en VENPRO para Sitios web 2.0")]
    public ObtieneProveedorRegistradoVenprodos ConsultarDatosUsuarioVENPRO(string Usuario,
                                                                           string Password,
                                                                           string Rut
                                                                           )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ObtieneProveedorRegistradoVenprodos objObtieneProveedorRegistradoResult = new ObtieneProveedorRegistradoVenprodos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ObtieneProveedorRegistrado20 objObtieneProveedorRegistrado;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ObtieneProveedorRegistradoVENPRO20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.sp_obt_proveedor";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion

            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;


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
                objObtieneProveedorRegistrado = new ObtieneProveedorRegistrado20();
                objObtieneProveedorRegistrado.rut = dr["rut"].ToString();
                objObtieneProveedorRegistrado.clave = dr["clave"].ToString();
                objObtieneProveedorRegistrado.nombre = dr["nombre"].ToString();
                objObtieneProveedorRegistrado.apellido = dr["apellido"].ToString();
                objObtieneProveedorRegistrado.email = dr["email"].ToString();

                arrComunas.Add(objObtieneProveedorRegistrado);
            }
            #endregion
            #region Set objListadoDocumentosResult
            objObtieneProveedorRegistradoResult.Status = objStatus;
            objObtieneProveedorRegistradoResult.ObtieneProveedorRegistrado20 = (ObtieneProveedorRegistrado20[])arrComunas.ToArray(typeof(ObtieneProveedorRegistrado20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objObtieneProveedorRegistradoResult, 78), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objObtieneProveedorRegistradoResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objObtieneProveedorRegistradoResult.Status = objStatus;
            objObtieneProveedorRegistradoResult.ObtieneProveedorRegistrado20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objObtieneProveedorRegistradoResult, 78), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objObtieneProveedorRegistradoResult;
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

    #endregion

    #region CONSULTA RESPUESTA REQUERIMIENTO

    [WebMethod(Description = "Metodo que retorna  consulta respuesta requerimiento en VENPRO para Sitios web 2.0")]
    public obtieneresprrequerimientoVenprodos ConsultarRespuestaRequerimientoVENPRO(string Usuario, string Password, int ID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        obtieneresprrequerimientoVenprodos objobtieneresprrequerimientoResult = new obtieneresprrequerimientoVenprodos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        obtieneresprrequerimiento20 objobtieneresprrequerimiento;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "objobtieneresprrequerimientoResult", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.OBTIENE_RESPUESTA_REQ";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion

            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id = cmd.Parameters.Add("p_id", OracleType.Number);
            p_id.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_id.Value = ID;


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
                objobtieneresprrequerimiento = new obtieneresprrequerimiento20();

                objobtieneresprrequerimiento.id = dr["id"].ToString();
                objobtieneresprrequerimiento.rut = dr["rut"].ToString();
                objobtieneresprrequerimiento.fecha_ingreso = dr["fecha_ingreso"].ToString();
                objobtieneresprrequerimiento.fecha_respuesta = dr["fecha_respuesta"].ToString();
                objobtieneresprrequerimiento.tipo = dr["tipo"].ToString();
                objobtieneresprrequerimiento.estado = dr["estado"].ToString();
                objobtieneresprrequerimiento.glosa_requerimiento = dr["glosa_requerimiento"].ToString();
                objobtieneresprrequerimiento.glosa_respuesta = dr["glosa_respuesta"].ToString();
                objobtieneresprrequerimiento.archivo_respuesta = dr["archivo_respuesta"].ToString();

                DirectoryInfo di = new DirectoryInfo(ConfigurationManager.AppSettings["pathArchivosRespuesta"] + dr["id"].ToString());
                try
                {

                    foreach (var fi in di.GetFiles())
                    {
                        objobtieneresprrequerimiento.direccion_archivo = dr["empresa"].ToString() + "venpro/venpro/ADJUNTOS/" + dr["id"].ToString() + "/" + fi.Name;
                    }
                }
                catch (Exception ex)
                {
                    objobtieneresprrequerimiento.direccion_archivo = "";
                }



                arrComunas.Add(objobtieneresprrequerimiento);

            }
            #endregion
            #region Set objListadoDocumentosResult
            objobtieneresprrequerimientoResult.Status = objStatus;
            objobtieneresprrequerimientoResult.obtieneresprrequerimiento20 = (obtieneresprrequerimiento20[])arrComunas.ToArray(typeof(obtieneresprrequerimiento20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objobtieneresprrequerimientoResult, 79), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objobtieneresprrequerimientoResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objobtieneresprrequerimientoResult.Status = objStatus;
            objobtieneresprrequerimientoResult.obtieneresprrequerimiento20 = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objobtieneresprrequerimientoResult, 79), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objobtieneresprrequerimientoResult;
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

    #endregion

    #region REGISTRAR REQUERIMIENTO VENPRO

    [WebMethod(Description = "Metodo que permite ingresar cliente VENPRO para sitios web 2.0")]
    public RegistraRequerimientoVenprodos RegistrarRequerimientoVENPRO(string Usuario,
                                                                       string Password,
                                                                       string Rut,
                                                                       int EmpresaID,
                                                                       int TipoRequerimiento,
                                                                       string DescripcionRequerimiento
                                                                        )
    {



        #region Declaration
        OracleConnection myConnection = null;
        RegistraRequerimientoVenprodos objRegistraRequerimientoResult = new RegistraRequerimientoVenprodos();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.SP_INSERT_REQUERIMIENTO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.Number);
            OracleParameter p_glosa = cmd.Parameters.Add("p_glosa", OracleType.VarChar, 4000);
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            OracleParameter p_id_tipo_requerimiento = cmd.Parameters.Add("p_id_tipo_requerimiento", OracleType.Number);
            OracleParameter P_ID = cmd.Parameters.Add("P_ID", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);


            p_rut.Direction = ParameterDirection.Input;
            p_glosa.Direction = ParameterDirection.Input;
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_tipo_requerimiento.Direction = ParameterDirection.Input;
            P_ID.Direction = ParameterDirection.Output;

            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;
            p_glosa.Value = DescripcionRequerimiento;
            p_id_empresa.Value = EmpresaID;
            p_id_tipo_requerimiento.Value = TipoRequerimiento;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();

            #endregion
            #region Set objModificarRegistroClienteResult
            objRegistraRequerimientoResult.Status = objStatus;
            objRegistraRequerimientoResult.IdRequerimiento = P_ID.Value.ToString();
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistraRequerimientoResult, 81), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistraRequerimientoResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDesuscribirBoletaOnlineResult
            objRegistraRequerimientoResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistraRequerimientoResult, 81), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objRegistraRequerimientoResult;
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

    #endregion

    #region FormasDePagoVENPRO

    [WebMethod(Description = "Metodo que permite Consultar los Localidades sinc para Sitios web 2.0")]
    public FormasDePagoV FormasDePagoVENPRO(string Usuario,
                                                string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        FormasDePagoV objFormasDePagoVENPROResult = new FormasDePagoV();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        FormasDePago objFormasDePago;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "FormasDePagoV", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_venpro.FORMAS_PAGO";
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
            while (dr.Read())
            {
                objFormasDePago = new FormasDePago();
                objFormasDePago.ID = dr["ID"].ToString();
                objFormasDePago.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objFormasDePago);
            }
            #endregion
            #region Set objLeeComunasResult
            objFormasDePagoVENPROResult.Status = objStatus;
            objFormasDePagoVENPROResult.FormasDePago = (FormasDePago[])arrComunas.ToArray(typeof(FormasDePago));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFormasDePagoVENPROResult, 85), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objFormasDePagoVENPROResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objFormasDePagoVENPROResult.Status = objStatus;
            objFormasDePagoVENPROResult.FormasDePago = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objFormasDePagoVENPROResult, 85), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objFormasDePagoVENPROResult;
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


    #endregion

    #region ModificarDatosEmpresaVENPRO

    [WebMethod(Description = "Metodo que permite Enviar solicitud de nmodificacion de informacion de la empresa venpro  para sitios web 2.0")]
    public ModificaDatosEmpresa ModificarDatosEmpresaVENPRO(string Usuario,
                                                                       string Password,
                                                                          int EmpresaID,
                                                                       string Rut,
                                                                       string Nombre,
                                                                       string Telefono,
                                                                       string Email,
                                                                       int FormaPagoID
                                                                        )
    {



        #region Declaration
        OracleConnection myConnection = null;
        ModificaDatosEmpresa objModificaDatosEmpresaResult = new ModificaDatosEmpresa();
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ModificarRegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.MODIFICACION_EMPRESA";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            OracleParameter p_rut_empresa = cmd.Parameters.Add("p_rut_empresa", OracleType.VarChar, 4000);
            OracleParameter p_nombre_empresa = cmd.Parameters.Add("p_nombre_empresa", OracleType.VarChar, 4000);
            OracleParameter p_fono = cmd.Parameters.Add("p_fono", OracleType.VarChar, 4000);
            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar, 4000);
            OracleParameter p_form_pago_id = cmd.Parameters.Add("p_form_pago_id", OracleType.Number);

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);


            p_id_empresa.Direction = ParameterDirection.Input;
            p_rut_empresa.Direction = ParameterDirection.Input;
            p_nombre_empresa.Direction = ParameterDirection.Input;
            p_fono.Direction = ParameterDirection.Input;
            p_email.Direction = ParameterDirection.Input;
            p_form_pago_id.Direction = ParameterDirection.Input;


            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_id_empresa.Value = EmpresaID;
            p_rut_empresa.Value = Rut;
            p_nombre_empresa.Value = Nombre;
            p_fono.Value = Telefono;
            p_email.Value = Email;
            p_form_pago_id.Value = FormaPagoID;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
            #region Set objModificarRegistroClienteResult
            objModificaDatosEmpresaResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaDatosEmpresaResult, 86), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objModificaDatosEmpresaResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objDesuscribirBoletaOnlineResult
            objModificaDatosEmpresaResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objModificaDatosEmpresaResult, 86), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objModificaDatosEmpresaResult;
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

    #endregion

    #region BANCOS

    [WebMethod(Description = "Metodo que permite Consultar los Localidades sinc para Sitios web 2.0")]
    public BancosV BancosVENPRO(string Usuario,
                                                string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        BancosV objBancosVENPROResult = new BancosV();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        Bancos objBancos;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "BancosV", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_venpro.sp_obt_bancos";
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
            while (dr.Read())
            {
                objBancos = new Bancos();
                objBancos.ID = dr["ID"].ToString();
                objBancos.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objBancos);
            }
            #endregion
            #region Set objLeeComunasResult
            objBancosVENPROResult.Status = objStatus;
            objBancosVENPROResult.Bancos = (Bancos[])arrComunas.ToArray(typeof(Bancos));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objBancosVENPROResult, 101), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objBancosVENPROResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objBancosVENPROResult.Status = objStatus;
            objBancosVENPROResult.Bancos = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objBancosVENPROResult, 85), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objBancosVENPROResult;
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


    #endregion

    #region TIPO CUENTA

    [WebMethod(Description = "Metodo que permite Consultar los Localidades sinc para Sitios web 2.0")]
    public TIPOCUENTAV TipoCuentaVENPRO(string Usuario,
                                                string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        TIPOCUENTAV objTIPOCUENTAVENPROResult = new TIPOCUENTAV();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        TIPOCUENTA objTIPOCUENTA;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "TIPOCUENTAV", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_venpro.sp_obt_tipo_cuenta";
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
            while (dr.Read())
            {
                objTIPOCUENTA = new TIPOCUENTA();
                objTIPOCUENTA.ID = dr["ID"].ToString();
                objTIPOCUENTA.Descripcion = dr["DESCRIPCION"].ToString();
                arrComunas.Add(objTIPOCUENTA);
            }
            #endregion
            #region Set objLeeComunasResult
            objTIPOCUENTAVENPROResult.Status = objStatus;
            objTIPOCUENTAVENPROResult.TIPOCUENTA = (TIPOCUENTA[])arrComunas.ToArray(typeof(TIPOCUENTA));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objTIPOCUENTAVENPROResult, 102), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objTIPOCUENTAVENPROResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objLeeComunasResult
            objTIPOCUENTAVENPROResult.Status = objStatus;
            objTIPOCUENTAVENPROResult.TIPOCUENTA = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objTIPOCUENTAVENPROResult, 102), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objTIPOCUENTAVENPROResult;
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


    #endregion


    #endregion

    #endregion

    #region CONSULTA DATOS REGISTRO PROVEEDOR

    [WebMethod(Description = "Metodo que retorna datos del proveedor existentes en VENPRO para Sitios web 2.0")]
    public ConsultarDatosregistroproveedorVenprodos ConsultarDatosregistroproveedorVENPRO(string Usuario,
                                                                           string Password,
                                                                           string Rut
                                                                           )
    {
        #region Declaration
        OracleConnection myConnection = null;
        ConsultarDatosregistroproveedorVenprodos objConsultarDatosregistroproveedorResult = new ConsultarDatosregistroproveedorVenprodos();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrComunas = new ArrayList();
        ConsultarDatosregistroproveedor20 objConsultarDatosregistroproveedor20;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ObtieneProveedorRegistradoVENPRO20", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_VENPRO.sp_obt_proveedor_registrado";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion

            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("p_sal", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.VarChar, 255);
            p_rut.Direction = ParameterDirection.Input;
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            p_rut.Value = Rut;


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
                objConsultarDatosregistroproveedor20 = new ConsultarDatosregistroproveedor20();
                objConsultarDatosregistroproveedor20.clave = dr["clave"].ToString();

                arrComunas.Add(objConsultarDatosregistroproveedor20);
            }
            #endregion
            #region Set objListadoDocumentosResult
            objConsultarDatosregistroproveedorResult.Status = objStatus;
            objConsultarDatosregistroproveedorResult.ConsultarDatosregistroproveedor20 = (ConsultarDatosregistroproveedor20[])arrComunas.ToArray(typeof(ConsultarDatosregistroproveedor20));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultarDatosregistroproveedorResult, 88), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultarDatosregistroproveedorResult;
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
                #region Set objLeeComunasResult
                objConsultarDatosregistroproveedorResult.Status = objStatus;
                objConsultarDatosregistroproveedorResult.ConsultarDatosregistroproveedor20 = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultarDatosregistroproveedorResult, 88), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objConsultarDatosregistroproveedorResult;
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

    #endregion

    #region Inhibirrecargo
    [WebMethod(Description = "Metodo que permite confirmar mail a cliente registrado")]
    public InhibirRecargo Inhibirrecargo(string Usuario,
                                         string Password,
                                         int IDServicio,
                                         int IDUsuario,
                                         int IDUsuarioSolicitante,
                                         int IDEmpresa,
                                         int Accion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        InhibirRecargo objInhibirRecargoResult = new InhibirRecargo();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        string v_confirm;
        int UsuarioID = 0;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ConfirmaEmail", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.INHIBIRRECARGO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = IDServicio;

            OracleParameter p_usuario_id = cmd.Parameters.Add("p_usuario_id", OracleType.Number);
            p_usuario_id.Direction = ParameterDirection.Input;
            p_usuario_id.Value = IDUsuario;

            OracleParameter p_usuario_solicitante_id = cmd.Parameters.Add("p_usuario_solicitante_id", OracleType.Number);
            p_usuario_solicitante_id.Direction = ParameterDirection.Input;
            p_usuario_solicitante_id.Value = IDUsuarioSolicitante;


            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = IDEmpresa;

            OracleParameter p_accion = cmd.Parameters.Add("p_accion", OracleType.Number);
            p_accion.Direction = ParameterDirection.Input;
            p_accion.Value = Accion;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;




            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {

                Server.Transfer("correcto.aspx?action=4&mensaje=" + p_mensaje_error.Value.ToString());

            }
            else
            {

                Server.Transfer("correcto.aspx?action=3");

            }

            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objInhibirRecargoResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objInhibirRecargoResult, 105), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objInhibirRecargoResult;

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
                #region Set objResult
                objInhibirRecargoResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objInhibirRecargoResult, 105), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objInhibirRecargoResult;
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



    #endregion


    #region Listado Adjuntos Riles

    [WebMethod(Description = "Metodo que permite Consultar los Adjuntos Riles para Sitios web 2.0")]
    public ListarAdjuntosRiles ListaAdjuntosRiles(string Usuario,
                                                  string Password,
                                                  int EmpresaID,
                                                  int ServicioID,
                                                  int ProcesoID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        ListarAdjuntosRiles objListaAdjuntosRilesResult = new ListarAdjuntosRiles();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrservAdjunto = new ArrayList();
        ListaAdjuntosRiles objListaAdjuntosRiles;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ListaAdjuntosRiles", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.RecuperarAdjuntosRiles";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ServicioID;
            OracleParameter p_id_proceso = cmd.Parameters.Add("p_proceso_id", OracleType.Number);
            p_id_proceso.Direction = ParameterDirection.Input;
            p_id_proceso.Value = ProcesoID;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;


            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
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
                objListaAdjuntosRiles = new ListaAdjuntosRiles();
                objListaAdjuntosRiles.Adjunto = dr["adjunto"].ToString();
                objListaAdjuntosRiles.DocumentacionAnexa = dr["documentacion_anexa"].ToString();
                arrservAdjunto.Add(objListaAdjuntosRiles);
            }
            #endregion
            #region Set objLeeComunasResult
            objListaAdjuntosRilesResult.Status = objStatus;
            objListaAdjuntosRilesResult.ListaAdjuntosRiles = (ListaAdjuntosRiles[])arrservAdjunto.ToArray(typeof(ListaAdjuntosRiles));

            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListaAdjuntosRilesResult, 106), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListaAdjuntosRilesResult;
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
                #region Set objLeeComunasResult
                objListaAdjuntosRilesResult.Status = objStatus;
                objListaAdjuntosRilesResult.ListaAdjuntosRiles = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objListaAdjuntosRilesResult, 106), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objListaAdjuntosRilesResult;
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

    #endregion Listado Adjuntos Riles

    #region Recuperacion de Clave
    [WebMethod(Description = "Metodo que permite confirmar mail a cliente registrado")]
    public RecuperaClave RecuperaClave20(string Usuario,
                                               string Password,
                                               string UsuaCodigo,
                                               int EmpresaID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RecuperaClave objRecuperaResult = new RecuperaClave();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Recuperar objrecuperar;

        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RecuperaClave", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_LOGIN20.RecuperarClave";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.VarChar, 255);
            p_usua_codigo.Direction = ParameterDirection.Input;
            p_usua_codigo.Value = UsuaCodigo;

            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;

            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 255);
            p_usua_clave.Direction = ParameterDirection.Output;


            OracleParameter p_usua_email = cmd.Parameters.Add("p_usua_email", OracleType.VarChar, 255);
            p_usua_email.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;

            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;



            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());


            }
            else
            {

                objrecuperar = new Recuperar();
                objrecuperar.Clave = p_usua_clave.Value.ToString();
                objrecuperar.Email = p_usua_email.Value.ToString();
                objRecuperaResult.Recuperar = objrecuperar;

            }

            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objResult
            objRecuperaResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperaResult, 107), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRecuperaResult;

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
                #region Set objResult
                objRecuperaResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRecuperaResult, 107), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRecuperaResult;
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



    #endregion

    #endregion

    #endregion

    #region Integracion
    [WebMethod(Description = "Consulta beneficio ley morerno para sitios web 2.0")]
    public Integracion.ConsultaLeyMorenoDatosResponse ConsultaLeyMoreno(string Usuario, string Password, int EmpresaID, int ServicioID)
    {
        return Integracion.ConsultaLeyMoreno(Usuario, Password, EmpresaID, ServicioID);
    }
    #endregion


    #region  Registro clientes 2.0 nuevo

    [WebMethod(Description = "Metodo que permite registrar a un Cliente para Sitios web 2.0")]
    public RegistroClienteResult RegistroClienteServicioNuevo(string Usuario,
                                                             string Password,
                                                             int EmpresaID,
                                                             string ClienteID,
                                                             int ClienteRut,
                                                             string ClienteDV,
                                                             string ClienteNombre,
                                                             string ClienteEmail,
                                                             string ClienteFono,
                                                             string ClienteCelular,
                                                             string ClienteDireccionCalle,
                                                             string ClienteDireccionNumero,
                                                             string ClienteDireccionDepto,
                                                             string ClienteDireccionComuna,
                                                             string ClienteDireccionCiudad,
                                                             int ClienteDireccionComunaId,
                                                             int ClienteDireccionCiudadId,
                                                             bool ClienteRecibeBoletaPorEmail,
                                                             bool ClienteRecibeInfoPorEmail,
                                                             int NumeroMedidor,
                                                             int NumeroUltBoleta,
                                                             string Sexo,
                                                             string ClienteDireccion,
                                                             string ApellidoPaterno,
                                                             string ApellidoMaterno,
                                                             int EsEmpresa,
                                                             string ClienteRazonSocial,
                                                             string ClienteGiro,
                                                             string ClienteConEmpNombre,
                                                             string ClienteConEmpApellidoPaterno,
                                                             string ClienteConEmpApellidoMaterno,
                                                             int ClienteConEmpRut,
                                                             string ClienteConEmpDV,
                                                             string ClienteConEmpEmail,
                                                             string ClienteConEmpFono,
                                                             string ClienteConEmpCelular,
                                                             int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.IngresarClienteSinServicio";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 10);
            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            OracleParameter p_no_ult_boleta = cmd.Parameters.Add("p_no_ult_boleta", OracleType.Number);
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            OracleParameter p_usua_cliente_direccion = cmd.Parameters.Add("p_usua_cliente_direccion", OracleType.VarChar, 100);
            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            OracleParameter p_es_empresa = cmd.Parameters.Add("p_es_empresa", OracleType.Int32);
            OracleParameter p_usua_razon_social = cmd.Parameters.Add("p_usua_razon_social", OracleType.VarChar, 100);
            OracleParameter p_usua_giro = cmd.Parameters.Add("p_usua_giro", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad = cmd.Parameters.Add("p_usua_dire_ciudad", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad_id = cmd.Parameters.Add("p_usua_dire_ciudad_id", OracleType.Int32);
            OracleParameter p_usua_dire_comuna_id = cmd.Parameters.Add("p_usua_dire_comuna_id", OracleType.Int32);
            OracleParameter p_usua_rep_nombre = cmd.Parameters.Add("p_usua_rep_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_pat = cmd.Parameters.Add("p_usua_rep_apellido_pat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_mat = cmd.Parameters.Add("p_usua_rep_apellido_mat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_rut = cmd.Parameters.Add("p_usua_rep_rut", OracleType.Int32);
            OracleParameter p_usua_rep_dv = cmd.Parameters.Add("p_usua_rep_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_rep_correo = cmd.Parameters.Add("p_usua_rep_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_rep_fono = cmd.Parameters.Add("p_usua_rep_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_rep_celular = cmd.Parameters.Add("p_usua_rep_celular", OracleType.VarChar, 10);
            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);

            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            p_usua_dv.Value = ClienteDV;
            p_usua_nombre.Value = ClienteNombre;
            p_usua_correo.Value = EsEmpresa == 0 ? ClienteEmail : ClienteConEmpEmail;
            p_usua_fono.Value = ClienteFono;
            p_usua_celular.Value = ClienteCelular;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }


            p_usua_empresa_codigo.Value = EmpresaID;
            p_servicio_id.Value = ClienteID;
            p_no_medidor.Value = NumeroMedidor;
            p_no_ult_boleta.Value = NumeroUltBoleta;
            p_usua_sexo.Value = Sexo;
            p_usua_cliente_direccion.Value = ClienteDireccion;
            p_ap_paterno.Value = ApellidoPaterno;
            p_ap_materno.Value = ApellidoMaterno;
            p_es_empresa.Value = EsEmpresa;
            p_usua_razon_social.Value = ClienteRazonSocial;
            p_usua_giro.Value = ClienteGiro;
            p_usua_dire_ciudad.Value = ClienteDireccionCiudad;

            p_usua_dire_ciudad_id.Value = ClienteDireccionCiudadId;
            p_usua_dire_comuna_id.Value = ClienteDireccionComunaId;
            p_usua_rep_nombre.Value = ClienteConEmpNombre;
            p_usua_rep_apellido_pat.Value = ClienteConEmpApellidoPaterno;
            p_usua_rep_apellido_mat.Value = ClienteConEmpApellidoMaterno;
            p_usua_rep_rut.Value = ClienteConEmpRut;
            p_usua_rep_dv.Value = ClienteConEmpDV;
            p_usua_rep_correo.Value = ClienteConEmpEmail;
            p_usua_rep_fono.Value = ClienteConEmpFono;
            p_usua_rep_celular.Value = ClienteConEmpCelular;

            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion

            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion

            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion

            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;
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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistroClienteResult;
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

            if (!String.IsNullOrEmpty(jsonRequest))
            {
                Tool.ClienteCRMLog(ClienteRut, jsonRequest, jsonResponse, false);
            }
        }
    }

    #endregion
    #region  Registro servicio clientes 2.0 nuevo

    [WebMethod(Description = "Metodo que permite registrar a un Cliente para Sitios web 2.0")]
    public RegistroClienteResult RegistroServicioCliente(string Usuario,
                                                             string Password,
                                                             int EmpresaID,
                                                             string ClienteID,
                                                             int ClienteRut,
                                                             bool ClienteRecibeBoletaPorEmail,
                                                             bool ClienteRecibeInfoPorEmail,
                                                             int NumeroMedidor,
                                                             int NumeroUltBoleta,
                                                             int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.IngresarServicioCliente";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 10);
            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            OracleParameter p_no_ult_boleta = cmd.Parameters.Add("p_no_ult_boleta", OracleType.Number);
            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);

            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;

            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }


            p_usua_empresa_codigo.Value = EmpresaID;
            p_servicio_id.Value = ClienteID;
            p_no_medidor.Value = NumeroMedidor;
            p_no_ult_boleta.Value = NumeroUltBoleta;
            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion

            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion

            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion

            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;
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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistroClienteResult;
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

            if (!String.IsNullOrEmpty(jsonRequest))
            {
                Tool.ClienteCRMLog(ClienteRut, jsonRequest, jsonResponse, false);
            }
        }
    }

    #endregion

 #region CARTOLAS TELELECTURA

    [WebMethod(Description = "Metodo que recupera datos de Consumo de un cliente.")]
    public CartolaDeConsumosTelelecturaResult CartolaDeConsumosTelelectura(string Usuario,
                                                  string Password,
                                                  int EmpresaID,
                                                  int ClienteID,
                                                  int Opcion,
                                                  int ValorOpcionMes,
                                                  int ValotOpcionAnyo)
    {
        #region Declaration
        OracleConnection myConnection = null;
        CartolaDeConsumosTelelecturaResult objCartolaDeConsumosResult = new CartolaDeConsumosTelelecturaResult();
        OracleDataReader dr = null;
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        ArrayList arrConsumo = new ArrayList();
        ConsumoTelelectura objConsumo;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "CartolaDeConsumos", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SGC20.cartola_consumosTelelectura";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_id_empresa = cmd.Parameters.Add("p_id_empresa", OracleType.Number);
            p_id_empresa.Direction = ParameterDirection.Input;
            p_id_empresa.Value = EmpresaID;
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.Number);
            p_id_servicio.Direction = ParameterDirection.Input;
            p_id_servicio.Value = ClienteID;
            OracleParameter p_opcion = cmd.Parameters.Add("p_opcion", OracleType.Number);
            p_opcion.Direction = ParameterDirection.Input;
            p_opcion.Value = Opcion; 
            OracleParameter p_valor_opcionmes = cmd.Parameters.Add("p_valor_opcionmes", OracleType.Number);
             p_valor_opcionmes.Direction = ParameterDirection.Input;
             p_valor_opcionmes.Value = ValorOpcionMes;
             OracleParameter p_valor_opcionanyo = cmd.Parameters.Add("p_valor_opcionanyo", OracleType.Number);
            p_valor_opcionanyo.Direction = ParameterDirection.Input;
            p_valor_opcionanyo.Value = ValotOpcionAnyo;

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
                objConsumo = new ConsumoTelelectura();
                objConsumo.FechaLectura = dr["fecha_lectura"].ToString();
		objConsumo.Fechaconsumo= dr["fecha_facturacion"].ToString();
                objConsumo.Lectura = Convert.ToDecimal(dr["lectura"].ToString());
                objConsumo.Consumo = Convert.ToDecimal(dr["consumo"].ToString());
                objConsumo.acumulado =Convert.ToDecimal( dr["acumulado"].ToString());
                arrConsumo.Add(objConsumo);
            }
            #endregion
            #region Set objCartolaDeConsumosResult
            objCartolaDeConsumosResult.Status = objStatus;
            objCartolaDeConsumosResult.Consumos = (ConsumoTelelectura[])arrConsumo.ToArray(typeof(ConsumoTelelectura));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 111), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objCartolaDeConsumosResult;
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
                #region Set objCartolaDeConsumosResult
                objCartolaDeConsumosResult.Status = objStatus;
                objCartolaDeConsumosResult.Consumos = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objCartolaDeConsumosResult, 111), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion

            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objCartolaDeConsumosResult;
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




    #endregion

    #region FICHA COMERCIAL 2.0 NEW
    [WebMethod(Description = "Metodo que recupera los datos de la ficha comercial de un cliente")]
    public FichaComercialdos2Result FichaComercial20_new(string Usuario,
                                                 string Password,
                                                 int EmpresaID,
                                                 int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        FichaComercialdos2Result objFichaComercialResult = new FichaComercialdos2Result();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        FichaComercial20_2 objFichaComercial;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "FichaComercial", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login Recaudador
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
            cmd.CommandText = "METODOS_SGC20.fichacomercial20_new";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;

            OracleParameter p_numero_documento = cmd.Parameters.Add("p_numero_documento", OracleType.Number);
            p_numero_documento.Direction = ParameterDirection.Output;

            OracleParameter p_saldo_anterior = cmd.Parameters.Add("p_saldo_anterior", OracleType.VarChar, 255);
            p_saldo_anterior.Direction = ParameterDirection.Output;
            OracleParameter p_saldo_actual = cmd.Parameters.Add("p_saldo_actual", OracleType.VarChar, 255);
            p_saldo_actual.Direction = ParameterDirection.Output;

            OracleParameter p_deuda_total = cmd.Parameters.Add("p_deuda_total", OracleType.VarChar, 255);
            p_deuda_total.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_lec_actual = cmd.Parameters.Add("p_fecha_lectura_actual", OracleType.DateTime);
            p_fecha_lec_actual.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_facturacion = cmd.Parameters.Add("p_fecha_facturacion", OracleType.DateTime);
            p_fecha_facturacion.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_vencimiento = cmd.Parameters.Add("p_fecha_vencimiento", OracleType.DateTime);
            p_fecha_vencimiento.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_prox_lectura = cmd.Parameters.Add("p_fecha_prox_lectura", OracleType.DateTime);
            p_fecha_prox_lectura.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_prox_fact = cmd.Parameters.Add("p_fecha_prox_fact", OracleType.DateTime);
            p_fecha_prox_fact.Direction = ParameterDirection.Output;

            OracleParameter p_consumo_del_periodo = cmd.Parameters.Add("p_consumo_del_periodo", OracleType.Number);
            p_consumo_del_periodo.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_actual = cmd.Parameters.Add("p_lectura_actual", OracleType.Number);
            p_lectura_actual.Direction = ParameterDirection.Output;
            OracleParameter p_lectura_anterior = cmd.Parameters.Add("p_lectura_anterior", OracleType.Number);
            p_lectura_anterior.Direction = ParameterDirection.Output;

            OracleParameter p_estado_corte = cmd.Parameters.Add("p_estado_corte", OracleType.VarChar, 255);
            p_estado_corte.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_notificacion = cmd.Parameters.Add("p_fecha_notificacion", OracleType.DateTime);
            p_fecha_notificacion.Direction = ParameterDirection.Output;
            OracleParameter p_corte_a_partir_de = cmd.Parameters.Add("p_corte_a_partir_de", OracleType.VarChar, 255);
            p_corte_a_partir_de.Direction = ParameterDirection.Output;
            OracleParameter p_localidad = cmd.Parameters.Add("p_localidad", OracleType.VarChar, 255);
            p_localidad.Direction = ParameterDirection.Output;
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar, 255);
            p_direccion.Direction = ParameterDirection.Output;
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar, 255);
            p_nombre.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_convenio = cmd.Parameters.Add("p_tiene_convenio", OracleType.Number);
            p_tiene_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_subsidio = cmd.Parameters.Add("p_tiene_subsidio", OracleType.Number);
            p_tiene_subsidio.Direction = ParameterDirection.Output;
            OracleParameter p_fecha_termino_subsidio = cmd.Parameters.Add("p_fecha_termino_subsidio", OracleType.DateTime);
            p_fecha_termino_subsidio.Direction = ParameterDirection.Output;

            OracleParameter p_monto_subsidio = cmd.Parameters.Add("p_monto_subsidio", OracleType.Number);
            p_monto_subsidio.Direction = ParameterDirection.Output;
            OracleParameter p_monto_convenio = cmd.Parameters.Add("p_monto_convenio", OracleType.Number);
            p_monto_convenio.Direction = ParameterDirection.Output;
            OracleParameter p_tiene_req_abierto = cmd.Parameters.Add("p_tiene_req_abierto", OracleType.Number);
            p_tiene_req_abierto.Direction = ParameterDirection.Output;

            OracleParameter p_consumo_proyectado = cmd.Parameters.Add("p_consumo_proyectado", OracleType.Number);
            OracleParameter p_estadofacturacioServicio = cmd.Parameters.Add("p_estadofacturacioServicio", OracleType.Number);
            OracleParameter p_promConsumseismeses = cmd.Parameters.Add("p_promConsumoSeisMeses", OracleType.Number);
            OracleParameter p_es_telelectura = cmd.Parameters.Add("p_es_telelectura", OracleType.Number);     
	    OracleParameter p_fecha_ultimo_pago = cmd.Parameters.Add("p_fecha_ultimo_pago", OracleType.DateTime);
            OracleParameter p_monto_ultimo_pago = cmd.Parameters.Add("p_monto_ultimo_pago", OracleType.VarChar, 255);
	    
	    p_fecha_ultimo_pago.Direction = ParameterDirection.Output;
            p_monto_ultimo_pago.Direction = ParameterDirection.Output;
            p_consumo_proyectado.Direction = ParameterDirection.Output;
            p_estadofacturacioServicio.Direction = ParameterDirection.Output;
            p_consumo_proyectado.Direction = ParameterDirection.Output;
            p_estadofacturacioServicio.Direction = ParameterDirection.Output;
            p_promConsumseismeses.Direction = ParameterDirection.Output;
           p_es_telelectura.Direction = ParameterDirection.Output;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje", OracleType.VarChar, 255);
            p_mensaje_error.Direction = ParameterDirection.Output;

            #endregion
            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje_error.Value.ToString());
            }
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objFichaComercial
            objFichaComercial = new FichaComercial20_2();

            objFichaComercial.NumeroDocumento = p_numero_documento.Value.ToString();
            objFichaComercial.SaldoAnterior = p_saldo_anterior.Value.ToString();
            objFichaComercial.SaldoActual = p_saldo_actual.Value.ToString();
            objFichaComercial.DeudaTotal = p_deuda_total.Value.ToString();
            objFichaComercial.FechaFacturacion = p_fecha_facturacion.Value.ToString();
            objFichaComercial.FechaLecturaActual = p_fecha_lec_actual.Value.ToString();
            objFichaComercial.FechaVencimiento = p_fecha_vencimiento.Value.ToString();
            objFichaComercial.FechaProximaLectura = p_fecha_prox_lectura.Value.ToString();
            objFichaComercial.FechaProximaFacturacion = p_fecha_prox_fact.Value.ToString();
            objFichaComercial.ConsumoPeriodo = p_consumo_del_periodo.Value.ToString();
            objFichaComercial.LecturaActual = p_lectura_actual.Value.ToString();
            objFichaComercial.LecturaAnterior = p_lectura_anterior.Value.ToString();
            objFichaComercial.EstadoCorte = p_estado_corte.Value.ToString();
            objFichaComercial.FechaNotificacion = p_fecha_notificacion.Value.ToString();
            objFichaComercial.CorteaPartirDe = p_corte_a_partir_de.Value.ToString();
            objFichaComercial.Localidad = p_localidad.Value.ToString();
            objFichaComercial.Direccion = p_direccion.Value.ToString();
            objFichaComercial.Nombre = p_nombre.Value.ToString();
            objFichaComercial.TieneConvenio = p_tiene_convenio.Value.ToString();
            objFichaComercial.TieneSubsidio = p_tiene_subsidio.Value.ToString();
            objFichaComercial.FechaTerminoSubsidio = p_fecha_termino_subsidio.Value.ToString();
            objFichaComercial.MontoConvenio = p_monto_convenio.Value.ToString();
            objFichaComercial.MontoSubsidio = p_monto_subsidio.Value.ToString();
            objFichaComercial.TieneRequerimientoAbierto = p_tiene_req_abierto.Value.ToString();
            objFichaComercial.Consumoproyectado = p_consumo_proyectado.Value.ToString();
            objFichaComercial.EstadofacturacionServicio = p_estadofacturacioServicio.Value.ToString();
            objFichaComercial.PromConsumseismeses = p_promConsumseismeses.Value.ToString();
            objFichaComercial.IsTelelectura = p_es_telelectura.Value.ToString();
             objFichaComercial.Fecha_ultimo_pago = p_fecha_ultimo_pago.Value.ToString();
            objFichaComercial.Monto_ultimo_pago = p_monto_ultimo_pago.Value.ToString();

            #endregion
            #region Set objFichaComercialResult
            objFichaComercialResult.Status = objStatus;
            objFichaComercialResult.FichaComercial  = objFichaComercial;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 110), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objFichaComercialResult;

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
                #region Set objFichaComercialResult
                objFichaComercialResult.Status = objStatus;
                objFichaComercialResult.FichaComercial  = null;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 110), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objFichaComercialResult;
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
 #endregion




    #region  Registro clientes 2.0 con activacion

    [WebMethod(Description = "Metodo que permite registrar a un Cliente para Sitios web 2.0")]
    public RegistroClienteResult RegistroClienteconactivacion(string Usuario,
                                                    string Password,
                                                    int EmpresaID,
                                                    string ClienteID,
                                                    int ClienteRut,
                                                    string ClienteDV,
                                                    string ClienteClave,
                                                    string ClienteNombre,
                                                    string ClienteEmail,
                                                    string ClienteFono,
                                                    string ClienteCelular,
                                                    string ClienteDireccionCalle,
                                                    string ClienteDireccionNumero,
                                                    string ClienteDireccionDepto,
                                                    string ClienteDireccionComuna,
                                                    string ClienteDireccionCiudad,
                                                    int ClienteDireccionComunaId,
                                                    int ClienteDireccionCiudadId,
                                                    bool ClienteRecibeBoletaPorEmail,
                                                    bool ClienteRecibeInfoPorEmail,
                                                    int NumeroMedidor,
                                                    int NumeroUltBoleta,
                                                    string Sexo,
                                                    string ClienteDireccion,
                                                    string ApellidoPaterno,
                                                    string ApellidoMaterno,
                                                    int EsEmpresa,
                                                    string ClienteRazonSocial,
                                                    string ClienteGiro,
                                                    string ClienteConEmpNombre,
                                                    string ClienteConEmpApellidoPaterno,
                                                    string ClienteConEmpApellidoMaterno,
                                                    int ClienteConEmpRut,
                                                    string ClienteConEmpDV,
                                                    string ClienteConEmpEmail,
                                                    string ClienteConEmpFono,
                                                    string ClienteConEmpCelular,
                                                    int Canal)
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "RegistroCliente", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCLIENTE20_CACTIVACION";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_usua_dv = cmd.Parameters.Add("p_usua_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_nombre = cmd.Parameters.Add("p_usua_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_clave = cmd.Parameters.Add("p_usua_clave", OracleType.VarChar, 12);
            OracleParameter p_usua_correo = cmd.Parameters.Add("p_usua_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_fono = cmd.Parameters.Add("p_usua_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_calle = cmd.Parameters.Add("p_usua_dire_calle", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_numero = cmd.Parameters.Add("p_usua_dire_numero", OracleType.VarChar, 500);
            OracleParameter p_usua_dire_depto = cmd.Parameters.Add("p_usua_dire_depto", OracleType.VarChar, 20);
            OracleParameter p_usua_dire_comuna = cmd.Parameters.Add("p_usua_dire_comuna", OracleType.VarChar, 500);
            OracleParameter p_usua_reci_bole_correo = cmd.Parameters.Add("p_usua_reci_bole_correo", OracleType.Number);
            OracleParameter p_usua_reci_info_correo = cmd.Parameters.Add("p_usua_reci_info_correo", OracleType.Number);
            OracleParameter p_usua_empresa_codigo = cmd.Parameters.Add("p_usua_empresa_codigo", OracleType.Number);
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.VarChar, 10);
            OracleParameter p_no_medidor = cmd.Parameters.Add("p_no_medidor", OracleType.Number);
            OracleParameter p_no_ult_boleta = cmd.Parameters.Add("p_no_ult_boleta", OracleType.Number);
            OracleParameter p_usua_sexo = cmd.Parameters.Add("p_usua_sexo", OracleType.VarChar, 1);
            OracleParameter p_usua_cliente_direccion = cmd.Parameters.Add("p_usua_cliente_direccion", OracleType.VarChar, 100);
            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            OracleParameter p_es_empresa = cmd.Parameters.Add("p_es_empresa", OracleType.Int32);
            OracleParameter p_usua_razon_social = cmd.Parameters.Add("p_usua_razon_social", OracleType.VarChar, 100);
            OracleParameter p_usua_giro = cmd.Parameters.Add("p_usua_giro", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad = cmd.Parameters.Add("p_usua_dire_ciudad", OracleType.VarChar, 100);
            OracleParameter p_usua_dire_ciudad_id = cmd.Parameters.Add("p_usua_dire_ciudad_id", OracleType.Int32);
            OracleParameter p_usua_dire_comuna_id = cmd.Parameters.Add("p_usua_dire_comuna_id", OracleType.Int32);
            OracleParameter p_usua_rep_nombre = cmd.Parameters.Add("p_usua_rep_nombre", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_pat = cmd.Parameters.Add("p_usua_rep_apellido_pat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_apellido_mat = cmd.Parameters.Add("p_usua_rep_apellido_mat", OracleType.VarChar, 100);
            OracleParameter p_usua_rep_rut = cmd.Parameters.Add("p_usua_rep_rut", OracleType.Int32);
            OracleParameter p_usua_rep_dv = cmd.Parameters.Add("p_usua_rep_dv", OracleType.VarChar, 1);
            OracleParameter p_usua_rep_correo = cmd.Parameters.Add("p_usua_rep_correo", OracleType.VarChar, 500);
            OracleParameter p_usua_rep_fono = cmd.Parameters.Add("p_usua_rep_fono", OracleType.VarChar, 20);
            OracleParameter p_usua_rep_celular = cmd.Parameters.Add("p_usua_rep_celular", OracleType.VarChar, 10);
            OracleParameter p_canal = cmd.Parameters.Add("p_canal", OracleType.Int32);

            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;
            p_usua_dv.Value = ClienteDV;
            p_usua_nombre.Value = ClienteNombre;
            p_usua_clave.Value = ClienteClave;
            p_usua_correo.Value = EsEmpresa == 0 ? ClienteEmail : ClienteConEmpEmail;
            p_usua_fono.Value = ClienteFono;
            p_usua_celular.Value = ClienteCelular;
            p_usua_dire_calle.Value = ClienteDireccionCalle;
            p_usua_dire_numero.Value = ClienteDireccionNumero;
            p_usua_dire_depto.Value = ClienteDireccionDepto;
            p_usua_dire_comuna.Value = ClienteDireccionComuna;
            if (ClienteRecibeBoletaPorEmail)
            {
                p_usua_reci_bole_correo.Value = 1;
            }
            else
            {
                p_usua_reci_bole_correo.Value = 0;
            }
            p_usua_reci_info_correo.Direction = ParameterDirection.Input;
            if (ClienteRecibeInfoPorEmail)
            {
                p_usua_reci_info_correo.Value = 1;
            }
            else
            {
                p_usua_reci_info_correo.Value = 0;
            }


            p_usua_empresa_codigo.Value = EmpresaID;
            p_servicio_id.Value = ClienteID;
            p_no_medidor.Value = NumeroMedidor;
            p_no_ult_boleta.Value = NumeroUltBoleta;
            p_usua_sexo.Value = Sexo;
            p_usua_cliente_direccion.Value = ClienteDireccion;
            p_ap_paterno.Value = ApellidoPaterno;
            p_ap_materno.Value = ApellidoMaterno;
            p_es_empresa.Value = EsEmpresa;
            p_usua_razon_social.Value = ClienteRazonSocial;
            p_usua_giro.Value = ClienteGiro;
            p_usua_dire_ciudad.Value = ClienteDireccionCiudad;

            p_usua_dire_ciudad_id.Value = ClienteDireccionCiudadId;
            p_usua_dire_comuna_id.Value = ClienteDireccionComunaId;
            p_usua_rep_nombre.Value = ClienteConEmpNombre;
            p_usua_rep_apellido_pat.Value = ClienteConEmpApellidoPaterno;
            p_usua_rep_apellido_mat.Value = ClienteConEmpApellidoMaterno;
            p_usua_rep_rut.Value = ClienteConEmpRut;
            p_usua_rep_dv.Value = ClienteConEmpDV;
            p_usua_rep_correo.Value = ClienteConEmpEmail;
            p_usua_rep_fono.Value = ClienteConEmpFono;
            p_usua_rep_celular.Value = ClienteConEmpCelular;

            p_canal.Value = Canal;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion

            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion

            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion

            string CRMMensaje = "";
            bool CRMHayError = false;

            if (EsEmpresa == 0)
            {
                #region Llamada a Servicio Persona Natural
                #region Set Parameter

                var r = new RegistroClienteRootObject();
                r.Request = new List<RegistroClienteRequest>();
                var registroClienteRequest = new RegistroClienteRequest();
                registroClienteRequest.RUT = ClienteRut.ToString();
                registroClienteRequest.DV = ClienteDV;
                registroClienteRequest.NombresCliente = ClienteNombre;
                registroClienteRequest.ApellidoPaterno = ApellidoPaterno;
                registroClienteRequest.ApellidoMaterno = ApellidoMaterno;
                registroClienteRequest.TelefonoNumero1 = ClienteFono;
                registroClienteRequest.TelefonoNumero2 = ClienteCelular;
                registroClienteRequest.CorreoElectronico = ClienteEmail;
                registroClienteRequest.Calle = ClienteDireccion;
                registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();
                registroClienteRequest.Departamento = "";
                registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal;
                registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;
                registroClienteRequest.Comuna = ClienteDireccionComunaId.ToString();
                registroClienteRequest.Ciudad = ClienteDireccionCiudadId.ToString();
                registroClienteRequest.RegistroWeb = "SI";
                registroClienteRequest.CodigoCanalIngresoCliente = "7";

                r.Request.Add(registroClienteRequest);

                jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
                var servicio = urlServicio + "/SGC_CREACION_CONTACT";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                jsonResponse = reader.ReadToEnd();

                var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteResponse[]>(jsonResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    CRMHayError = true;
                }
                #endregion
                CRMMensaje = registro[0].Mensaje;
                #endregion
            }
            else
            {
                #region Llamada a Servicio Empresa
                #region Set Parameter

                var r = new RegistroClienteEmpresaRootObject();
                r.Request = new List<RegistroClienteEmpresaRequest>();
                var registroClienteRequest = new RegistroClienteEmpresaRequest();
                registroClienteRequest.ApellidoMaternoRep = ApellidoMaterno;
                registroClienteRequest.ApellidoPaternoRep = ApellidoPaterno;
                registroClienteRequest.NumeroMunicipal = ClienteDireccionNumero.ToString();
                registroClienteRequest.Calle = ClienteDireccion;
                registroClienteRequest.Ciudad = ClienteDireccionCiudadId.ToString();
                registroClienteRequest.Comuna = ClienteDireccionComunaId.ToString();
                //registroClienteRequest.CorreoElectronico = ClienteEmail;
                registroClienteRequest.Departamento = ClienteDireccionDepto;
                registroClienteRequest.DvEmpresa = ClienteDV;
                registroClienteRequest.GiroEmpresa = ClienteGiro;
                registroClienteRequest.InformacionAdicional = registroClienteRequest.Calle + " " + registroClienteRequest.NumeroMunicipal; ;

                registroClienteRequest.NombreRep = ClienteConEmpNombre;
                registroClienteRequest.ApellidoMaternoRep = ClienteConEmpApellidoMaterno;
                registroClienteRequest.ApellidoPaternoRep = ClienteConEmpApellidoPaterno;
                registroClienteRequest.CorreoElectronicoRep = ClienteConEmpEmail;
                registroClienteRequest.RutNormalizadoRep = ClienteConEmpRut.ToString("n0") + "-" + ClienteConEmpDV;
                registroClienteRequest.RUTRep = ClienteConEmpRut.ToString();
                registroClienteRequest.DVRep = ClienteConEmpDV;
                registroClienteRequest.Telefono1Rep = ClienteConEmpFono;
                registroClienteRequest.Telefono2Rep = ClienteConEmpCelular;

                registroClienteRequest.RazonSocial = ClienteNombre;
                registroClienteRequest.RutEmpresa = ClienteRut.ToString();
                registroClienteRequest.RutNormalizado = ClienteRut.ToString("n0") + "-" + ClienteDV;

                registroClienteRequest.Telefono1 = ClienteFono;
                registroClienteRequest.Telefono2 = ClienteCelular;

                registroClienteRequest.RegistradoWeb = "SI";

                r.Request.Add(registroClienteRequest);

                jsonRequest = JsonConvert.SerializeObject(r, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                byte[] data = UTF8Encoding.UTF8.GetBytes(jsonRequest);

                #endregion
                #region Llama Servicio

                JObject json = new JObject();

                HttpWebRequest request;
                var urlServicio = WebConfigurationManager.AppSettings["URLServicioIntegracionSGC"].ToString();
                var servicio = urlServicio + "/SGC_CREACION_ACCOUNT";
                request = WebRequest.Create(servicio) as HttpWebRequest;
                request.Timeout = 120 * 1000;
                request.Method = "POST";
                request.ContentLength = data.Length;
                request.ContentType = "application/json";

                Stream postStream = request.GetRequestStream();
                postStream.Write(data, 0, data.Length);

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                jsonResponse = reader.ReadToEnd();

                var registro = Newtonsoft.Json.JsonConvert.DeserializeObject<RegistroClienteEmpresaResponse[]>(jsonResponse, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                #endregion
                #region Check isOK
                if (registro[0].IsOK != "1")
                {
                    CRMHayError = true;
                }

                #endregion
                CRMMensaje = registro[0].Mensaje;
                #endregion
            }

            #region Es Necesario Actualizar ?
            if (CRMMensaje.ToLower().Contains("existe cliente"))
            {
                string jsonRequestEdicion = "";
                CRMActualizarCliente(ClienteRut,
                    ClienteDV,
                    ClienteNombre,
                    ClienteEmail,
                    ClienteFono,
                    ClienteDireccion,
                    ClienteDireccionNumero,
                    ClienteDireccionDepto,
                    ClienteCelular,
                    ApellidoPaterno,
                    ApellidoMaterno,
                    EsEmpresa,
                    ClienteGiro,
                    ClienteConEmpNombre,
                    ClienteConEmpApellidoPaterno,
                    ClienteConEmpApellidoMaterno,
                    ClienteConEmpRut,
                    ClienteConEmpDV,
                    ClienteConEmpFono,
                    ClienteConEmpCelular,
                    ClienteConEmpEmail,
                    objStatus,
                    ref jsonRequestEdicion,
                    ref jsonResponse,
                    false);

            }
            #endregion
            else if (CRMHayError)
            {
                throw new System.Exception(CRMMensaje);
            }

            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;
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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistroClienteResult;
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

        /*    if (!String.IsNullOrEmpty(jsonRequest))
            {
              Tool.ClienteCRMLog(ClienteRut, jsonRequest, jsonResponse, false);
            }*/
        }
    }

    #endregion
    #region  VALIDACION CLIENTE

    [WebMethod(Description = "Metodo que permite registrar a un Cliente para Sitios web 2.0")]
    public RegistroClienteResult ValidacionCuenta(string Usuario,
                                                    string Password,
                                                    int EmpresaID,
                                                    int ClienteRut
                                                    )
    {
        #region Declaration
        OracleConnection myConnection = null;
        RegistroClienteResult objRegistroClienteResult = new RegistroClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string jsonRequest = "";
        string jsonResponse = "";

        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "ValidacionCuenta", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_LOGIN20.Activacion_cuenta";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_codigo_usuario", OracleType.Number); 
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number); 

            p_usua_codigo.Direction = ParameterDirection.InputOutput;
            p_usua_codigo.Value = ClienteRut;

            p_empresa.Direction = ParameterDirection.InputOutput;
            p_empresa.Value = EmpresaID;

            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            p_is_ok.Direction = ParameterDirection.Output;
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);
            p_mensaje.Direction = ParameterDirection.Output;
            #endregion

            #region Ejecuta ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion

            #region Check isOK
            if (p_is_ok.Value.ToString() == "0")
            {
                throw new System.Exception(p_mensaje.Value.ToString());
            }
            #endregion

            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
            #endregion
             
            #region Set objRegistroClienteResult
            objRegistroClienteResult.Status = objStatus;
            #endregion

            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistroClienteResult;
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
                #region Set objRegistroClienteResult
                objRegistroClienteResult.Status = objStatus;
                #endregion
                #region Actualizar Log
                if (LogID > 0)
                {
                    Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                    Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistroClienteResult, 14), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
                }
                #endregion
            }
            catch (Exception ex2)
            {
                Utility.SendEmailError(ex2);
            }
            return objRegistroClienteResult;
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

    #endregion


}


