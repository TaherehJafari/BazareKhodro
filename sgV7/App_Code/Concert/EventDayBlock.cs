using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class EventDayBlock
    {
        private static object updateStatusLock = new object();
        public int EventDayId { get; set; }
        public int BlockId { get; set; }

        //public static DataRow InsertRow(int EventDayId, int BlockId, int ChairTypeId, bool Enable,bool IsForLessChair ,int? ChairCount=null)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.EventDayBlock_Save";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("EventDayId", EventDayId);
        //        cmd.Parameters.AddWithValue("BlockId", BlockId);
        //        cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
        //        cmd.Parameters.AddWithValue("Enable", Enable);
        //        cmd.Parameters.AddWithValue("IsForLessChair", IsForLessChair);
        //        cmd.Parameters.AddWithValue("ChairCount", ChairCount);
               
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

        public static int CheckForUseEvent(params object[] Parameters)
        {
            int Allow = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_CheckForUseInEvent";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Allow = Convert.ToInt32(DtData.Rows[0]["Allow"]);
                    else
                        return 0;
                }
                else return 0;
            }
        }
        public static DataRow InsertRow(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_Save";
                #region Command Parameters
                //cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                //cmd.Parameters.AddWithValue("BlockId", BlockId);
                //cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                //cmd.Parameters.AddWithValue("Enable", Enable);
                //cmd.Parameters.AddWithValue("IsForLessChair", IsForLessChair);
                //cmd.Parameters.AddWithValue("ChairCount", ChairCount);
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
        public static void updateStatusBlock(int edbId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_UpdateActiveStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("edbId", edbId);
                cmd.Parameters.AddWithValue("Enable", status);
               #endregion
                Function.ExecuteSP(cmd);
                
            }

        }
       

       
        public static DataSet SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable GetListChairType(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_ListChairType";
                #region Command Parameters

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetListBlockForEventDay(int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetBlockListByEventDayID";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRow(int edId,int bId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("BlockId", bId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", Id);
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


        public static int GetEventDayBlockId(int edId,int bId,params object[] Parameters)
        {
            int edbId = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_GetEventDayBlockId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("BlockId", bId);
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return edbId = Convert.ToInt32(DtData.Rows[0]["edbId"]);
                    else
                        return 0;
                }
                else return 0;
            }
        }

        public static DataSet SelectRowBlock(int EventDayId,int? UserId=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SelectBlock";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
    
                cmd.Parameters.AddWithValue("UserId", UserId);
                

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet SelectRowBlockForHallMap(int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SelectBlockForHallMap";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

    }

}