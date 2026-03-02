using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;

namespace SINC
{
    public class Pruebass
    {
        public static void ObtError(decimal ID)
        {
            List<LocalidadDatos> localidades = new List<LocalidadDatos>();
            OracleParameter[] miParams = new OracleParameter[1];
            //miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[0] = new OracleParameter("P_ID", OracleType.Number);
            miParams[0].Value = ID;

            try
            {

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "PRUEBA_CP.ERROR");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Lectura(decimal ID)
        {
            OracleParameter[] miParams = new OracleParameter[1];
            //miParams[0] = new OracleParameter("cur", OracleType.Cursor);
            miParams[0] = new OracleParameter("P_ID", OracleType.Number);
            miParams[0].Value = ID;

            try
            {

                UtilityDB.Execute_NonQuery(UtilityDB.MiConexion, miParams, "PRUEBA_CP.LECTURA");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}