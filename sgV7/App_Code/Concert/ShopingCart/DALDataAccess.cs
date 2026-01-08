using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace DAL
{
    public class DALDataAccess
    {
        public string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
                
            }
        }

        public object ExecuteNoneQuery(CommandType commandType, string commandText, bool Outparam, string ParamName, params SqlParameter[] commandParameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                SqlTransaction tr;
                cmd.Connection = con;
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                cmd.Parameters.AddRange(commandParameters);
                con.Open();
                tr = con.BeginTransaction();
                cmd.Transaction = tr;
                object retVal="";
                if (Outparam)
                {
                    try
                    {
                        cmd.ExecuteNonQuery();
                        tr.Commit();
                        retVal = (cmd.Parameters[ParamName].Value).ToString();
                    }
                    catch
                    {
                        // any errors are logged in GenericDataAccess, we ignore them here
                        try
                        {
                            tr.Rollback();
                        }
                        catch
                        {
                        }
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed)
                            con.Close();
                    }
                }
                else
                    
                    try
                    {
                        retVal = cmd.ExecuteNonQuery();
                        tr.Commit();
                    }
                    catch
                    {
                        // any errors are logged in GenericDataAccess, we ignore them here
                        try
                        {
                            tr.Rollback();
                        }
                        catch
                        {
                        }
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed)
                            con.Close();
                    }
              
                return (retVal);


            }
        }

        public object ExecuteNoneQuerywithOutputParams(CommandType commandType, string commandText, bool Outparam, string ParamName, params SqlParameter[] commandParameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                SqlTransaction tr;
                cmd.Connection = con;
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                cmd.Parameters.AddRange(commandParameters);
                con.Open();
                tr = con.BeginTransaction();
                cmd.Transaction = tr;
                object retVal = "";
                if (Outparam)
                {
                    try
                    {
                        cmd.ExecuteNonQuery();
                        tr.Commit();
                        string[] param = ParamName.Split('~');
                        retVal += (cmd.Parameters[param[0]].Value).ToString();
                        retVal += '~' + (cmd.Parameters[param[1]].Value).ToString();
                      
                    }
                    catch
                    {
                        
                        try
                        {
                            tr.Rollback();
                        }
                        catch
                        {
                        }
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed)
                            con.Close();
                    }
                }
                else

                    try
                    {
                        retVal = cmd.ExecuteNonQuery();
                        tr.Commit();
                    }
                    catch
                    {
                        // any errors are logged in GenericDataAccess, we ignore them here
                        try
                        {
                            tr.Rollback();
                        }
                        catch
                        {
                        }
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed)
                            con.Close();
                    }
                // result will be 1 in case of success
                //con.Close();
                return (retVal);


            }
        }

        public SqlDataReader ExecuteReader(CommandType commandType, string commandText, SqlParameter[] commandParameters)
        {
            SqlConnection con = new SqlConnection(ConnectionString);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = commandType;
            cmd.CommandText = commandText;
            cmd.Parameters.AddRange(commandParameters);

            bool mustCloseConnection = false;
            try
            {

                if (con.State != ConnectionState.Open)
                {
                    mustCloseConnection = true;
                    con.Open();
                }
                else
                {
                    mustCloseConnection = false;
                }

                SqlDataReader dataReader;

                dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                return dataReader;
            }
            catch
            {
                if (mustCloseConnection)
                    con.Close();
                throw;
            }


        }

        public string ExecuteScaler(CommandType commandType, string commandText, bool Outparam, string ParamName, params SqlParameter[] commandParameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                cmd.Parameters.AddRange(commandParameters);
                string retVal = "";
                con.Open();
                if (Outparam)
                {
                    try
                    {
                        cmd.ExecuteScalar();
                        retVal = Convert.ToInt32(cmd.Parameters[ParamName].Value).ToString();
                    }
                    catch
                    {
                        // any errors are logged in GenericDataAccess, we ignore them here
                    }
                }
                else
                    try
                    {
                        retVal = cmd.ExecuteScalar().ToString();
                    }
                    catch
                    {
                        // any errors are logged in GenericDataAccess, we ignore them here
                    }



                con.Close();

                return retVal;

            }
        }

        
        public SqlDataReader ExecuteReaderForPagingReport(CommandType commandType, string commandText, out int howManyPages, int moreTbInSp, SqlParameter[] commandParameters)
        {
            int howManyProducts = 0;
            SqlDataReader dataReader;
            SqlConnection con = new SqlConnection(ConnectionString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = commandType;
            cmd.CommandText = commandText;
            cmd.Parameters.AddRange(commandParameters);

            bool mustCloseConnection = false;
            try
            {

                if (con.State != ConnectionState.Open)
                {
                    mustCloseConnection = true;
                    con.Open();
                }
                else
                {
                    mustCloseConnection = false;
                }



                dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                howManyProducts = Convert.ToInt32(dataReader.RecordsAffected.ToString());
                // فیلد نشان دهنده تعداد جداول ساخته شده در پروسیجر است که باید تعداد سطرهایmoreTbInSp   
                //اتفاق افتاده را بر تعداد جداول تقسیم کرد تا صفحه بندی به درستی انجام شود
                if (moreTbInSp > 0)
                {
                    int howManyRow = howManyProducts / moreTbInSp;
                    howManyPages = (int)Math.Ceiling((double)howManyRow / 20);
                }
                else
                    howManyPages = (int)Math.Ceiling((double)howManyProducts / 20);
                return dataReader;

            }
            catch
            {
                if (mustCloseConnection)
                    con.Close();
                throw;
            }


        }

        public DataTable ExecuteDataTable(CommandType commandType, string commandText, SqlParameter[] commandParameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                cmd.Parameters.AddRange(commandParameters);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                reader.Close();

                con.Close();

                return dt;

            }
        }

    }
}
