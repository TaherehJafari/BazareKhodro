using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class OrderDetail
    {
         private static object updateStatusLock = new object();
         public static DataTable SelectAll(int OrderId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderDetail_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OrderId", OrderId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}