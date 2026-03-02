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
using System.Collections.Generic;


#region ConsultaTiposConvenioResult
public class ConsultaTiposConvenioResult
{
    public Status Status;
    public TipoID[] Servicios;
}
public class TipoID
{
    public int id_tipo_convenio;
    public string nom_tipo_convenio;

}
#endregion

#region ConsultaTiposConvenioTextoResult
public class ConsultaTiposConvenioTextoResult
{
    public Status Status;
    public TipoID_Texto[] Servicios;
}
public class TipoID_Texto
{
    public int id_tipo_convenio;
    public string nom_tipo_convenio;
    public string texto_convenio;
}
#endregion
#region Utility
public class Status
{
    public bool isOK;
    public string Mensaje;
    public string TokenSoporte;
}
public class Usuario
{
    public bool isOK;
    public string Mensaje;
    public int UsuarioID;
}
#endregion

#region Comercial

#region LeerClienteResult
public class LeerClienteResult
{
    public Status Status;
    public Cliente Cliente;
}

public class Cliente
{
    public string Rut;
    public string Nombre;
    public string Direccion;
    public string Localidad;
}
#endregion

#region LeerClientePorDirecciónResult
public class LeerClientePorDirecciónResult
{
    public Status Status;
    public Servicio[] Servicios;
}

public class Servicio
{
    public int ClienteID;
    public string Direccion;
}
#endregion

#region LeerLocalidadesResult
public class LeerLocalidadesResult
{
    public Status Status;
    public Localidad[] Localidades;
}

public class Localidad
{
    public int LocalidadID;
    public string Nombre;
}
#endregion

#region LeerComunasCRMResult
public class LeerComunasCRMResult
{
    public Status Status;
    public ComunaCRM[] Comunas;
}

public class ComunaCRM
{
    public int ID;
    public string Nombre;
}
#endregion

#region LeerLocalidadesResult
public class LeerCiudadesCMRResult
{
    public Status Status;
    public CiudadCRM[] Ciudades;
}

public class CiudadCRM
{
    public int ID;
    public string Nombre;
}
#endregion


#region ComprobanteDePagoResult
public class ComprobanteDePagoResult
{
    public Status Status;
    public Deuda Deuda;
}

public class Deuda
{
    public int DeudaTotal;
    public int DocumentoVencido;
    public int SaldoAnterior;
    public int Cobranza;
    public int MontoBomberos;
}
#endregion

#region ConsultaDeFechasResult
public class ConsultaDeFechasResult
{
    public Status Status;
    public DetalleFechas DetalleFechas;
}

public class DetalleFechas
{
    public string FechaUltimaLectura;
    public string FechaProximaLectura;
    public string FechaUltimaFacturacion;
    public string FechaVencimientoUltimaFacturacion;
    public string FechaNotificacion;
    public string FechaCorte;
    public string EstadoDeCorte;
}
#endregion

#region CartolaDeFacturacionResult
public class CartolaDeFacturacionResult
{
    public Status Status;
    public Cartola[] Cartolas;
}

public class Cartola
{
    public string Fecha;
    public string Movimiento;
    public string Cargo;
    public string Abono;
    public string Saldo;
}
#endregion

#region CartolaDeConsumosResult
public class CartolaDeConsumosResult
{
    public Status Status;
    public Consumo[] Consumos;
}

public class Consumo
{
    public string FechaLectura;
    public string Lectura;
    public string Valor;
}
#endregion
#region LeerEmpresasResult
public class LeerEmpresasResult
{
    public Status Status;
    public Empresa[] Empresas;
}

public class Empresa
{
    public int EmpresaID;
    public string Nombre;
}
#endregion

#region RequerimientosClienteResult
public class RequerimientosClienteResult
{
    public Status Status;
    public List<RequerimientoCliente> Requerimientos;
}

public class Requerimiento
{
    public int Numero;
    public string Tipo;
    public string FechaCreacion;
    public string Estado;
    public string Descripcion;
    public string CodigoRequerimiento;
    public string DescripcionRequerimiento;
}

public class RequerimientosClienteRequest
{
    public string IDServicio { get; set; }
    public string NroCliente { get; set; }
    public string FechaDesde { get; set; }
    public string NroRequerimiento { get; set; }
}

public class RequerimientoCliente
{
    public string NCaso { get; set; }
    public string FCreacion { get; set; }
    public string Estado { get; set; }
    public string Sintoma { get; set; }
    public string CSintoma { get; set; }
    public string Diagnostico { get; set; }
    public string CDiagnostico { get; set; }
    public string Solucion { get; set; }
    public string TipoRequerimiento { get; set; }
    public string RespuestaCliente { get; set; }
}

public class RequerimientosClienteRootObject
{
    public RequerimientosClienteRequest Request { get; set; }
}

public class RequerimientosClienteResponse
{
    public string Descripcion { get; set; }
    public int IsOk { get; set; }
    public string Mensaje { get; set; }
    public string Casos { get; set; }
}
#endregion

#region CorteSuministroResult
public class CorteSuministroResult
{
    public Status Status;
    public Corte[] Cortes;
}

public class Corte
{
    public string Importancia;
    public string Encabezado;
    public string Glosa;
    public string FechaInicio;
    public string FechaFin;
}
#endregion

#region ConsultaOtrosDatosResult
public class ConsultaOtrosDatosResult
{
    public Status Status;
    public Datos Datos;
}

public class Datos
{
    public string Ruta;
    public string Medidor;
    public string Subsidio;
    public string Convenio;
    public string GrupoFacturacion;
    public string LecturaActual;
    public string LecturaAnterior;
    public string ClaveLectura;
    public string ConsumoPeriodo;
    public string TipoCliente;
    public string EstadoActivacion;
}
#endregion

#region ValidarClienteResult
public class ValidarClienteResult
{
    public Status Status;
    public string Nombre;
}
#endregion

#region Suscripcion despacho electronico
public class Suscripdespachoelectronico
{
    public Status Status;
}
#endregion


#region RegistroClienteResult
public class RegistroClienteResult
{
    public Status Status;
}


public class RegistroClienteRequest
{
    public string RUT { get; set; }
    public string DV { get; set; }
    public string NombresCliente { get; set; }
    public string ApellidoPaterno { get; set; }
    public string ApellidoMaterno { get; set; }
    public string TelefonoNumero1 { get; set; }
    public string TelefonoNumero2 { get; set; }
    public string CorreoElectronico { get; set; }
    public string Calle { get; set; }
    public string NumeroMunicipal { get; set; }
    public string Departamento { get; set; }
    public string InformacionAdicional { get; set; }
    public string RutNormalizado { get; set; }
    public string Comuna { get; set; }
    public string Ciudad { get; set; }
    public string RegistroWeb { get; set; }
    public string CodigoCanalIngresoCliente { get; set; }
}

public class RegistroClienteRootObject
{
    public List<RegistroClienteRequest> Request { get; set; }
}

