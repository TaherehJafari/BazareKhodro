using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Reflection;
using System.Threading.Tasks;

namespace AsyncConnLibrary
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
                ConfigurationManager.ConnectionStrings["ConnectionAsync"].ToString());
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
      public async Task Open()
      {
         await _sqlDbConnection.OpenAsync();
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
      public async Task<object> ExecuteScalar(SqlCommand cmd, SqlDbType _SqlDbType)
      {
          cmd.Connection = _sqlDbConnection;
          SqlParameter sqlRes = new SqlParameter("Result", _SqlDbType);
          sqlRes.Direction = ParameterDirection.ReturnValue;
          cmd.Parameters.Add(sqlRes);
         await cmd.ExecuteNonQueryAsync();
          return sqlRes.Value;
      }

      public async Task<DataTable> ExecuteScalar(SqlCommand cmd)
      {
          // SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
          cmd.Connection = _sqlDbConnection;
          cmd.CommandTimeout = 180;
          cmd.CommandType = CommandType.StoredProcedure;
          DataTable Dt_DecPrice_Save = new DataTable();

          SqlDataAdapter da = new SqlDataAdapter(cmd);
          await Task.Run(() => da.Fill(Dt_DecPrice_Save));
          return Dt_DecPrice_Save;
      }
      public bool ExecuteSqlBulkCopy<T>(string tb,List<T> items)
      {
          SqlBulkCopy bulk = new SqlBulkCopy(_sqlDbConnection);
          bulk.DestinationTableName = tb;
          try
          {
              _sqlDbConnection.Open();
              bulk.BulkCopyTimeout = 100000;
              DataTable dt = ToDataTable(items);
              bulk.WriteToServer(dt);
              _sqlDbConnection.Close();
              bulk.Close();
              return true;

          }
          catch (Exception ex)
          {
              return false;
          }
      }
      public bool ExecuteSqlBulkCopyGeneral<T>(string tb, List<T> items)
        {
            SqlBulkCopy bulk = new SqlBulkCopy(_sqlDbConnection);
            bulk.DestinationTableName = tb;
            try
            {
                _sqlDbConnection.Open();
                bulk.BulkCopyTimeout = 100000;
                DataTable dt = ToDataTableGeneral(items);
                bulk.WriteToServer(dt);
                _sqlDbConnection.Close();
                bulk.Close();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DataTable ToDataTable<T>(List<T> items)
      {

          DataTable dataTable = new DataTable(typeof(T).Name);

          //Get all the properties

          PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
          var check = false;
          foreach (PropertyInfo prop in Props)
          {

              if (prop.Name == "Radif")
                  check = true;
              //Setting column names as Property names
              if ((prop.Name != "ClassName") && (prop.Name != "Col") && (prop.Name != "Price") && (prop.Name != "ChairTypeName") && (prop.Name != "Discount"))
              {
                  dataTable.Columns.Add(prop.Name);
                
              }

          }

          
          foreach (T item in items)
          {

              var values = new object[dataTable.Columns.Count];

              for (int i = 0; i < dataTable.Columns.Count; i++)
              {

                  //inserting property values to datatable rows

                  values[i] = Props[i].GetValue(item, null);

              }

              dataTable.Rows.Add(values);

          }

          //put a breakpoint here and check datatable
          if (check)
          {
              dataTable.Columns["ChairID"].SetOrdinal(0);
              dataTable.Columns["ChairHallID"].SetOrdinal(1);
              dataTable.Columns["Radif"].SetOrdinal(2);
              dataTable.Columns["ChairInRadif"].SetOrdinal(3);
              dataTable.Columns["NoExist"].SetOrdinal(4); 
          }
          return dataTable;

      }
        public DataTable ToDataTableGeneral<T>(List<T> items)
        {

            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties

            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            //var check = false;
            foreach (PropertyInfo prop in Props)
            {

                //if (prop.Name == "Radif")
                //    check = true;
                ////Setting column names as Property names
                //if ((prop.Name != "ClassName") && (prop.Name != "Col") && (prop.Name != "Price") && (prop.Name != "ChairTypeName") && (prop.Name != "Discount"))
                //{
                    dataTable.Columns.Add(prop.Name);

              //  }

            }


            foreach (T item in items)
            {

                var values = new object[dataTable.Columns.Count];

                for (int i = 0; i < dataTable.Columns.Count; i++)
                {

                    //inserting property values to datatable rows

                    values[i] = Props[i].GetValue(item, null);

                }

                dataTable.Rows.Add(values);

            }

            //put a breakpoint here and check datatable
            //if (check)
            //{
            //    dataTable.Columns["ChairID"].SetOrdinal(0);
            //    dataTable.Columns["ChairHallID"].SetOrdinal(1);
            //    dataTable.Columns["Radif"].SetOrdinal(2);
            //    dataTable.Columns["ChairInRadif"].SetOrdinal(3);
            //    dataTable.Columns["NoExist"].SetOrdinal(4);
            //}
            return dataTable;

        }

        public async Task<DataSet> ExecuteDataSet(SqlCommand cmd)
      {
          // SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
          cmd.Connection = _sqlDbConnection;
          cmd.CommandTimeout = 180;
          cmd.CommandType = CommandType.StoredProcedure;
          DataSet Dt_DecPrice_Save = new DataSet();

          SqlDataAdapter da = new SqlDataAdapter(cmd);
          await Task.Run(() => da.Fill(Dt_DecPrice_Save));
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
      public async Task<object> ExecuteScalar(string commandString, DbTransaction transaction)
      {
         SqlCommand cmd = new SqlCommand(commandString, _sqlDbConnection);
         cmd.Transaction = (SqlTransaction)transaction;
         return await cmd.ExecuteScalarAsync();  
      }
      


   }


   
}
