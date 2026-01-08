using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{

     [Serializable]
    public class ChairHall
    {
        private static object updateStatusLock = new object();
        public int ChairHallID { get; set; }
        public int RowNumber { get; set; }
        public int ChairCountInRow { get; set; }
        public int BlockId { get; set; }
        public string RowCaption { get; set; }    
        public string FirstChairNumber { get; set; }

        public static int GetChairHallId(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairHall_GetChairHallId";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["ChairHallId"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
        public static DataTable SelectRow(int BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairHall_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", BlockId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairHall_GetChairHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static void updateRowCaption(int ChairHallID, string RowCaption)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairHall_UpdateRowCaption";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ChairHallID", ChairHallID);
                cmd.Parameters.AddWithValue("RowCaption", RowCaption);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static int GetMaxChairInRow(int BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairHall_GetMaxChairInRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["MaxChairCountInRow"]);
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
                cmd.CommandText = "Concert.ChairHall_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", Id);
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