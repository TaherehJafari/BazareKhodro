using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class ProductOrder
    {

         private static object updateStatusLock = new object();
         public static DataTable SelectAllClient(int? Start, int? Count, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.ProductOrder_ListClient";
                 #region Command Parameters

                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("Count", Count);
                 Function.SetCommandParameters(ref cmd, Parameters);
                 #endregion
                 return Function.ExecuteSP(cmd);               
             }
         }
         public static DataTable FileList(int? Start, int? Count, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "[Shop].[ProductOrder_FileList]";
                 #region Command Parameters

                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("Count", Count);
                 Function.SetCommandParameters(ref cmd, Parameters);
                 #endregion
                 return Function.ExecuteSP(cmd);               
             }
         }
         public static DataTable ProductOrderByDetail(int? ProductId, int? UserId, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "[shop].[ProductOrderByDetail]";
                 #region Command Parameters

                 cmd.Parameters.AddWithValue("ProductId", ProductId);
                 cmd.Parameters.AddWithValue("UserId", UserId);
                 Function.SetCommandParameters(ref cmd, Parameters);
                 #endregion
                 return Function.ExecuteSP(cmd);               
             }
         }

         public static int GetCountClient(params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.ProductOrder_CountClient";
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

         public static DataTable SelectAll(int Start, int Count, DateTime? SendDate, string TrackingCode, string UserName, Int16? PayStatus)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOrder_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("SendDate", SendDate);
                cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                cmd.Parameters.AddWithValue("UserName", UserName);
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

         public static int GetCount(DateTime? SendDate, string TrackingCode, string UserName, Int16? PayStatus)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.ProductOrder_Count";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("SendDate", SendDate);
                 cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                 cmd.Parameters.AddWithValue("UserName", UserName);
                 cmd.Parameters.AddWithValue("PayStatus", PayStatus);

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


         

        public static string SelectTrackCode(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOrder_SelectTrackCode";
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

        public static DataRow InsertRow(int UserId,DateTime SendDate,DateTime CreatDate,double Price,int PaymentId,bool IsRead,short PayStatus, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOrder_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("UserId",UserId);
					cmd.Parameters.AddWithValue("SendDate",SendDate);
					cmd.Parameters.AddWithValue("CreatDate",CreatDate);
					cmd.Parameters.AddWithValue("Price",Price);
					cmd.Parameters.AddWithValue("PaymentId",PaymentId);
					cmd.Parameters.AddWithValue("IsRead",IsRead);
					cmd.Parameters.AddWithValue("PayStatus",PayStatus);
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

       public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOrder_Delete";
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

        public static DataTable GetFollowCode(string TrackCode, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderFollowCode_Select";
                #region Command Parameters
               
                cmd.Parameters.AddWithValue("Trackcode", TrackCode);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        
         public static string SelectOrderType()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.public_SelectOrder";
                #region Command Parameters
               // return Function.ExecuteSP(cmd);
                  DataTable DtData = Function.ExecuteSP(cmd);
                 // if (DtData != null)
                  //{
                     // if (DtData.Rows.Count > 0)
                         
                return DtData.Rows[0]["Value"].ToString();
                  //}
                #endregion
            }
        }
    }
}