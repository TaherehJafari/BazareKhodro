using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SugesstedAdv
/// </summary>
public class SugesstedAdv
{
    private static object updateStatusLock = new object();
    public SugesstedAdv()
    {
    }
    public static DataRow UpdateUserAdv(int AdvId, int UserId, Boolean Checked, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SugesstedAdv_UpdateUserAdv]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("AdvId", AdvId);
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("Checked", Checked);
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