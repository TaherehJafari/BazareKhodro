using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Setting
    {
         private static object updateStatusLock = new object();
        
        public static DataTable SelectRow(int? IdPublic, string MasterName, string Keyword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Setting_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdPublic", IdPublic);
                cmd.Parameters.AddWithValue("Master", MasterName);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectBoxSetting(string ThemeName, int BoxPosition)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSettingCss_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ThemeName", ThemeName);
                cmd.Parameters.AddWithValue("BoxPosition", BoxPosition);
   

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



    }
}