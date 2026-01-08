using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RelatedProductByCategory
/// </summary>
public class RelatedProductByCategory
{
    private static object updateStatusLock = new object();
    public static DataTable ListByCategory(int CategoryId, int? ProductId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[RelatedProuductByCategory_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("ProductId", ProductId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable RelatedPeriorityDetailList(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[RelatedPeriorityDetail_List]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow InsertRow(int TotalCount, int CategoryId, short? TypeModule, short? DisplayId, short? CountModule, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[RelatedProByCategory_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("TotalCount", TotalCount); 
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("TypeModule", TypeModule);
            cmd.Parameters.AddWithValue("DisplayId", DisplayId);
            cmd.Parameters.AddWithValue("CountModule", CountModule);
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
}