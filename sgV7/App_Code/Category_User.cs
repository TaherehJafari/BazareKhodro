using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Category_User
/// </summary>
public class Category_User
{
    private static object updateStatusLock = new object();

    public Category_User()
    {
    }

    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.Category_User_Count";
            #region Command Parameters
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

    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.Category_User_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GetButtonList(int UserId, int CategoryId, String PageURL, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Category_User_ButtonList";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("PageURL", PageURL);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else return null;
        }
    }
    public static DataTable GetCheckedButtonList(int AdminId, int CategoryId, String PageURL, int UserId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Category_User_CheckedButtonList]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("AdminId", AdminId);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("PageURL", PageURL);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else return null;
        }
    }
    public static DataRow DeleteRow(int CategoryId, int uId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Category_User_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", uId);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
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
    public static DataRow InsertRow(int UserId, int CategoryId, string AccessIds, int PageId,bool IsEdit, params object[] Parameters)//,bool InsertCategory, bool UpdateCategory, bool DeleteCategory, bool SetPrice, bool SetConfirmation, 
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Category_User_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("@AccessIds", AccessIds);
            cmd.Parameters.AddWithValue("@PageId", PageId);
            cmd.Parameters.AddWithValue("@IsEdit", IsEdit);
            //cmd.Parameters.AddWithValue("@InsertCategory", InsertCategory);
            //cmd.Parameters.AddWithValue("@UpdateCategory", UpdateCategory);
            //cmd.Parameters.AddWithValue("@DeleteCategory", DeleteCategory);
            //cmd.Parameters.AddWithValue("@SetPrice", SetPrice);
            //cmd.Parameters.AddWithValue("@SetConfirmation", SetConfirmation);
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