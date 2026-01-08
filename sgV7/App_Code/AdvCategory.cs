using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AdvCategory
/// </summary>
public class AdvCategory
{ 
    private static object updateStatusLock = new object();
    public static DataTable ChildsTree(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Category_ChildsTree";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Category_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GetParent(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.category_ParentList";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectAllClient(int? IdParent, int? Start = null, int? End = null, string Param = null, int? Id = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Category_ListClient";
            #region Command Parameters
            cmd.Parameters.AddWithValue("IdParent", IdParent);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("Param", Param);
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectAllCategoryOfAdvertisment(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.CategoryOfAdvertis_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GetCategoryFields(int CategoryId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[CategoryFields_Find]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Category_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow InsertRow(int IdParent, string Title, string Keyword, string Image, string Description, DateTime CreatDate, int CreatBy, 
            bool ShowSubCategories, bool FavoritAdvertise, short? FavoritAdvertiseOrder, short? FavoritAdvertiseCnt, bool Newer, short? NewerOrder, short? NewerCnt, 
            bool ShowCompareForAdvertises, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "Adv.Category_Save";
            #region Command Parameters

            cmd.Parameters.AddWithValue("IdParent", IdParent);
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("keyword", Keyword);
            cmd.Parameters.AddWithValue("Image", Image);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("ShowSubCategories", ShowSubCategories);
            cmd.Parameters.AddWithValue("FavoritAdvertise", FavoritAdvertise);
            cmd.Parameters.AddWithValue("FavoritAdvertiseCnt", FavoritAdvertiseCnt);
            cmd.Parameters.AddWithValue("FavoritAdvertiseOrder", FavoritAdvertiseOrder);
            cmd.Parameters.AddWithValue("Newer", Newer);
            cmd.Parameters.AddWithValue("NewerCnt", NewerCnt);
            cmd.Parameters.AddWithValue("NewerOrder", NewerOrder);
            cmd.Parameters.AddWithValue("ShowCompareForAdvertises", ShowCompareForAdvertises);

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
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.Category_Delete";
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
}