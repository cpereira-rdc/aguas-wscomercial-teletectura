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
    public Requerimiento[] Requerimientos;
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

#region RegistroClienteResult
public class RegistroClienteResult
{
    public Status Status;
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
#endregion

#region SolicitudCambioNombreResult
public class SolicitudCambioNombreResult
{
    public Status Status;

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
    public string localidad;
    public string sector_afectado;
    public string inicio;
    public string termino;
    public string motivo;
    public string estado;
    public int info_adicional;
    public int  cor_gis_idpm;
    public string cor_tipo;
    public string ruta_gis;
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
    public int ClienteDireccionNumero;
    public string ClienteDireccionDepto;
    public string ClienteDireccionComuna;
    public bool ClienteRecibeBoletaPorEmail;
    public bool ClienteRecibeInfoPorEmail;
    public string ClienteSexo;
    public string ClienteEstado;
    public string ApellidoPaterno;
    public string ApellidoMaterno;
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
#endregion

#region INGRESO ARCHIVO REQUERIMIENTOS

public class IngresoArchivosSolicitud
{
    public Status Status;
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

#endregion

#endregion