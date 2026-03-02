using AguasAraucaniaSoporte;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;

namespace SINC
{
    public class LocalidadDatos
    {
        public string Codigo;
        public string Descripcion;

        public LocalidadDatos()
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }

	public class LocalidadContratista
	{	
		public static List<LocalidadDatos> Listar(decimal ContratistaID)
		{
			OracleDataReader miDrd = null;
			List<LocalidadDatos> localidades = new List<LocalidadDatos>();
			OracleParameter[] miParams = new OracleParameter[2];
			miParams[0] = new OracleParameter("cur", OracleType.Cursor);
			miParams[1] = new OracleParameter("P_CON_ID", OracleType.Number);
			miParams[1].Value = ContratistaID;

			try
			{
				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.OBT_LCO_LISTAR");
				while (miDrd.Read())
				{
					LocalidadDatos localidad = new LocalidadDatos();

					localidad.Codigo = miDrd["CODIGO"].ToString();
					localidad.Descripcion = miDrd["DESCRIPCION"].ToString();

					localidades.Add(localidad);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (miDrd != null)
					miDrd.Close();
			}

			return localidades;
		}
	}

	public class LocalidadProyectista
	{
		public static List<LocalidadDatos> Listar(decimal ProyectistaID)
		{
			OracleDataReader miDrd = null;
			List<LocalidadDatos> localidades = new List<LocalidadDatos>();
			OracleParameter[] miParams = new OracleParameter[2];
			miParams[0] = new OracleParameter("cur", OracleType.Cursor);
			miParams[1] = new OracleParameter("P_PRY_ID", OracleType.Number);
			miParams[1].Value = ProyectistaID;

			try
			{
				miDrd = UtilityDB.Execute_Reader(UtilityDB.MiConexion, miParams, "METODOS_SINC.OBT_LOP_LISTAR");
				while (miDrd.Read())
				{
					LocalidadDatos localidad = new LocalidadDatos();

					localidad.Codigo = miDrd["CODIGO"].ToString();
					localidad.Descripcion = miDrd["DESCRIPCION"].ToString();

					localidades.Add(localidad);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (miDrd != null)
					miDrd.Close();
			}

			return localidades;
		}
	}
}