using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for WalletOp
/// </summary>
public class WalletOp
{
    private static object updateStatusLock = new object();
    public static DataTable GetTransactions( params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Wallet_GetTransactions";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectInfoForPayment(int OrderPaymentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Wallet_OrderPaymentSelect";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", OrderPaymentId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow InsertRow(string name, string family, string website, string description, string pic, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Artist_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Name", name);
            cmd.Parameters.AddWithValue("Family", family);
            cmd.Parameters.AddWithValue("WebSite", website);
            cmd.Parameters.AddWithValue("Description", description);
            cmd.Parameters.AddWithValue("Pic", pic);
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
    public static Int64 GetBalance(int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Wallet_GetBalance";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            DataTable dt= Function.ExecuteSP(cmd);
            return Convert.ToInt64(dt.Rows[0]["Balance"]);
            #endregion
        }
    }
    public static DataRow CreateTopUpPending(int userId, long amount,int paymentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Wallet_TopUp_CreatePending";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", userId);
            cmd.Parameters.AddWithValue("Amount", amount);
            cmd.Parameters.AddWithValue("PaymentId", paymentId);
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
    public static DataRow ConfirmTopUp(int tranId, bool isSuccess, string gatewayCode)
    {
        SqlCommand cmd = new SqlCommand("Concert.Wallet_TopUp_Confirm")
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("TranId", tranId);
        cmd.Parameters.AddWithValue("IsSuccess", isSuccess);
        cmd.Parameters.AddWithValue("GatewayCode", (object)gatewayCode ?? DBNull.Value);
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

    public void ExecutePurchaseByWallet(int userId, int ticketId, long amount)
    {
        var cmd = new SqlCommand("Account.Wallet_Purchase_ByWallet")
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("UserId", userId);
        cmd.Parameters.AddWithValue("TicketId", ticketId);
        cmd.Parameters.AddWithValue("Amount", amount);

        Function.ExecuteStor(cmd);      // متد کمکی شما
    }
    public static int GetCount(params object[] Parameters)
    {
        int count = 0;
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Artist_Count";
            #region Command Parameters

            Function.SetCommandParameters(ref cmd, Parameters);
            DataTable DtData = Function.ExecuteSP(cmd);
            #endregion

            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return count = Convert.ToInt32(DtData.Rows[0]["Count"]);
                else
                    return 0;
            }
            else return 0;
        }
    }
    public static DataRow DeleteRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Artist_Delete";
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
    public static DataSet GetTopUpTransactions(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Concert.Wallet_GetTopUpTransactionsPaged";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            DataTable DtData = Function.ExecuteSP(cmd);

            #endregion
            DataSet dt = Function.ExecuteSPSet(cmd);
            return dt;
            
        }
    }
}