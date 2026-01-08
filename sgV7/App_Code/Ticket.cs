using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Ticket
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(int? SenderUserId, int? ResiverUserId, int ParentId, string name, string subject, int? TitleId, int PriorityId,
            string content, DateTime date, int status, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("SenderUserId", SenderUserId);
                cmd.Parameters.AddWithValue("ResiveUserId", ResiverUserId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("Subject", subject);
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("TitleId", TitleId);
                cmd.Parameters.AddWithValue("PriorityId", PriorityId);
                cmd.Parameters.AddWithValue("content", content);
                cmd.Parameters.AddWithValue("CreatDate", date);
                cmd.Parameters.AddWithValue("Status", status);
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
        public static DataTable UserPayList(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UserPayList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int UserPayListCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UserPayListCount";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion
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

        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GenerateRandomId(int Id, int BankId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_GenerateRandomId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("BankId", BankId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllDetail(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_ListDetail";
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
                cmd.CommandText = "Ticket_Count";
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
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_Delete";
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
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow UpdateStatus(int Id, int status, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UpdateStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("status", status);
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
        public static DataRow UpdateVisit(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UpdateVisit";
                cmd.Parameters.AddWithValue("Id", Id);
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

        public static DataRow UpdateSection(int Id, int? TitleId, string KeyWord)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UpdateSection";
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("TitleId", TitleId);
                cmd.Parameters.AddWithValue("KeyWord", KeyWord);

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
        public static DataTable SelectParentChild(int Id, int? UserId, bool? IsPrivate, bool? IsShow, bool? IsFrequently, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_SelectParentChild";

                #region Command Parameters

                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("userId", UserId);
                cmd.Parameters.AddWithValue("IsShow", IsShow);
                cmd.Parameters.AddWithValue("IsPrivate", IsPrivate);
                cmd.Parameters.AddWithValue("IsFrequently", IsFrequently);
                Function.SetCommandParameters(ref cmd, Parameters);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable Listparent(string TrackingCod, int? section, short SortType, short SortBy, int? start, int? end, bool? IsFrequently, string Description = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_Listparent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TrackingCod", TrackingCod);
                cmd.Parameters.AddWithValue("section", section);
                cmd.Parameters.AddWithValue("SortType", SortType);
                cmd.Parameters.AddWithValue("SortBy", SortBy);
                cmd.Parameters.AddWithValue("start", start);
                cmd.Parameters.AddWithValue("end", end);
                cmd.Parameters.AddWithValue("IsFrequently", IsFrequently);
                cmd.Parameters.AddWithValue("Description", Description);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable ListparentInfo(string TrackingCod, int? section, int? start, int? end, bool? IsFrequently, string Description = null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_ListparentInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TrackingCod", TrackingCod);
                cmd.Parameters.AddWithValue("section", section);
                cmd.Parameters.AddWithValue("start", start);
                cmd.Parameters.AddWithValue("end", end);
                cmd.Parameters.AddWithValue("IsFrequently", IsFrequently);
                cmd.Parameters.AddWithValue("Description", Description);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow Update(int Id, bool? status, int type, bool SetVisitByAdmin, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("status", status);
                cmd.Parameters.AddWithValue("Type", type);
                cmd.Parameters.AddWithValue("SetVisitByAdmin", SetVisitByAdmin);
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

        public static DataRow UpdatePayment(Int64 RandId, bool IsPayed, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Ticket_UpdatePayment";
                #region Command Parameters
                cmd.Parameters.AddWithValue("RandId", RandId);
                cmd.Parameters.AddWithValue("IsPayed", IsPayed);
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