public class RegistroClienteResponse
{
    public string Descripcion { get; set; }
    public string GUID { get; set; }
    public string IsOK { get; set; }
    public string Mensaje { get; set; }
}

public class RegistroClienteEmpresaRootObject
{
    public List<RegistroClienteEmpresaRequest> Request { get; set; }
}

public class RegistroClienteEmpresaRequest
{
    public string RazonSocial { get; set; }
    public string GiroEmpresa { get; set; }
    public string CorreoElectronico { get; set; }
    public string Telefono1 { get; set; }
    public string Telefono2 { get; set; }
    public string Calle { get; set; }
    public string NumeroMunicipal { get; set; }
    public string Departamento { get; set; }
    public string InformacionAdicional { get; set; }
    public string Comuna { get; set; }
    public string Ciudad { get; set; }
    public string NombreRep { get; set; }
    public string ApellidoPaternoRep { get; set; }
    public string ApellidoMaternoRep { get; set; }
    public string RUTRep { get; set; }
    public string RutNormalizadoRep { get; set; }
    public string DVRep { get; set; }
    public string Telefono1Rep { get; set; }
    public string Telefono2Rep { get; set; }
    public string CorreoElectronicoRep { get; set; }
    public string RutEmpresa { get; set; }
    public string DvEmpresa { get; set; }
    public string RutNormalizado { get; set; }
    public string RegistradoWeb { get; set; }
}

public class RegistroClienteEmpresaResponse
{
    public string Descripcion { get; set; }
    public string GUID { get; set; }
    public string IsOK { get; set; }
    public string Mensaje { get; set; }
}

#endregion

#region ConsultaDatosRegistroClienteResult
public class ConsultaDatosRegistroClienteResult
{
    public Status Status;
    public RegistroCliente RegistroCliente;
}

public class RegistroCliente
{
    public int ClienteRut;
    public string ClienteDV;
    public string ClienteClave;
    public string ClienteNombre;
    public string ClienteEmail;
    public string ClienteFono;
    public string ClienteDireccionCalle;
    public int ClienteDireccionNumero;
    public string ClienteDireccionDepto;
    public string ClienteDireccionComuna;
    public bool ClienteRecibeBoletaPorEmail;
    public bool ClienteRecibeInfoPorEmail;
}
#endregion

#region ConsultaDatosRegistroClienteNewResult
public class ConsultaDatosRegistroClienteNewResult
{
    public Status Status;
    public RegistroClienteNew RegistroClienteNew;
}

public class RegistroClienteNew
{
    public int ClienteRut;
    public string ClienteDV;
    public string ClienteClave;
    public string ClienteNombre;
    public string ClienteEmail;
    public string ClienteFono;
    public string ClienteCelular;
    public string ClienteDireccionCalle;
    public int ClienteDireccionNumero;
    public string ClienteDireccionDepto;
    public string ClienteDireccionComuna;
    public bool ClienteRecibeBoletaPorEmail;
    public bool ClienteRecibeInfoPorEmail;
    public string ClienteSexo;
    public string ClienteEstado;
}
#endregion

#region ModificarRegistroClienteResult
public class ModificarRegistroClienteResult
{
    public Status Status;
}
#endregion

#region IngresarRequerimientoResult
public class IngresarRequerimientoResult
{
    public Status Status;
    public string N_CASO;
}


public class RequerimientoRequest
{
    public string IDServicio { get; set; }
    public string Nrocliente { get; set; }
    public string Sintoma { get; set; }
    public string ComplementoSintoma { get; set; }
    public string AdjuntoB64 { get; set; }
    public string NombreAdjunto { get; set; }
    public string ExtensionAdjunto { get; set; }
    public string ComentariosCasos { get; set; }
    public string Canal { get; set; }
    public bool Hallazgo { get; set; }
    public string MedioIngreso { get; set; }
    public string FuenteRequerimiento { get; set; }
    public string LecturaInformada { get; set; }
    public string FechaLectura { get; set; }
    //public string NroRequerimiento { get; set; }
}

public class RequerimientoRootObject
{
    public RequerimientoRequest[] Request { get; set; }
}

public class ArchivosRequest
{
    public string AdjuntoB641 { get; set; }
    public string NombreAdjunto1 { get; set; }
    public string ExtensionAdjunto1 { get; set; }

}

public class RequerimientoArchivosRequest
{
    public string IDServicio { get; set; }
    public string Nrocliente { get; set; }
    public string Sintoma { get; set; }
    public string ComplementoSintoma { get; set; }
    public string ComentariosCasos { get; set; }
    public string Canal { get; set; }
    public bool Hallazgo { get; set; }
    public string MedioIngreso { get; set; }
    public string FuenteRequerimiento { get; set; }
    public string LecturaInformada { get; set; }
    public string FechaLectura { get; set; }
    public ArchivosRequest[] ArchivosBase64 { get; set; }
    //public string NroRequerimiento { get; set; }
}

public class RequerimientoArchivosRootObject
{
    public RequerimientoArchivosRequest[] Request { get; set; }
}

public class IngresarRequerimientoResponse
{
    public string Descripcion { get; set; }
    public string Mensaje { get; set; }
    public string N_CASO { get; set; }
    public int Resultado { get; set; }
    public int IsOK { get; set; }
    public int adn_estadocreacionrequerimiento { get; set; }
    public string detallecreacionrequerimiento { get; set; }
}

public class IngresoRequerimientoRequest
{
    public string AdjuntoB64 { get; set; }
    public string NombreAdjunto { get; set; }
    public string ExtensionAdjunto { get; set; }
    public string ComentariosCasos { get; set; }
    public string NroRequerimiento { get; set; }
}

public class IngresoRequerimientoRootObject
{
    public IngresoRequerimientoRequest[] Request { get; set; }
}

public class IngresarComplementoRequerimientoResponse
{
    public string Descripcion { get; set; }
    public int IsOK { get; set; }
    public string Mensaje { get; set; }
}

public class IngresarComplementoRequerimientoResult
{
    public Status Status;
}

#endregion

#region IngresarEmergencia
public class IngresarEmergenciaResult
{
    public Status Status;
}
#endregion

#region ConsultaHistoricoPagosResult
public class ConsultaHistoricoPagosResult
{
    public Status Status;
    public Pago[] Pagos;
}

public class Pago
{
    public string FechaPago;
    public string Descripcion;
    public int Monto;
}
#endregion

#region RecuperarUltimasBoletasResult
public class RecuperarUltimasBoletasResult
{
    public Status Status;
    public Documento Documentos;
}

public class Documento
{
    public string WebAddress1;
    public string WebAddress2;
    public string WebAddress3;
}
#endregion

#region RecuperarUltimasBoletasResult
public class RecuperarUltimasBoletasNewResult
{
    public Status Status;
    public DocumentoNew[] DocumentosNew;
}

public class DocumentoNew
{
    public string WebAddress;
}
#endregion

