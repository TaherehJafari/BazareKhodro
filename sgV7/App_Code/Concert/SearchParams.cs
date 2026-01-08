using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SearchParams
/// </summary>

namespace Portal
{
    public class SearchParams
    {
        private static object updateStatusLock = new object();
        public static DataRow SearchParamInsertRow(string Title, int CreatBy,int SeachPanelId,  int? Id,bool UsedFor)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParams_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("IsForEvent", UsedFor);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("SeachPanelId", SeachPanelId);
                cmd.Parameters.AddWithValue("Id", Id);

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
        public static DataTable SelectAll(string Title)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.SearchParam_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow UpdateNumber(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParams_ChangeOrderNumber";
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
                cmd.CommandText = "Concert.SearchParams_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow SearchParamSubGroup_Save(string Title, short Type,int CreateBy ,int ParentId,int? Id, string Image, bool IsShow)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamsSubGroup_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("CreateBy", CreateBy);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("IsShow", IsShow);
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
        public static DataRow SearchParamValue_Save(string Title, int SearchParamId, int? Id,  string Image,  string Link)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamsValue_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("SearchParamId", SearchParamId);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("Link", Link);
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
        public static DataRow DeleteRow(int Id, bool? ForImageDel = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.SearchParams_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ForImageDel", ForImageDel);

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

        public static DataTable SelectAllDetailValues(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamValues_SelectOne";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int SearchParamDetailValue_GetCount(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamDetailValues_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@Id", Id);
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

        public static DataTable SearchParamDetailValues_SelectAll(int? Start, int? End, int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamDetailValues_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectSearchParentResult(bool IsForEvent)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParam_Parent_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IsForEvent", IsForEvent);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectSearchParamValue(int? ParentId,params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamValues_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SearchParamValues_SelectAll(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamValues_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SearchParamValues_SelectAllClient(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamValues_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow SearchParamValueResultInsertRow(int? EventId,int? HallId,string DetailResualt )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SearchParamValueResult_Insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("DetailResualt", DetailResualt);
               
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