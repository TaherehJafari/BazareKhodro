using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfFetchInfo
/// </summary>
public class SenfFetchInfo
{
    private static object updateStatusLock = new object();
    public static DataRow InsertToProduct(string ListIds, int CategoryId, int AdminId, string ListExtera, /*string DescCode, string SumCode,*/ params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Save_fetchedInfoToProduct]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ListIds", ListIds);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("AdminId", AdminId);
            cmd.Parameters.AddWithValue("StrExtera", ListExtera);
            //cmd.Parameters.AddWithValue("DescCode", DescCode);
            //cmd.Parameters.AddWithValue("SumCode", SumCode);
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
    public static DataRow InsertToProducerProduct(int ProductId, int FetchId, string strPrice, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Save_fetchedInfoToProducerProduct]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ProductId", ProductId);
            cmd.Parameters.AddWithValue("FetchId", FetchId);
            cmd.Parameters.AddWithValue("strPrice", strPrice);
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
    public static DataTable GetSimilarProducts(string ListIds, int? Percentage, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetSimilarProducts_ByFetchId]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ListIds", ListIds);
            cmd.Parameters.AddWithValue("Percentage", Percentage);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectAll(int? From, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[FetchInfo_SelectAll]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("From", From);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataSet SelectByListId(string ListIds, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetFetchedInfo_ByListId]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ListIds", ListIds);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSPSet(cmd);
            #endregion
        }
    }
    public static DataTable SelectToSetSearch(int ResourceId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetFetchedInfo_ForSearch]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow UpdateStatus(int Id, int Status, int ResourceId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[FetchInfo_UpdateStatus]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Status", Status);
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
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
    public static DataSet SelectById(int FetchId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[FetchInfo_SelectById]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", FetchId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSPSet(cmd);
            #endregion
        }
    }
    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[FetchInfo_GetCount]";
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
}