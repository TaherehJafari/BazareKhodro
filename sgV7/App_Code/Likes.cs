using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Likes
/// </summary>
namespace Portal
{
    public class Likes
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(int TableId,int Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Link_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("TableId", TableId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static bool CheckExistIp(string Ip,int Type,int TableId)
        {
            bool ExistIp = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Likes_CheckExistIp";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Ip", Ip);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("TableId", TableId);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return ExistIp = Convert.ToBoolean(DtData.Rows[0]["ExistIp"]);
                    else
                        return false;
                }
                else return false;
            }
        }

       
     public static DataRow UpdateLikeStatus(int TableId,int Type,Int16 likeType)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.LikeDetal_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TableId", TableId);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("typLink", likeType);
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

        public static DataSet Insert(int TableId, int Type, string Ip,Int16 TypeLike)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Like_Insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TableId", TableId);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("Ip", Ip);
                cmd.Parameters.AddWithValue("TypeLike", TypeLike);
                #endregion
                DataSet DtData = Function.ExecuteSPSet(cmd);
                return DtData;
                //if (DtData != null)
                //{
                //    if (DtData.Rows.Count > 0)
                //        return DtData.Rows[0];
                //    else
                //        return null;
                //}
                //else return null;
            }

        }

    }
}