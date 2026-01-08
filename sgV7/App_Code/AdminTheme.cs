using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AdminTheme
/// </summary>
namespace Portal 
{
    public class AdminTheme
    {
        private static object updateStatusLock = new object();

        public static DataTable SelectAll()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "AdminTheme_SelectAll";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}