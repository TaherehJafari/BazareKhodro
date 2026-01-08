using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for FormBuilderInfo
/// </summary>
public class FormBuilderInfo
{
    private static object updateStatusLock = new object();

    public static DataTable CheckUniq(string Id, string Value, int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_CheckUniq";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("FormId", FormId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow InsertRow(int? CreatBy, DateTime CreatDate, int FormId, string xml, int? UsrId, int? Id, string Price, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            cmd.Parameters.AddWithValue("UsrId", UsrId);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("XML", xml);
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Price", Price);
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



    public static DataTable SelectAll(int? Start, int? End,params object[] Parameters)
    {
        lock (updateStatusLock) 
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
 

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
            cmd.CommandText = "FB_FormBuilderInfo_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectAll(int FormId, int? Start, int? End, string Xml, int? PayStatus, int? UserId, string TrackingCod, int? FormTypeSend)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_ListDynamic";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("Xml", Xml);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("TrackingCod", TrackingCod);
            cmd.Parameters.AddWithValue("FormTypeSend", FormTypeSend);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectUserInfo(int? FormId, int? Start, int? End,  int? PayStatus, int? UserId, int? FormTypeSend,string Mobile)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_UserInfo";
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("Mobile", Mobile);
            cmd.Parameters.AddWithValue("FormTypeSend", FormTypeSend);
            #region Command Parameters
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int GetCountCient(int UserCode, string TrackingCod, Int16? PayStatus, int? FormTypeSend)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_ListCountClient";
            #region Command Parameters
            cmd.Parameters.AddWithValue("TrackingCod", TrackingCod);
            cmd.Parameters.AddWithValue("UserCode", UserCode);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("FormTypeSend", FormTypeSend);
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

    public static int GetCount(int? FormId, string Xml, int? PayStatus, int? UserId, string TrackingCod, int? FormTypeSend,string Mobile=null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_Count";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Xml", Xml);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("TrackingCod", TrackingCod);
            cmd.Parameters.AddWithValue("FormTypeSend", FormTypeSend);
            cmd.Parameters.AddWithValue("Mobile", Mobile);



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
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_delete";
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

    public static DataTable SelectData(int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfoDetail_SelectData";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}