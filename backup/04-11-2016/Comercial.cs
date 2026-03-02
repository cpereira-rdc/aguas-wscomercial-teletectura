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




/// <summary>
/// Summary description for Comercial
/// </summary>
[WebService(Namespace = "http://www.aguasnuevas.cl/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Comercial :  System.Web.Services.WebService
{

    #region SITIOS WEB ACTUALES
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
            objCliente.Direccion = HttpUtility.HtmlEncode(p_direccion.Value.ToString().Replace(":",""));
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
            OracleParameter p_mensaje_error = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar,255);
            p_mensaje_error.Direction = ParameterDirection.Output;
            #endregion
            #region Ejecuta Reader
            dr = cmd.ExecuteReader();
            #endregion
            #region Check isOK
            if (p_is_ok.Value.ToString()=="0")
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
            OracleParameter p_fecha_ultima_lectura = cmd.Parameters.Add("p_fecha_ultima_lectura", OracleType.VarChar,255);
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
                objConsumo.Valor =  dr["consumo"].ToString();
                objConsumo.Lectura =  dr["lectura"].ToString();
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
                                                             int EmpresaID,
                                                             int ClienteID)
    {
        #region Declaration
        OracleConnection myConnection = null;
        OracleDataReader dr = null;
        ArrayList arrRequerimientos = new ArrayList();
        RequerimientosClienteResult objRequerimientosClienteResult = new RequerimientosClienteResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        Requerimiento objRequerimiento;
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
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "METODOS_SAR.REQUERIMIENTOS_CLIENTES";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_cur = cmd.Parameters.Add("cur", OracleType.Cursor);
            p_cur.Direction = ParameterDirection.Output;
            OracleParameter p_num_cliente = cmd.Parameters.Add("p_num_cliente", OracleType.Number);
            p_num_cliente.Direction = ParameterDirection.Input;
            p_num_cliente.Value = ClienteID;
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
                objRequerimiento = new Requerimiento();
                objRequerimiento.Numero = Convert.ToInt32(dr["nro_requerimiento"].ToString());
                objRequerimiento.Tipo = dr["tipo_requerimiento"].ToString();
                objRequerimiento.FechaCreacion = dr["fecha_creacion"].ToString();
                objRequerimiento.Estado = dr["estado"].ToString();
                objRequerimiento.Descripcion = dr["descripcion"].ToString();
                objRequerimiento.CodigoRequerimiento = dr["requerimiento"].ToString();
                objRequerimiento.DescripcionRequerimiento = dr["desc_requerimiento"].ToString();
                arrRequerimientos.Add(objRequerimiento);
            }
            #endregion
            #region Set objRequerimientosClienteResult
            objRequerimientosClienteResult.Status = objStatus;
            objRequerimientosClienteResult.Requerimientos = (Requerimiento[])arrRequerimientos.ToArray(typeof(Requerimiento));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRequerimientosClienteResult, 10), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objRequerimientosClienteResult;

        }
        catch (Exception ex)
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
            return objRequerimientosClienteResult;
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
                                                 int ClienteDireccionNumero,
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
                                                    int ClienteDireccionNumero,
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
                                                             int EmpresaID,
                                                             int ClienteID,
                                                             string  Direccion,
                                                             string Descripcion,
                                                             string Email,
                                                             string Nombre,
                                                             string Fono,
                                                             string Relacionado)
    {
        #region Declaration
        OracleConnection myConnection = null;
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
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "METODOS_SAR.INGRESAR_REQUERIMIENTO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_direccion = cmd.Parameters.Add("p_direccion", OracleType.VarChar,255);
            p_direccion.Direction = ParameterDirection.Input;
            p_direccion.Value = Direccion;
            OracleParameter p_empresa_id = cmd.Parameters.Add("p_empresa_id", OracleType.Number);
            p_empresa_id.Direction = ParameterDirection.Input;
            p_empresa_id.Value = EmpresaID;
            OracleParameter p_descripcion = cmd.Parameters.Add("p_descripcion", OracleType.VarChar,500);
            p_descripcion.Direction = ParameterDirection.Input;
            p_descripcion.Value = Descripcion;
            OracleParameter p_servicio_id = cmd.Parameters.Add("p_servicio_id", OracleType.Number);
            p_servicio_id.Direction = ParameterDirection.Input;
            p_servicio_id.Value = ClienteID;
            OracleParameter p_email = cmd.Parameters.Add("p_email", OracleType.VarChar,255);
            p_email.Direction = ParameterDirection.Input;
            p_email.Value = Email;
            OracleParameter p_nombre = cmd.Parameters.Add("p_nombre", OracleType.VarChar,255);
            p_nombre.Direction = ParameterDirection.Input;
            p_nombre.Value = Nombre;
            OracleParameter p_fono = cmd.Parameters.Add("p_fono", OracleType.VarChar,255);
            p_fono.Direction = ParameterDirection.Input;
            p_fono.Value = Fono;
            OracleParameter p_relacionado = cmd.Parameters.Add("p_relacionado", OracleType.VarChar,500);
            p_relacionado.Direction = ParameterDirection.Input;
            p_relacionado.Value = Relacionado;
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
            #region Set objIngresarRequerimientoResult
            objIngresarRequerimientoResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objIngresarRequerimientoResult, 17), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objIngresarRequerimientoResult;

        }
        catch (Exception ex)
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
            return objIngresarRequerimientoResult;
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


    [WebMethod(Description = "Metodo que permite Ingresar un Servicio a un Cliente")]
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
                                                                    string RecibeInfoCorreo)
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



    [WebMethod(Description = "Metodo que recupera los Clientes Registrados")]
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
           
            OracleParameter p_estado_corte = cmd.Parameters.Add("p_estado_corte", OracleType.VarChar,255);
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
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult,28), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objFichaComercialResult;

        }
        catch (Exception ex)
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

            OracleParameter p_validacion = cmd.Parameters.Add("p_mensaje_validacion", OracleType.VarChar,255);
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
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objListarTipoEmergenciaResult,35), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objListarTipoEmergenciaResult;

        }
        catch (Exception ex)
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
    public LecturaInformadaPorClienteResult LecturaInformadaPorCliente(string Usuario,
                                                                       string Password,
                                                                       int UsuaCodigo,
                                                                       int EmpresaID,
                                                                       int ClienteID,
                                                                       int Lectura,
                                                                       string Descripcion)
    {
        #region Declaration
        OracleConnection myConnection = null;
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
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "METODOS_SAR.LecturaInformadaPorCliente";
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
            OracleParameter p_lectura = cmd.Parameters.Add("p_lectura", OracleType.Number);
            p_lectura.Direction = ParameterDirection.Input;
            p_lectura.Value = Lectura;
            OracleParameter p_descripcion = cmd.Parameters.Add("p_descripcion", OracleType.VarChar, 255);
            p_descripcion.Direction = ParameterDirection.Input;
            p_descripcion.Value = Descripcion;

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 1000);
            p_respuesta.Direction = ParameterDirection.Output;

            OracleParameter p_coodinar_inspeccion = cmd.Parameters.Add("p_coodinar_inspeccion", OracleType.Number);
            p_coodinar_inspeccion.Direction = ParameterDirection.Output;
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
            objLecturaInformadaPorCliente = new LecturaInformadaPorCliente();
            objLecturaInformadaPorCliente.Respuesta = HttpUtility.HtmlEncode(p_respuesta.Value.ToString());
            objLecturaInformadaPorCliente.CoordinaInspeccion = p_coodinar_inspeccion.Value.ToString();
            #endregion
            #region Set objFichaComercialResult
            objLecturaInformadaPorClienteResult.Status = objStatus;
            objLecturaInformadaPorClienteResult.LecturaInformadaPorCliente = objLecturaInformadaPorCliente;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaInformadaPorClienteResult, 37), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objLecturaInformadaPorClienteResult;

        }
        catch (Exception ex)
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
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objLecturaInformadaPorClienteResult, 37), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objLecturaInformadaPorClienteResult;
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
   

    [WebMethod(Description = "Metodo que ingresa una solicitud de cambio de nombre en el SAR")]
    public SolicitudCambioNombreResult SolicitudCambioNombre(string Usuario,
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
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "METODOS_SAR.solicitud_cambio_nombre";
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

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar, 1000);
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
                                                 int EmpresaID)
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

            OracleParameter p_respuesta = cmd.Parameters.Add("p_respuesta", OracleType.VarChar,255);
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
                v_confirm = CodigoConfirmacion.Substring(largo-1);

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
            cmd.CommandText = "CORTE_FAS.SP_CORTE_PUBLICADO";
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
		        objCorteID.cor_tipo =dr["cor_tipo"].ToString();
                objCorteID.ruta_gis = dr["ruta_gis"].ToString();    
                arrCortes.Add(objCorteID);
            }
            #endregion
            #region Set objConsultaCortesPublicadosResult
            objConsultaCortesPublicadosResult.Status = objStatus;
            objConsultaCortesPublicadosResult.Servicios = (CorteID[])arrCortes.ToArray(typeof(CorteID));
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objConsultaCortesPublicadosResult, 46), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            #region Close Reader
            dr.Close();
            #endregion
            return objConsultaCortesPublicadosResult;

        }
        catch (Exception ex)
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "DireccionSGC",Tool.GetParametros(Context.Request), 0);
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
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objDireccionSGCResult, 50),Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objDireccionSGCResult;

        }
        catch (Exception ex)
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



    [WebMethod(Description = "Metodo que recupera las localidades para FAS.")]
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

    [WebMethod(Description = "Metodo que permite Modificar los datos de un Servicio")]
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
            objFichaComercial.CorteaPartirDe =  p_corte_a_partir_de.Value.ToString();
            objFichaComercial.Localidad =  p_localidad.Value.ToString();
            objFichaComercial.Direccion =  p_direccion.Value.ToString();
            objFichaComercial.Nombre =  p_nombre.Value.ToString();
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
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objFichaComercialResult, 87), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objFichaComercialResult;

        }
        catch (Exception ex)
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
                                                    int ClienteDireccionNumero,
                                                    string ClienteDireccionDepto,
                                                    string ClienteDireccionComuna,
                                                    bool ClienteRecibeBoletaPorEmail,
                                                    bool ClienteRecibeInfoPorEmail,
                                                    int NumeroMedidor,
                                                    int NumeroUltBoleta,
                                                    string Sexo,
                                                    string ClienteDireccion,
                                                    string ApellidoPaterno,
                                                    string ApellidoMaterno)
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
            cmd.CommandText = "METODOS_LOGIN20.INGRESARCLIENTE20";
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
            OracleParameter p_usua_celular = cmd.Parameters.Add("p_usua_celular", OracleType.VarChar, 20);
            p_usua_celular.Direction = ParameterDirection.Input;
            p_usua_celular.Value = ClienteCelular;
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


            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            p_ap_paterno.Direction = ParameterDirection.Input;
            p_ap_paterno.Value = ApellidoPaterno;

            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            p_ap_materno.Direction = ParameterDirection.Input;
            p_ap_materno.Value = ApellidoMaterno;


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

            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 4000);
            p_ap_paterno.Direction = ParameterDirection.Output;
            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 4000);
            p_ap_materno.Direction = ParameterDirection.Output;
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
            objRegistroClienteNew = new RegistroCliente20();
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
            objRegistroClienteNew.ApellidoPaterno = p_ap_paterno.Value.ToString();
            objRegistroClienteNew.ApellidoMaterno = p_ap_materno.Value.ToString();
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

    [WebMethod(Description = "Metodo que permite modificar los datos del registro de un Cliente para sitios web 2.0")]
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
                                                                      int ClienteDireccionNumero,
                                                                      string ClienteDireccionDepto,
                                                                      string ClienteDireccionComuna,
                                                                      bool ClienteRecibeBoletaPorEmail,
                                                                      bool ClienteRecibeInfoPorEmail,
                                                                      string ClienteCelular,
                                                                      string ClienteSexo,
                                                                      string ClienteDireccion,
                                                                      string ApellidoPaterno,
                                                                      string ApellidoMaterno)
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
            cmd.CommandText = "METODOS_LOGIN20.MODIFICARCLIENTE20";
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

            OracleParameter p_ap_paterno = cmd.Parameters.Add("p_ap_paterno", OracleType.VarChar, 100);
            p_ap_paterno.Direction = ParameterDirection.Input;
            p_ap_paterno.Value = ApellidoPaterno;

            OracleParameter p_ap_materno = cmd.Parameters.Add("p_ap_materno", OracleType.VarChar, 100);
            p_ap_materno.Direction = ParameterDirection.Input;
            p_ap_materno.Value = ApellidoMaterno;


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

    [WebMethod(Description = "Metodo que recupera las localidades (ciudades) de una empresa.")]
    public LeerEmpresasResult LeerEmpresas20 (string Usuario,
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



    [WebMethod(Description = "Metodo que recupera las localidades (ciudades) de una empresa.")]
    public EstadoSubsidio EstadoSubsidio20 (string Usuario,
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
                objEstadoSubsidioarr.Beneficiario =dr["beneficiario"].ToString();
                objEstadoSubsidioarr.FechadeInicio =dr["fecha_inicio"].ToString();
                objEstadoSubsidioarr.FechadeTermino =dr["fecha_fin"].ToString();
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
                        objConsumos.ConsumoFacturadoMonto    = dr["monto_fact"].ToString();
                        objConsumos.ConsumoPuntaCantidad     = dr["CONSUMO_FACT_AP_PUNTA"].ToString();
                        objConsumos.ConsumoPuntaMonto        = dr["monto_fact_punta"].ToString();
                        objConsumos.SobreConsumoCantidad     = dr["sobreconsumo_ap"].ToString();
                        objConsumos.SobreConsumoMonto        = dr["monto_sobreconsumo"].ToString();
                        objConsumos.LimiteSobreconsumo       = dr["lim_sobreconsumo"].ToString();
                        objConsumos.PoromedioSobreonsumo     = dr["PROMEDIO_CONSUMO"].ToString();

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
    #endregion

    #region METODOS NUEVOS

            #region METODOS SITIOS WEB 2.0


            #region  	DATOS FACTURACION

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
                                                  string Correo)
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
/*
    #region MODIFICA DESPACHO BOLETA

    [WebMethod(Description = "Metodo que permite anular suscripcion de envio de boleta online para sitios web 2.0")]
    public DesuscribirBoletaOnlinedos AnularSuscripcionBoletEnLinea(string Usuario,
                                                                     string Password,
                                                                     int EmpresaID,
                                                                     int ClienteID,
                                                                     string ServicioID
                                                                     )
    {
        #region Declaration
        OracleConnection myConnection = null;
        DesuscribirBoletaOnlinedos objDesuscribirBoletaOnlineResult = new DesuscribirBoletaOnlinedos();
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
            cmd.CommandText = "METODOS_LOGIN20.DESUSCRIBIRBOLETAONLINE20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.VarChar, 20);
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

            p_usua_codigo.Direction = ParameterDirection.Input;
            p_empresa.Direction = ParameterDirection.Input;
            p_id_servicio.Direction = ParameterDirection.Input;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_id_servicio.Value = ServicioID;
            p_usua_codigo.Value = ClienteID;
            p_empresa.Value = EmpresaID;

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
            objDesuscribirBoletaOnlineResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objDesuscribirBoletaOnlineResult, 65), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objDesuscribirBoletaOnlineResult;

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
            objDesuscribirBoletaOnlineResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objDesuscribirBoletaOnlineResult, 65), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objDesuscribirBoletaOnlineResult;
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
    
    #region MODIFICA ENVIO INFORMACION ADICIONAL

    [WebMethod(Description = "Metodo que permite anular suscripcion de informacion adicional para sitios web 2.0")]
    public DesuscribirBoletaOnlinedos AnulaSuscripcionIformacionAdicional(string Usuario,
                                                                     string Password,
                                                                     int EmpresaID,
                                                                     int ClienteID,
                                                                     string ServicioID
                                                                     )
    {
        #region Declaration
        OracleConnection myConnection = null;
        DesuscribirBoletaOnlinedos objDesuscribirBoletaOnlineResult = new DesuscribirBoletaOnlinedos();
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
            cmd.CommandText = "METODOS_LOGIN20.DESUSCRIBIRINFOADIC20";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_usua_codigo = cmd.Parameters.Add("p_usua_codigo", OracleType.Number);
            OracleParameter p_id_servicio = cmd.Parameters.Add("p_id_servicio", OracleType.VarChar, 20);
            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);

            p_usua_codigo.Direction = ParameterDirection.Input;
            p_empresa.Direction = ParameterDirection.Input;
            p_id_servicio.Direction = ParameterDirection.Input;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;

            p_id_servicio.Value = ServicioID;
            p_usua_codigo.Value = ClienteID;
            p_empresa.Value = EmpresaID;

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
            objDesuscribirBoletaOnlineResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objDesuscribirBoletaOnlineResult, 65), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objDesuscribirBoletaOnlineResult;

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
            objDesuscribirBoletaOnlineResult.Status = objStatus;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objDesuscribirBoletaOnlineResult, 65), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objDesuscribirBoletaOnlineResult;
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

*/
    #region MODIFICA ENVIO ONLINE

    [WebMethod(Description = "Metodo que permite anular suscripcion de envio de boleta online para sitios web 2.0")]
    public ModificaEnvioDocOnlinedos ModificaEnvioDocOnline(string Usuario,
                                                                     string Password,
                                                                     int EmpresaID,
                                                                     int ClienteID,
                                                                     string ServicioID,
                                                                     int EnvioBoletaOnline,
                                                                     int EnvioInfoAdicional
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

            p_usua_codigo.Direction = ParameterDirection.Input;
            p_empresa.Direction = ParameterDirection.Input;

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

    [WebMethod(Description = "Metodo retorna Listado de solicitudes existentes en SINC para Sitios web 2.0")]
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

               if(File.Exists(ConfigurationManager.AppSettings["pahtArchivosSINCValidacion"]+ dr["DESCARGA"].ToString() + ".pdf"))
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
            #region Set objStatus
            objStatus = new Statuslist();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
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

    #region REGISTRAR INGENIERO PROYECTISTA

    [WebMethod(Description = "Metodo que permite ingresar cliente VENPRO para sitios web 2.0")]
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
                                                                              string Profesion,                                                                            
                                                                              string Localidades
                                                                        )
    {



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
                OracleParameter p_profesion = cmd.Parameters.Add("p_profesion", OracleType.VarChar, 4000);
                OracleParameter p_digito= cmd.Parameters.Add("p_digito", OracleType.VarChar, 4000);
                OracleParameter p_localidades = cmd.Parameters.Add("p_localidades", OracleType.VarChar, 4000);
                OracleParameter p_id_proyectista = cmd.Parameters.Add("p_id_solicitud", OracleType.VarChar,4000);  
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
                p_profesion.Direction = ParameterDirection.Input;
                p_digito.Direction = ParameterDirection.Input;
                p_localidades.Direction = ParameterDirection.Input; 

                p_id_proyectista.Direction = ParameterDirection.Output;
                p_is_ok.Direction  = ParameterDirection.Output;
                p_mensaje.Direction = ParameterDirection.Output;               
              
                p_empresa.Value = EmpresaID;
                p_nombre.Value = Nombre;
                p_universidad.Value = Universidad;
                p_apellidopaterno.Value = ApellidoPaterno;
                p_rut.Value = Rut;
                p_digito.Value = DigitoRut;
                p_apellidomaterno.Value = ApellidoMaterno;
                p_telefono.Value = Telefono;
                p_direccion.Value = Direccion;
                p_email.Value = Email;
                p_profesion.Value = Profesion;
                p_localidades.Value = Localidades; 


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
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarIngenieroProyectistadosResult, 82), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objRegistrarIngenieroProyectistadosResult;

        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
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
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objRegistrarIngenieroProyectistadosResult, 82), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objRegistrarIngenieroProyectistadosResult;
        }
        finally
        {
         /*   #region Close myConnection
            if (myConnection != null)
            {
                myConnection.Dispose();
                myConnection.Close();
            }
            #endregion*/
        }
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
                                                                       string NombreANP,
                                                                       string RutANP,
                                                                       string DVANP,
                                                                       string DireccionANP,
                                                                       string CiudadANP,
                                                                       string FonoFijoANP,
                                                                       string FonoCelularANP,
                                                                       string EmailANP,
                                                                       string NombreANS,
                                                                       string RutANS,
                                                                       string DVANS,
                                                                       string DireccionANS,
                                                                       string CiudadANS,
                                                                       string FonoFijoANS,
                                                                       string FonoCelularANS,
                                                                       string EmailANS,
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
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion



            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "METODOS_SINC.SP_INSERT_REQUERIMIENTO";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter

            OracleParameter p_empresa = cmd.Parameters.Add("p_empresa", OracleType.Number);
            OracleParameter p_nombre_proy = cmd.Parameters.Add("p_nombre_proy", OracleType.VarChar, 4000);
            OracleParameter p_num_cliente = cmd.Parameters.Add("p_num_cliente", OracleType.VarChar, 4000);
            OracleParameter p_ref_tipo_cliente = cmd.Parameters.Add("p_ref_tipo_cliente", OracleType.VarChar, 4000);
            OracleParameter p_ref_rol_propiedad = cmd.Parameters.Add("p_ref_rol_propiedad", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_nombre = cmd.Parameters.Add("p_ref_pro_nombre", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_rut = cmd.Parameters.Add("p_ref_pro_rut", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_dv = cmd.Parameters.Add("p_ref_pro_dv", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_direccion = cmd.Parameters.Add("p_ref_pro_direccion", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_ciudad = cmd.Parameters.Add("p_ref_pro_ciudad", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_telefonofijo = cmd.Parameters.Add("p_ref_pro_telefonofijo", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_fonocelular = cmd.Parameters.Add("p_ref_pro_fonocelular", OracleType.VarChar, 4000);
            OracleParameter p_ref_pro_email = cmd.Parameters.Add("p_ref_pro_email", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_nombre = cmd.Parameters.Add("p_ref_sol_nombre", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_rut = cmd.Parameters.Add("p_ref_sol_rut", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_dv = cmd.Parameters.Add("p_ref_sol_dv", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_direccion = cmd.Parameters.Add("p_ref_sol_direccion", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_ciudad = cmd.Parameters.Add("p_ref_sol_ciudad", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_telefonofijo = cmd.Parameters.Add("p_ref_sol_telefonofijo", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_telefonocelular = cmd.Parameters.Add("p_ref_sol_telefonocelular", OracleType.VarChar, 4000);
            OracleParameter p_ref_sol_email = cmd.Parameters.Add("p_ref_sol_email", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_calle = cmd.Parameters.Add("p_ref_fac_calle", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_numero = cmd.Parameters.Add("p_ref_fac_numero", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_localidad = cmd.Parameters.Add("p_ref_fac_localidad", OracleType.VarChar,4000);
            OracleParameter p_ref_fac_superficie = cmd.Parameters.Add("p_ref_fac_superficie", OracleType.Number);
            OracleParameter p_ref_fac_calle_1 = cmd.Parameters.Add("p_ref_fac_calle_1", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_calle_2 = cmd.Parameters.Add("p_ref_fac_calle_2", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_calle_3 = cmd.Parameters.Add("p_ref_fac_calle_3", OracleType.VarChar, 4000);
            OracleParameter p_ref_fac_calle_4 = cmd.Parameters.Add("p_ref_fac_calle_4", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_bajocuota = cmd.Parameters.Add("p_ref_terr_bajocuota", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_arranque_ap = cmd.Parameters.Add("p_ref_terr_arranque_ap", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_tiene_udom = cmd.Parameters.Add("p_ref_terr_tiene_udom", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_posee_fuente_prop = cmd.Parameters.Add("p_ref_terr_posee_fuente_prop", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_tiene_med_prop = cmd.Parameters.Add("p_ref_terr_tiene_med_prop", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_capacidad_prop = cmd.Parameters.Add("p_ref_terr_capacidad_prop", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_posee_sol_par = cmd.Parameters.Add("p_ref_terr_posee_sol_par", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_medicion_par = cmd.Parameters.Add("p_ref_terr_medicion_par", OracleType.VarChar, 4000);
            OracleParameter p_ref_terr_capacidad_par = cmd.Parameters.Add("p_ref_terr_capacidad_par", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_desc_edificacion = cmd.Parameters.Add("p_ref_apr_desc_edificacion", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_consumo_ap = cmd.Parameters.Add("p_ref_apr_consumo_ap", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_caudal_as = cmd.Parameters.Add("p_ref_apr_caudal_as", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_consumo_conex_ap = cmd.Parameters.Add("p_ref_apr_consumo_conex_ap", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_volumen_max = cmd.Parameters.Add("p_ref_apr_volumen_max", OracleType.VarChar, 4000);
            OracleParameter p_ref_apr_caudal_instalado_ap = cmd.Parameters.Add("p_ref_apr_caudal_instalado_ap", OracleType.VarChar, 4000);
            OracleParameter p_ref_atip_vivienda = cmd.Parameters.Add("p_ref_atip_vivienda", OracleType.Number);
            OracleParameter p_ref_atip_vivienda_num_depto = cmd.Parameters.Add("p_ref_atip_vivienda_num_depto", OracleType.Number);
            OracleParameter p_ref_atip_vivienda_num_dorm = cmd.Parameters.Add("p_ref_atip_vivienda_num_dorm", OracleType.Number);
            OracleParameter p_ref_atip_vivienda_num_banos = cmd.Parameters.Add("p_ref_atip_vivienda_num_banos", OracleType.Number);
            OracleParameter p_ref_atip_vivienda_superficie = cmd.Parameters.Add("p_ref_atip_vivienda_superficie", OracleType.Number);
            OracleParameter p_ref_atip_loteo = cmd.Parameters.Add("p_ref_atip_loteo", OracleType.Number);
            OracleParameter p_ref_atip_loteo_num_depto = cmd.Parameters.Add("p_ref_atip_loteo_num_depto", OracleType.Number);
            OracleParameter p_ref_atip_loteo_num_dorm = cmd.Parameters.Add("p_ref_atip_loteo_num_dorm", OracleType.Number);
            OracleParameter p_ref_atip_loteo_num_banos = cmd.Parameters.Add("p_ref_atip_loteo_num_banos", OracleType.Number);
            OracleParameter p_ref_atip_loteo_superficie = cmd.Parameters.Add("p_ref_atip_loteo_superficie", OracleType.Number);
            OracleParameter p_ref_atip_cond = cmd.Parameters.Add("p_ref_atip_cond", OracleType.Number);
            OracleParameter p_ref_atip_cond_num_depto = cmd.Parameters.Add("p_ref_atip_cond_num_depto", OracleType.Number);
            OracleParameter p_ref_atip_cond_num_dorm = cmd.Parameters.Add("p_ref_atip_cond_num_dorm", OracleType.Number);
            OracleParameter p_ref_atip_cond_num_banos = cmd.Parameters.Add("p_ref_atip_cond_num_banos", OracleType.Number);
            OracleParameter p_ref_atip_cond_superficie = cmd.Parameters.Add("p_ref_atip_cond_superficie", OracleType.Number);
            OracleParameter p_ref_atip_edi = cmd.Parameters.Add("p_ref_atip_edi", OracleType.Number);
            OracleParameter p_ref_atip_edi_num_depto = cmd.Parameters.Add("p_ref_atip_edi_num_depto", OracleType.Number);
            OracleParameter p_ref_atip_edi_num_dorm = cmd.Parameters.Add("p_ref_atip_edi_num_dorm", OracleType.Number);
            OracleParameter p_ref_atip_edi_num_banos = cmd.Parameters.Add("p_ref_atip_edi_num_banos", OracleType.Number);
            OracleParameter p_ref_atip_edi_superficie = cmd.Parameters.Add("p_ref_atip_edi_superficie", OracleType.Number);
            OracleParameter p_ref_aest_est_edu = cmd.Parameters.Add("p_ref_aest_est_edu", OracleType.Number);
            OracleParameter p_ref_aest_num_alumnos_ext = cmd.Parameters.Add("p_ref_aest_num_alumnos_ext", OracleType.Number);
            OracleParameter p_ref_aest_num_alumnos_med = cmd.Parameters.Add("p_ref_aest_num_alumnos_med", OracleType.Number);
            OracleParameter p_ref_aest_almuerzo = cmd.Parameters.Add("p_ref_aest_almuerzo", OracleType.Number);
            OracleParameter p_ref_otro = cmd.Parameters.Add("p_ref_otro", OracleType.Number);
            OracleParameter p_ref_otro_tipo_indicar = cmd.Parameters.Add("p_ref_otro_tipo_indicar", OracleType.VarChar, 4000);
            OracleParameter p_ref_otro_num_trabajador = cmd.Parameters.Add("p_ref_otro_num_trabajador", OracleType.Number);
            OracleParameter p_ref_otro_superficie = cmd.Parameters.Add("p_ref_otro_superficie", OracleType.Number);
            OracleParameter p_ref_ant_desc_general = cmd.Parameters.Add("p_ref_ant_desc_general", OracleType.VarChar, 4000);
            OracleParameter p_ref_ant_usa_agua = cmd.Parameters.Add("p_ref_ant_usa_agua", OracleType.VarChar, 4000);
            OracleParameter p_ref_ant_genera_riles = cmd.Parameters.Add("p_ref_ant_genera_riles", OracleType.VarChar, 4000);
            OracleParameter p_ref_ant_consumo_ap = cmd.Parameters.Add("p_ref_ant_consumo_ap", OracleType.Number);
            OracleParameter p_ref_codigo_1 = cmd.Parameters.Add("p_ref_codigo_1", OracleType.VarChar, 4000);
            OracleParameter p_ref_codigo_2 = cmd.Parameters.Add("p_ref_codigo_2", OracleType.VarChar, 4000);
            OracleParameter p_ref_codigo_3 = cmd.Parameters.Add("p_ref_codigo_3", OracleType.VarChar, 4000);
            OracleParameter p_ref_codigo_4 = cmd.Parameters.Add("p_ref_codigo_4", OracleType.VarChar, 4000);
            OracleParameter p_ref_act_minera = cmd.Parameters.Add("p_ref_act_minera", OracleType.Number);
            OracleParameter p_ref_act_pesquera = cmd.Parameters.Add("p_ref_act_pesquera", OracleType.Number);
            OracleParameter p_ref_act_combustible = cmd.Parameters.Add("p_ref_act_combustible", OracleType.Number);
            OracleParameter p_ref_act_agricola = cmd.Parameters.Add("p_ref_act_agricola", OracleType.Number);
            OracleParameter p_ref_act_forestal = cmd.Parameters.Add("p_ref_act_forestal", OracleType.Number);
            OracleParameter p_ref_act_construccion = cmd.Parameters.Add("p_ref_act_construccion", OracleType.Number);
            OracleParameter p_ref_com_aceite = cmd.Parameters.Add("p_ref_com_aceite", OracleType.Number);
            OracleParameter p_ref_com_desecho = cmd.Parameters.Add("p_ref_com_desecho", OracleType.Number);
            OracleParameter p_ref_com_combustible = cmd.Parameters.Add("p_ref_com_combustible", OracleType.Number);
            OracleParameter p_ref_com_metal = cmd.Parameters.Add("p_ref_com_metal", OracleType.Number);
            OracleParameter p_ref_com_otro = cmd.Parameters.Add("p_ref_com_otro", OracleType.Number);

            OracleParameter p_coordenada_x = cmd.Parameters.Add("p_coordenada_x", OracleType.VarChar, 4000);
            OracleParameter p_coordenada_y = cmd.Parameters.Add("p_coordenada_y", OracleType.VarChar, 4000);
            OracleParameter p_interseccion = cmd.Parameters.Add("p_interseccion", OracleType.VarChar, 4000);

            OracleParameter p_id_solicitud = cmd.Parameters.Add("p_id_solicitud", OracleType.VarChar, 4000);
            OracleParameter p_num_solicitud = cmd.Parameters.Add("p_numero_solicitud", OracleType.VarChar, 4000);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 4000);



            p_empresa.Direction = ParameterDirection.Input;
            p_nombre_proy.Direction = ParameterDirection.Input;
            p_num_cliente.Direction = ParameterDirection.Input;
            p_ref_tipo_cliente.Direction = ParameterDirection.Input;
            p_ref_rol_propiedad.Direction = ParameterDirection.Input;
            p_ref_pro_nombre.Direction = ParameterDirection.Input;
            p_ref_pro_rut.Direction = ParameterDirection.Input;
            p_ref_pro_dv.Direction = ParameterDirection.Input;
            p_ref_pro_direccion.Direction = ParameterDirection.Input;
            p_ref_pro_ciudad.Direction = ParameterDirection.Input;
            p_ref_pro_telefonofijo.Direction = ParameterDirection.Input;
            p_ref_pro_fonocelular.Direction = ParameterDirection.Input;
            p_ref_pro_email.Direction = ParameterDirection.Input;
            p_ref_sol_nombre.Direction = ParameterDirection.Input;
            p_ref_sol_rut.Direction = ParameterDirection.Input;
            p_ref_sol_dv.Direction = ParameterDirection.Input;
            p_ref_sol_direccion.Direction = ParameterDirection.Input;
            p_ref_sol_ciudad.Direction = ParameterDirection.Input;
            p_ref_sol_telefonofijo.Direction = ParameterDirection.Input;
            p_ref_sol_telefonocelular.Direction = ParameterDirection.Input;
            p_ref_sol_email.Direction = ParameterDirection.Input;
            p_ref_fac_calle.Direction = ParameterDirection.Input;
            p_ref_fac_numero.Direction = ParameterDirection.Input;
            p_ref_fac_localidad.Direction = ParameterDirection.Input;
            p_ref_fac_superficie.Direction = ParameterDirection.Input;
            p_ref_fac_calle_1.Direction = ParameterDirection.Input;
            p_ref_fac_calle_2.Direction = ParameterDirection.Input;
            p_ref_fac_calle_3.Direction = ParameterDirection.Input;
            p_ref_fac_calle_4.Direction = ParameterDirection.Input;
            p_ref_terr_bajocuota.Direction = ParameterDirection.Input;
            p_ref_terr_arranque_ap.Direction = ParameterDirection.Input;
            p_ref_terr_tiene_udom.Direction = ParameterDirection.Input;
            p_ref_terr_posee_fuente_prop.Direction = ParameterDirection.Input;
            p_ref_terr_tiene_med_prop.Direction = ParameterDirection.Input;
            p_ref_terr_capacidad_prop.Direction = ParameterDirection.Input;
            p_ref_terr_posee_sol_par.Direction = ParameterDirection.Input;
            p_ref_terr_medicion_par.Direction = ParameterDirection.Input;
            p_ref_terr_capacidad_par.Direction = ParameterDirection.Input;
            p_ref_apr_desc_edificacion.Direction = ParameterDirection.Input;
            p_ref_apr_consumo_ap.Direction = ParameterDirection.Input;
            p_ref_apr_caudal_as.Direction = ParameterDirection.Input;
            p_ref_apr_consumo_conex_ap.Direction = ParameterDirection.Input;
            p_ref_apr_volumen_max.Direction = ParameterDirection.Input;
            p_ref_apr_caudal_instalado_ap.Direction = ParameterDirection.Input;
            p_ref_atip_vivienda.Direction = ParameterDirection.Input;
            p_ref_atip_vivienda_num_depto.Direction = ParameterDirection.Input;
            p_ref_atip_vivienda_num_dorm.Direction = ParameterDirection.Input;
            p_ref_atip_vivienda_num_banos.Direction = ParameterDirection.Input;
            p_ref_atip_vivienda_superficie.Direction = ParameterDirection.Input;
            p_ref_atip_loteo.Direction = ParameterDirection.Input;
            p_ref_atip_loteo_num_depto.Direction = ParameterDirection.Input;
            p_ref_atip_loteo_num_dorm.Direction = ParameterDirection.Input;
            p_ref_atip_loteo_num_banos.Direction = ParameterDirection.Input;
            p_ref_atip_loteo_superficie.Direction = ParameterDirection.Input;
            p_ref_atip_cond.Direction = ParameterDirection.Input;
            p_ref_atip_cond_num_depto.Direction = ParameterDirection.Input;
            p_ref_atip_cond_num_dorm.Direction = ParameterDirection.Input;
            p_ref_atip_cond_num_banos.Direction = ParameterDirection.Input;
            p_ref_atip_cond_superficie.Direction = ParameterDirection.Input;
            p_ref_atip_edi.Direction = ParameterDirection.Input;
            p_ref_atip_edi_num_depto.Direction = ParameterDirection.Input;
            p_ref_atip_edi_num_dorm.Direction = ParameterDirection.Input;
            p_ref_atip_edi_num_banos.Direction = ParameterDirection.Input;
            p_ref_atip_edi_superficie.Direction = ParameterDirection.Input;
            p_ref_aest_est_edu.Direction = ParameterDirection.Input;
            p_ref_aest_num_alumnos_ext.Direction = ParameterDirection.Input;
            p_ref_aest_num_alumnos_med.Direction = ParameterDirection.Input;
            p_ref_aest_almuerzo.Direction = ParameterDirection.Input;
            p_ref_otro.Direction = ParameterDirection.Input;
            p_ref_otro_tipo_indicar.Direction = ParameterDirection.Input;
            p_ref_otro_num_trabajador.Direction = ParameterDirection.Input;
            p_ref_otro_superficie.Direction = ParameterDirection.Input;
            p_ref_ant_desc_general.Direction = ParameterDirection.Input;
            p_ref_ant_usa_agua.Direction = ParameterDirection.Input;
            p_ref_ant_genera_riles.Direction = ParameterDirection.Input;
            p_ref_ant_consumo_ap.Direction = ParameterDirection.Input;
            p_ref_codigo_1.Direction = ParameterDirection.Input;
            p_ref_codigo_2.Direction = ParameterDirection.Input;
            p_ref_codigo_3.Direction = ParameterDirection.Input;
            p_ref_codigo_4.Direction = ParameterDirection.Input;
            p_ref_act_minera.Direction = ParameterDirection.Input;
            p_ref_act_pesquera.Direction = ParameterDirection.Input;
            p_ref_act_combustible.Direction = ParameterDirection.Input;
            p_ref_act_agricola.Direction = ParameterDirection.Input;
            p_ref_act_forestal.Direction = ParameterDirection.Input;
            p_ref_act_construccion.Direction = ParameterDirection.Input;
            p_ref_com_aceite.Direction = ParameterDirection.Input;
            p_ref_com_desecho.Direction = ParameterDirection.Input;
            p_ref_com_combustible.Direction = ParameterDirection.Input;
            p_ref_com_metal.Direction = ParameterDirection.Input;
            p_ref_com_otro.Direction = ParameterDirection.Input;

            p_coordenada_x.Direction = ParameterDirection.Input;
            p_coordenada_y.Direction = ParameterDirection.Input;
            p_interseccion.Direction = ParameterDirection.Input;

            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;
            p_id_solicitud.Direction = ParameterDirection.Output;
            p_num_solicitud.Direction = ParameterDirection.Output;




            p_empresa.Value = EmpresaID;
            p_nombre_proy.Value = NombreProyecto;
            p_num_cliente.Value = ClienteIDSFA;
            p_ref_tipo_cliente.Value = TipoClienteSFA;
            p_ref_rol_propiedad.Value = RolSFA;
            p_ref_pro_nombre.Value = NombreANP;
            p_ref_pro_rut.Value = RutANP;
            p_ref_pro_dv.Value = DVANP;
            p_ref_pro_direccion.Value = DireccionANP;
            p_ref_pro_ciudad.Value = CiudadANP;
            p_ref_pro_telefonofijo.Value = FonoFijoANP;
            p_ref_pro_fonocelular.Value = FonoCelularANP;
            p_ref_pro_email.Value = EmailANP;
            p_ref_sol_nombre.Value = NombreANS;
            p_ref_sol_rut.Value = RutANS;
            p_ref_sol_dv.Value = DVANS;
            p_ref_sol_direccion.Value = DireccionANS;
            p_ref_sol_ciudad.Value = CiudadANS;
            p_ref_sol_telefonofijo.Value = FonoFijoANS;
            p_ref_sol_telefonocelular.Value = FonoCelularANS;
            p_ref_sol_email.Value = EmailANS;
            p_ref_fac_calle.Value = CalleDFA;
            p_ref_fac_numero.Value = NumeroDFA;
            p_ref_fac_localidad.Value =LocalidadDFA.Replace("%20"," ");

          if (!String.IsNullOrEmpty(SuperficieDFA)){p_ref_fac_superficie.Value =SuperficieDFA;}else{ p_ref_fac_superficie.Value = OracleNumber.Null;}
          //  p_ref_fac_superficie.Value = SuperficieDFA ;
            p_ref_fac_calle_1.Value = CalleUnoDFA;
            p_ref_fac_calle_2.Value = CalleDosDFA;
            p_ref_fac_calle_3.Value = CalleTresDFA;
            p_ref_fac_calle_4.Value = CalleCuatroDFA;
            p_ref_terr_bajocuota.Value = BajoCota;
            p_ref_terr_arranque_ap.Value = TieneArranqueAP;
            p_ref_terr_tiene_udom.Value = TieneUnionDomiciliaria;
            p_ref_terr_posee_fuente_prop.Value = TieneFuentePropia;
            p_ref_terr_tiene_med_prop.Value = TieneMedicionFP;
            p_ref_terr_capacidad_prop.Value = CapacidadFP;
            p_ref_terr_posee_sol_par.Value = TieneSolucionParticular;
            p_ref_terr_medicion_par.Value = TieneMedicionSP;
            p_ref_terr_capacidad_par.Value = CapacidadSP;
            p_ref_apr_desc_edificacion.Value = DescripcionEdificacion;
            p_ref_apr_consumo_ap.Value = ConsumoEstimadoAP;
            p_ref_apr_caudal_as.Value = CaudalAS;
            p_ref_apr_consumo_conex_ap.Value = ConsumoConexionAP;
            p_ref_apr_volumen_max.Value = VolumenMaximoAS;
            p_ref_apr_caudal_instalado_ap.Value = CaudalInstaladoAP;
            if (!String.IsNullOrEmpty(Vivienda)){p_ref_atip_vivienda.Value = Vivienda;}else{p_ref_atip_vivienda.Value = OracleNumber.Null;}
            if (!String.IsNullOrEmpty(CantidadVivienda)){p_ref_atip_vivienda_num_depto.Value = CantidadVivienda;}else{p_ref_atip_vivienda_num_depto.Value = OracleNumber.Null;}
            if (!String.IsNullOrEmpty(NroDormitoriosVivienda)){p_ref_atip_vivienda_num_dorm.Value = NroDormitoriosVivienda;}else{p_ref_atip_vivienda_num_dorm.Value = OracleNumber.Null;}
            if (!String.IsNullOrEmpty(NroBanosVivienda)){p_ref_atip_vivienda_num_banos.Value = NroBanosVivienda;}else{p_ref_atip_vivienda_num_banos.Value = OracleNumber.Null;}
            if (!String.IsNullOrEmpty(SuperficieVivienda)){p_ref_atip_vivienda_superficie.Value = SuperficieVivienda;}else{p_ref_atip_vivienda_superficie.Value = OracleNumber.Null;}
            if (!String.IsNullOrEmpty(Loteo)){ p_ref_atip_loteo.Value = Loteo; } else { p_ref_atip_loteo.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CantidadCondominio)) { p_ref_atip_edi_num_depto.Value = CantidadCondominio; } else { p_ref_atip_cond_num_depto.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CantidadLoteo)) { p_ref_atip_loteo_num_depto.Value = CantidadLoteo; } else { p_ref_atip_loteo_num_depto.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroDormitoriosLoteo)) { p_ref_atip_loteo_num_dorm.Value = NroDormitoriosLoteo; } else { p_ref_atip_loteo_num_dorm.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroBanosLoteo)) { p_ref_atip_loteo_num_banos.Value = NroBanosLoteo; } else { p_ref_atip_loteo_num_banos.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(SuperficieLoteo)) { p_ref_atip_loteo_superficie.Value = SuperficieLoteo; } else { p_ref_atip_loteo_superficie.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(Condominio)) { p_ref_atip_cond.Value = Condominio; } else { p_ref_atip_cond.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CantidadCondominio)) { p_ref_atip_cond_num_depto.Value = CantidadCondominio; } else { p_ref_atip_cond_num_depto.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroDormitoriosCondominio)) { p_ref_atip_cond_num_dorm.Value = NroDormitoriosCondominio; } else { p_ref_atip_cond_num_dorm.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroBanosCondominio)) { p_ref_atip_cond_num_banos.Value = NroBanosCondominio; } else { p_ref_atip_cond_num_banos.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(SuperficieCondominio)) { p_ref_atip_cond_superficie.Value = SuperficieCondominio; } else { p_ref_atip_cond_superficie.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(Edificios)) { p_ref_atip_edi.Value = Edificios; } else { p_ref_atip_edi.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CantidadEdificios)) { p_ref_atip_edi_num_depto.Value = CantidadEdificios; } else { p_ref_atip_edi_num_depto.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroDormitoriosEdificios)) { p_ref_atip_edi_num_dorm.Value = NroDormitoriosEdificios; } else { p_ref_atip_edi_num_dorm.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroBanosEdificios)) { p_ref_atip_edi_num_banos.Value = NroBanosEdificios; } else { p_ref_atip_edi_num_banos.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(SuperficieEdificios)) { p_ref_atip_edi_superficie.Value = SuperficieEdificios; } else { p_ref_atip_edi_superficie.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(EstablecimientoEducacional)) { p_ref_aest_est_edu.Value = EstablecimientoEducacional; } else { p_ref_aest_est_edu.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroAlumnosExternosES)) { p_ref_aest_num_alumnos_ext.Value = NroAlumnosExternosES; } else { p_ref_aest_num_alumnos_ext.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(NroAlumnosMedioES)) { p_ref_aest_num_alumnos_med.Value = NroAlumnosMedioES; } else { p_ref_aest_num_alumnos_med.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(AlmuerzoES)) { p_ref_aest_almuerzo.Value = AlmuerzoES; } else { p_ref_aest_almuerzo.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(Otros)) { p_ref_otro.Value = Otros; } else { p_ref_otro.Value = OracleNumber.Null; }

            p_ref_otro_tipo_indicar.Value = TipoIndicarOtros;

            if (!String.IsNullOrEmpty(NroTrabajadoresOtros)) { p_ref_otro_num_trabajador.Value = NroTrabajadoresOtros; } else { p_ref_otro_num_trabajador.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(SuperficieOtros)) { p_ref_otro_superficie.Value = SuperficieOtros; } else { p_ref_otro_superficie.Value = OracleNumber.Null; }
            
            p_ref_ant_desc_general.Value = DescripcionGeneralAAE;
            p_ref_ant_usa_agua.Value = UsaAguaPPAAE;
            p_ref_ant_genera_riles.Value = GeneraRilesAAE;

            if (!String.IsNullOrEmpty(ConsumoAPAAE)) { p_ref_ant_consumo_ap.Value = ConsumoAPAAE; } else { p_ref_ant_consumo_ap.Value = OracleNumber.Null; } 
           
            p_ref_codigo_1.Value = CodigoUnoCIIUAAE;
            p_ref_codigo_2.Value = CodigoDosCIIUAAE;
            p_ref_codigo_3.Value = CodigoTresCIIUAAE;
            p_ref_codigo_4.Value = CodigoCuatroCIIUAAE;

            if (!String.IsNullOrEmpty(ActMinerasAAE)) { p_ref_act_minera.Value = ActMinerasAAE; } else { p_ref_act_minera.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(ActPesquerasAAE)) { p_ref_act_pesquera.Value = ActPesquerasAAE; } else { p_ref_act_pesquera.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(ActCombustiblesAAE)) { p_ref_act_combustible.Value = ActCombustiblesAAE; } else { p_ref_act_combustible.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(ActAgricolasAAE)) { p_ref_act_agricola.Value = ActAgricolasAAE; } else { p_ref_act_agricola.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(ActForestalesAAE)) { p_ref_act_forestal.Value = ActForestalesAAE; } else { p_ref_act_forestal.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(ActContruccionAAE)) { p_ref_act_construccion.Value = ActContruccionAAE; } else { p_ref_act_construccion.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CRAceitesGrasasAAE)) { p_ref_com_aceite.Value = CRAceitesGrasasAAE; } else { p_ref_com_aceite.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CRDesechosBiologicosAAE)) { p_ref_com_desecho.Value = CRDesechosBiologicosAAE; } else { p_ref_com_desecho.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CRCombustiblesAAE)) { p_ref_com_combustible.Value = CRCombustiblesAAE; } else { p_ref_com_combustible.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CRMetalesPesadosAAE)) { p_ref_com_metal.Value = CRMetalesPesadosAAE; } else { p_ref_com_metal.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CROtrosAAE)) { p_ref_com_otro.Value = CROtrosAAE; } else { p_ref_com_otro.Value = OracleNumber.Null; }


            if (!String.IsNullOrEmpty(CoordenadaX)) { p_coordenada_x.Value = CoordenadaX; } else { p_coordenada_x.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(CoordenadaY)) { p_coordenada_y.Value = CoordenadaY; } else { p_coordenada_y.Value = OracleNumber.Null; }
            if (!String.IsNullOrEmpty(Interseccion)) { p_interseccion.Value = Interseccion; } else { p_interseccion.Value = OracleNumber.Null; } 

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
            RegistrarSolicitudFactibilidad20 = new RegistrarSolicitudFactibilidad20();
            RegistrarSolicitudFactibilidad20.IDSolicitud = p_id_solicitud.Value.ToString();
            RegistrarSolicitudFactibilidad20.NumeroSolicitud = p_num_solicitud.Value.ToString();

            arrfact.Add(RegistrarSolicitudFactibilidad20);


            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            objStatus.Mensaje = p_mensaje.Value.ToString();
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

    [WebMethod(Description = "Metodo que permite ingresar ingeniero proyectista VENPRO para sitios web 2.0")]
    public IngresoArchivosSolicitud IngresarArchivosSolicitudSINC(string Usuario,
                                                                            string Password,
                                                                               int Rut,
                                                                            string IDSolicitud,
                                                                            string NombreArchivo,
                                                                            byte[] Archivo
                                                                            )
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
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "objIngresoArchivosSolicitudResult", Tool.GetParametros(Context.Request), 0);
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
            cmd.CommandText = "METODOS_SIN.SP_INGRESO_ADJ_SOLICITUD";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter



            OracleParameter p_rut = cmd.Parameters.Add("p_rut", OracleType.Number);
            OracleParameter p_id_solicitud = cmd.Parameters.Add("p_id_solicitud", OracleType.Number);
            OracleParameter p_archivo = cmd.Parameters.Add("p_archivo", OracleType.Blob);
            OracleParameter p_nom_archivo = cmd.Parameters.Add("p_nom_archivo", OracleType.VarChar, 4000);
            OracleParameter p_is_ok = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            OracleParameter p_mensaje = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 255);




            p_rut.Direction = ParameterDirection.Input;
            p_id_solicitud.Direction = ParameterDirection.Input;
            p_archivo.Direction = ParameterDirection.Input;
            p_nom_archivo.Direction = ParameterDirection.Input;
            p_is_ok.Direction = ParameterDirection.Output;
            p_mensaje.Direction = ParameterDirection.Output;


            p_rut.Value = Rut;
            p_id_solicitud.Value = IDSolicitud;
            p_archivo.Value = Archivo;
            p_nom_archivo.Value = NombreArchivo;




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
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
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
    public obtieneresprrequerimientoVenprodos ConsultarRespuestaRequerimientoVENPRO(string Usuario,
                                                                                     string Password,
                                                                                        int ID
                                                                                        )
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
                        objobtieneresprrequerimiento.direccion_archivo = dr["empresa"].ToString()+"venpro/venpro/ADJUNTOS/"+dr["id"].ToString()+"/" + fi.Name;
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
            p_glosa.Value = DescripcionRequerimiento ;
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
            objRegistraRequerimientoResult.IdRequerimiento =  P_ID.Value.ToString();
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


    #endregion

    #endregion

    #endregion

}

