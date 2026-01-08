using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HallSansDate
/// </summary>
/// 
namespace Portal
{
    [Serializable]
    public class HallSansDate
    {
        private static object updateStatusLock = new object();
        public int? HallSansDateId { get; set; }
        public int? HallSansId { get; set; }
        public string SansTime { get; set; }
        public string Caption { get; set; }
        public bool IsActive { get; set; }
        public string Price { get; set; }
        public string PriceWithDiscount { get; set; }
        
        public string ClassName { get; set; }
        public int? Discount { get; set; }
        public int? DiscountLevel { get; set; }
        public DateTime Date { get; set; }
        public string ShamsiDate { get; set; }
        public bool? IsBuy { get; set; }
        public int DayId { get; set; }
        public bool? IsReservation { get; set; }
        public int? CountRemaing { get; set; }
        public int UserGroupAccessLevelId { get; set; }

        public static DataSet GeClientListHallSansDate(int HallId, int Step=0,bool? ForNewYear=null, string OtherMonth = "")
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSansDateClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("Step", Step);
                cmd.Parameters.AddWithValue("ForNewYear", ForNewYear);
                cmd.Parameters.AddWithValue("OtherMonth", Function.ConvertToMiladi(OtherMonth));
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GeListHallSansDateForAdmin(int HallId, int Step = 0, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSansDateForAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("Step", Step);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow GeClientListInstallpayment(string NationCode,int HallId, int HallSansId, int HallSportId, int HallSansDay, DateTime HallSansDate)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallPaymentAccessForClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("NationCode", NationCode);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("DayId", HallSansDay);
                cmd.Parameters.AddWithValue("HallSansDate", HallSansDate);
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0];
                    else
                        return null;
                }
                else return null;
                #endregion
            }
        }
        public static DataSet GeClientListHallSansDateAdmin(int HallId, int UserId,int Step = 0, bool? ForNewYear = null,string OtherMonth = "")
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSansDateAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Step", Step);
                cmd.Parameters.AddWithValue("ForNewYear", ForNewYear);
                cmd.Parameters.AddWithValue("OtherMonth", Function.ConvertToMiladi(OtherMonth));
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataSet GetHallSansInfoForEdit(int HallId,int HallSportId, int Step = 0)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSansGetforEdit";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportInfoId", HallSportId);
                cmd.Parameters.AddWithValue("Step", Step);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }


        //public static DataTable GetClientListHallSansDateForSession(DateTime StartDate, int CountSession, int HallSansId, DateTime? EndDate = null)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.Hall_GetSansDateSpecificClient";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("CurrentDateFilter", StartDate);
        //        cmd.Parameters.AddWithValue("CountSession", CountSession);
        //        cmd.Parameters.AddWithValue("HallSansId", HallSansId);
        //        cmd.Parameters.AddWithValue("EndDateFilter", EndDate);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        public static DataSet GetClientListHallSansDateForRange(DateTime StartDate, DateTime EndDate,String DayId, int HallId, int HallSansId,int?UserId,ref string Msg)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSansDateWithRangeClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("startDate", StartDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("DayId", DayId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataSet dt = Function.ExecuteSPSet(cmd);
                Msg = cmd.Parameters["@Message"].Value.ToString();
                return dt;
                
                #endregion
            }
        }

        public static DataTable GetClientListHallSansDateForPeriodic(DateTime StartDate, string Id, int HallId, int HallSansId,int? UserId, ref string Msg)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSansDateWithPeriodic";
                #region Command Parameters
                cmd.Parameters.AddWithValue("startDate", StartDate);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataTable dt = Function.ExecuteSP(cmd);
                Msg = cmd.Parameters["@Message"].Value.ToString();
                return dt;

                #endregion
            }
        }


        public static DataRow InsertHallSansDateold(int ReserveMethod,DateTime StartDate, int CountSession,int HallSansId,int HallId,int HallSportId,int DayId,int PeriodicId, string IpAddress, string Description, string Name, string LastName, string Mobile, string NationalCode, string Email, byte BuyStatusForMe, int? UserId, int? PaymentId,string SansDate,DateTime? EndDate,string DiscountCode,string InstallmentPaymentInfo,   ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveHallSansDate";
                #region Command 

                cmd.Parameters.AddWithValue("ReserveMethod", ReserveMethod);
                cmd.Parameters.AddWithValue("startDate", StartDate);
                cmd.Parameters.AddWithValue("CountSession", CountSession);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("DayId", DayId);
                cmd.Parameters.AddWithValue("PeriodicId", PeriodicId);
                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("BuyStatusForMe", BuyStatusForMe);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("SansDate", SansDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("Discount", DiscountCode);
                cmd.Parameters.AddWithValue("InstallmentPaymentInfo", InstallmentPaymentInfo);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataTable DtData = Function.ExecuteSP(cmd);
                Message = cmd.Parameters["@Message"].Value.ToString();

                #endregion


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

        public static DataRow InsertHallSansDate(string info, string IpAddress, string Description, string Name, string LastName, string Mobile, string NationalCode, string Email, byte BuyStatusForMe, int? UserId,bool Admin, int? PaymentId,  string DiscountCode, string InstallmentPaymentInfo,bool IsSendForReservation,string CreditPaymentDescription,Int16 PaymentType, ref string Message, Int32? HallType = null, Int32? CountTicketForReserve = null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveHallSansDateGetBasket";
                #region Command 
                cmd.Parameters.AddWithValue("xmlData", info);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("BuyStatusForMe", BuyStatusForMe);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("IsAdmin", Admin);
                cmd.Parameters.AddWithValue("Discount", DiscountCode);
                cmd.Parameters.AddWithValue("InstallmentPaymentInfo", InstallmentPaymentInfo);
                cmd.Parameters.AddWithValue("IsSendForReservation", IsSendForReservation);
                cmd.Parameters.AddWithValue("CreditPaymentDescription", CreditPaymentDescription);
                cmd.Parameters.AddWithValue("CountTicketForReserve", CountTicketForReserve);
                cmd.Parameters.AddWithValue("HallType", HallType);
                cmd.Parameters.AddWithValue("PaymentType", PaymentType);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                Message = cmd.Parameters["@Message"].Value.ToString();
              
               
                #endregion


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


        public static DataRow InsertHallSansDateAdmin(int ReserveMethod, DateTime StartDate, int CountSession, int HallSansId, int HallId, int HallSportId,int DayId, int PeriodicId, string IpAddress, string Description, string Name, string LastName, string Mobile, string NationalCode, string Email, byte BuyStatusForMe, int? UserId, int? PaymentId, Int16? PaymentType, string SansDate, DateTime? EndDate, string DiscountCode, string InstallmentPaymentInfo, string CreditPaymentDescription, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveHallSansDateAdmin";
                #region Command 

                cmd.Parameters.AddWithValue("ReserveMethod", ReserveMethod);
                cmd.Parameters.AddWithValue("startDate", StartDate);
                cmd.Parameters.AddWithValue("CountSession", CountSession);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("DayId", DayId);
                cmd.Parameters.AddWithValue("PeriodicId", PeriodicId);
                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("BuyStatusForMe", BuyStatusForMe);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PaymentType", PaymentType);
                cmd.Parameters.AddWithValue("SansDate", SansDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("Discount", DiscountCode);
                cmd.Parameters.AddWithValue("InstallmentPaymentInfo", InstallmentPaymentInfo);
                cmd.Parameters.AddWithValue("CreditPaymentDescription", CreditPaymentDescription);

                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataTable DtData = Function.ExecuteSP(cmd);
                Message = cmd.Parameters["@Message"].Value.ToString();

                #endregion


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

        public static DataRow HallSansDateExceptionUpdate(DataTable dt)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSansDateException_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("tblHallSansDateException", dt);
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
        public static DataRow HallSansUpdateBulk(DataTable dt)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_UpdateBulk";
                #region Command Parameters
                cmd.Parameters.AddWithValue("tblHallSans", dt);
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
        public static int HallSansCheckTime(string StartTime,string EndTime,  int HallSansId,int HallSportId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSansCheckTime";
                #region Command 
                cmd.Parameters.AddWithValue("StartTime", StartTime);
                cmd.Parameters.AddWithValue("EndTime", EndTime);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                return Convert.ToInt32(DtData.Rows[0][0]);
            }
        }

        public static bool CheckForDefineUserGroupDiscount(int HallId, int DiscountId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CheckForAllowCreateDiscountForUserGroup";
                #region Command 
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);
              
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                return Convert.ToBoolean(DtData.Rows[0][0]);
            }
        }

        public static bool CheckForAllowCreateDiscountGeneral(int DiscountId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CheckForAllowCreateDiscountGeneral";
                #region Command 
                 cmd.Parameters.AddWithValue("DiscountId", DiscountId);

                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                return Convert.ToBoolean(DtData.Rows[0][0]);
            }
        }



        public static string GetLawInfo(int HallId)
        {
            lock (updateStatusLock)
            {
                string result = "";
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetInfoForLaw";
                #region Command 
                cmd.Parameters.AddWithValue("HallId", HallId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if(DtData.Rows.Count>0)
                    result= DtData.Rows[0][0].ToString();
                return result;
            }
        }
        public static int CheckForDelEvent(params object[] Parameters)
        {
            int Allow = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_CheckForDel";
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

        public static DataRow DeleteRow(int HallSansId,int HallId, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataTable DtData = Function.ExecuteSP(cmd);
                Message = cmd.Parameters["@Message"].Value.ToString();
                #endregion
                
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
        public static DataRow HallSansEdit(int HallSansId, string FromTime, string ToTime,string SansCaption,bool ShowSansCaption)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_Edit";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FromTime", FromTime);
                cmd.Parameters.AddWithValue("ToTime", ToTime);
                cmd.Parameters.AddWithValue("SansCaption", SansCaption);
                cmd.Parameters.AddWithValue("ShowSansCaption", ShowSansCaption);
                cmd.Parameters.AddWithValue("Id", HallSansId);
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

        public static DataTable GetInfoForHallSportReserveMethod(Int16 Type ,int HallSportInfoId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportReserveMethod_GetInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("HallSportInfoId", HallSportInfoId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static bool checkForExistType(params object[] Parameters)
        {

            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportInfo_CheckForExistType";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["IsExistType"].ToString() == "1";
                    else
                        return false;
                }
                else return false;
            }
        }
        public static DataRow InsertRowForHallSansReserveMethod(DataTable dt)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSansReserveMethod_Operation";
                #region Command Parameters
                cmd.Parameters.AddWithValue("tblHallSansReseveMethod", dt);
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

        public static DataTable GetHallSportReserveMethod(int HallSportInfoId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportReserveMethod_Get";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallSportInfoId", HallSportInfoId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static void updateStatusShowCaption(int HallSansId, bool ShowCaption)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_UpdateShowCaption";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ShowCaption", ShowCaption);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }

        public static DataTable GetHallSportsInfo(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallSportInfo";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                 return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}