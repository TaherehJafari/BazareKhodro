using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Permission
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Permission_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@PermissoinId", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectPermission(int UserId,int pageId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Permission_GetListPermission";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PageId", pageId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectProviderPermission(int UserId,int pageId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Permission_GetListPermissionForProvider";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PageId", pageId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Permisson_Count";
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
        public static int GetPermission(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Permisson_GetPermission";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["PermissionId"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
    }
}