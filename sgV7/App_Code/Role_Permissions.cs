using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Role_Permissions
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(int RoleId,int PermissionId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Role_Permission_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RoleId", RoleId);
                cmd.Parameters.AddWithValue("PermissoinId", PermissionId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetButtonPgaeId(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Page_button_Check";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Id"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
        public static DataRow DeleteRow(int RoleId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Role_Permission_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RoleId", RoleId);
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
        public static DataRow InsertRow(int RoleId, int Page_ButtonId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Role_Permission_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@RoleId", RoleId);
                cmd.Parameters.AddWithValue("@Page_Button_Id", Page_ButtonId);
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
        public static DataTable CheckPermission(int RoleId, int PageButtonId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Page_button_CheckPermission";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PageButtonId", PageButtonId);
                cmd.Parameters.AddWithValue("RoleId", RoleId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}