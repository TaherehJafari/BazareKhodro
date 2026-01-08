using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for advPriceType
/// </summary>
public class advPriceType
{
    private static object updateStatusLock = new object();

    public static DataTable SelectAll(params object[] Parameters)
    {
        lock (updateStatusLock)
        { 
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[adv].[PriceType_Select]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable Save(int ATypeId, int TimeSpanId, Int64 Price, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[adv].[PriceType_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ATypeId", ATypeId);
            cmd.Parameters.AddWithValue("TimeSpanId", TimeSpanId);
            cmd.Parameters.AddWithValue("Price", Price);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable Delete(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.PriceType_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}