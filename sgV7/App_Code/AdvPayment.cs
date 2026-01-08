using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AdvPayment
/// </summary>
public class AdvPayment
{
    private static object updateStatusLock = new object();

    public static DataTable SelectRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock) 
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Payment_OnlineSelect";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            Function.SetCommandParameters(ref cmd, Parameters);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectRowPayment(int OrderId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[Payment_SelectbyOrder]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("AdvertiseId", OrderId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow Update(int Id, Int16 PayStatus, string Description, string TrackingBank = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[Payment_UpdatePaymentStatus]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("TrackingBank", TrackingBank);

            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return DtData.Rows[0];
                else
                    return null;
            }
            else return null;
            #endregion
        }
    }
}