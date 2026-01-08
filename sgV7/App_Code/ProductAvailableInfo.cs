using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductAvailableInfo
/// </summary>
public class ProductAvailableInfo
{
    private static object updateStatusLock = new object();

    public static DataSet SelectAllInfoTOSendSms(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.ProductAvailableInfo_select";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            return Function.ExecuteSPSet(cmd);
        }
    }
    public static DataTable GetInfo(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.Get_ProductAvailableInfo";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            return Function.ExecuteSP(cmd);
        }
    }
    public static DataTable SelectAll(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.ProductAvailableInfo_SelectAll";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            return Function.ExecuteSP(cmd);
        }
    }
    public static void UpdateRow(string SendXml, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.ProductAvailableInfo_Update";
            #region Command Parameters
            cmd.Parameters.AddWithValue("SendXml", SendXml);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            Function.ExecuteSP(cmd);
        }
    }
}