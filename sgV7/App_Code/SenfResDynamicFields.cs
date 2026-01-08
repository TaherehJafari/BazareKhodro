using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfResDynamicFields
/// </summary>
public class SenfResDynamicFields
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ResourceDynamicField_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("From", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ResourceDynamicField_Count]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            DataTable DtData = Function.ExecuteSP(cmd);
            #endregion
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["CNT"]);
                else
                    return 0;
            }
            else
                return 0;
        }
    }
    public static DataRow Save(int ResourceId, string MainNode, string TitleNode, string TitleProp, string SepratorParam, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ResourceDynamicField_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
            cmd.Parameters.AddWithValue("MainNode", MainNode);
            cmd.Parameters.AddWithValue("TitleNode", TitleNode);
            cmd.Parameters.AddWithValue("TitleProp", TitleProp);
            cmd.Parameters.AddWithValue("SepratorParam", SepratorParam);
            Function.SetCommandParameters(ref cmd, Parameters);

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
    public static DataRow EditFetchedById(int Id, string DyValue, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[FetchDynamicInfo_EditById]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DyValue", DyValue);
            Function.SetCommandParameters(ref cmd, Parameters);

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
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ResourceDynamicField_Delete]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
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
    public static DataRow SetSearchFields(int ResourceId, string StrValues, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[DynamicSearchFields_Insert]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
            cmd.Parameters.AddWithValue("StrValues", StrValues);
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
    public static DataTable ForSearchWithValues(int ResourceId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetFetchedInfo_ForSearchWithValues]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectByListId(string ListIds, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetDynamicFetchedInfo_ByListId]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ListIds", ListIds);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}