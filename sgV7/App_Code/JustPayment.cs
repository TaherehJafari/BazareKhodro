using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
public class JustPayment
{
         private static object updateStatusLock = new object();
         public static DataRow InsertRow(string name,string lastName,string nationalcode,double? price,int? bankId , params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.JustPayment_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Name",name);
                    cmd.Parameters.AddWithValue("LastName", lastName);
                    cmd.Parameters.AddWithValue("Nationalcode", nationalcode);
                    cmd.Parameters.AddWithValue("Price", price);
                    cmd.Parameters.AddWithValue("BankId", bankId);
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
                 cmd.CommandText = "Shop.JustPayment_UpdateStatuse";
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

}
}