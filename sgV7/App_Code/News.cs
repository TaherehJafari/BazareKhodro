using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class News
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "News_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllClient(bool? IsSpecial, int? Top, int? Start, string Param = null, int? NewsCategoryId=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "News_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IsSpecial", IsSpecial);
                cmd.Parameters.AddWithValue("Top", Top);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("NewsCategoryId", NewsCategoryId);
                cmd.Parameters.AddWithValue("Param", Param);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int? Top)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "News_ListMaster";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Top", Top);
       
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        

		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "News_Count";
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
                cmd.CommandText = "News_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow InsertRow(string Title, string Descriprion, bool IsShow, string Image, string Summary, string KeyWord,string DescriptionMeta, int CreatBy, DateTime CreatDate, Int16 Comment, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "News_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Title",Title);
					cmd.Parameters.AddWithValue("Descriprion",Descriprion);
					cmd.Parameters.AddWithValue("IsShow",IsShow);
					cmd.Parameters.AddWithValue("Image",Image);
					cmd.Parameters.AddWithValue("Summary",Summary);
					cmd.Parameters.AddWithValue("KeyWord",KeyWord);
                    cmd.Parameters.AddWithValue("MetaDescription", DescriptionMeta);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
					cmd.Parameters.AddWithValue("CreatDate",CreatDate);
                    cmd.Parameters.AddWithValue("Comment", Comment);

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
                cmd.CommandText = "News_Delete";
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