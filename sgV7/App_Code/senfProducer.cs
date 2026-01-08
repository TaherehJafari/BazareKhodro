using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for senfProducer
/// </summary>
public class senfProducer
{
    private static object updateStatusLock = new object();

    public static DataTable GetProducersByKeyword(int CategoryId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetProducers_ByKeyword]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
            return Function.ExecuteSP(cmd);
        }
    }
    public static DataTable GetProducersAndProductsByCategory(int CategoryId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetProducersAndProducts_ByCategory]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
            return Function.ExecuteSP(cmd);
        }
    }
    public static DataTable GetProducersByCategory(int CategoryId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[GetProducers_ByCategory]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
            return Function.ExecuteSP(cmd);
        }
    }
    public static int ProducerCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Producer_Count]";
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
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Producer_SelectAll]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("From", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow Save(int UserId, int CityId, int SenfCategoryId, string Title, string Manager, string Description, string Logo, string Address,
         string Website, string Email, string PhoneNumber, string Mobile, string Instagram, string WhatsApp, string Telegram, string ContactBy, 
         int ProvienceId, string CityName, string ProvienceName,params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Producer_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("CityId", CityId);
            cmd.Parameters.AddWithValue("SenfCategoryId", SenfCategoryId);
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("Manager", Manager);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("Logo", Logo);
            cmd.Parameters.AddWithValue("Address", Address);
            cmd.Parameters.AddWithValue("Website", Website);
            cmd.Parameters.AddWithValue("Email", Email);
            cmd.Parameters.AddWithValue("PhoneNumber", PhoneNumber);
            cmd.Parameters.AddWithValue("Mobile", Mobile);
            cmd.Parameters.AddWithValue("Instagram", Instagram);
            cmd.Parameters.AddWithValue("WhatsApp", WhatsApp);
            cmd.Parameters.AddWithValue("Telegram", Telegram);
            cmd.Parameters.AddWithValue("ContactBy", ContactBy);
            cmd.Parameters.AddWithValue("ProvienceId", ProvienceId);
            cmd.Parameters.AddWithValue("CityName", CityName);
            cmd.Parameters.AddWithValue("ProvienceName", ProvienceName);
            Function.SetCommandParameters(ref cmd, Parameters);

            DataSet DsData = Function.ExecuteSPSet(cmd);
            if (DsData != null && DsData.Tables[1] != null)
            {
                if (DsData.Tables[1].Rows.Count > 0)
                    return DsData.Tables[1].Rows[0];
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
            cmd.CommandText = "[snf].[Producer_Delete]";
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
    public static DataRow SetStatus(int Id, Int16 Status, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Producer_SetStatus]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Status", Status);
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