#region RecuperarUltimosRielesResult
public class RecuperarUltimosRielesResult
{
    public Status Status;
    public DocumentoRiles[] DocumentosRiles;
}

public class DocumentoRiles
{
    public string Mes;
    public string SharePointQuery;
}
#endregion

#region ModificaClaveClienteResult
public class ModificaClaveClienteResult
{
    public Status Status;
}
#endregion

#region ModificaServicioClienteResult
public class ModificaServicioClienteResult
{
    public Status Status;
}
#endregion

#region IngresarServicioClienteResult
public class IngresarServicioClienteResult
{
    public Status Status;
}
#endregion

#region EliminarServicioClienteResult
public class EliminarServicioClienteResult
{
    public Status Status;
}
#endregion

#region IngresarConsultaClienteResult
public class IngresarConsultaClienteResult
{
    public Status Status;
}
#endregion

#region ConsultaServiciosClienteResult
public class ConsultaServiciosClienteResult
{
    public Status Status;
    public ServicioID[] Servicios;
}
public class ServicioID
{
    public string ID;
}
#endregion

#region ConsultaServiciosClienteNewResult
public class ConsultaServiciosClienteNewResult
{
    public Status Status;
    public ServicioIDNew[] Servicios;
}
public class ServicioIDNew
{
    public string ID;
    public string RecibeBoletaPapel;
    public string RecibeInfoCorreo;
    public string TieneRiles;
}
#endregion

#region ConsultaClientesRegistradosResult
public class ConsultaClientesRegistradosResult
{
    public Status Status;
    public ClienteRegistrado[] ClientesRegistrados;
}

public class ClienteRegistrado
{
    public string Nombre;
    public string Email;
    public string ClienteEstado;
}
#endregion

#region ConsultaTiposRequerimientosResult
public class ConsultaTiposRequerimientosResult
{
    public Status Status;
    public TipoRequerimiento[] Requerimientos;
}

public class TipoRequerimiento
{
    public string ID;
    public string Descripcion;
}

#endregion

#region GetPDFResult
public class GetPDFResult
{
    public Status Status;
    public string URLPDF;
}
#endregion

#region FichaComercialResult
public class FichaComercialResult
{
    public Status Status;
    public FichaComercial FichaComercial;
}

public class FichaComercial
{
    public string SaldoAnterior;
    public string SaldoActual;
    public string DeudaTotal;
    public string FechaFacturacion;
    public string FechaVencimiento;
    public string FechaProximaLectura;
    public string ConsumoPeriodo;
    public string LecturaActual;
    public string LecturaAnterior;
    public string EstadoCorte;
    public string FechaNotificacion;
    public string CorteaPartirDe;
    public string Localidad;
    public string Direccion;
    public string Nombre;
    public string TieneConvenio;
    public string TieneSubsidio;
    public string FechaTerminoSubsidio;
    public string TieneRequerimientoAbierto;
}
#endregion

#region IngresoComprobantePagoResult
public class IngresoComprobantePagoResult
{
    public Status Status;
    public IngresoComprobantePago IngresoComprobantePago;
}

public class IngresoComprobantePago
{
    public string NumComprobante;
    public string NombreCliente;
    public string Direccion;
    public string Ciudad;
    public string FechaFacturacion;
    public string FechaVencimiento;
    public string FechaEmision;
    public string FechaVigencia;
    public string CodigoBarra;

}
#endregion

#region EstadoConvenioResult
public class EstadoConvenioResult
{
    public Status Status;
    public EstadoConvenio EstadoConvenio;
}

public class EstadoConvenio
{
    public string Validacion;
    public string NumConvenio;
    public string SaldoConvenio;
    public string MontoCuota;
    public string CuotasEmitidas;
    public string MontoConvenido;
    public string MontoPie;
    public string CuotasConvenidas;
    public string FechaConvenio;
    public string TieneConvenio;
    public string CodBarra;
    public string NombreConvenio;
}
#endregion

#region HorarioReposicionResult
public class HorarioReposicionResult
{
    public Status Status;
    public HorarioReposicion HorarioReposicion;
}

public class HorarioReposicion
{
    public string FechaOrdenReposicion;
    public string Respuesta;

}
#endregion

#region MandatoNoGenerarImpreso
public class MandatoNoGenerarImpresoResult
{
    public Status Status;
    public MandatoNoGenerarImpreso MandatoNoGenerarImpreso;
}

public class MandatoNoGenerarImpreso
{
    public string MandatoID;
    public string Respuesta;

}
#endregion

#region ConsultaDesplazamientoPago
public class ConsultaDesplazamientoPagoResult
{
    public Status Status;
    public ConsultaDesplazamientoPago ConsultaDesplazamientoPago;
}

public class ConsultaDesplazamientoPago
{
    public string FechaDesplazamiento;
    public string Respuesta;

}
#endregion

#region IngresoDesplazamientoPago
public class IngresoDesplazamientoPagoResult
{
    public Status Status;
    public IngresoDesplazamientoPago IngresoDesplazamientoPago;
}

public class IngresoDesplazamientoPago
{
    public string FechaDesplazamiento;

}
#endregion

#region ListarTiposEmergencia
public class ListarTipoEmergenciaResult
{
    public Status Status;
    public TipoEmergencia[] Emergencia;
}

public class TipoEmergencia
{
    public string ID;
    public string Descripcion;
}
#endregion

#region ListarSubtipoEmergencia
public class ListarSubtipoEmergenciaResult
{
    public Status Status;
    public SubtipoEmergencia[] SubtipoEmergencia;
}

public class SubtipoEmergencia
{
    public string ID;
    public string Descripcion;
}
#endregion

#region LecturaInformadaPorClienteResult
public class LecturaInformadaPorClienteResult
{
    public Status Status;
    public LecturaInformadaPorCliente LecturaInformadaPorCliente;
}

public class LecturaInformadaPorCliente
{
    public string Respuesta;
    public string CoordinaInspeccion;


}


public class ServicioRequest
{
    public string ServicioID { get; set; }
}

public class EmpresaRequest
{
    public string ID { get; set; }
}

public class LecturaRequest
{
    public int Medicion { get; set; }
    public string Fecha { get; set; }
    public string Descripcion { get; set; }
}

public class LecturaRootObject
{
    public ServicioRequest Servicio { get; set; }
    public EmpresaRequest Empresa { get; set; }
    public LecturaRequest Lectura { get; set; }
    public string RutUsuarioCrm { get; set; }
    public string DvUsuarioCrm { get; set; }
    public string NumReq { get; set; }
    public string Origen { get; set; }
    public int Canal { get; set; }
}

public class LecturaValidaRequest
{
    public int IdEmpresa { get; set; }
    public string IdServicio { get; set; }
    public int Lectura { get; set; }
    public string Descripcion { get; set; }
}

