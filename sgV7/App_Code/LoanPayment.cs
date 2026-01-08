using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class LoanPayment
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Loanpayments_Save";
                #region Command Parameters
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
        public static DataRow UpdateStatuse(int orderId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Loanpayments_UpdateStatuse";
                #region Command Parameters
                cmd.Parameters.AddWithValue("orderId", orderId);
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
                cmd.CommandText = "Shop.Loanpayment_UpdateDescription";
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

        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.LoanPayment_List";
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
                cmd.CommandText = "Shop.LoanPayment_Count";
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

        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.LoanPayment_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
         public static DataTable SelectTypePayment(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.LoanPayment_SelectTypePayment";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
         public static DataRow DeleteRow(int Id, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.LoanPayment_Delete";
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

         public static string SelectTrackCode(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.Loan_SelectTrackCode";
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