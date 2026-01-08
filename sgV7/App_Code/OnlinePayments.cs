using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class OnlinePayments
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(int PaymentId, int PaymentType, int PayStatus, Int64 Price, string Name, string Family, string NationalCode, string Mobile, string Description, string WhyDescription, string TrackingCode,DateTime Date,string Number,int? Id=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "OnlinePayment_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PaymentType", PaymentType);
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Family", Family);
                cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("WhyDescription", WhyDescription);
                cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                cmd.Parameters.AddWithValue("Date", Date);
                cmd.Parameters.AddWithValue("Number", Number);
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



        public static DataRow Update(int Id, Int16 PayStatus, string Description, string TrackingBank = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "OnlinePayment_UpdateStatuse";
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



        public static DataTable SelectAll(int? Start, int? End, Int16? PayStatus, string Name, string StartDate, string EndDate, string TrackingCode)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "OnlinePayment_List";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("End", End);
                 cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                 cmd.Parameters.AddWithValue("Name", Name);
                 cmd.Parameters.AddWithValue("StartDate", StartDate);
                 cmd.Parameters.AddWithValue("EndDate", EndDate);

                 cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
  
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }




         public static DataTable SelectRow(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "OnlinePayment_SelectRow";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }


         public static DataTable SelectRowUpdate(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "OnlinePayment_Update";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

         public static int GetCount(Int16? PayStatus, string Name, string StartDate, string EndDate, string TrackingCode)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "OnlinePayment_Count";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                 cmd.Parameters.AddWithValue("Name", Name);
                 cmd.Parameters.AddWithValue("StartDate", StartDate);
                 cmd.Parameters.AddWithValue("EndDate", EndDate);
                 cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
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

         public static string SumPrice(Int16? PayStatus, string Name, string StartDate, string EndDate, string TrackingCode)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "OnlinePayment_SumPrice";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                 cmd.Parameters.AddWithValue("Name", Name);
                 cmd.Parameters.AddWithValue("StartDate", StartDate);
                 cmd.Parameters.AddWithValue("EndDate", EndDate);
                 cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                 #endregion
                 DataTable DtData = Function.ExecuteSP(cmd);
                 if (DtData != null)
                 {
                     if (DtData.Rows.Count > 0)
                         return DtData.Rows[0]["SumPrice"].ToString();
                     else
                         return "0";
                 }
                 else
                     return "0";
             }
         }
        
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "OnlinePayment_Delete";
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
}