public class LecturaValidaResponse
{
    public string IsOk { get; set; }
    public string b_permite { get; set; }
    public string Respuesta { get; set; }
}

public class LecturaValidaResult
{
    public Status Status;
    public string Permite;
}

public class LecturaInformadaRequest
{
    public int IdEmpresa { get; set; }
    public string IdServicio { get; set; }
    public int Lectura { get; set; }
    public string FechaLect_terreno { get; set; }
    public string FechaIngresoLectura { get; set; }
    public string Origen { get; set; }
    public string ProcesoOrigen { get; set; }
    public int BLectRefact { get; set; }
    public string MSJValidacion { get; set; }
    public string LecturaProporcional { get; set; }
    public string URLRespaldo { get; set; }
    public string Coordenada_x { get; set; }
    public string Coordenada_y { get; set; }
    public string Descripcion { get; set; }
    public int Canal { get; set; }
    public int Rut { get; set; }
    public string Dv { get; set; }
}

public class LecturaInformadaResponse
{
    public int IsOK { get; set; }
    public string Mensaje { get; set; }
}
public class LecturaResponse
{
    public object ID { get; set; }
    public double MetrosCubicos { get; set; }
    public object MontoRefacturarado { get; set; }
    public int IsOK { get; set; }
    public string Descripcion { get; set; }
    public string Mensaje { get; set; }
    public string Respuesta { get; set; }
}

#endregion

#region SolicitudCambioNombreResult
public class SolicitudCambioNombreResult
{
    public Status Status;

}


public class SolicitudCambioNombreServicio
{
    public SolicitudCambioNombreServicio()
    {
        ServicioID = "";
        DireccionEmpresa = "";
        InfoServicio = "";
    }
    public string ServicioID { get; set; }
    public string DireccionEmpresa { get; set; }
    public string InfoServicio { get; set; }
}

public class SolicitudCambioNombreEmpresa
{
    public SolicitudCambioNombreEmpresa()
    {
        ID = "";
        Rut = "";
        DvRut = "";
        RazonSocial = "";
        Giro = "";
    }
    public string ID { get; set; }
    public string Rut { get; set; }
    public string DvRut { get; set; }
    public string RazonSocial { get; set; }
    public string Giro { get; set; }
}

public class SolicitudCambioNombreComuna
{
    public SolicitudCambioNombreComuna()
    {
        ID = "";
    }
    public string ID { get; set; }
}

public class SolicitudCambioNombreCiudad
{
    public SolicitudCambioNombreCiudad()
    {
        ID = "";
    }
    public string ID { get; set; }
}

public class SolicitudCambioNombreDireccion
{
    public SolicitudCambioNombreDireccion()
    {
        Calle = "";
        NumeroMunicipal = "";
        Piso = "";
        Departamento = "";
        InfoAdicional = "";
        Comuna = new SolicitudCambioNombreComuna();
        Ciudad = new SolicitudCambioNombreCiudad();
    }
    public string Calle { get; set; }
    public string NumeroMunicipal { get; set; }
    public string Piso { get; set; }
    public string Departamento { get; set; }
    public string InfoAdicional { get; set; }
    public SolicitudCambioNombreComuna Comuna { get; set; }
    public SolicitudCambioNombreCiudad Ciudad { get; set; }
}

public class SolicitudCambioNombreCliente
{
    public SolicitudCambioNombreCliente()
    {
        Rut = "";
        DvRut = "";
        Nombre = "";
        ApellidoMaterno = "";
        ApellidoPaterno = "";
        Direccion = new SolicitudCambioNombreDireccion();
    }
    public string Rut { get; set; }
    public string DvRut { get; set; }
    public string Nombre { get; set; }
    public string ApellidoPaterno { get; set; }
    public string ApellidoMaterno { get; set; }
    public SolicitudCambioNombreDireccion Direccion { get; set; }
}

public class SolicitudCambioNombreEjecutivo
{
    public SolicitudCambioNombreEjecutivo()
    {
        Rut = "";
        DvRut = "";
    }
    public string Rut { get; set; }
    public string DvRut { get; set; }
}

public class SolicitudCambioNombreRequerimiento
{
    public SolicitudCambioNombreRequerimiento()
    {
        ID = "";
    }
    public string ID { get; set; }
}

public class SolicitudCambioNombreRootObject
{
    public SolicitudCambioNombreServicio Servicio { get; set; }
    public SolicitudCambioNombreEmpresa Empresa { get; set; }
    public SolicitudCambioNombreCliente Cliente { get; set; }
    public SolicitudCambioNombreEjecutivo Ejecutivo { get; set; }
    public SolicitudCambioNombreRequerimiento Requerimiento { get; set; }
    public string MedioIngreso { get; set; }
}

#endregion

#region SolicitudCertificadoDeudaResult
public class SolicitudCertificadoDeudaResult
{
    public Status Status;

}

#endregion

#region ListaServicioPorCuartelResult

public class ListaServicioPorCuartelResult
{
    public Status Status;
    public ListaServicioPorCuartel[] ListaServicioPorCuartel;
    public CantNoServicios CantNoServicios;
}

public class ListaServicioPorCuartel
{
    public string NumServicio;
}
public class CantNoServicios
{
    public string NoServicios;
}
#endregion

#region ListaServicioPorCuartelNResult
public class ListaServicioPorCuartelNResult
{
    public Status Status;
    public ListaServicioPorCuartelN[] ListaServicioPorCuartelN;
    public CantNoServiciosN CantNoServiciosN;
}

public class ListaServicioPorCuartelN
{
    public string Correo;
    public string NumServicio;
    public string Cuartel;
}
public class CantNoServiciosN
{
    public string NoServicios;
}
#endregion

#region EliminarClienteResult
public class EliminarClienteResult
{
    public Status Status;
}
#endregion

#region AnulaNoGenerarImpreso
public class AnulaNoGenerarImpresoResult
{
    public Status Status;
    public AnulaNoGenerarImpreso AnulaNoGenerarImpreso;
}
public class AnulaNoGenerarImpreso
{
    public string MandatoID;
    public string Respuesta;

}
#endregion

#region ConfirmaEmailResult
public class ConfirmaEmailResult
{
    public Status Status;
}
#endregion


#region InhibirRecargo
public class InhibirRecargo
{
    public Status Status;
}
#endregion


#region ConsultaCortesPublicadosResult
public class ConsultaCortesPublicadosResult
{
    public Status Status;
    public CorteID[] Servicios;
}
public class CorteID
{
    public int cor_id;
    public string imagen;
    public string cod_localidad;
	public string des_evento;
    public string localidad;
    public string sector_afectado;
    public string inicio;
    public string termino;
    public string motivo;
    public string estado;
    public int info_adicional;
    public int cor_gis_idpm;
    public string cor_tipo;
    public string ruta_gis;
    public string puntoreparto;
    public string evento;
}
#endregion

