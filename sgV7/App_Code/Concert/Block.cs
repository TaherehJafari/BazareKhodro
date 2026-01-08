using System;
using System.Data;
using System.Data.SqlClient;

namespace Portal
{
    [Serializable]
    public class Block
    {
        private static object updateStatusLock = new object();
        public string BlockName { get; set; }
        public int BlockId { get; set; }
        public string PositionName { get; set; }
        public string Direction { get; set; }
        public int ChairTypeId { get; set; }
        public string Enable { get; set; }
        public bool IsEnable { get; set; }

        public int? edbId { get; set; }
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllByHallId(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetWithHallId";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(string blockName, string blockImage, int blockOrder, string blockDes, int hallId, int direction, bool isActive, int Position, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockName", blockName);
                cmd.Parameters.AddWithValue("BlockImage", blockImage);
                cmd.Parameters.AddWithValue("BlockOrder", blockOrder);
                cmd.Parameters.AddWithValue("BlockDes", blockDes);
                cmd.Parameters.AddWithValue("HallId", hallId);
                cmd.Parameters.AddWithValue("Direction", direction);
                cmd.Parameters.AddWithValue("IsActive", isActive);
                cmd.Parameters.AddWithValue("Position", Position);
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

        public static DataTable GetQRcode(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetQRCode";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetChairTypeCaption(int BlockId,int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetChairTypeCaption";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static DataTable GetChairListForBlock(int ChairHallId, int BlockId, int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetChairWithChairType";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ChairHallID", ChairHallId);
                cmd.Parameters.AddWithValue("BlockID", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetBlokForEvent(int? EvetntId,int PositionId,int? HallId=null,int? EventDayId=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetListBlock";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EvetntId);
                cmd.Parameters.AddWithValue("Position", PositionId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetBlokForEventDay(int EventDayId,bool IsForLessChair=false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDay_GetListBlock";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("IsForLessChair", IsForLessChair);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetChairForBlock(int BlockId, int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_GetAllChair";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetBlokForExistEventDay(int EventDayId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_GetListBlock";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                Function.SetCommandParameters(ref cmd, Parameters);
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
                cmd.CommandText = "Concert.Block_Count";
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
        public static int CheckForEditOrDel(params object[] Parameters)
        {
            int Allow = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_CheckForAllowEditOrDel";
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
        public static bool checkForExistBlock(params object[] Parameters)
        {

            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_CheckForExist";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    string ssss = DtData.Rows[0]["IsExistBlock"].ToString();
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["IsExistBlock"].ToString() == "1";
                    else
                        return false;
                }
                else return false;
            }
        }

        public static DataTable GetChairTypeOfBlock(int BlockId,int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetChairContByChairTypeId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_Delete";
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
        public static DataRow DeleteImage(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BlockImage_Delete";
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
        public static DataRow CheckForDeleteRow(int Id,int? edId,int? edbId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Block_CheckForDelete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("edId", edId);
                cmd.Parameters.AddWithValue("edbId", edbId);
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