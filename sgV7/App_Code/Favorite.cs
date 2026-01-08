using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Favorite
/// </summary>
namespace Portal 
{
    public class Favorite
    {

        private static object updateStatusLock = new object();
        public static bool AddFavorite(int TypeTable, int TableId,int UserId)
        {
            bool Favorite = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Favorite_Insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TableId", TableId);
                cmd.Parameters.AddWithValue("TypeTable", TypeTable);
                cmd.Parameters.AddWithValue("UserId", UserId);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Favorite = Convert.ToBoolean(DtData.Rows[0]["Favorite"]);
                    else
                        return false;
                }
                else return false;
            }
        }
        public static bool CheckFavorite(int TypeTable, int TableId, int UserId)
        {
            bool Favorite = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Favorite_CheckExist";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TableId", TableId);
                cmd.Parameters.AddWithValue("TypeTable", TypeTable);
                cmd.Parameters.AddWithValue("UserId", UserId);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Favorite = Convert.ToBoolean(DtData.Rows[0]["Favorite"]);
                    else
                        return false;
                }
                else return false;
            }
        }
        public static DataTable SelectAll(int? Start, int? End,int UserId,int? Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Favorite_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Type", Type);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Favorite_Count";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
        public static DataRow DeleteRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Favorite_Delete";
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