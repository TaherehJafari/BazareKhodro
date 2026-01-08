using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class User_Role
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_Role_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}