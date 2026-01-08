using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Pages
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(object Id, object pId, object positionId, int UserId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Pages_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@ParentId", Id);
                cmd.Parameters.AddWithValue("@PageId", pId);
                cmd.Parameters.AddWithValue("@PositionId", positionId);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRowlevel()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Pages_SelectRowParent";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectEnableStatus(int PageId, int ButtonId,bool type ) // type 0 for page and 1 for button
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "GetEnbaleStatusForPageOrButton";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@PageId", PageId);
                cmd.Parameters.AddWithValue("@ButtonId", ButtonId);
                cmd.Parameters.AddWithValue("@Type", type);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


    }
}