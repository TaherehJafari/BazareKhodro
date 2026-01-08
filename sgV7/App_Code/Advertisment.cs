using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Advertisment
/// </summary>
namespace Portal
{
    public class Advertisment
    {
        private static object updateStatusLock = new object();
        public static bool VisitSpecialAdv(int UserId, int AdvId, params object[] Parameters) 
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[adv].[SP_MaxSpecialAdvVisit_Check]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("AdvId", AdvId);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToBoolean(DtData.Rows[0]["Valid"]);
                    else
                        return false;
                }
                else
                    return false;
            }            
        }
        public static bool Refresh(int AdvId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Adv].[Advertise_Refresh]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", AdvId);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToBoolean(DtData.Rows[0]["Valid"]);
                    else
                        return false;
                }
                else
                    return false;
            }            
        }
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Adv.Advertise_Count";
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
        public static DataTable SelectAll(int? UserId, int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Adv.Advertise_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable AdvertiseReport(int CategoryId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[adv].[Advertise_Report]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable Extended(int AdvId, int ATypeId, int TimeSpanId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Adv.Advertise_Extended";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", AdvId);
                cmd.Parameters.AddWithValue("ATypeId", ATypeId);
                cmd.Parameters.AddWithValue("TimeSpanId", TimeSpanId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow UpdateVisit(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Adv].[Advertise_UpdateVisit]";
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
        public static DataRow UpdateCategory(int Id, int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Adv.Advertise_CategoryUpdate";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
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
                cmd.CommandText = "Adv.Advertise_Delete";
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
        public static DataRow InsertRow(string Title, bool PriceType, string Description, int CategoryId, int ATypeId, int ProvinceId, int TimeSpanId,
                string FielsValues, string advImage, string Mobile, Boolean Urgent, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "Adv.Advertise_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("PriceType", PriceType);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ATypeId", ATypeId);
                cmd.Parameters.AddWithValue("ProvinceId", ProvinceId);
                cmd.Parameters.AddWithValue("TimeSpanId", TimeSpanId);
                cmd.Parameters.AddWithValue("FielsValues", FielsValues);
                cmd.Parameters.AddWithValue("advImage", advImage);
                cmd.Parameters.AddWithValue("Urgent", Urgent);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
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
        public static DataTable SelectListSortType(int? UserID, int? CategoryId, int From, Int16? SortType, Int16 Sort, Boolean Urgent, Boolean HasImage,
            string SearchProperty, int? Count, int? End = 24, string Param = null, int? RelatedAdvId = null, params object[] Parameters)//مقدار 24 برای پیش فرض صفحه لیست محصولات
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Adv.Advertise_ListSortCategory";

                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("From", From);
                cmd.Parameters.AddWithValue("SortType", SortType);
                cmd.Parameters.AddWithValue("Sort", Sort);
                cmd.Parameters.AddWithValue("Urgent", Urgent);
                cmd.Parameters.AddWithValue("HasImage", HasImage);
                cmd.Parameters.AddWithValue("SearchProperty", SearchProperty);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("Param", Param);
                cmd.Parameters.AddWithValue("UserID", UserID);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetUserAdvRecentVisit(int? UserID, int? End = 10, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[adv].[GetUserAdvRecentVisit]";

                #region Command Parameters
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("UserID", UserID);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow UpdateStatus(int Id, Boolean Checked, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Adv].[Advertise_UpdateStatus]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Checked", Checked);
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
        public static int GetSortTypeCount(int? CategoryId, Int16 SortType, string SearchProperty, int? Count, int? UserID, Boolean Urgent, Boolean HasImage, 
            int? ProvinceId, int? CityId, int? RegionId, string strTagTitle)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[adv].[Advertise_CountSortCategory]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("SortType", SortType);
                cmd.Parameters.AddWithValue("SearchProperty", SearchProperty);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("UserID", UserID);
                cmd.Parameters.AddWithValue("Urgent", Urgent);
                cmd.Parameters.AddWithValue("HasImage", HasImage);
                cmd.Parameters.AddWithValue("ProvinceId", ProvinceId);
                cmd.Parameters.AddWithValue("CityId", CityId);
                cmd.Parameters.AddWithValue("RegionId", RegionId);
                cmd.Parameters.AddWithValue("TagTitle", strTagTitle);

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
    }
}