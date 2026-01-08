using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for FormBuilder
/// </summary>
public class Form_Payment
{
    private static object updateStatusLock = new object();

    public static DataRow InsertRow(int FKId, int PayStatus, int PaymentId, int PaymentType, Int64 Price, string Description, string Number, string TrackingBank, int TypeForm, string DescriptionPayment, int FormPriceId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Form_Payment_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FKId", FKId);
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("PaymentId", PaymentId);
            cmd.Parameters.AddWithValue("PaymentType", PaymentType);
            cmd.Parameters.AddWithValue("Price", Price);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("Number", Number);
            cmd.Parameters.AddWithValue("TrackingBank", TrackingBank);
            cmd.Parameters.AddWithValue("TypeForm", TypeForm);
            cmd.Parameters.AddWithValue("DescriptionPayment", DescriptionPayment);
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





    public static DataTable SelectAll(int Id,int? UserCode=null )
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Form_Payment_OnlineSelect";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("UserCode", UserCode);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    
    public static DataTable Select(int? UserCode = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Form_Payment_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserCode", UserCode);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int GetCountCient(int UserCode)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormPayment_ListCountClient";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserCode", UserCode);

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

    public static DataRow SelectRowOutput(int Id )
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.Form_Payment_SelectRow";
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd).Rows[0];
        }
    }
    public static DataTable SelectRow(int OrderId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.Form_Payment_SelectbyOrder";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", OrderId);
            //cmd.Parameters.AddWithValue("TypeForm", TypeForm);


            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow Update(int? Id, string Description, int? PayStatus = null,long? Price = null, int? PaymentId = null, int? PaymentType = null, string TrackingBank = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.Form_Payment_UpdatePayment";
            #region Command Parameters
            cmd.Parameters.AddWithValue("PayStatus", PayStatus);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("PaymentId", PaymentId);
            cmd.Parameters.AddWithValue("PaymentType", PaymentType);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("Price", Price);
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


    public static DataRow UpdateStatus(int Id, Int16 PayStatus, string Description, string TrackingBank = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Form_Payment_UpdatePaymentStatus";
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
    //public static DataRow UpdatePricePayment(int FKId, long Price,int PaymentId,int PaymentType,string DescriptionPayment)
    //{
    //    lock (updateStatusLock)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "dbo.Form_Payment_UpdatePricePayment";
    //        #region Command Parameters
    //        cmd.Parameters.AddWithValue("FKId", FKId);
    //        cmd.Parameters.AddWithValue("Price", Price);
    //        cmd.Parameters.AddWithValue("PaymentId", PaymentId);
    //        cmd.Parameters.AddWithValue("PaymentType", PaymentType);
    //        cmd.Parameters.AddWithValue("DescriptionPayment", DescriptionPayment);

    //        DataTable DtData = Function.ExecuteSP(cmd);
    //        if (DtData != null)
    //        {
    //            if (DtData.Rows.Count > 0)
    //                return DtData.Rows[0];
    //            else
    //                return null;
    //        }
    //        else return null;
    //        #endregion
    //    }
    //}
}