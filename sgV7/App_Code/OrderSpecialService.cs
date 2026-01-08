using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class OrderSpecialService
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderSpecialServices_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

         public static DataTable SelectAllSpecial(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.SpecialService_SelectList";
                #region Command Parameters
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
                 cmd.CommandText = "Shop.OrderSpecialServices_Count";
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

         public static DataRow DeleteRow(int Id, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderDimension_Delete";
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

         public static DataTable SelectRow(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderSpecialServices_SelectRow";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

         public static DataRow InsertRow(int cartId, string ServiceId, double Price, int Time, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderSpecialService_Save";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("CartId", cartId);
                 cmd.Parameters.AddWithValue("ServiceId", ServiceId);
                 cmd.Parameters.AddWithValue("Price", Price);
                 cmd.Parameters.AddWithValue("DateDelivery", Time);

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