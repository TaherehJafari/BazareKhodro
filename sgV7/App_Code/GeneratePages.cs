using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for GeneratePages
/// </summary>
public class GeneratePages
{
    private static object updateStatusLock = new object();
    public GeneratePages()
	{
    }
    public static DataTable GetListCompanyByKeyword(int GeneratedPId, int? Province, int? City, int? Start = null, int? Count = null, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[Product_SearchForGeneratedPageKeyword]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("GeneratedPId ", GeneratedPId);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            cmd.Parameters.AddWithValue("Start ", Start);
            cmd.Parameters.AddWithValue("Count ", Count);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else
                return null;
        }
    }
    public static DataTable GetCountCompanyByKeyword(int GeneratedPId, int? Province, int? City)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[Product_CountForGeneratedPageKeyword]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("GeneratedPId ", GeneratedPId);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else
                return null;
        }
    }
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Shop].[GeneratePages_Delete]";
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
    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Shop].[GeneratePages_GetCount]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["CNT"]);
                else
                    return 0;
            }
            else
                return 0;
            #endregion
        }
    }
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[GeneratePages_SelectAll]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectAllWithCategory(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[shop].[GeneratePages_SelectAllwithCategory]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow InsertRow(string GeneratedUrl, string Html1, string Html2, string PageTitle, string DHtml1, string DHtml2, 
        string Keywords, string PageDesc, string senfIds, string PageKeywords, string PagedyDesc, string PageDyKeywords, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "[shop].[GeneratePages_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("GeneratedUrl", GeneratedUrl);
            cmd.Parameters.AddWithValue("Html1", Html1);
            cmd.Parameters.AddWithValue("Html2", Html2);
            cmd.Parameters.AddWithValue("DHtml1", DHtml1);
            cmd.Parameters.AddWithValue("DHtml2", DHtml2);
            cmd.Parameters.AddWithValue("Keywords", Keywords);
            cmd.Parameters.AddWithValue("PageDesc", PageDesc);
            cmd.Parameters.AddWithValue("PageTitle", PageTitle);
            cmd.Parameters.AddWithValue("PageKeywords", PageKeywords);
            cmd.Parameters.AddWithValue("PageDyDesc", PagedyDesc);
            cmd.Parameters.AddWithValue("PageDyKeywords", PageDyKeywords);
            cmd.Parameters.AddWithValue("senfIds", senfIds);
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