using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data.OracleClient;
using System.Data;
using ExpertPdf.HtmlToPdf;
using System.Drawing;
using System.Web.Configuration;

using System.Net.Mail;
using System.IO;

/// <summary>
/// Summary description for Utility
/// </summary>
[WebService(Namespace = "http://www.aguasnuevas.cl/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Utility : System.Web.Services.WebService {

    [WebMethod(Description = "Metodo que permite autentificarse en el sitio web de consulta comercial")]
    public Status AutentificacionWebSite(string Usuario, string Password, string UsuarioWS, string PasswordWS)
    {
        #region Declaration
        OracleConnection myConnection = null;
        Usuario objUsuario;
        Status objStatus = new Status();
        string Token = Guid.NewGuid().ToString();
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "AutentificacionWebSite", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login WS
            objUsuario = Tool.LoginWS(UsuarioWS, PasswordWS);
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
            cmd.CommandText = "UTILITY.LOGIN_WEB_APPL";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_login = cmd.Parameters.Add("p_login", OracleType.VarChar);
            p_login.Direction = ParameterDirection.Input;
            p_login.Value = Usuario;
            OracleParameter p_password = cmd.Parameters.Add("p_password", OracleType.VarChar);
            p_password.Direction = ParameterDirection.Input;
            p_password.Value = Password;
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
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objStatus, 9), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objStatus;

        }
        catch (Exception ex)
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

    [WebMethod(Description = "Metodo que permite obtener un archivo PDF a partir de una URL")]
    public GetPDFResult GetPDF(string Usuario,
                               string Password, 
                               string URL)
    {
        #region Declaration
        GetPDFResult objGetPDFResult = new GetPDFResult();
        string Token = Guid.NewGuid().ToString();
        Usuario objUsuario;
        Status objStatus;
        int LogID = 0;
        TimeSpan Runtime;
        long DateTimeStart = DateTime.Now.Ticks;
        int UsuarioID = 0;
        string URLPDF = "";
        #endregion
        try
        {
            #region Insertar Log
            LogID = Tool.InsertarLog(Token, System.Net.Dns.GetHostName(), Context.Request.UserHostAddress, "GetPDF", Tool.GetParametros(Context.Request), 0);
            #endregion
            #region Login WS
            objUsuario = Tool.LoginWS(Usuario, Password);
            UsuarioID = objUsuario.UsuarioID;
            if (!objUsuario.isOK)
            {
                throw (new Exception(objUsuario.Mensaje));
            }
            #endregion
            #region Set URLPDF
            URLPDF = Tool.ConvertHTMLToPDF(URL);
            #endregion
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = true;
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objGetPDFResult
            objGetPDFResult.Status = objStatus;
            objGetPDFResult.URLPDF = URLPDF;
            #endregion
            #region Actualizar Log
            Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
            Tool.ActualizarLog(LogID, Tool.SerializeObject(objGetPDFResult, 27), Runtime.TotalSeconds, objUsuario.UsuarioID, 0, null, null);
            #endregion
            return objGetPDFResult;
        }
        catch (Exception ex)
        {
            #region Set objStatus
            objStatus = new Status();
            objStatus.isOK = false;
            objStatus.Mensaje = ex.Message.ToString();
            objStatus.TokenSoporte = Token;
            #endregion
            #region Set objGetPDFResult
            objGetPDFResult.Status = objStatus;
            objGetPDFResult.URLPDF = null;
            #endregion
            #region Actualizar Log
            if (LogID > 0)
            {
                Runtime = new TimeSpan(DateTime.Now.Ticks - DateTimeStart);
                Tool.ActualizarLog(LogID, Tool.SerializeObject(objGetPDFResult, 27), Runtime.TotalSeconds, UsuarioID, 1, ex.Message.ToString(), ex.Source.ToString());
            }
            #endregion
            return objGetPDFResult;
        }
    }


    public static void SendEmailError(Exception excException)
    {
        #region Declaracion
        //OracleConnection myConnection = null;
        string strBody;
        string strSMTPServer;
        string strFromEMail;
        string strToEMails;
        SmtpClient smtpNotification;
        string OracleError;
        #endregion
        try
        {
            #region Send Email
            strSMTPServer = Global.SmtpServer;
            strFromEMail = Global.FromEmailError;
            strToEMails = Global.ToEmailError;

            strBody = "Server Name: " + System.Net.Dns.GetHostName() + "\r\n";
            strBody += "Time stamp: " + DateTime.Now.ToString() + "\r\n";
            strBody += "Message: " + excException.Message + "\r\n";
            strBody += "Source: " + excException.Source + "\r\n";
            strBody += "Stack: " + excException.StackTrace + "\r\n\r\n";
            strBody += "Inner Exceptions Messages:\r\n";
            while (excException.InnerException != null)
            {
                excException = excException.InnerException;
                strBody += "   Message: " + excException.Message + "\r\n";
                strBody += "   Source: " + excException.Source + "\r\n";
                strBody += "   Stack: " + excException.StackTrace + "\r\n\r\n";

            }
            smtpNotification = new SmtpClient(strSMTPServer);
            smtpNotification.Send(strFromEMail, strToEMails, "Error Web Services SitioWeb", strBody);
            #endregion
        }
        catch (Exception ex2)
        {
            try
            {
                FileStream fs = new FileStream("c:\\log_ws_sitioweb.txt", FileMode.Append, FileAccess.Write);
                StreamWriter m_streamWriter = new StreamWriter(fs);
                m_streamWriter.Write(System.DateTime.Now.ToString() + "->Error Original" + excException.ToString() + "\r\n");
                m_streamWriter.Write(System.DateTime.Now.ToString() + "->Error Send Email" + ex2.ToString() + "\r\n");
                m_streamWriter.Flush();
                m_streamWriter.Close();
                fs.Close();
            }
            catch
            {
            }
        }

    }

}

