using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class ChairType
    {
        private static object updateStatusLock = new object();
        public static DataSet SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairType_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(string ChairTypeName, int ChairTypePrice, string ColorNumber, string Caption, int? EventId,int? HallId, bool IsForSell, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairType_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ChairTypeName", ChairTypeName);
                cmd.Parameters.AddWithValue("ChairTypePrice", ChairTypePrice);
                cmd.Parameters.AddWithValue("ColorNumber", ColorNumber);
                cmd.Parameters.AddWithValue("Caption", Caption);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("IsForSell", IsForSell);
                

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
                cmd.CommandText = "Concert.ChairType_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectChairTypeForDiscount(int EventId,int? EventDayId=null ,int? BlockId=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairType_ListForDiscount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectChairTypeWithEventDay(int edId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairType_GetChairTypeForEventDay";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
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
                cmd.CommandText = "Concert.ChairType_Count";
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
                cmd.CommandText = "Concert.ChairType_Delete";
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
        public static int CheckForEditOrDel(params object[] Parameters)
        {
            int Allow = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ChairType_CheckForAllowEditOrDel";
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
    }
}