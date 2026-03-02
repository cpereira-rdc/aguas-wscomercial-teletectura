using System;
using System.Data.OracleClient;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

namespace AguasAraucaniaSoporte
{
    /// <summary>
    /// Clases de componentes de acceso a datos
    /// Desarrollo por: Cristian Pereira    
    /// </summary>
    public class UtilityDB
    {
        public static string MiConexion = ConfigurationManager.ConnectionStrings["LOCAL"].ConnectionString;
        public UtilityDB()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static OracleDataReader Execute_Reader(string strConnection, string sp_name, CommandType ComType)
        {
            OracleDataReader dt_Reader = null;
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();

            cmd.CommandText = sp_name;
            cmd.CommandType = ComType;
            OracleParameter oparam1 = new OracleParameter("cur", OracleType.Cursor);
            oparam1.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(oparam1);

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader(string CommandText)
        {
            OracleDataReader dt_Reader = null;
            OracleConnection myConnection = new OracleConnection(MiConexion);
            OracleCommand cmd = myConnection.CreateCommand();

            cmd.CommandText = CommandText;
            cmd.CommandType = CommandType.Text;
            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader(string strConnection, string sp_name, CommandType ComType, out OracleConnection myConnection)
        {
            OracleDataReader dt_Reader = null;
            myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            cmd.CommandText = sp_name;
            cmd.CommandType = ComType;
            OracleParameter oparam1 = new OracleParameter("cur", OracleType.Cursor);
            oparam1.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(oparam1);

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader(string strConnection, OracleParameter[] Params, string sp_name)
        {
            OracleDataReader dt_Reader = null;
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;

            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                    {
                        myParam.Value = DBNull.Value;
                    }

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                myConnection.Close();
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader(string strConnection, OracleParameter[] Params, string sp_name, out OracleConnection myConnection)
        {
            OracleDataReader dt_Reader = null;
            myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;


            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                    {
                        myParam.Value = DBNull.Value;
                    }

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                myConnection.Close();
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader(OracleTransaction myTrans, string strConnection, OracleParameter[] Params, string sp_name)
        {
            OracleDataReader dt_Reader = null;
            OracleConnection myConnection = new OracleConnection(strConnection);

            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = myTrans;

            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                    {
                        myParam.Value = DBNull.Value;
                    }

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                myConnection.Open();
                myTrans = myConnection.BeginTransaction();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
                myTrans.Commit();
            }
            catch (Exception ex)
            {
                myTrans.Rollback();
                myConnection.Close();
                throw ex;
            }
            finally
            {
                //myConnection.Close();
            }

            return dt_Reader;

        }

        public static DataTable Execute_Table(DataTable TableStructure, string strConnection, OracleParameter[] Params, string sp_name)
        {
            DataSet dts_table = new DataSet();
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable tbl;//= new DataTable();  
            tbl = TableStructure.Clone();

            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                    {
                        myParam.Value = DBNull.Value;
                    }

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                using (OracleDataAdapter adapter1 = new OracleDataAdapter(cmd))
                {
                    dts_table.Tables.Add(tbl);
                    adapter1.Fill(dts_table, tbl.TableName);
                    cmd.Parameters.Clear();

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                myConnection.Dispose();
                myConnection.Close();
            }

            return dts_table.Tables[tbl.TableName];

        }

        public static DataTable Execute_Table(string strConnection, OracleParameter[] Params, string sp_name)
        {
            DataSet dts_table = new DataSet();
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;

            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                    {
                        myParam.Value = DBNull.Value;
                    }

                    cmd.Parameters.Add(myParam);
                }
            }
            try
            {
                using (OracleDataAdapter adapter1 = new OracleDataAdapter(cmd))
                {
                    DataSet set1 = new DataSet();
                    adapter1.Fill(set1);
                    cmd.Parameters.Clear();
                    dts_table = set1;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                myConnection.Dispose();
                myConnection.Close();
            }

            return dts_table.Tables[0];

        }

        public static DataTable Execute_Table(string CommantText)
        {
            DataSet dts_table = new DataSet();
            OracleConnection myConnection = new OracleConnection(MiConexion);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = CommantText;
            cmd.CommandType = CommandType.Text;

            try
            {
                using (OracleDataAdapter adapter1 = new OracleDataAdapter(cmd))
                {
                    dts_table.EnforceConstraints = true;
                    adapter1.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                    adapter1.FillSchema(dts_table, SchemaType.Source);
                    adapter1.Fill(dts_table);
                    cmd.Parameters.Clear();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                myConnection.Dispose();
                myConnection.Close();
            }

            return dts_table.Tables[0];

        }


        public static DataTable Execute_Table(string strConnection, OracleParameter[] Params, CommandType TypeComn, string sp_name)
        {
            DataSet dts_table = new DataSet();
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = TypeComn;

            if (Params != null)
            {
                for (i = 0; i < Params.Length; i++)
                {
                    OracleParameter myParam = Params[i];
                    if (myParam != null)
                    {
                        if (myParam.OracleType == OracleType.Cursor)
                            myParam.Direction = ParameterDirection.Output;

                        if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                        {
                            myParam.Value = DBNull.Value;
                        }

                        cmd.Parameters.Add(myParam);
                    }
                }
            }
            try
            {
                using (OracleDataAdapter adapter1 = new OracleDataAdapter(cmd))
                {
                    DataSet set1 = new DataSet();
                    adapter1.Fill(set1);
                    cmd.Parameters.Clear();
                    dts_table = set1;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                myConnection.Dispose();
                myConnection.Close();
            }

            return dts_table.Tables[0];
        }

        public static DataSet Execute_DataSet(string strConnection, OracleParameter[] Params, string sp_name)
        {
            DataSet dts = new DataSet();
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;

            if (Params != null)
            {
                for (i = 0; i < Params.Length; i++)
                {
                    OracleParameter myParam = Params[i];
                    if (myParam != null)
                    {
                        if (myParam.OracleType == OracleType.Cursor)
                            myParam.Direction = ParameterDirection.Output;

                        if (((myParam.Direction == ParameterDirection.InputOutput) || (myParam.Direction == ParameterDirection.Input)) && (myParam.Value == null))
                        {
                            myParam.Value = DBNull.Value;
                        }

                        cmd.Parameters.Add(myParam);
                    }
                }
            }
            try
            {
                using (OracleDataAdapter adapter1 = new OracleDataAdapter(cmd))
                {
                    DataSet set1 = new DataSet();
                    adapter1.Fill(set1);
                    cmd.Parameters.Clear();
                    dts = set1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                myConnection.Dispose();
                myConnection.Close();
            }

            return dts;
        }

        public static OracleDataReader Execute_Reader_Like(string strConnection, OracleParameter[] Params, string sp_name)
        {
            OracleDataReader dt_Reader = null;
            OracleConnection myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;


            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                myConnection.Dispose();
                myConnection.Close();
                throw ex;
            }

            return dt_Reader;

        }

        public static OracleDataReader Execute_Reader_Like(string strConnection, OracleParameter[] Params, string sp_name, out OracleConnection myConnection)
        {
            OracleDataReader dt_Reader = null;
            myConnection = new OracleConnection(strConnection);
            OracleCommand cmd = myConnection.CreateCommand();
            int i = 0;
            cmd.CommandText = sp_name;
            cmd.CommandType = CommandType.StoredProcedure;


            for (i = 0; i < Params.Length; i++)
            {
                OracleParameter myParam = Params[i];
                if (myParam != null)
                {
                    if (myParam.OracleType == OracleType.Cursor)
                        myParam.Direction = ParameterDirection.Output;

                    cmd.Parameters.Add(myParam);
                }
            }

            try
            {
                myConnection.Open();
                dt_Reader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                myConnection.Dispose();
                myConnection.Close();
                throw ex;
            }
            finally
            {
                //myConnection.Close();
            }

            return dt_Reader;

        }

        public static int Execute_NonQuery(string strConnection, OracleParameter[] Params, string sp_name)
        {
            OracleConnection connection = new OracleConnection(strConnection);

            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            try
            {
                OracleCommand command1 = new OracleCommand();
                bool flag1 = false;
                PrepareCommand(command1, connection, null, CommandType.StoredProcedure, sp_name, Params, out flag1);
                int num1 = command1.ExecuteNonQuery();
                command1.Parameters.Clear();

                return num1;
            }
            finally
            {
                connection.Dispose();
                connection.Close();
            }
        }

        public static int Execute_NonQuery(OracleTransaction myTrans, string strConnection, OracleParameter[] Params, string sp_name)
        {
            OracleConnection connection = new OracleConnection(strConnection);

            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            OracleCommand command1 = new OracleCommand();
            bool flag1 = false;

            try
            {
                connection.Open();
                myTrans = connection.BeginTransaction();
                PrepareCommand(command1, connection, myTrans, CommandType.StoredProcedure, sp_name, Params, out flag1);
                int num1 = command1.ExecuteNonQuery();
                myTrans.Commit();
                command1.Parameters.Clear();

                return num1;
            }
            catch (Exception ex)
            {
                myTrans.Rollback();
                throw ex;
            }
            finally
            {
                connection.Dispose();
                connection.Close();
            }
        }

        /// <summary>
        /// connection object is not close in method
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="strConnection"></param>
        /// <param name="Params"></param>
        /// <param name="sp_name"></param>
        /// <returns></returns>
        public static int Execute_NonQuery(ref OracleConnection connection, ref OracleTransaction myTrans, OracleParameter[] Params, string sp_name)
        {
            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }

            OracleCommand command1 = new OracleCommand();
            bool flag1 = false;

            try
            {
                //if(connection.State!=ConnectionState.Open)    
                //  connection.Open();

                PrepareCommand(command1, connection, myTrans, CommandType.StoredProcedure, sp_name, Params, out flag1);
                int num1 = command1.ExecuteNonQuery();

                command1.Parameters.Clear();

                return num1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int Execute_NonQuery(string strConnection, string commandText)
        {
            OracleConnection connection = new OracleConnection(strConnection);

            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            OracleCommand command1 = new OracleCommand();
            bool flag1 = false;

            try
            {
                connection.Open();
                PrepareCommand(command1, connection, null, CommandType.Text, commandText, null, out flag1);
                int num1 = command1.ExecuteNonQuery();
                command1.Parameters.Clear();

                return num1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                connection.Dispose();
                connection.Close();
            }
        }

        private static void PrepareCommand(OracleCommand command, OracleConnection connection, OracleTransaction transaction, CommandType commandType, string commandText, OracleParameter[] commandParameters, out bool mustCloseConnection)
        {
            if (command == null)
            {
                throw new ArgumentNullException("command");
            }
            if ((commandText == null) || (commandText.Length == 0))
            {
                throw new ArgumentNullException("commandText");
            }
            if (connection.State != ConnectionState.Open)
            {
                mustCloseConnection = true;
                connection.Open();
            }
            else
            {
                mustCloseConnection = false;
            }
            command.Connection = connection;
            command.CommandText = commandText;
            if (transaction != null)
            {
                if (transaction.Connection == null)
                {
                    throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
                }
                command.Transaction = transaction;
            }
            command.CommandType = commandType;
            if (commandParameters != null)
            {
                AttachParameters(command, commandParameters);
            }
        }

        private static void AttachParameters(OracleCommand command, OracleParameter[] commandParameters)
        {
            if (command == null)
            {
                throw new ArgumentNullException("command");
            }
            if (commandParameters != null)
            {
                OracleParameter[] parameterArray1 = commandParameters;
                for (int num1 = 0; num1 < parameterArray1.Length; num1++)
                {
                    OracleParameter parameter1 = parameterArray1[num1];
                    if (parameter1 != null)
                    {
                        if (((parameter1.Direction == ParameterDirection.InputOutput) || (parameter1.Direction == ParameterDirection.Input)) && (parameter1.Value == null))
                        {
                            parameter1.Value = DBNull.Value;
                        }
                        command.Parameters.Add(parameter1);
                    }
                }
            }
        }
    }
}