#region ConsultaInfoAdicionalCortesResult
public class ConsultaInfoAdicionalCortesResult
{
    public Status Status;
    public InfoAdicionalID[] Servicios;
}
public class InfoAdicionalID
{
    public string puntos_reparto;
    public string avance;
    public string Info_adicional;
    public string fecha_info_adicional;
}
#endregion

#region ServicioValidadoSGC
public class ServicioValidadoSGCResult
{
    public Status Status;
    public ServicioValidadoSGC ServicioValidadoSGC;
}

public class ServicioValidadoSGC
{
    public string Validado;
}
#endregion

#region ConfirmaMandatoResult
public class ConfirmaMandatoResult
{
    public Status Status;
}
#endregion

#region DireccionSGCResult
public class DireccionSGCResult
{
    public Status Status;
    public DireccionSGC DireccionSGC;
}

public class DireccionSGC
{
    public string Direccion;
    public string Comuna;
}
#endregion

#region ObtieneHorarioReposicionResult
public class ObtieneHorarioReposicionResult
{
    public Status Status;
    public ObtieneHorarioReposicion ObtieneHorarioReposicion;
}

public class ObtieneHorarioReposicion
{
    public string MensajeCorte;
}
#endregion

#region ObtieneHexadecimalinsertos
public class ObtieneHexadecimalinsertos
{
    public Status Status;
    public ObtieneHexadecimal[] ObtieneHexadecimal;
}

public class ObtieneHexadecimal
{
    public string nombre;
    public string extencion;
    public string hexadecimal;
}
#endregion


#region STRUNCT SITIOS WEB 20
#region Ficha Comercial
public class FichaComercialdosResult
{
    public Status Status;
    public FichaComercial20 FichaComercial;
}

public class FichaComercial20
{
    public string NumeroDocumento;
    public string SaldoAnterior;
    public string SaldoActual;
    public string DeudaTotal;
    public string FechaLecturaActual;
    public string FechaFacturacion;
    public string FechaVencimiento;
    public string FechaProximaLectura;
    public string FechaProximaFacturacion;
    public string ConsumoPeriodo;
    public string LecturaActual;
    public string LecturaAnterior;
    public string EstadoCorte;
    public string FechaNotificacion;
    public string CorteaPartirDe;
    public string Localidad;
    public string Direccion;
    public string Nombre;
    public string TieneConvenio;
    public string TieneSubsidio;
    public string FechaTerminoSubsidio;
    public string MontoSubsidio;
    public string MontoConvenio;
    public string TieneRequerimientoAbierto;
    public string Rut;
}
#endregion

#region ConsultaDatosRegistroClientedos
public class ConsultaDatosRegistroClientedos
{
    public Status Status;
    public RegistroCliente20 RegistroCliente20;
}

public class RegistroCliente20
{
    public int ClienteRut;
    public string ClienteDV;
    public string ClienteClave;
    public string ClienteNombre;
    public string ClienteEmail;
    public string ClienteFono;
    public string ClienteCelular;
    public string ClienteDireccionCalle;
    public string ClienteDireccionNumero;
    public string ClienteDireccionDepto;
    public string ClienteDireccionComuna;
    public string ClienteDireccionCiudad;
    public bool ClienteRecibeBoletaPorEmail;
    public bool ClienteRecibeInfoPorEmail;
    public string ClienteSexo;
    public string ClienteEstado;
    public string ApellidoPaterno;
    public string ApellidoMaterno;
    public bool ClienteEsEmpresa;
    public string ClienteRazonSocial;
    public string ClienteGiro;
    public string ContactoNombre;
    public string ContactoApellidoPaterno;
    public string ContactoApellidoMaterno;
    public string ContactoRut;
    public string ContactoDv;
    public string ContactoFono;
    public string ContactoCelular;
    public string ContactoCorreo;

}
#endregion

#region DatosFacturaciondos
public class DatosFacturaciondos
{
    public Status Status;
    public DatosFacturacion20 DatosFacturacion20;
}

public class DatosFacturacion20
{
    public string TotalAPagar;
    public string MontoVcto;
    public string FechaEmision;
    public string FactorCobro;
    public string NumeroMedidor;
    public string DiametroMedidor;
}
#endregion

#region LeeComunas
public class LeeComunas
{
    public Status Status;
    public LeeComunas20[] LeeComunas20;
}

public class LeeComunas20
{
    public string Descripcion;

}
#endregion

#region Modidica email cliente
public class ModificarEmailClientedos
{
    public Status Status;

}
#endregion

#region Localidades SINC
public class LocalidadesSINCdos
{
    public Status Status;
    public LocalidadesSINC20[] LocalidadesSINC20;
}

public class LocalidadesSINC20
{
    public string ID;
    public string Descripcion;

}
#endregion

#region Ingreso Proyectista

public class IngresoProyectista
{
    public Status Status;
}
#endregion

#region Tipo clientes SINC
public class TipoClientesSINCdos
{
    public Status Status;
    public TipoClientesSINC20[] TipoClientesSINC20;
}

public class TipoClientesSINC20
{
    public string ID;
    public string Descripcion;

}
#endregion

#region Status para listas con Paginación
public class Statuslist
{
    public bool isOK;
    public string Mensaje;
    public int CantidadPaginas;
    public string TokenSoporte;
}
#endregion

#region ListarSolicitudesSINCdos

public class ListarSolicitudesSINCdos
{
    public Statuslist Status;
    public ListarSolicitudesSINC20[] ListarSolicitudesSINC20;
}
public class ListarSolicitudesSINC20
{
    public string ID;
    public string NroSolicitud;
    public string TipoSolicitud;
    public string Estado;
    public string FechaRecepcion;
    public string FechaPlazo;
    public string RutPropietario;
    public string Archivo;

}
#endregion

#region ListarIngenierosProyectistasSINCdos

public class ListarIngenierosProyectistasSINCdos
{
    public Statuslist Status;
    public ListarIngenierosProyectistasSINC20[] ListarIngenierosProyectistasSINC20;
}
public class ListarIngenierosProyectistasSINC20
{
    public string Nombre;
    public string ApellidoPaterno;
    public string ApellidoMaterno;
    public string Rut;
    public string Direccion;
    public string Profesion;
    public string Universidad;
    public string Telefono;
    public string Email;
    public string Aprobado;

}
#endregion

#region Tipo Solicitud SINC
public class TiposDeSolicitudSINCdos
{
    public Status Status;
    public TiposDeSolicitudSINC20[] TiposDeSolicitudSINC20;
}

public class TiposDeSolicitudSINC20
{
    public string ID;
    public string Descripcion;

}
#endregion

#region Estado Solicitud SINC
public class EstadoSolicitudSINCdos
{
    public Status Status;
    public EstadoSolicitudSINC20[] EstadoSolicitudSINC20;
}

public class EstadoSolicitudSINC20
{
    public string ID;
    public string Descripcion;

}
#endregion

#region desuscribir boleta en linea
public class ModificaEnvioDocOnlinedos
{
    public Status Status;
}

