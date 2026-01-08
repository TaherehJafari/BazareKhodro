using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProducerProduct
/// </summary>
public class SenfProducerProduct
{
    private static object updateStatusLock = new object();
    public SenfProducerProduct()
    {
    }
    public static DataRow Save(int ProducerId, int ProductId, string MainDesc, string SecondDesc, string ProductLink, bool PriceType, string Price, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ProducerId", ProducerId);
            cmd.Parameters.AddWithValue("ProductId", ProductId);
            cmd.Parameters.AddWithValue("MainDesc", MainDesc);
            cmd.Parameters.AddWithValue("SecondDesc", SecondDesc);
            cmd.Parameters.AddWithValue("ProductLink", ProductLink);
            cmd.Parameters.AddWithValue("PriceType", PriceType);
            cmd.Parameters.AddWithValue("Price", Price);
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
    public static DataRow SetStatus(int Id, Int16 Status, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_SetStatus]";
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
    public static bool Refresh(int AdvId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_Refresh]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", AdvId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToBoolean(DtData.Rows[0]["Valid"]);
                else
                    return false;
            }
            else
                return false;
        }
    }
    public static DataRow SetActive(int Id, bool IsActive, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_SetIsActive]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("IsActive", IsActive);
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
    public static int ProductCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_Count]";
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
            cmd.CommandText = "[snf].[ProducerProduct_SelectAll]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable ForModification(int CategoryId, int UserId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProductForModification]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("ShopUserId", UserId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow ChangeApplyForProduct(DataTable dtProducts, int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProducerProduct_ApplyChange]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("tblProducts", dtProducts);
            cmd.Parameters.AddWithValue("UserId", UserId);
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
            cmd.CommandText = "[snf].[ProducerProduct_Delete]";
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