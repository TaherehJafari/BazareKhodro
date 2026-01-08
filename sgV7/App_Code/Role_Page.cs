using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Role_Page
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(Int64 RoleId, Int64 PageId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Role_Page_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@RoleId", RoleId);
                cmd.Parameters.AddWithValue("@PageId", PageId);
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
        public static bool SelectRow(int UserId,int PageId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Role_Page_Check";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PageId", PageId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToBoolean(DtData.Rows[0][0]);
                    else
                        return false;
                }
                else
                    return false;
            }
            
            
        }
        public static DataTable SelectRowCheck(int RoleId,int pageId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "RolePage_Check";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RoloId", RoleId);
                cmd.Parameters.AddWithValue("PageId", pageId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}