using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Send
    {
         private static object updateStatusLock = new object();


         public static DataRow InsertUser(string Data,int SendId,short? Type)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "SendUser_Save";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Data", Data);
                 cmd.Parameters.AddWithValue("SendId", SendId);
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





         public static DataTable SelectUserSend(int SendId, short Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SendUser_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("SendId", SendId);
                cmd.Parameters.AddWithValue("Type", Type);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Send_List";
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
                cmd.CommandText = "Send_Count";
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
                cmd.CommandText = "Send_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectTable(int @TypeModdule, int? Count)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Send_ListTable";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TypeModdule", TypeModdule);
                cmd.Parameters.AddWithValue("Count", Count);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow UpdateStatues(string Data)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SendUser_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", Data);
               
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


        public static DataRow InsertRow(string Title, string Description, bool AllUser, bool IsEmail, string SettingsPostId, DateTime CreatDate, int CreatBy, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Send_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Title",Title);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("AllUser",AllUser);
					cmd.Parameters.AddWithValue("IsEmail",IsEmail);
                    cmd.Parameters.AddWithValue("SettingsPostId", SettingsPostId);

					cmd.Parameters.AddWithValue("CreatDate",CreatDate);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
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
                cmd.CommandText = "Send_Delete";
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