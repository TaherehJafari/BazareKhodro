using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace ConnLibraryTemplate
{
    public static class SharedConnectionManager
    {
        public static DBConnection Connection
        {
            get
            {
                return DBConnection.Instance;
            }
        }
    }

   public class DBConnectionManager
   {
       DBConnection _connection;
       public DBConnectionManager()
       {
           _connection = new DBConnection();
       }

       public DBConnection Connection
       {
           get
           {
               return _connection;
           }
       }
   }

   public class DBConnection
   {
      private SqlConnection _sqlDbConnection;
      private static DBConnection appConnection;
      internal DBConnection()
      {
          _sqlDbConnection = new SqlConnection(
                ConfigurationManager.ConnectionStrings["ConnectionTemplate"].ToString());
      }

      internal static DBConnection Instance
      {
          get
          {
              if (appConnection == null)
              {
                  appConnection = new DBConnection();
              }
              return appConnection;
          }
          set
          {
              appConnection = value;
          }
      }

      /// <summary>
      /// Open Connection.
      /// </summary>
      /// <exception cref="System.Data.SqlClient.SqlException">System.Data.SqlClient.SqlException</exception>
      /// <exception cref="System.InvalidOperationException">System.InvalidOperationException</exception>
      public void Open()
      {
          _sqlDbConnection.Open();
      }
      
      /// <summary>
      /// Close Connection.
      /// </summary>
      /// <exception cref="System.Data.SqlClient.SqlException">System.Data.SqlClient.SqlException</exception>  
      public void Close()
      {
          _sqlDbConnection.Close();
      }

      public bool IsOpen()
      {
          return _sqlDbConnection.State == ConnectionState.Open;
      }



      /// <summary>
      /// Gets Transaction object.
      /// </summary>
      /// <exception cref="System.Data.SqlClient.SqlException">System.Data.SqlClient.SqlException</exception>
      /// <exception cref="System.InvalidOperationException">System.InvalidOperationException</exception>
      public DbTransaction BeginTransaction()
      {
         return _sqlDbConnection.BeginTransaction();
      }
      /// <summary>
      /// Executes the query, and returns the first column of the first row in the
      /// result set returned by the query. Additional columns or rows are ignored. 
      /// </summary>
      /// <param name="commandString">SQL query for execution</param>
      /// <returns>The first column of the first row in the result set, or a null reference
      /// (Nothing in Visual Basic) if the result set is empty.</returns>     
      /// <exception cref="System.Data.SqlClient.SqlException">System.Data.SqlClient.SqlException</exception>
      public object ExecuteScalar(SqlCommand cmd, SqlDbType _SqlDbType)
      {
          cmd.Connection = _sqlDbConnection;
          SqlParameter sqlRes = new SqlParameter("Result", _SqlDbType);
          sqlRes.Direction = ParameterDirection.ReturnValue;
          cmd.Parameters.Add(sqlRes);
          cmd.ExecuteNonQuery();
          return sqlRes.Value;
      }

      public DataTable ExecuteScalar(SqlCommand cmd)
      {
          // SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
          cmd.Connection = _sqlDbConnection;
          cmd.CommandTimeout = 180;
          cmd.CommandType = CommandType.StoredProcedure;
          DataTable Dt_DecPrice_Save = new DataTable();

          SqlDataAdapter da = new SqlDataAdapter(cmd);


          da.Fill(Dt_DecPrice_Save);

          return Dt_DecPrice_Save;
      }
      public DataSet ExecuteDataSet(SqlCommand cmd)
      {
          // SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
          cmd.Connection = _sqlDbConnection;
          cmd.CommandTimeout = 180;
          cmd.CommandType = CommandType.StoredProcedure;
          DataSet Dt_DecPrice_Save = new DataSet();

          SqlDataAdapter da = new SqlDataAdapter(cmd);

          da.Fill(Dt_DecPrice_Save);

          return Dt_DecPrice_Save;
      }
     /// <summary>
      /// Executes the query, and returns the first column of the first row in the
      /// result set returned by the query. Additional columns or rows are ignored. 
      /// </summary>
      /// <param name="commandString">SQL query for execution</param>
      /// <returns>The first column of the first row in the result set, or a null reference
      /// (Nothing in Visual Basic) if the result set is empty.</returns>    
      /// <exception cref="System.Data.SqlClient.SqlException">System.Data.SqlClient.SqlException</exception>
      public object ExecuteScalar(string commandString, DbTransaction transaction)
      {
         SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
         cmd.Transaction = (SqlTransaction)transaction;
         return cmd.ExecuteScalar();  
      }
      


   }


   
}
