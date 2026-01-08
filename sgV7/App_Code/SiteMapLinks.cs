using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SiteMapLinks
/// </summary>
public class SiteMapLinks
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(string TableName, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[dbo].[GetSiteMapLinks_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("TableName", TableName);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SetIsProcessed(string TableName, bool IsProcessed, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[dbo].[GetSiteMapLinks_SetIsProcessed]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("TableName", TableName);
            cmd.Parameters.AddWithValue("IsProcessed", IsProcessed);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}