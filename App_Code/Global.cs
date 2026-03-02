using System;
using System.Threading;
using System.Globalization;
using System.Net;

/// <summary>
/// Summary description for Global
/// </summary>
public partial class Global : System.Web.HttpApplication
{

    #region Global Configuration
    public static string ConnectionString;
    public static string SmtpServer;
    public static string FromEmailError;
    public static string ToEmailError;
    public static string URLServicioArchivos;
    #endregion

    public Global()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    void Application_Start(object sender, EventArgs e)
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

        #region Load Global Configuration
        ConnectionString = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["LOCAL"].ConnectionString;
        SmtpServer = System.Web.Configuration.WebConfigurationManager.AppSettings["SmtpServer"].ToString();
        FromEmailError = System.Web.Configuration.WebConfigurationManager.AppSettings["FromEmailError"].ToString();
        ToEmailError = System.Web.Configuration.WebConfigurationManager.AppSettings["ToEmailError"].ToString();
        #endregion
    }

    protected void Application_BeginRequest(Object sender, EventArgs e)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("es-CL");
    }  
}
