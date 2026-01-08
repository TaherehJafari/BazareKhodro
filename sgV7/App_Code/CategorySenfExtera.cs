using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CategorySenfExtera
/// </summary>
public class CategorySenfExtera
{
    private static object updateStatusLock = new object();
    public static DataRow InsertRow(int CategoryId, string Html1, string Html2, string DynamicHtml1, string DynamicHtml2, string Keywords,
        string SenfIds, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "[Shop].[CategorySenfExtera_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Html1", Html1);
            cmd.Parameters.AddWithValue("Html2", Html2);
            cmd.Parameters.AddWithValue("DynamicHtml1", DynamicHtml1);
            cmd.Parameters.AddWithValue("DynamicHtml2", DynamicHtml2);
            cmd.Parameters.AddWithValue("Keywords", Keywords);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("SenfIds", SenfIds);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);

            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return DtData.Rows[0];
                else
                    return null;
            }
            else return null;
        }
    }
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Shop].[CategorySenfExtera_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}