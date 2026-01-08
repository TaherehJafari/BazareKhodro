using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CampaignIP
/// </summary>
public class CampaignIP
{
    public static object updateStatusLock = new object();
    public CampaignIP()
    {
    }
    public static DataRow InsertRow(string IP, string CampaignId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "CampaignIPs_Insert";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CampaignID", CampaignId);
            cmd.Parameters.AddWithValue("IP", IP);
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