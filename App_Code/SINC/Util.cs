using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace SINC
{
    /// <summary>
    /// Summary description for Util
    /// </summary>
    public class Util
    {
        #region OBTENER DIGITO DV
        /// <summary>
        /// Obtiene el numero verificador de un RUT
        /// </summary>
        /// <param name="NumParte">Parte numérica del RUT</param>
        /// <returns></returns>
        public static string ObtenerDigitoV(string NumParte)
        {
            string[] DigVer = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "K", "0" };
            int Suma = 0;
            int Resto = 0;
            bool band = true;
            int aux = 0;
            int numMag = 2;
            int i = 0;

            // Se calcula el dígito verificador del rut
            for (i = NumParte.Length - 1; i >= 0 && band; i--)
            {
                aux = int.Parse(NumParte[i].ToString());
                Suma += aux * numMag;

                if (numMag > 6)
                    numMag = 1;

                numMag++;
            }

            Resto = 11 - (Suma % 11);
            return DigVer[Resto].ToUpper();
        }
        #endregion

        public static object ObtValorDBString(string s)
        {
            return (String.IsNullOrEmpty(s)) ? string.Empty : s;
        }

        public static object ObtValorDBNumber(int v)
        {
            return v == 0 ? OracleNumber.Null : (object)v;
        }

        public static int ObtValorDBNumber(string v)
        {
            return (String.IsNullOrEmpty(v)) ? 0 :  Convert.ToInt32(v);
        }

        public static object ObtValorDBDate(string s)
        {
            return (String.IsNullOrEmpty(s)) ? OracleDateTime.Null : (object)s;
        }

        #region MOSTRAR UN ERROR AL USUARIO
        /// <summary>
        /// Retorna el mensaje de una excepción formateado de acuerdo a la tabla
        /// de errores definidos.
        /// </summary>
        /// <param name="ex">Excepción</param>
        /// <returns>Mensaje de la excepción formateado</returns>
        public static string MostrarErrorUsuario(Exception ex)
        {
            string Error = ex.Message;
            string BDError = "";
            string DBConstraint = "";

            try
            {
                BDError = Regex.Match(Error, "ORA-([^:]*)", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Multiline).Groups[0].Value;
                DBConstraint = Regex.Match(Error, "\\((.*)\\)", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Multiline).Groups[0].Value;
                if (!String.IsNullOrEmpty(BDError))
                {
                    if (BDError == "ORA-20004" || BDError == "ORA-20001")
                    {
                        Error = Regex.Match(Error, "<error>(.*?)</error>").Groups[1].Value;
                    }
                }

                if (BDError.Contains("ORA-"))
                {
                    Error = Error.Replace(BDError + ": ", "");
                }
            }
            catch { }
            if (!Error.EndsWith("."))
            {
                Error += ".";
            }
            return Error;
        }
        #endregion
    }

    public class DatosResponse<T>
    {
        public Status Status;
        public List<T> Datos;

        public DatosResponse()
        {
            this.Datos = new List<T>();
        }
    }
    public class DatosPaginaResponse<T> : DatosResponse<T>
    {
        public int CantidadPaginas;

        public DatosPaginaResponse():base()
        {
           
        }
    }
    public class DatoResponse<T>
    {
        public Status Status;
        public T Dato;

        public DatoResponse()
        {

        }
    }

    public class DatoResponse
    {
        public Status Status;

        public DatoResponse()
        {

        }
    }
}