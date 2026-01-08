using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Credit
    {

        private static object updateStatusLock = new object();

        
         public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_List";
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
                 cmd.CommandText = "Shop.Credit_Count";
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
        
        public static DataRow SelectOne(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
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

        public static DataRow SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_SelectUserCredit";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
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

        public static DataRow InsertRow(int registerId, string CreditValue, DateTime CreateDate, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RegisterId", registerId);
                cmd.Parameters.AddWithValue("CreditValue", CreditValue);
                cmd.Parameters.AddWithValue("CreateDate", CreateDate);
              
                //cmd.Parameters.AddWithValue("PaymentStatus", paymentStatus);
                //cmd.Parameters.AddWithValue("PaymentId", paymentId);
           
               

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
     
        public static DataRow UpdateDescription(int orderId, string description)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_UpdateDescription";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", orderId);
                cmd.Parameters.AddWithValue("Description", description);
                // Function.SetCommandParameters(ref cmd, Parameters);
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

        public static DataRow UpdateStatus(int Status,int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_UpdateStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Status", Status);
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

        public static string SelectTrackCode(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Credit_SelectTrackCode";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["TrackingCode"].ToString();
                    else
                        return "0";
                }
                else
                    return "0";
                #endregion
            }
        }

       
    }
}