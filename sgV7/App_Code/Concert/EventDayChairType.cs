using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    [Serializable]
    public class EventDayChairType
    {
        private static object updateStatusLock = new object();
        public int ChairID { get; set; }
        public int EventDayId { get; set; }
        public int ChairTypeId { get; set; }
        public string ColorNumber { get; set; }
        public string Radif { get; set; }
        public string ChairInRadif { get; set; }
        public int Col { get; set; }
        public bool NotExist { get; set; }
        public bool IsForSell { get; set; }
        public bool IsSelected { get; set; }
        public List<string> NationCode { get; set; }
        public List<string> UserInGroup { get; set; }

        public static DataRow InsertRow(int EventDayId, int ChairId, int ChairTypeId,int BlockId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("ChairId", ChairId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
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

        public static DataRow Update(int BlockId, string ChairId, int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("ChairId", ChairId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
  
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

        public static string GetChairType(params object[] Parameters)
        {
            string ChairType = "0";
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_CheckChairType";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return ChairType = DtData.Rows[0]["ColorNumber"].ToString();
                    else
                        return "0";
                }
                else return "0";
            }
        }
        public static DataRow DeleteRow(int EventDayId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_Delete";
                #region Command Parameters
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
         public static DataRow DeleteRowWithEventDayAndBlock(int EventDayId,int BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_DeleteWithEventDayIdBlockId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
               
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
        
        public static DataTable GetChairType(int edId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayChairType_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}