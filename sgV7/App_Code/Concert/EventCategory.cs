using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class EventCategory
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(string title,int? eventcatId,int? ParentId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", title);
                cmd.Parameters.AddWithValue("Id", eventcatId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClient(int ? EventCatId=null,int? HallId=null,String EventName="")
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventCatId", EventCatId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(string title, int parentId, string pic,int ViewMode,  params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", title);
                cmd.Parameters.AddWithValue("ParentId", parentId);
                cmd.Parameters.AddWithValue("Pic", pic);
                cmd.Parameters.AddWithValue("ViewMode", ViewMode);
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
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_Count";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return count = Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else return 0;
            }
        }
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventCategory_Delete";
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
        //public static DataRow DeleteRow(int Id, params object[] Parameters)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Hall_Delete";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Id", Id);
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

    }
}