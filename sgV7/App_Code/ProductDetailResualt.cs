using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class ProductDetailResult
    {
         private static object updateStatusLock = new object();




public static DataRow Save(string Data,int ProductId,Boolean Edit)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", Data);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("Edit", Edit);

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