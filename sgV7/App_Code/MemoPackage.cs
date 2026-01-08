using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for MemoPackage
/// </summary>
public class MemoPackage
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(int? From, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[memo].[Packages_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("From", From);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow Save(string Title, int Duration, int Price, int ContPrice, int PictureCnt, int VideoVolume, int AnnouncementCnt, Boolean IsShow, 
        Boolean HasBarcode, Boolean ShareInfo, Boolean HasLocation, Boolean AnswerMsg, Boolean HasTemplate, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[memo].[Package_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("HasBarcode", HasBarcode);
            cmd.Parameters.AddWithValue("ShareInfo", ShareInfo);
            cmd.Parameters.AddWithValue("HasLocation", HasLocation);
            cmd.Parameters.AddWithValue("HasTemplate", HasTemplate);
            cmd.Parameters.AddWithValue("AnswerMsg", AnswerMsg);
            cmd.Parameters.AddWithValue("VideoVolume", VideoVolume);
            cmd.Parameters.AddWithValue("AnnouncementCnt", AnnouncementCnt);
            cmd.Parameters.AddWithValue("PictureCnt", PictureCnt);
            cmd.Parameters.AddWithValue("IsShow", IsShow);
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("Duration", Duration);
            cmd.Parameters.AddWithValue("Price", Price);
            cmd.Parameters.AddWithValue("ContPrice", ContPrice);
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
            cmd.CommandText = "[memo].[Packages_Count]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["Cnt"]);
                else
                    return 0;
            }
            else
                return 0;
        }
    }
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[memo].[Packages_Delete]";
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