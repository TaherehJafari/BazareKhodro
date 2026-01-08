using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FetchParentsValueAssignment
/// </summary>
public class SenfFetchParentsValueAssignment
{
    private static object updateStatusLock = new object();
    public static DataTable SelectByProuductDetail(int? ExteraId, int? ParentId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetAssignment_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ExteraId", ExteraId);
            cmd.Parameters.AddWithValue("ParentId", ParentId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}