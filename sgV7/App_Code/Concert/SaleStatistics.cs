using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


namespace Portal
{
    public class SaleStatistics
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(int EventDayBlockId, int ChairTypeId,int CountAll, int CountSellUser, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SaleStatistics_save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayBlockId", EventDayBlockId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("CountAll", CountAll);
                cmd.Parameters.AddWithValue("CountSellUser", CountSellUser);
              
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
        public static DataRow InsertOperationRow(int EventDayId, int BlockId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SaleStatistic_op_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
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
                cmd.CommandText = "Concert.SaleStatistics_Delete";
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