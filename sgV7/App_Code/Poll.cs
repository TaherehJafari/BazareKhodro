using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Poll
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllClient(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_Count";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
               DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }


		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


 public static DataRow InsertRow(string Name,string Picture,int CreatBy,bool Active, DateTime CreatDate, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Name",Name);
					cmd.Parameters.AddWithValue("Picture",Picture);
                    cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                    cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                    cmd.Parameters.AddWithValue("Active", Active);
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

public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Poll_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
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
}