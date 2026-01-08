using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for OrderFormResualt
/// </summary>
public class OrderFormResualt
{

    private static object updateStatusLock = new object();

    public static DataTable SelectSendInfo(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormDetailResualt_SelectSendInfo";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
   
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_Delete";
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
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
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
            cmd.CommandText = "Shop.OrderFormResualt_Count";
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
        
    public static DataRow InsertOrderRow(string DetailResualt, int? userId, int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderForm_SaveInfo";
            #region Command Parameters
            cmd.Parameters.AddWithValue("DetailResualt", DetailResualt);
            cmd.Parameters.AddWithValue("userId", userId);
            cmd.Parameters.AddWithValue("FormId", FormId);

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

    public static DataRow InsertOrder(int? PaymentId, int PaymentType, int? TransferId, Int64 PriceAll,int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualtPay_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("PaymentId", PaymentId);
            cmd.Parameters.AddWithValue("PaymentType", PaymentType);
            cmd.Parameters.AddWithValue("TransferId", TransferId);
            cmd.Parameters.AddWithValue("PriceAll", PriceAll);
            cmd.Parameters.AddWithValue("Id", Id);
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

    public static DataSet SelectRow(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_SelectRow";
           
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            return Function.ExecuteSPSet(cmd);           
        }
    }

    public static DataSet SelectRowAdmin(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_SelectRowAdmin";

            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            return Function.ExecuteSPSet(cmd);
        }
    }

    public static DataTable SelectOrderPayment(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderPaymentForm_OnlineSelect";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow UpdatePaymentStatus(int Id, Int16 PayStatus, string Description, string TrackingBank = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderPaymentForm_UpdatePaymentStatus";
            #region Command Parameters
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("TrackingBank", TrackingBank);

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

    public static DataRow UpdateOrderStatus(int Id, Int16 Status, string Description,long? Price, int? prepareTime,int? AdminId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_UpdateOrderStatus";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Status", Status);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("Price", Price);
            cmd.Parameters.AddWithValue("prepareTime", prepareTime);
            cmd.Parameters.AddWithValue("AdminId", AdminId);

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
    public static DataTable SelectRowPayment(int IdOrderPayment)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.OrderFormResualt_SelectRowPayment";
            cmd.Parameters.AddWithValue("IdOrderPayment", IdOrderPayment);

            return Function.ExecuteSP(cmd);
        }
    }

}