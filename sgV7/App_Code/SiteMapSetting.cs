using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SiteMapSetting
/// </summary>
public class SiteMapSetting
{
    private static object updateStatusLock = new object();
    public static DataTable GetSiteMapSettingList(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SiteMapSetting_List";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
            return Function.ExecuteSP(cmd);
        }
    }
    public static DataTable SiteMapSettingSave(DataTable dtSetting ,params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SiteMapSetting_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("tblSiteMapHelper", dtSetting);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
            return Function.ExecuteSP(cmd);
        }
    }
}