using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfOrder
/// </summary>
public class SenfOrder
{
    private static object updateStatusLock = new object();
    public static DataRow Update(int Id, Int16 PayStatus, string Description, int? discountId, string TrackingBank = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[OrderPayment_UpdatePaymentStatus]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("TrackingBank", TrackingBank);
            cmd.Parameters.AddWithValue("DiscountId", discountId);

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
            cmd.CommandText = "Shop.ProductOrder_Delete";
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
    public static DataTable SelectOrderDetailByOrderId(int OrderId, int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "snf.OrderDetail_SelectByOrder";
            #region Command Parameters
            cmd.Parameters.AddWithValue("OrderId", OrderId);
            cmd.Parameters.AddWithValue("UserId", UserId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectOrderExport(int OrderId, int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[OrderDetail_Export]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("OrderId", OrderId);
            cmd.Parameters.AddWithValue("UserId", UserId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow InsertCustomOrder(int UserId, int PaymentId, Int16 PaymentType, string PaymentNumber, int? discountId,int? ProvinceId, 
        int? GroupId, int? SubGroupId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[OrderCustomer_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("PaymentId", PaymentId);
            cmd.Parameters.AddWithValue("PaymentType", PaymentType);
            cmd.Parameters.AddWithValue("PaymentNumber", PaymentNumber);
            cmd.Parameters.AddWithValue("DiscountId", discountId);
            cmd.Parameters.AddWithValue("Province", ProvinceId);
            cmd.Parameters.AddWithValue("Group", GroupId);
            cmd.Parameters.AddWithValue("SubGroup", SubGroupId);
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
    public static DataTable SelectRow(int Id, int? UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[OrderPayment_OnlineSelect]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("UserId", UserId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static int GetCount(string TrackingCode, string UserName, Int16? PayStatus)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProductOrder_Count]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
            cmd.Parameters.AddWithValue("UserName", UserName);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);

            #endregion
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
        }
    }
    public static DataTable SelectAll(int Start, int Count, string TrackingCode, string UserName, Int16? PayStatus)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].ProductOrder_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("Count", Count);
            cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
            cmd.Parameters.AddWithValue("UserName", UserName);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}