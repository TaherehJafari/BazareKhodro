using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfOrderPayment
/// </summary>
public class SenfOrderPayment
{
    private static object updateStatusLock = new object();
    public static DataTable SelectRowPayment(int OrderId, int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "snf.OrderPayment_SelectbyOrder";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", OrderId);
            cmd.Parameters.AddWithValue("UserId", UserId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}