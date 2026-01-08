using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class BlogPostCategory
    {
         private static object updateStatusLock = new object();
         public static DataTable SelectAll(string Title, int CreateBy)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BlogPostCategory_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CreateBy", CreateBy);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

         public static DataTable GetParent(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "BlogPostCategory_ParentList";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
       public static DataTable SelectAllClient(int? Id=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BlogPostCategory_ListCleint";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

         public static DataTable SelectAll()
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "BlogPostCategory_ListDrop";
                 #region Command Parameters

                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BlogPostCategory_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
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

		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BlogPostCategory_Count";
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
                cmd.CommandText = "BlogPostCategory_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


 public static DataRow InsertRow(string Title,int ParentId,DateTime CreateDate,int CreateBy,string Description,string Image, params object[] Parameters)
         {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BlogPostCategory_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Title",Title);
					cmd.Parameters.AddWithValue("ParentId",ParentId);
					cmd.Parameters.AddWithValue("CreateDate",CreateDate);
					cmd.Parameters.AddWithValue("CreateBy",CreateBy);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("Image",Image);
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
                cmd.CommandText = "BlogPostCategory_Delete";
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