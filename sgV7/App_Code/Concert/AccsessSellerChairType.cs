using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class AccsessSellerChairType
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int UserId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SellerAccessSelect";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(int? eId, int? edId, int? bId,int? HallId, int? ChairTypeId,int? HallSportId,int? HallSansId, int Discount,int? Count,int UserId,bool AllowBuyBeforeStarting=false,Int16 UsedFor=0, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.SellerAccessSave";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", eId);
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("BlockId", bId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("HallSportInfoId", HallSportId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("discount", Discount);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("AllowBuyBeforeStarting", AllowBuyBeforeStarting);
                cmd.Parameters.AddWithValue("UsedFor", UsedFor);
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


        public static DataRow DeleteRow(int Id,int? EventId,int? HallId=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SellerAccessDelete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", Id);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);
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
        public static DataRow CheckForAccess(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.AccsessSellerChairType_Check";
                #region Command Parameters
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

    }
}