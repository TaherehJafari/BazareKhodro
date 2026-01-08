using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Discount
/// </summary>
namespace Portal
{
    public class Discount
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(string Code, byte Type, int AmountType, DateTime? StartDate, DateTime? EndDate, byte? TypeUse, Int16 ValueTypeUse, bool IsActive, int AdminId,
                                            int? EventId, int? EventDayId, int? BlockId, bool UsedForAdmin, bool UsedForPublicUser, string Title, bool DiscountForHall, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Code", Code);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("AmountType", AmountType);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("TypeUse", TypeUse);
                cmd.Parameters.AddWithValue("ValueTypeUse", ValueTypeUse);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("UsedForAdmin", UsedForAdmin);
                cmd.Parameters.AddWithValue("UsedForPublicUser", UsedForPublicUser);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("DiscountForHall", DiscountForHall);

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



        public static DataRow InsertRowForHall(string Code, byte Type, int AmountType, DateTime? StartDate, DateTime? EndDate, byte? TypeUse, Int16 ValueTypeUse, bool IsActive, int AdminId,
                                                bool UsedForAdmin, bool UsedForPublicUser, string Title, bool DiscountForHall, bool DiscountForConferenceHall, bool IsForUserGroup, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_SaveForHallSport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Code", Code);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("AmountType", AmountType);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("TypeUse", TypeUse);
                cmd.Parameters.AddWithValue("ValueTypeUse", ValueTypeUse);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("UsedForAdmin", UsedForAdmin);
                cmd.Parameters.AddWithValue("UsedForPublicUser", UsedForPublicUser);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("DiscountForHall", DiscountForHall);
                cmd.Parameters.AddWithValue("DiscountForConferenceHall", DiscountForConferenceHall);
                cmd.Parameters.AddWithValue("IsForUserGroup", IsForUserGroup);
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


        public static DataRow InsertRowForHallAccess(int HallId, int? HallSportId, string HallSansId, string Day, string Date, int DiscountId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_SaveForHallAccess";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("Day", Day);
                cmd.Parameters.AddWithValue("Date", Date);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);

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



        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll_GetDiscountUsed(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetDicountUsed";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllHall(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_List_Hall";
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
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_Count";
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

        public static int GetCountUsedDiscount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetDicountUsed_Count";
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

        public static int GetCountHall(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_Count_Hall";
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
        public static DataSet SelectRow(int DiscountId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("DiscountId", Id);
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
        public static int GetCountHallAccess(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_Count_HallAccess";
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
        public static DataTable SelectAllHallAccess(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_List_HallAccess";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int DiscountUserGroupGetCount(int UserGroupAccessId, int DiscountId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountUserGroup_ListCount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", UserGroupAccessId);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);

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
        public static DataTable DiscountUserGroup_SelectAll(int? Start, int? End, int? HallAccessId, int? Id, int? DiscountId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountUserGroup_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", HallAccessId);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DiscountAccessSave(int UserGroupAccessLevelId, int UserGroupId, int CountSelected, int DiscountId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountUserGroupAccess_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", UserGroupAccessLevelId);
                cmd.Parameters.AddWithValue("UserGroupId", UserGroupId);
                cmd.Parameters.AddWithValue("CountSelected", CountSelected);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);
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
        public static DataSet DiscountAccess_SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountAccess_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }
        public static DataRow DiscountHallAccessDeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountHallAccess_Delete";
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
        public static DataSet SelectAllDiscountHallAccess(int UserGroupId, int? HallAccessId = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountUserGroupAccess_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserGroupId", UserGroupId);
                cmd.Parameters.AddWithValue("HallAccessId", HallAccessId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
    }
}