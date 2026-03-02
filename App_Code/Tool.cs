using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.OracleClient;
using System.Xml.Xsl;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Globalization;
using System.Text;
using System.Drawing;
using System.Web.Configuration;
using ExpertPdf.HtmlToPdf;

/// <summary>
/// Summary description for Tool
/// </summary>
public class Tool
{
    public static DataSet GetListas(string NombreMetodo)
    {
        #region Declaration
        DataSet dsDataSet = new DataSet();
        OracleConnection conn = new OracleConnection();
        #endregion

        try
        {
            #region Open Connection
            conn.ConnectionString = Global.ConnectionString;
            conn.Open();
            #endregion
            #region Create the command object
            OracleCommand comm = conn.CreateCommand();
            #endregion
            #region Set CommandText
            switch (NombreMetodo)
            {
                case "ListarEmpresas":
                    comm.CommandText = "PARAMETROS.ListarEmpresas";
                    break;
                case "ListarTipoDocumentosPago":
                    comm.CommandText = "PARAMETROS.ListarTipoDocumentosPago";
                    break;
                case "ListarFormasPago":
                    comm.CommandText = "PARAMETROS.ListarFormasPago";
                    break;
                case "ListarEstadosCorte":
                    comm.CommandText = "PARAMETROS.ListarEstadosCorte";
                    break;
                case "ListarEstadosCobranza":
                    comm.CommandText = "PARAMETROS.ListarEstadosCobranza";
                    break;
                case "ListarEstadosDocumentoPago":
                    comm.CommandText = "PARAMETROS.ListarEstadosDocumentoPago";
                    break;
                case "ListarEstadosPago":
                    comm.CommandText = "PARAMETROS.ListarEstadosPago";
                    break;
                case "ListarEstadosEliminacionPago":
                    comm.CommandText = "PARAMETROS.ListarEstadosEliminacionPago";
                    break;
                default:
                    break;
            }
            #endregion
            #region Set CommandType
            comm.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Create the parameter object
            System.Data.OracleClient.OracleParameter param = new System.Data.OracleClient.OracleParameter("cur", System.Data.OracleClient.OracleType.Cursor);
            param.Direction = ParameterDirection.Output;
            comm.Parameters.Add(param);
            #endregion
            #region Create the adapter and fill the DataSet
            System.Data.OracleClient.OracleDataAdapter adapter = new System.Data.OracleClient.OracleDataAdapter(comm);
            adapter.Fill(dsDataSet);
            #endregion
            return dsDataSet;
        }
        catch (Exception ex)
        {
            #region Set dataTable
            DataTable dataTable = new DataTable("table1");
            dataTable.Columns.Add("Error", typeof(string));
            dsDataSet.Tables.Add(dataTable);
            string xmlData = "<XmlDS><table1><Error>" + ex.Message.ToString() + "</Error></table1></XmlDS>";
            System.IO.StringReader xmlSR = new System.IO.StringReader(xmlData);
            dsDataSet.ReadXml(xmlSR, XmlReadMode.IgnoreSchema);
            #endregion
            return dsDataSet;
        }

        finally
        {
            #region Close Conn
            conn.Close();
            conn.Dispose();
            #endregion
        }

    }
    public static Usuario LoginWS(string Usuario, string Password)
    {
        #region Declaration
        OracleConnection myConnection = null;
        Usuario objUsuario = new Usuario();
        #endregion

        try
        {
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "UTILITY.LOGIN_WEB_SERVICE";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter op_USUARIO = cmd.Parameters.Add("p_login", OracleType.VarChar);
            op_USUARIO.Direction = ParameterDirection.Input;
            op_USUARIO.Value = Usuario;
            OracleParameter op_Password = cmd.Parameters.Add("p_password", OracleType.VarChar);
            op_Password.Direction = ParameterDirection.Input;
            op_Password.Value = Password;
            OracleParameter op_isOK = cmd.Parameters.Add("p_is_ok", OracleType.Number);
            op_isOK.Direction = ParameterDirection.Output;
            OracleParameter op_Message = cmd.Parameters.Add("p_mensaje_error", OracleType.VarChar, 1000);
            op_Message.Direction = ParameterDirection.Output;
            OracleParameter op_UsuarioID = cmd.Parameters.Add("p_usuario_ID", OracleType.Number);
            op_UsuarioID.Direction = ParameterDirection.Output;
            #endregion
            #region Execute ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            #region Set objUsuario
            if (op_isOK.Value.ToString() == "1")
            {
                objUsuario.isOK = true;
                objUsuario.Mensaje = null;
                objUsuario.UsuarioID = Convert.ToInt32(op_UsuarioID.Value.ToString());
            }
            else
            {
                objUsuario.isOK = false;
                objUsuario.Mensaje = op_Message.Value.ToString();
            }
            #endregion
            return objUsuario;
        }
        catch (Exception ex)
        {
            throw ex;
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
    public static int InsertarLog(string Token,
                                  string Server,
                                  string ClientIP,
                                  string Metodo,
                                  string XMLRequest,
                                  int TieneError)
    {
        #region Declaration
        OracleConnection myConnection = null;
        #endregion

        try
        {
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "WEBSERVICE.INSERTARLOG";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            #region Input
            OracleParameter p_Token = cmd.Parameters.Add("p_Token", OracleType.VarChar, 1000);
            p_Token.Direction = ParameterDirection.Input;
            p_Token.Value = Token;
            OracleParameter p_Server = cmd.Parameters.Add("p_Server", OracleType.VarChar, 1000);
            p_Server.Direction = ParameterDirection.Input;
            p_Server.Value = Server;
            OracleParameter p_ClienteIP = cmd.Parameters.Add("p_ClienteIP", OracleType.VarChar, 1000);
            p_ClienteIP.Direction = ParameterDirection.Input;
            p_ClienteIP.Value = ClientIP;
            OracleParameter p_Metodo = cmd.Parameters.Add("p_Metodo", OracleType.VarChar, 1000);
            p_Metodo.Direction = ParameterDirection.Input;
            p_Metodo.Value = Metodo;

            OracleParameter p_XmlRequest = cmd.Parameters.Add("p_XmlRequest", OracleType.Clob, XMLRequest.Length);
            p_XmlRequest.Direction = ParameterDirection.Input;
            if (XMLRequest.Length > 32767)
                p_XmlRequest.Value = XMLRequest.Substring(0, 32767);
            else
                p_XmlRequest.Value = XMLRequest;

            OracleParameter p_TieneError = cmd.Parameters.Add("p_TieneError", OracleType.Number);
            p_TieneError.Direction = ParameterDirection.Input;
            p_TieneError.Value = TieneError;
            #endregion
            #region Output
            OracleParameter p_Wlg_ID = cmd.Parameters.Add("p_Wlg_ID", OracleType.Number);
            p_Wlg_ID.Direction = ParameterDirection.Output;
            #endregion
            #endregion
            #region Execute ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
            return Convert.ToInt32(p_Wlg_ID.Value.ToString());
        }
        catch (Exception ex)
        {
            throw ex;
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
    public static void ActualizarLog(int LogID,
                                     string XMLResponse,
                                     double Tiempo,
                                     int UsuarioID,
                                     int TieneError,
                                     string MensajeError,
                                     string SourceError)
    {
        #region Declaration
        OracleConnection myConnection = null;
        #endregion

        try
        {
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "WEBSERVICE.ACTUALIZARLOG";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
            #region Set Parameter
            OracleParameter p_Wlg_ID = cmd.Parameters.Add("p_Wlg_ID", OracleType.Number);
            p_Wlg_ID.Direction = ParameterDirection.Input;
            p_Wlg_ID.Value = LogID;

            //OracleParameter p_XmlResponseTemp = cmd.Parameters.Add("p_XmlResponseTemp", OracleType.Clob);
            //p_XmlResponseTemp.Direction = ParameterDirection.Output;
            //OracleLob clob = (OracleLob)p_XmlResponseTemp.Value;
            //clob.Write(System.Text.Encoding.UTF8.GetBytes (XMLResponse), 0, XMLResponse.Length);
            //clob.Close();

            OracleParameter p_XmlResponse = cmd.Parameters.Add("p_XmlResponse", OracleType.Clob, XMLResponse.Length);
            p_XmlResponse.Direction = ParameterDirection.Input;
            if (XMLResponse.Length > 32767)
                p_XmlResponse.Value = XMLResponse.Substring(0, 32767);
            else
                p_XmlResponse.Value = XMLResponse;
           
            OracleParameter p_TiempoEjecucionSeg = cmd.Parameters.Add("p_TiempoEjecucionSeg", OracleType.Number);
            p_TiempoEjecucionSeg.Direction = ParameterDirection.Input;
            p_TiempoEjecucionSeg.Value = Tiempo;
            OracleParameter p_UsuarioID = cmd.Parameters.Add("p_UsuarioID", OracleType.Number);
            p_UsuarioID.Direction = ParameterDirection.Input;
            if (UsuarioID == 0)
            {
                p_UsuarioID.Value = OracleNumber.Null;
            }
            else
            {
                p_UsuarioID.Value = UsuarioID;
            }
            OracleParameter p_TieneError = cmd.Parameters.Add("p_TieneError", OracleType.Number);
            p_TieneError.Direction = ParameterDirection.Input;
            p_TieneError.Value = TieneError;
            OracleParameter p_MensajeError = cmd.Parameters.Add("p_MensajeError", OracleType.VarChar, 1000);
            p_MensajeError.Direction = ParameterDirection.Input;
            if (string.IsNullOrEmpty(MensajeError))
            {
                p_MensajeError.Value = String.Empty;
            }
            else
            {
                p_MensajeError.Value = MensajeError;
            }
            OracleParameter p_SourceError = cmd.Parameters.Add("p_SourceError", OracleType.Clob);
            p_SourceError.Direction = ParameterDirection.Input;
            if (string.IsNullOrEmpty(SourceError))
            {
                p_SourceError.Value = OracleLob.Null;
            }
            else
            {
                if (SourceError.Length > 32767)
                    p_SourceError.Value = SourceError.Substring(0, 32767);
                else
                    p_SourceError.Value = SourceError;
            }
            #endregion
            #region Execute ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
        }
        catch (Exception ex)
        {
            throw ex;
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

    public static void ClienteCRMLog(int Codigo,
                                     string RequestJson,
                                     string ResponseJson,
                                     bool EsActualizacion)
    {
        #region Declaration
        OracleConnection myConnection = null;
        #endregion

        try
        {
            #region Open Connection
            myConnection = new OracleConnection(Global.ConnectionString);
            myConnection.Open();
            #endregion
            #region Set OracleCommand
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = "UTILITY20.CLIENT_CRM_LOG";
            cmd.CommandType = CommandType.StoredProcedure;
            #endregion
           
            OracleParameter p_codigo = cmd.Parameters.Add("p_codigo", OracleType.Number);
            OracleParameter p_es_actualizacion = cmd.Parameters.Add("p_es_actualizacion", OracleType.Number);
            OracleParameter p_request_json = cmd.Parameters.Add("p_request_json", OracleType.Clob, RequestJson.Length);
            OracleParameter p_response_json = cmd.Parameters.Add("p_response_json", OracleType.Clob, ResponseJson.Length);

            p_codigo.Value = Codigo;
            p_es_actualizacion.Value = EsActualizacion ? 1 : 0;
            p_request_json.Value = RequestJson;
            p_response_json.Value = ResponseJson;

            #region Execute ExecuteNonQuery
            cmd.ExecuteNonQuery();
            #endregion
        }
        catch (Exception ex)
        {
            throw ex;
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


    public static string GetParametros(HttpRequest objRequest)
    {
        #region Declaration
        string InputXML = "";
        string[] arrParams;
        string strParams;
        #endregion
        if (objRequest != null)
        {
            if (objRequest is HttpRequest)
            {
                InputXML = "<Parameters>";
                for (int i = 0; i < objRequest.Params.Count; i++)
                {
                    arrParams = objRequest.Params.GetValues(i);
                    strParams = "";
                    for (int j = 0; j < arrParams.Length; j++)
                    {
                        strParams = strParams + arrParams[j].ToString();
                    }

                    InputXML = InputXML + "<" + objRequest.Params.GetKey(i) + ">" + strParams + "</" + objRequest.Params.GetKey(i) + ">";
                }
                InputXML = InputXML + "</Parameters>";
            }
        }
        return InputXML;
    }

    public static string SerializeObject(Object pObject, Type TypeObject)
    {
        #region Declaration
        string XmlizedString = null;
        MemoryStream memoryStream = new MemoryStream();
        XmlSerializer xs = new XmlSerializer(TypeObject);
        XmlTextWriter xmlTextWriter;
        #endregion
        if (pObject != null)
        {
            xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            xs.Serialize(xmlTextWriter, pObject);
            memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
            XmlizedString = UTF8ByteArrayToString(memoryStream.ToArray());
            #region Remove Start Character
            if ((XmlizedString != "") && (XmlizedString != null))
            {
                if (XmlizedString.Substring(0, 1) != "<")
                    XmlizedString = XmlizedString.Substring(1, XmlizedString.Length - 1);
            }
            #endregion
        }
        return XmlizedString;
    }

    public static string SerializeObject(Object pObject, int TypeObject)
    {
        #region Declaration
        String XmlizedString = null;
        MemoryStream memoryStream = new MemoryStream();
        XmlSerializer xs = new XmlSerializer(typeof(LeerClienteResult));
        XmlTextWriter xmlTextWriter;
        #endregion
        #region switch Type Object
        switch (TypeObject)
        {
            case 1:
                xs = new XmlSerializer(typeof(LeerClienteResult));
                break;
            case 2:
                xs = new XmlSerializer(typeof(LeerClientePorDirecciónResult));
                break;
            case 3:
                xs = new XmlSerializer(typeof(LeerLocalidadesResult));
                break;
            case 4:
                xs = new XmlSerializer(typeof(ComprobanteDePagoResult));
                break;
            case 5:
                xs = new XmlSerializer(typeof(ConsultaDeFechasResult));
                break;

            case 6:
                xs = new XmlSerializer(typeof(CartolaDeFacturacionResult));
                break;

            case 7:
                xs = new XmlSerializer(typeof(CartolaDeConsumosResult));
                break;

            case 8:
                xs = new XmlSerializer(typeof(LeerEmpresasResult));
                break;

            case 9:
                xs = new XmlSerializer(typeof(Status));
                break;

            case 10:
                xs = new XmlSerializer(typeof(RequerimientosClienteResult));
                break;

            case 11:
                xs = new XmlSerializer(typeof(CorteSuministroResult));
                break;

            case 12:
                xs = new XmlSerializer(typeof(ConsultaOtrosDatosResult));
                break;

            case 13:
                xs = new XmlSerializer(typeof(ValidarClienteResult));
                break;
            
            case 14:
                xs = new XmlSerializer(typeof(RegistroClienteResult));
                break;
            
            case 15:
                xs = new XmlSerializer(typeof(ConsultaDatosRegistroClienteResult));
                break;

            case 16:
                xs = new XmlSerializer(typeof(ModificarRegistroClienteResult));
                break;           

            case 17:
                xs = new XmlSerializer(typeof(IngresarRequerimientoResult));
                break;  
         
            case 18:
                xs = new XmlSerializer(typeof(ConsultaHistoricoPagosResult));
                break;  

            case 19:
                xs = new XmlSerializer(typeof(RecuperarUltimasBoletasResult));
                break;  

            case 20:
                xs = new XmlSerializer(typeof(ModificaClaveClienteResult));
                break;  

            case 21:
                xs = new XmlSerializer(typeof(IngresarServicioClienteResult));
                break;  

            case 22:
                xs = new XmlSerializer(typeof(EliminarServicioClienteResult));
                break;  

            case 23:
                xs = new XmlSerializer(typeof(IngresarConsultaClienteResult));
                break;  

            case 24:
                xs = new XmlSerializer(typeof(ConsultaServiciosClienteResult));
                break;  

            case 25:
                xs = new XmlSerializer(typeof(ConsultaClientesRegistradosResult));
                break;  

            case 26:
                xs = new XmlSerializer(typeof(ConsultaTiposRequerimientosResult));
                break;  

            case 27:
                xs = new XmlSerializer(typeof(GetPDFResult));
                break;
            case 28:
                xs = new XmlSerializer(typeof(FichaComercialResult));
                break;
            case 29:
                xs = new XmlSerializer(typeof(IngresoComprobantePagoResult));
                break;
            case 30:
                xs = new XmlSerializer(typeof(EstadoConvenioResult));
                break;
            case 31:
                xs = new XmlSerializer(typeof(HorarioReposicionResult));
                break;
            case 32:
                xs = new XmlSerializer(typeof(MandatoNoGenerarImpresoResult));
                break;
            case 33:
                xs = new XmlSerializer(typeof(ConsultaDesplazamientoPagoResult));
                break;
            case 34:
                xs = new XmlSerializer(typeof(IngresoDesplazamientoPagoResult));
                break;
            case 35:
                xs = new XmlSerializer(typeof(ListarTipoEmergenciaResult));
                break;
            case 36:
                xs = new XmlSerializer(typeof(ListarSubtipoEmergenciaResult));
                break;
            case 37:
                xs = new XmlSerializer(typeof(LecturaInformadaPorClienteResult));
                break;
            case 38:
                xs = new XmlSerializer(typeof(SolicitudCambioNombreResult));
                break;
            case 39:
                xs = new XmlSerializer(typeof(SolicitudCertificadoDeudaResult));
                break;  
             case 40:
                xs = new XmlSerializer(typeof(ListaServicioPorCuartelResult));
                break; 
             case 41:
                xs = new XmlSerializer(typeof(EliminarClienteResult));
                break;
             case 42:
                xs = new XmlSerializer(typeof(AnulaNoGenerarImpresoResult));
                break;
             case 43:
                 xs = new XmlSerializer(typeof(ListaServicioPorCuartelNResult));
                break;  
             case 44:
                 xs = new XmlSerializer(typeof(IngresarEmergenciaResult));
                break;
             case 45:
                 xs = new XmlSerializer(typeof(ConfirmaEmailResult));
                break;
             case 46:
                 xs = new XmlSerializer(typeof(ConsultaCortesPublicadosResult));
                break;
            case 47:
                 xs = new XmlSerializer(typeof(ConsultaInfoAdicionalCortesResult));
                break;
            case 48:
                 xs = new XmlSerializer(typeof(ServicioValidadoSGCResult));
                break;
            case 49:
                 xs = new XmlSerializer(typeof(ConfirmaMandatoResult));
                break;
            case 50:
                 xs = new XmlSerializer(typeof(DireccionSGCResult));
                break;
            case 51:
                xs = new XmlSerializer(typeof(ConsultaDatosRegistroClienteNewResult));
                break;
            case 52:
                xs = new XmlSerializer(typeof(ConsultaServiciosClienteNewResult));
                break;
            case 53:
                xs = new XmlSerializer(typeof(RecuperarUltimasBoletasNewResult));
                break;
            case 54:
                xs = new XmlSerializer(typeof(ModificaServicioClienteResult));
                break;
            case 55:
                xs = new XmlSerializer(typeof(ConsultaDatosRegistroClientedos));
                break;
            case 56:
                xs = new XmlSerializer(typeof(DatosFacturaciondos));
                break;
            case 57:
                xs = new XmlSerializer(typeof(LeeComunas));
                break;
            case 58:
                xs = new XmlSerializer(typeof(ModificarEmailClientedos));
                break;
            case 59:
                xs = new XmlSerializer(typeof(LocalidadesSINCdos));
                break;
            case 60:
                xs = new XmlSerializer(typeof(TipoClientesSINCdos));
                break;
            case 61:
                xs = new XmlSerializer(typeof(ListarSolicitudesSINCdos));
                break;
            case 62:
                xs = new XmlSerializer(typeof(ListarIngenierosProyectistasSINCdos));
                break;
            case 63:
                xs = new XmlSerializer(typeof(TiposDeSolicitudSINCdos));
                break;
            case 64:
                xs = new XmlSerializer(typeof(EstadoSolicitudSINCdos));
                break;
            case 65:
                xs = new XmlSerializer(typeof(ModificaEnvioDocOnlinedos));
                break;     
            case 66:
                xs = new XmlSerializer(typeof(ObtieneHorarioReposicionResult));
                break;
            case 67:
                xs = new XmlSerializer(typeof(ObtieneHexadecimalinsertos));
                break;
            case 68:
                xs = new XmlSerializer(typeof(ListadoEmpresasVenpro));
                break;
            case 69:
                xs = new XmlSerializer(typeof(ListadoEstReqVenpro));
                break;
            case 70:
                xs = new XmlSerializer(typeof(ListadoTipoReqVenpro));
                break;
            case 71:
                xs = new XmlSerializer(typeof(ListCalendarioPagoVenpro));
                break;
            case 72:
                xs = new XmlSerializer(typeof(ConsultaDatosEmpVenpro));
                break;
            case 73:
                xs = new XmlSerializer(typeof(ValidarProveedordos));
                break;
            case 74:
                xs = new XmlSerializer(typeof(IngresoProveedordos));
                break;
            case 75:
                xs = new XmlSerializer(typeof(ModificaProveedordos));
                break;
            case 76:
                xs = new XmlSerializer(typeof(ListadoDocumentosVenprodos));
                break;
            case 77:
                xs = new XmlSerializer(typeof(ListadoRequerimientosVenprodos));
                break;
            case 78:
                xs = new XmlSerializer(typeof(ObtieneProveedorRegistradoVenprodos));
                break;

            case 79:
                xs = new XmlSerializer(typeof(obtieneresprrequerimientoVenprodos));
                break;

            case 80:
                xs = new XmlSerializer(typeof(datossolicitantesincdos));
                break;

            case 81:
                xs = new XmlSerializer(typeof(RegistraRequerimientoVenprodos));
                break;
            case 82:
                xs = new XmlSerializer(typeof(RegistrarIngenieroProyectistados));
                break;

            case 83:
                xs = new XmlSerializer(typeof(RegistrarSolicitudFactibilidaddos));
                break;
            case 84:
                xs = new XmlSerializer(typeof(IngresoArchivosSolicitud));
                    break;
            case 85:
                    xs = new XmlSerializer(typeof(FormasDePagoV));
                    break;
            case 86:
                    xs = new XmlSerializer(typeof(ModificaDatosEmpresa));
                    break;
            case 87:
                    xs = new XmlSerializer(typeof(FichaComercialdosResult));
                    break;
            case 88:
                    xs = new XmlSerializer(typeof(ConsultarDatosregistroproveedorVenprodos));
                    break;
            case 89:
                    xs = new XmlSerializer(typeof(EstadoSubsidio));
                    break;
            case 90:
                    xs = new XmlSerializer(typeof(Consumos));
                    break;
            case 91:
                    xs = new XmlSerializer(typeof(SolicitudCrearConvenio));
                    break;
            case 92:
                    xs = new XmlSerializer(typeof(ValidaPieConvenio));
                    break;
            case 93:
                    xs = new XmlSerializer(typeof(ValidaPieConvenio));
                    break;
            case 94:
                    xs = new XmlSerializer(typeof(Convenio));
                    break;
			case 95:
					xs = new XmlSerializer(typeof(SintomasResult));
					break;
			case 96:
					xs = new XmlSerializer(typeof(Sintoma));
					break;
			case 97:
					xs = new XmlSerializer(typeof(ComplementosSintomaResult));
					break;
			case 98:
					xs = new XmlSerializer(typeof(IngresarComplementoRequerimientoResult));
					break;
            case 100:
                    xs = new XmlSerializer(typeof(DatosConveniosResult));
                    break;
            case 101:
                xs = new XmlSerializer(typeof(BancosV));
                break;
            case 102:
                xs = new XmlSerializer(typeof(TIPOCUENTAV));
                break;
            case 103:
                xs = new XmlSerializer(typeof(ListarServicioCliente));
                break;
            case 104:
                xs = new XmlSerializer(typeof(RegistrarServiciosClienteQR));
                break;
            case 105:
                xs = new XmlSerializer(typeof(InhibirRecargo));
                break;
            case 106:
                xs = new XmlSerializer(typeof(ListarAdjuntosRiles));
                break;

            case 107:
                xs = new XmlSerializer(typeof(RecuperaClave));
                break;

            case 108:
                xs = new XmlSerializer(typeof(Suscripdespachoelectronico));
                break;
            case 109:
                xs = new XmlSerializer(typeof(ConsultaTiposConvenioTextoResult));
                break;
            case 110:
                xs = new XmlSerializer(typeof(FichaComercialdos2Result));
                break;
            case 111:
                xs = new XmlSerializer(typeof(CartolaDeConsumosTelelecturaResult));
                break;
        }
        #endregion
        xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
        xs.Serialize(xmlTextWriter, pObject);
            memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
        XmlizedString = UTF8ByteArrayToString(memoryStream.ToArray());
        #region Remove Start Character
        if ((XmlizedString != "") && (XmlizedString != null))
        
        {
            if (XmlizedString.Substring(0, 1) != "<")
                XmlizedString = XmlizedString.Substring(1, XmlizedString.Length - 1);
        }
        #endregion
        return XmlizedString;
    }


    public static string SerializeToJSON(Object pObject)
    {
        return Newtonsoft.Json.JsonConvert.SerializeObject(pObject, Newtonsoft.Json.Formatting.Indented);
    }
    private static String UTF8ByteArrayToString(Byte[] characters)
    {

        UTF8Encoding encoding = new UTF8Encoding();
        String constructedString = encoding.GetString(characters);
        return (constructedString);
    }
    public static string ConvertHTMLToPDF(string URL)
    {
        string PDFName = Guid.NewGuid().ToString() + ".pdf";
        PdfConverter pdfConverter = new PdfConverter();
        pdfConverter.PdfDocumentOptions.PdfPageSize = PdfPageSize.Letter;
        pdfConverter.PdfDocumentOptions.PdfCompressionLevel = PdfCompressionLevel.Normal;
        //pdfConverter.PdfDocumentOptions.LeftMargin = 30;
        //pdfConverter.PdfDocumentOptions.RightMargin = 5;
        //pdfConverter.PdfDocumentOptions.TopMargin = 5;
        //pdfConverter.PdfDocumentOptions.BottomMargin = 5;
        pdfConverter.PdfDocumentOptions.GenerateSelectablePdf = true;
        pdfConverter.ActiveXEnabled = true;
        pdfConverter.ActiveXEnabledInImage = true;
        pdfConverter.ScriptsEnabled = true;
        pdfConverter.PdfDocumentOptions.ShowHeader = false;
        pdfConverter.PdfDocumentOptions.ShowFooter = false;
        pdfConverter.PdfFooterOptions.FooterTextColor = Color.Black;
        pdfConverter.PdfFooterOptions.DrawFooterLine = false;
        pdfConverter.PdfFooterOptions.PageNumberText = "Page";
        pdfConverter.PdfFooterOptions.ShowPageNumber = true;
        pdfConverter.LicenseKey = "IwgSAxsDEREQAxUNEwMQEg0SEQ0aGhoa";
        pdfConverter.ConversionDelay = 2;
        pdfConverter.PdfDocumentOptions.PdfCompressionLevel = PdfCompressionLevel.Best;
        byte[] downloadBytes = pdfConverter.GetPdfFromUrlBytes(URL);
        using (System.IO.Stream s = System.IO.File.Create(WebConfigurationManager.AppSettings["PathPDF"].ToString() + PDFName))
        {
            s.Write(downloadBytes, 0, downloadBytes.Length);
        }
        return WebConfigurationManager.AppSettings["URLPDF"].ToString() + PDFName;
    }
}