#endregion


#region Listado Empresas Venpro
public class ListadoEmpresasVenpro
{
    public Status Status;
    public ListadoEmpresasVenpro20[] ListadoEmpresasVenpro20;
}

public class ListadoEmpresasVenpro20
{
    public string ID;
    public string Descripcion;

}
#endregion


#region Listado Estados requerimientos Venpro
public class ListadoEstReqVenpro
{
    public Status Status;
    public ListadoEstReqVenpro20[] ListadoEstReqVenpro20;
}

public class ListadoEstReqVenpro20
{
    public string ID;
    public string Descripcion;

}
#endregion


#region Listado Tipo Requerimiento Venpro
public class ListadoTipoReqVenpro
{
    public Status Status;
    public ListadoTipoReqVenpro20[] ListadoTipoReqVenpro20;
}

public class ListadoTipoReqVenpro20
{
    public string ID;
    public string Descripcion;

}
#endregion

#region Listado de Calendario de pago
public class ListCalendarioPagoVenpro
{
    public Status Status;
    public ListCalendarioPagoVenpro20[] ListCalendarioPagoVenpro20;
}

public class ListCalendarioPagoVenpro20
{
    public string FECHA_ESTIMADA;

}
#endregion

#region Consulta Datos Empresa
public class ConsultaDatosEmpVenpro
{
    public Status Status;
    public ConsultaDatosEmpVenpro20[] ConsultaDatosEmpVenpro20;
}

public class ConsultaDatosEmpVenpro20
{

    public string rut;
    public string nombre;
    public string direccion;
    public string fono;
    public string mail;
    public string formapago;
    public string cuentacorriente;
    public string banco;

}
#endregion



#region Validar Proveedor
public class ValidarProveedordos
{
    public Status Status;

}
#endregion
#region Validar Proveedor
public class IngresoProveedordos
{
    public Status Status;
}

#endregion
#region Modifica Proveedor
public class ModificaProveedordos
{
    public Status Status;
}

#endregion
#region Listado Documentos de pago
public class ListadoDocumentosVenprodos
{
    public Statuslist Statuslist;
    public ListadoDocumentos20[] ListadoDocumentos20;
}

public class ListadoDocumentos20
{
    public string Empresa;
    public string NroDocumento;
    public string MontoDocumento;
    public string TipoDocumento;
    public string EstadoDocumento;
    public string FechaEmision;
    public string FechaRecepcion;
    public string FechaPago;

}


#endregion


#region Listado Requerimientos de pago
public class ListadoRequerimientosVenprodos
{
    public Statuslist Statuslist;
    public ListadoRequerimientos20[] ListadoDocumentos20;
}

public class ListadoRequerimientos20
{
    public string empresa;
    public string Id;
    public string fecha_ingreso;
    public string fecha_respuesta;
    public string estado;
    public string tipo;
}

#endregion

#region Obtiene proveedor registrado
public class ObtieneProveedorRegistradoVenprodos
{
    public Status Status;
    public ObtieneProveedorRegistrado20[] ObtieneProveedorRegistrado20;
}

public class ObtieneProveedorRegistrado20
{
    public string rut;
    public string nombre;
    public string apellido;
    public string email;
    public string clave;
}

#endregion

#region Obtiene respuesta requerimiento
public class obtieneresprrequerimientoVenprodos
{
    public Status Status;
    public obtieneresprrequerimiento20[] obtieneresprrequerimiento20;
}

public class obtieneresprrequerimiento20
{


    public string id;
    public string rut;
    public string fecha_ingreso;
    public string fecha_respuesta;
    public string tipo;
    public string estado;
    public string glosa_requerimiento;
    public string glosa_respuesta;
    public string archivo_respuesta;
    public string direccion_archivo;


}
public class datossolicitantesincdos
{
    public Status Status;
    public datossolicitante20[] datossolicitante20;
}


public class datossolicitante20
{



    public string id;
    public string rut;
    public string nombre;
    public string email;
    public string telefono;
    public string direccion;
    public string telefono_celular;
}
#endregion



#region REGISTRA REQUERIMIENTO VENPRO

public class RegistraRequerimientoVenprodos
{
    public Status Status;
    public string IdRequerimiento;
}

#endregion

#region REGISTRA INGENIERO PROYECTISTA

public class RegistrarIngenieroProyectistados
{
	public Status Status;
	public string AccessToken;
	public string Id_Proyectista;
}

public class ResultIngresoProyectista
{
    public int Id_Proyectista;
}

#endregion


#region REGISTRA SOLICITUD DE FATIBILIDAD

public class RegistrarSolicitudFactibilidaddos
{
    public Status Status;
    public RegistrarSolicitudFactibilidad20[] RegistrarSolicitudFactibilidad20;
}

public class RegistrarSolicitudFactibilidad20
{
    public string IDSolicitud;
    public string NumeroSolicitud;

}

public class ActualizaFactibilidadRequest
{
    public string NumeroRequerimiento { get; set; }
    public string EstadoSolicitudFactibilidad { get; set; }
    public string NumeroFactibilidad { get; set; }
}

public class ActualizaFactibilidadRootObject
{
    public List<ActualizaFactibilidadRequest> Request { get; set; }
}
public class ActualizaFactibilidadResponse
{
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public string GUID { get; set; }
}


