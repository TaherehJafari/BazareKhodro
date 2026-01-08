using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class OrderPayment
    {
         private static object updateStatusLock = new object();
         public static int GetCount(params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderPayment_Count";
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

         public static int GetCountCient(int UserId)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderPayment_ListCountClient";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("UserId", UserId);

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
         public static DataTable SelectShopUserTransaction(int? Start, int? End, int UserId, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.ShopUserTransaction_list";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("End", End);
                 cmd.Parameters.AddWithValue("UserId", UserId);
                 #region Command Parameters
                 Function.SetCommandParameters(ref cmd, Parameters);
                 #endregion
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
         public static DataTable Select(int? UserId = null)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderPayment_Select";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("UserId", UserId);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
        public static DataTable SelectRow(int Id, int? UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderPayment_OnlineSelect";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("UserId", UserId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable UpgradeLevelOnlineSelect(int Id, int? UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.UpgradeLevel_OnlineSelect";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("UserId", UserId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
       

        public static DataTable SelectRowPayment(int OrderId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderPayment_SelectbyOrder";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", OrderId);
                cmd.Parameters.AddWithValue("UserId", UserId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static DataRow Update(int Id, Int16 PayStatus, string Description, string TrackingBank=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderPayment_UpdatePaymentStatus";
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
    }
}