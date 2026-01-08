using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TimeSpan
/// </summary>
public class AdvTimeSpan
{
    private static object updateStatusLock = new object();

    public static DataTable SelectAll(params object[] Parameters)
    {
        lock (updateStatusLock) 
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[TimeSpan_Select]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}