using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class EventGeneralCategory
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(string title,int? eventcatId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventGeneralCategory_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", title);
                cmd.Parameters.AddWithValue("Id", eventcatId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
      

    }
}