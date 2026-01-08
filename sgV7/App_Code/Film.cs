using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Film
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable CheckPassword(int Id, string Password)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_CheckPassword";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Password", Password);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllClient( int? Top, int? Start, string Param = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_ListClient";
                #region Command Parameters

                cmd.Parameters.AddWithValue("Top", Top);
                cmd.Parameters.AddWithValue("Start", Start);



                cmd.Parameters.AddWithValue("Param", Param);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetParent(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_ParentList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_Count";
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
                cmd.CommandText = "Film_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataRow InsertRow(string ValueType, string Title, string Image, string Description, string Keyword, int CreatBy, DateTime CreatDate, Int16 Type, string Summery, bool ActiveLike, bool ActiveShowWebsite, string MetaDescription, Int16 Comment,bool AutoStartPlay, bool AutoReplay,bool ShowVideoTag, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Film_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ValueType", ValueType);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("Summery", Summery);
                cmd.Parameters.AddWithValue("ActiveLike", ActiveLike);
                cmd.Parameters.AddWithValue("ActiveShowWebsite", ActiveShowWebsite);
                cmd.Parameters.AddWithValue("MetaDescription", MetaDescription);
                cmd.Parameters.AddWithValue("Comment", Comment);
                cmd.Parameters.AddWithValue("AutoStartPlay", AutoStartPlay);
                cmd.Parameters.AddWithValue("AutoReplay", AutoReplay);
                cmd.Parameters.AddWithValue("UseVideoTag", ShowVideoTag);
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
                cmd.CommandText = "Film_Delete";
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