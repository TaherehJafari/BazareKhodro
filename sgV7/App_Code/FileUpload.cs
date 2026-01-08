using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class FileUpload
    {
        private static object updateStatusLock = new object();
        public static DataTable FileUploadDetailResultSelectValue(int Id, int? ProductId, int? FileUploadId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "FileUploadDetailResult_SelectValue";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("FileUploadId", FileUploadId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable FileUploadDetailResultSelect(int? ParentId, int? ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "FileUploadDetailResult_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "FileUpload_List";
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
                cmd.CommandText = "FileUpload_Count";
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
                cmd.CommandText = "FileUpload_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectDownload(int OrderId, int UserCode)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.FileUpload_SelectDownload";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OrderId", OrderId);
                cmd.Parameters.AddWithValue("UserCode", UserCode);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable ProductSelectRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.FileUploadProduct_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(string FileName, string Title, string DetailResult, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "FileUpload_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FileName", FileName);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("DetailResult", DetailResult);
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
                cmd.CommandText = "FileUpload_Delete";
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