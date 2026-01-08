using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Comment
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Comment_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClient(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Comments_List_Client";
                #region Command Parameters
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
                cmd.CommandText = "Comment_Count";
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
                cmd.CommandText = "Comment_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        //,bool IsPrivate
        public static DataRow InsertRow(string Text, int? TableId, int? Type, int? UserId,int? AdminId, int? ParentId,string Name,string Email, bool IsShow,bool IsPrivate=false,  params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Comment_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Text", Text);
                cmd.Parameters.AddWithValue("TableId", TableId);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("UserId", UserId==0?null:UserId);
                cmd.Parameters.AddWithValue("AdminId", AdminId==0?null:AdminId);
                cmd.Parameters.AddWithValue("ParentId", ParentId==0?null:ParentId);
                cmd.Parameters.AddWithValue("IsShow", IsShow);
                cmd.Parameters.AddWithValue("Name",Name);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("IsPrivate", IsPrivate);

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
        //public static DataRow InsertRow(string Description, int? NewsId, string Email, string Name, bool IsShow, params object[] Parameters)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Comment_Save";
        //        #region Command Parameters
        //        // cmd.Parameters.AddWithValue("Title", Title);
        //        cmd.Parameters.AddWithValue("Description", Description);
        //        cmd.Parameters.AddWithValue("NewsId", NewsId);
        //        cmd.Parameters.AddWithValue("Email", Email);
        //        cmd.Parameters.AddWithValue("Name", Name);
        //        cmd.Parameters.AddWithValue("IsShow", IsShow);
        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        #endregion
        //        DataTable DtData = Function.ExecuteSP(cmd);

        //        if (DtData != null)
        //        {
        //            if (DtData.Rows.Count > 0)
        //                return DtData.Rows[0];
        //            else
        //                return null;
        //        }
        //        else return null;
        //    }
        //}
        public static DataRow EditShow(String Data)
 {
     lock (updateStatusLock)
     {
         SqlCommand cmd = new SqlCommand();
         cmd.CommandText = "Comment_UpdateShow";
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



public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Comment_Delete";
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