public class SolicitudFactibilidadRootObject
{
    public int EmpresaID { get; set; }
    public string NombreProyecto { get; set; }
    public string TipoClienteSFA { get; set; }
    public string ClienteIDSFA { get; set; }
    public string RolSFA { get; set; }
    public string TipoANP { get; set; }
    public int PropietarioEsEmpresa { get; set; }
    public string PropietarioRazonSocial { get; set; }
    public string PropietarioGiro { get; set; }
    public int PropietarioRut { get; set; }
    public string PropietarioDV { get; set; }
    public string PropietarioTelefono { get; set; }
    public string PropietarioCalle { get; set; }
    public string PropietarioNumero { get; set; }
    public string PropietarioCiudad { get; set; }
    public string PropietarioComuna { get; set; }
    public string PropietarioNombresContacto { get; set; }
    public string PropietarioApellidoPaternoContacto { get; set; }
    public string PropietarioApellidoMaternoContacto { get; set; }
    public string PropietarioEmailContacto { get; set; }
    public int PropietarioRutContacto { get; set; }
    public string PropietarioDvContacto { get; set; }
    public string PropietarioCelularContacto { get; set; }
    public string PropietarioFonoFijoContacto { get; set; }
    public int SolicitanteEsEmpresa { get; set; }
    public string SolicitanteRazonSocial { get; set; }
    public string SolicitanteGiro { get; set; }
    public int SolicitanteRut { get; set; }
    public string SolicitanteDV { get; set; }
    public string SolicitanteTelefono { get; set; }
    public string SolicitanteCalle { get; set; }
    public string SolicitanteNumero { get; set; }
    public string SolicitanteCiudad { get; set; }
    public string SolicitanteComuna { get; set; }
    public string SolicitanteNombresContacto { get; set; }
    public string SolicitanteApellidoPaternoContacto { get; set; }
    public string SolicitanteApellidoMaternoContacto { get; set; }
    public string SolicitanteEmailContacto { get; set; }
    public int SolicitanteRutContacto { get; set; }
    public string SolicitanteDvContacto { get; set; }
    public string SolicitanteCelularContacto { get; set; }
    public string SolicitanteFonoFijoContacto { get; set; }
    public string CalleDFA { get; set; }
    public string NumeroDFA { get; set; }
    public string LocalidadDFA { get; set; }
    public int? SuperficieDFA { get; set; }
    public string CalleUnoDFA { get; set; }
    public string CalleDosDFA { get; set; }
    public string CalleTresDFA { get; set; }
    public string CalleCuatroDFA { get; set; }
    public string BajoCota { get; set; }
    public string TieneArranqueAP { get; set; }
    public string TieneUnionDomiciliaria { get; set; }
    public string TieneFuentePropia { get; set; }
    public string TieneMedicionFP { get; set; }
    public string CapacidadFP { get; set; }
    public string TieneSolucionParticular { get; set; }
    public string TieneMedicionSP { get; set; }
    public string CapacidadSP { get; set; }
    public string DescripcionEdificacion { get; set; }
    public string ConsumoEstimadoAP { get; set; }
    public string ConsumoConexionAP { get; set; }
    public string CaudalInstaladoAP { get; set; }
    public string CaudalAS { get; set; }
    public string VolumenMaximoAS { get; set; }
    public int? Vivienda { get; set; }
    public int? CantidadVivienda { get; set; }
    public int? NroDormitoriosVivienda { get; set; }
    public int? NroDeptoVivienda { get; set; }
    public int? NroBanosVivienda { get; set; }
    public int? SuperficieVivienda { get; set; }
    public int? Loteo { get; set; }
    public int? CantidadLoteo { get; set; }
    public int? NroDormitoriosLoteo { get; set; }
    public int? NroDeptoLoteo { get; set; }
    public int? NroBanosLoteo { get; set; }
    public int? SuperficieLoteo { get; set; }
    public int? Condominio { get; set; }
    public int? CantidadCondominio { get; set; }
    public int? NroDormitoriosCondominio { get; set; }
    public int? NroDeptoCondominio { get; set; }
    public int? NroBanosCondominio { get; set; }
    public int? SuperficieCondominio { get; set; }
    public int? Edificios { get; set; }
    public int? CantidadEdificios { get; set; }
    public int? NroDormitoriosEdificios { get; set; }
    public int? NroDeptoEdificios { get; set; }
    public int? NroBanosEdificios { get; set; }
    public int? SuperficieEdificios { get; set; }
    public int? EstablecimientoEducacional { get; set; }
    public int? NroAlumnosExternosES { get; set; }
    public int? NroAlumnosMedioES { get; set; }
    public int? NroAlumnosInternosES { get; set; }
    public int? AlmuerzoES { get; set; }
    public int? Otros { get; set; }
    public string TipoIndicarOtros { get; set; }
    public int? NroTrabajadoresOtros { get; set; }
    public int? SuperficieOtros { get; set; }
    public string DescripcionGeneralAAE { get; set; }
    public string UsaAguaPPAAE { get; set; }
    public string GeneraRilesAAE { get; set; }
    public int? ConsumoAPAAE { get; set; }
    public string CodigoUnoCIIUAAE { get; set; }
    public string CodigoDosCIIUAAE { get; set; }
    public string CodigoTresCIIUAAE { get; set; }
    public string CodigoCuatroCIIUAAE { get; set; }
    public string CodigoCincoCIIUAAE { get; set; }
    public string CodigoSeisCIIUAAE { get; set; }
    public int? ActMinerasAAE { get; set; }
    public int? ActPesquerasAAE { get; set; }
    public int? ActCombustiblesAAE { get; set; }
    public int? ActAgricolasAAE { get; set; }
    public int? ActForestalesAAE { get; set; }
    public int? ActContruccionAAE { get; set; }
    public int? CRAceitesGrasasAAE { get; set; }
    public int? CRDesechosBiologicosAAE { get; set; }
    public int? CRCombustiblesAAE { get; set; }
    public int? CRMetalesPesadosAAE { get; set; }
    public int? CROtrosAAE { get; set; }
    public string CoordenadaX { get; set; }
    public string CoordenadaY { get; set; }
    public string Interseccion { get; set; }
    public string Propietario { get; set; }
}

public class SolicitudFactibilidadResponse
{
    public int IsOK { get; set; }
    public string Mensaje { get; set; }
    public string ID_Solicitud { get; set; }
    public string Numero_Solicitud { get; set; }
}

#endregion

#region INGRESO ARCHIVO REQUERIMIENTOS

public class IngresoArchivosSolicitud
{
    public Status Status;
}

public class IngresoArchivosSolicitudRequest
{
    public string Rut { get; set; }
    public string IDSolicitud { get; set; }
    public string NombreArchivo { get; set; }
    public string Archivo { get; set; }
}


public class IngresoArchivosSolicitudResponse
{
    public string Descripcion { get; set; }
    public int IsOK { get; set; }
    public string Mensaje { get; set; }
}


#endregion


#region FORMA DE PAGOS VENPRO
public class FormasDePagoV
{
    public Status Status;
    public FormasDePago[] FormasDePago;
}

public class FormasDePago
{
    public string ID;
    public string Descripcion;

}
#endregion

#region BANCOS VENPRO
public class BancosV
{
    public Status Status;
    public Bancos[] Bancos;
}

public class Bancos
{
    public string ID;
    public string Descripcion;

}
#endregion

#region TIPO CUENTA VENPRO
public class TIPOCUENTAV
{
    public Status Status;
    public TIPOCUENTA[] TIPOCUENTA;
}

public class TIPOCUENTA
{
    public string ID;
    public string Descripcion;

}
#endregion



#region MODIFICAR EMPRESA VENPRO
public class ModificaDatosEmpresa
{
    public Status Status;
}
#endregion


#region Obtiene proveedor registrado
public class ConsultarDatosregistroproveedorVenprodos
{
    public Status Status;
    public ConsultarDatosregistroproveedor20[] ConsultarDatosregistroproveedor20;
}

public class ConsultarDatosregistroproveedor20
{
    public string clave;
}

#endregion


#region Estado Subsidio
public class EstadoSubsidio
{
    public Status Status;
    public EstadoSubsidio20[] EstadoSubsidio20;
}

public class EstadoSubsidio20
{
    public string Beneficiario;
    public string FechadeInicio;
    public string FechadeTermino;
    public string Beneficio;
    public string Estado;
}

#endregion

