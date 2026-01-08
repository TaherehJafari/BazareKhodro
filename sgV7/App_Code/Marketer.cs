using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Marketer
/// </summary>
namespace Portal
{
    public class Marketer
    {
        private static object updateStatusLock = new object();
        public static DataRow MarketerPayRequestSave(int MarketerId, DateTime RequestDate, int enumPay, string Year, string Month, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[SP_MarketerPayRequest_Save]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RequestDate", RequestDate);
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                cmd.Parameters.AddWithValue("Month", Month);
                cmd.Parameters.AddWithValue("Year", Year);
                cmd.Parameters.AddWithValue("RStatus", enumPay);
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
        public static DataTable MarketerGetAllInfo(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Sp_Marketer_GetAllInfo";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow GenerateCode(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.SP_Marketer_GenerateCode";
                #region Command Parameters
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
        public static DataTable SelectSellList(int MarketerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.SP_Marketer_SellList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectSellList(int MarketerId, int ProductId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.SP_Marketer_ProductSellList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRequestList(int? Start, int? End, int MarketerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.SP_Marketer_RequestList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(int MarketerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[MarketerRequest_Count]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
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
        public static DataTable MonthlyBenefit(int MarketerId, DateTime? FromDate, DateTime? ToDate, int Year, int Month, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[SP_Marketer_MonthlyBenefit]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                cmd.Parameters.AddWithValue("FromDate", FromDate);
                cmd.Parameters.AddWithValue("ToDate", ToDate);
                cmd.Parameters.AddWithValue("Year", Year);
                cmd.Parameters.AddWithValue("Month", Month);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetCustomerList(int MarketerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[SP_Marketer_CustomerList]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable MarketerNotPayedBenefit(int MarketerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[SP_MarketerNotPayedBenefit_Get]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("MarketerId", MarketerId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Sp_Marketer_Delete";
                #region Command Parameters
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
        public static DataRow Save(int? Id, int? CategoryId, int? ProductId, int UserTypeId, int ProductStartCnt, int ProductEndCnt, int? Commission, int? Percentage)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Sp_Marketer_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserTypeId", UserTypeId);
                cmd.Parameters.AddWithValue("ProductStartCnt", ProductStartCnt);
                cmd.Parameters.AddWithValue("ProductEndCnt", ProductEndCnt);
                cmd.Parameters.AddWithValue("Commission", Commission);
                cmd.Parameters.AddWithValue("Percentage", Percentage);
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
}