using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ImageSepahan
/// </summary>
/// 
namespace Portal
{
    public class ImageSepahan
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "ImageSepahan_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectListClient(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ImageSepahan_ListClient";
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
                cmd.CommandText = "ImageSepahan_Count";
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
        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "ImageSepahan_UpdateRow";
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

        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "ImageSepahan_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(string Image,string Adress, string Title, int CreatBy, DateTime CreatDate, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "ImageSepahan_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("Adress", Adress);
                cmd.Parameters.AddWithValue("Title", Title);

                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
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
                cmd.CommandText = "ImageSepahan_Delete";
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