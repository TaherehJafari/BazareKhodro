using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class BuyAccessForSeller
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(int? EventId,int? HallId, int UserId,bool Type, int BuyAccessType) //type =0 for Event and Type=1 for Hall
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BuyAccessForSeller_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("BuyAccessType", BuyAccessType);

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
        public static DataTable SelectAll(int userId,int? HallId=null,bool Type=false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BuyAccessForSeller_select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", userId);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAll(int userId,int? EventId,int? HallId  )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BuyAccessForSeller_selectByEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", userId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow DeleteRow(int UserId,int? HallId=null, bool Type=false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BuyAccessForSeller_Delete";
                #region Command Parameters
                 cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("Type", Type);
                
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