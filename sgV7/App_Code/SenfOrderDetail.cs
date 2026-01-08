using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfOrderDetail
/// </summary>
public class SenfOrderDetail
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(int OrderId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "snf.OrderDetail_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("OrderId", OrderId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}