using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
namespace Portal
{
    public class EventDay
    {
        private static object updateStatusLock = new object();
        public static DataSet SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet SelectAllForCopySans(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_ListForCopySans";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllCustom(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CustomList";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetAlarmMessage(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_AlarmMessage";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(int EventId, string EventDayName, DateTime StartEventDayDate, DateTime EndEventDayDate, string EventDayStartTime, string EventDayEndTime, string EventDayDes, bool OneChairRestrictions, bool IsActive, bool IsActiveForAdmin, bool ShowDiscount, int HallId,bool Display ,string ExpireTime = null, bool ReducedAmountWithDiscount = false, params object[] Parameters)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayName", EventDayName);
                cmd.Parameters.AddWithValue("EventDayDate", StartEventDayDate);
                cmd.Parameters.AddWithValue("EventDayStartTime", EventDayStartTime);
                cmd.Parameters.AddWithValue("EndEventDayDate", EndEventDayDate);
                cmd.Parameters.AddWithValue("EventDayEndTime", EventDayEndTime);
                cmd.Parameters.AddWithValue("EventDayDes", EventDayDes);
                cmd.Parameters.AddWithValue("OneChairRestrictions", OneChairRestrictions);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("IsManagmentActive", IsActiveForAdmin);
                cmd.Parameters.AddWithValue("ShowDiscount", ShowDiscount);
                cmd.Parameters.AddWithValue("ReducedAmountWithDiscount", ReducedAmountWithDiscount);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("ExpireTime", ExpireTime);
                cmd.Parameters.AddWithValue("Display", Display);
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
        public static DataRow CopySans(int OldEventDayId,int NewEventDayId)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CopySans";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OldEventDayId", OldEventDayId);
                cmd.Parameters.AddWithValue("NewEventDayId", NewEventDayId);
               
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
        
        public static DataRow CopySansSave(int EventId, string EventDayName, DateTime StartEventDayDate, DateTime EndEventDayDate, string EventDayStartTime, string EventDayEndTime, string EventDayDes, bool OneChairRestrictions, bool IsActive, bool IsActiveForAdmin, bool ShowDiscount, bool ReducedAmountWithDiscount, int OldEventDayId,bool Display ,string ExpireTime=null, int? categoryId=null)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CopySansSave";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayName", EventDayName);
                cmd.Parameters.AddWithValue("StartEventDayDate", StartEventDayDate);
                cmd.Parameters.AddWithValue("EndEventDayDate", EndEventDayDate);
                cmd.Parameters.AddWithValue("EventDayStartTime", EventDayStartTime);
                cmd.Parameters.AddWithValue("EventDayEndTime", EventDayEndTime);
                cmd.Parameters.AddWithValue("EventDayDes", EventDayDes);
                cmd.Parameters.AddWithValue("OneChairRestrictions", OneChairRestrictions);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("IsManagmentActive", IsActiveForAdmin);
                cmd.Parameters.AddWithValue("ShowDiscount", ShowDiscount);
                cmd.Parameters.AddWithValue("ReducedAmountWithDiscount", ReducedAmountWithDiscount);
                cmd.Parameters.AddWithValue("OldEventDayId", OldEventDayId);
                cmd.Parameters.AddWithValue("CategoryId", categoryId);
                cmd.Parameters.AddWithValue("ExpireTime", ExpireTime);
                cmd.Parameters.AddWithValue("Display", Display);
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
       
        public static DataRow CopySanswithChairType(int OldEventDayId, int NewEventDayId)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CopySansChairType";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OldEventDayId", OldEventDayId);
                cmd.Parameters.AddWithValue("NewEventDayId", NewEventDayId);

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
                cmd.CommandText = "Concert.EventDay_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static void updateStatusBlock(int edId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_UpdateActiveStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("edId", edId);
                cmd.Parameters.AddWithValue("IsActive", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        
        public static void updateDiplayStatus(int edId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_UpdateDisplayStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("edId", edId);
                cmd.Parameters.AddWithValue("IsActive", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static int GetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_Count";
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
        public static int GetCountForCopySans(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CountForCopySans";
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
        //public static int CheckTimeForSans(string endtime,string starttime,DateTime date,int hallId,int edid ,params object[] Parameters)
        //{
        //    int count = 0;
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.Eventday_CheckTimeForSans";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("EndTime", endtime);
        //        cmd.Parameters.AddWithValue("StartTime", starttime);
        //        cmd.Parameters.AddWithValue("date", date);
        //        cmd.Parameters.AddWithValue("hId", hallId);
        //        cmd.Parameters.AddWithValue("edId", edid);
        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        DataTable DtData = Function.ExecuteSP(cmd);
        //        return count = Convert.ToInt32(DtData.Rows[0][0]);
        //        #endregion Command Parameters





        //    }
        //}
        public static int CheckForRepateEventDayName(string EventDayName, int eId)
        {
            int ExistName = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_CheckForSansName";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayName", EventDayName);
                cmd.Parameters.AddWithValue("EventId", eId);
                DataTable DtData = Function.ExecuteSP(cmd);
                return ExistName = Convert.ToInt32(DtData.Rows[0][0]);
                #endregion Command Parameters





            }
        }
        
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_Delete";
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
        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_UpdateRow";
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
        public static DataRow CancelTicketNotEnter(int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetTicketNotEnter";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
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