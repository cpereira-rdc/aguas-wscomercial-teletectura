using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class _Default : System.Web.UI.Page
{
    public string strValue = null;


    protected void Page_Load(object sender, EventArgs e)
    {
        #region Set Request
        if (!String.IsNullOrEmpty(Request.Params["action"]))
        {
            switch (Request.Params["action"])
            {
                case "1":
                    strValue = "Estimado (a) Usuario" + "\\n" + "Registro realizado con éxito." + "\\n" + "Le damos una cordial bienvenida.";

                    break;
                case "2":
                    strValue = "Correo electrónico modificado con éxito";
                    break;
                case "3":
                    strValue = "Estimado (a) Usuario" + "\\n" + " La operación fue realizada con éxito.";
                    break;
                case "4":
                    strValue = Request.Params["mensaje"];//   "Estimado (a) Usuario" + "\\n" + "Registro realizado con éxito." + "\\n" + "Le damos una cordial bienvenida.";

                    break;

                default:
                    strValue = "Correo electrónico modificado con éxito";
                    break;
            }


        }

        #endregion
    }
}
