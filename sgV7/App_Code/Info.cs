using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Info
    {
         private static object updateStatusLock = new object();
		

        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_List";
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
                cmd.CommandText = "Info_Count";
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


        public static DataTable SelectRow(int Id, bool? Show = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PublicId", Id);
                cmd.Parameters.AddWithValue("IsShow", Show);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetMessage(string username,int publicId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_GetMessage";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", username);
                cmd.Parameters.AddWithValue("PublicId", publicId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectRowClient(int Id, bool? AllInfo = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_SelectRowClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PublicId", Id);
                cmd.Parameters.AddWithValue("AllInfo", AllInfo);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectByfield(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_SelectByfield";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_Delete";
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

        

        public static DataRow InsertRow(int? PublicId, string Descroption, bool IsShow, string Title, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Info_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("PublicId",PublicId);
					cmd.Parameters.AddWithValue("Descroption",Descroption);
					cmd.Parameters.AddWithValue("IsShow",IsShow);
                    cmd.Parameters.AddWithValue("Title", Title);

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