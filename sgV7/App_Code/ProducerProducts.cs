using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProducerProducts
/// </summary>
namespace Portal
{
    public class ProducerProducts
    {
        private static object updateStatusLock = new object();
        public ProducerProducts()
        {
        }

        public static DataRow SaveProducerProduct(bool OrderIsActive, int CategoryId, long Price, int? ProductCount, string DetailResualt, int ProductId, int UserId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProducerProduct_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("ProductCount", ProductCount);
                cmd.Parameters.AddWithValue("DetailResualt", DetailResualt);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("OrderIsActive", OrderIsActive);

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

        public static DataRow SellTotalCount(int UserId, DateTime? StartOfMonth)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[SP_Producer_SellTotalCount]";
                #region Command Parameters

                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("StartOfMonth", StartOfMonth);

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

        public static DataRow SelectRow(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.ProducerProducts_Select";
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
    }
}