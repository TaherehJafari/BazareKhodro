using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class PublicTable
    {
        private static object updateStatusLock = new object();

        public static DataTable SelectTickList()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Public_TickList";
                #region Command Parameters

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        //    public static DataTable SelectRow(int Id)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "public_SelectPrice";
        //        #region Command Parameters
        //       // cmd.Parameters.AddWithValue("Id", Id);


        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}

    }
}