using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PageDetail
/// </summary>
public class PageDetail
{
    private static object updateStatusLock = new object();
    public PageDetail()
    {
    }
    public static DataTable SelectAll(int RoleId, int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "PageDetail_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("RoleId", RoleId);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static int GetCount(int RoleId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "PageDetail_Count";
            #region Command Parameters
            cmd.Parameters.AddWithValue("RoleId", RoleId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["Count"]);
                else
                    return 0;
            }
            else
                return 0;
        }
    }
    public static DataRow InsertRow(int? Id, int PageId, int? PageParentId, int PositionId, string CssClass, bool Visible, int? DisplayOrder, 
        bool ShowInMainPage, int RoleId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "PageDetail_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@Id", Id);
            cmd.Parameters.AddWithValue("@PageId", PageId);
            cmd.Parameters.AddWithValue("@PageParentId", PageParentId);
            cmd.Parameters.AddWithValue("@PositionId", PositionId);
            cmd.Parameters.AddWithValue("@CssClass", CssClass);
            cmd.Parameters.AddWithValue("@Visible", Visible);
            cmd.Parameters.AddWithValue("@DisplayOrder", DisplayOrder);
            cmd.Parameters.AddWithValue("@ShowInMainPage", ShowInMainPage);
            cmd.Parameters.AddWithValue("@RoleId", RoleId);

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
    public static DataRow UpdateFromRole(int RoleId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "PageDetail_Update";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@RoleId", RoleId);
            #endregion
            DataTable dt = Function.ExecuteSP(cmd);

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                    return dt.Rows[0];
                else
                    return null;
            }
            else return null;
        }
    }
}