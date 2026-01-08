using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
     [Serializable]
    public class Chair
    {
        private static object updateStatusLock = new object();
        public int? ChairID { get; set; }
        public int? ChairHallID { get; set; }
        public string Radif { get; set; }
        public string ChairInRadif { get; set; }
        public bool NoExist { get; set; }
        public int? Col { get; set; }
        public string Price { get; set; }
        public string ClassName { get; set; }
        public string ChairTypeName { get; set; }
        public int? Discount { get; set; }
        public string BlockNameChair { get; set; }






        public static DataTable SelectRow(int ChairHallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Chair_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ChairHallID", ChairHallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet GetListChairAndChariHall(int BlockId, int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                //cmd.CommandText = "Concert.GetListChairAndChairHall";
                cmd.CommandText = "Concert.Block_GetChairWithChairType2";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataSet GeClientListChairAndChariHall(int BlockId, int EventDayId,string NationCode = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                //cmd.CommandText = "Concert.GetListChairAndChairHall";
                cmd.CommandText = "Concert.Block_GetChairClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("NationCode", NationCode);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetChairListForBlockWithOutEvent(int BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetChair";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataSet GeClientListChairAndChariHallAdmin(int BlockId, int EventDayId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                //cmd.CommandText = "Concert.GetListChairAndChairHall";
                cmd.CommandText = "Concert.Block_GetChairAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("UserId", UserId);

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }




        public static DataTable SelectRowWithBlock(int BlockId, bool NoExist, int? EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Chair_SelectRowWithBlockId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("WithNoExist", NoExist);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int BlockId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Chair_DeleteRowWithBlockId";
                #region Command Parameters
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
        public static int GetCountCols(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Chair_SelectMaxChairInRadif";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["CountCols"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
    }
}