#region Consumos
public class Consumos
{
    public Status Status;
    public Consumos20[] consumos20;
}
public class Consumos20
{
    public string ConsumoFacturadoCantidad;
    public string ConsumoFacturadoMonto;
    public string ConsumoPuntaCantidad;
    public string ConsumoPuntaMonto;
    public string SobreConsumoCantidad;
    public string SobreConsumoMonto;
    public string LimiteSobreconsumo;
    public string PoromedioSobreonsumo;
}
#endregion

#region Solicitud Crear Convenio
public class SolicitudCrearConvenio
{
    public Status Status;
    public SolicitudCrearConvenio20 SolicitudCrearConvenio20;
}

public class SolicitudCrearConvenio20
{
    public int CrearConvenio;
    public int IDTipoConvenio;
    public int PedirPie;
    public long TotalDeudaConv;
    public long PieMinimo;
    public long PieMaximo;
    public long DeudaVencida;
    public long DeudaNoVencida;
    public int Antiguedad;
    public long DeudaConvenida;
    public long DeudaCobranza;
}
#endregion

#region Valida Pie Convenio
public class ValidaPieConvenio
{
    public Status Status;
    public ValidaPieConvenio20 ValidaPieConvenio20;
}

public class ValidaPieConvenio20
{
    public int NumeroOpciones;
    public long OpcionMonto1;
    public int OpcionCuotas1;
    public long OpcionMonto2;
    public int OpcionCuotas2;
    public long OpcionMonto3;
    public int OpcionCuotas3;
    public long OpcionMonto4;
    public int OpcionCuotas4;
    public long OpcionMonto5;
    public int OpcionCuotas5;
    public long OpcionMonto6;
    public int OpcionCuotas6;
}
#endregion

public class Convenio
{
    public Status Status;
    public string Numero;
    public string Nombre;
    public string Monto;
    public string CompNumero;
    public string CompFechaValida;
    public string CompCB;
}

#endregion




#region CONSULTA CONVENIO MATICO
public class DatosConveniosResult
{
    public Status Status;
    public DatoConvenio DatosConvenios;
}

public class DatoConvenio
{

    public string FechaConvenio;
    public string IdConvenio;
    public string MontoPie;
    public string MontoConvenido;
    public string NoCuotasEmitidas;
    public string NoCuotas;
    public string Estado;

}
#endregion




#region EstadoCorteResult
public class EstadoCorteResult
{
    public Status Status;
    public EstadoCorte EstadoCorte;
}

public class EstadoCorte
{
    public int Estado;
}
#endregion



#endregion

#region SintomasResult
public class SintomasResult
{
    public Status Status;
    public List<Sintoma> Sintomas;
}

public class Sintoma
{
    public string id;
    public string descripcion;
}

public class SintomasResponse
{
    public string Descripcion { get; set; }
    public int IsOk { get; set; }
    public string Mensaje { get; set; }
    public string Sintomas { get; set; }
}

public class SintomaRequest
{
    public string Sintoma { get; set; }
}

public class SintomaRootObject
{
    public SintomaRequest Request { get; set; }
}

#endregion

#region ComplementosSintomasResult
public class ComplementosSintomaResult
{
    public Status Status;
    public List<Com_Sintoma> Com_Sintomas;
}

public class Com_Sintoma
{
    public string id;
    public string descripcion;
}

public class ComplementosSintomaResponse
{
    public string Descripcion { get; set; }
    public int IsOk { get; set; }
    public string Mensaje { get; set; }
    public string ComplementoSintomas { get; set; }
}

#endregion

#region Actualización de Clientes Datos
public class ValidacionActualizacionDatosClienteServicio
{
    public string ServicioID { get; set; }
    public string InfoServicio { get; set; }
}

public class ValidacionActualizacionDatosClienteEmpresa
{
    public string ID { get; set; }
}

public class ValidacionActualizacionDatosClienteCliente
{
    public string Rut { get; set; }
    public string DvRut { get; set; }
}

public class ValidacionActualizacionDatosClienteRequerimiento
{
    public string ID { get; set; }
}

public class ValidacionActualizacionDatosClienteRootObject
{
    public ValidacionActualizacionDatosClienteServicio Servicio { get; set; }
    public ValidacionActualizacionDatosClienteEmpresa Empresa { get; set; }
    public ValidacionActualizacionDatosClienteCliente Cliente { get; set; }
    public ValidacionActualizacionDatosClienteRequerimiento Requerimiento { get; set; }
    public string MedioIngreso { get; set; }
}
#endregion

#region ListarServicioClienteQR
public class ListarServicioCliente
{
    public Status Status;
    public ListaServicioClienteQR[] ListarServicioClienteQR;
}

public class ListaServicioClienteQR
{
    public string IDServicio;
}
#endregion



#region Registrar Servicios Cliente QR
public class RegistrarServiciosClienteQR
{
    public Status Status;
}

#endregion


#region Listar Adjuntos Riles
public class ListarAdjuntosRiles
{
    public Status Status;
    public ListaAdjuntosRiles[] ListaAdjuntosRiles;
}

public class ListaAdjuntosRiles
{
    public string DocumentacionAnexa;
    public string Adjunto;
}
#endregion


#region Recuperaclave
public class RecuperaClave
{
    public Status Status;
    public Recuperar Recuperar;
}
public class Recuperar
{
    public string Clave;
    public string Email;

}
#endregion

#region CartolaDeConsumosTelelecturaResult
public class CartolaDeConsumosTelelecturaResult
{
    public Status Status;
    public ConsumoTelelectura[] Consumos;
}

public class ConsumoTelelectura
{
    public string FechaLectura;
    public string Fechaconsumo;
    public decimal Lectura;
    public decimal Consumo;
    public decimal acumulado;
}
#endregion


#region Ficha Comercial 2
public class FichaComercialdos2Result
{
    public Status Status;
    public FichaComercial20_2 FichaComercial;
}

public class FichaComercial20_2
{
    public string NumeroDocumento;
    public string SaldoAnterior;
    public string SaldoActual;
    public string DeudaTotal;
    public string FechaLecturaActual;
    public string FechaFacturacion;
    public string FechaVencimiento;
    public string FechaProximaLectura;
    public string FechaProximaFacturacion;
    public string ConsumoPeriodo;
    public string LecturaActual;
    public string LecturaAnterior;
    public string EstadoCorte;
    public string FechaNotificacion;
    public string CorteaPartirDe;
    public string Localidad;
    public string Direccion;
    public string Nombre;
    public string TieneConvenio;
    public string TieneSubsidio;
    public string FechaTerminoSubsidio;
    public string MontoSubsidio;
    public string MontoConvenio;
    public string TieneRequerimientoAbierto;
    public string Consumoproyectado;
    public string EstadofacturacionServicio;
    public string PromConsumseismeses;
    public string Fecha_ultimo_pago;
    public string Monto_ultimo_pago;
    public string IsTelelectura;

}

#endregion
