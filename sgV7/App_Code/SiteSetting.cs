using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SiteSetting
/// </summary>
namespace Portal
{
    public class SiteSetting
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(string siteName, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SiteSetting_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("siteName", siteName);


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
        public static DataTable SelectRow()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SiteSetting_List";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}