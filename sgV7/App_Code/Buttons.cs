using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Buttons
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(int Id,object btnId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Buttons_Permission_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@PageId", Id);
                cmd.Parameters.AddWithValue("@ButtonId", btnId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRowAll()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Buttons_SelectRow";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    
    }
}