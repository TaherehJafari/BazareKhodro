using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class SettingsPost
    {
         private static object updateStatusLock = new object();
	




		public static DataTable SelectRow(Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SettingsPost_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataRow InsertRow( string UserName, string Password, string Adress, string Number, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SettingsPost_Save";
                #region Command Parameters
           
					cmd.Parameters.AddWithValue("UserName",UserName);
					cmd.Parameters.AddWithValue("Password",Password);
                    cmd.Parameters.AddWithValue("Adress", Adress);
					cmd.Parameters.AddWithValue("Number",Number);
                    cmd.Parameters.AddWithValue("Type", Type);

		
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
}