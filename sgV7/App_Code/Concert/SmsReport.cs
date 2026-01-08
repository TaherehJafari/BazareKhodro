using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SmsReport
/// </summary>
 namespace Portal
{
     public class SmsReport
     {
         private static object updateStatusLock = new object();
         public static DataRow InsertRow(string Keyword, int EventId, int? EventDayId, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Concert.SmsReport_Save";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Keyword", Keyword);
                 cmd.Parameters.AddWithValue("EventId", EventId);
                 cmd.Parameters.AddWithValue("EventDayId", EventDayId);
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

         public static int GetCount(params object[] Parameters)
         {
             int count = 0;
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Concert.SmsReport_SelectAll_Count";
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

         public static string GetSmsMessage(string Keyword,string Mobile)
         {
             string smsMessage ="";
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Concert.SmsReport_GetInfoWithKeyword";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Keyword", Keyword);
                 cmd.Parameters.AddWithValue("Mobile", Mobile);
               
                 DataTable DtData = Function.ExecuteSP(cmd);
                 #endregion

                 if (DtData != null)
                 {
                     if (DtData.Rows.Count > 0)
                         return smsMessage = DtData.Rows[0]["smsMessage"].ToString();
                     else
                         return "";
                 }
                 else return "";
             }
         }

         public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Concert.SmsReport_SelectAll";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("End", End);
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
                 cmd.CommandText = "Concert.SmsReport_Delete";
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