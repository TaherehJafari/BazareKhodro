using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class ConcertTicket
    {
        private static object updateStatusLock = new object();

        public static DataRow InsertRowLessChair(string Discount, Int16 PatmentType, int EdbId, string IpAddress, string Description, int? UserId, int ChairCount, int EventId, int EventDayId, int BlockId, string CustomerInfo, int? PaymentId, bool IsGroupingPrint, byte BuyStatusForMe, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveLessChair";
                #region Command 

                cmd.Parameters.AddWithValue("EdbId", EdbId);
                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ChairCount", ChairCount);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                //cmd.Parameters.AddWithValue("Name", Name);
                //cmd.Parameters.AddWithValue("LastName", LastName);
                //cmd.Parameters.AddWithValue("Mobile", Mobile);
                //cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                //cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("CustomerInfo", CustomerInfo);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PatmentType", PatmentType);
                cmd.Parameters.AddWithValue("Discount", Discount);
                cmd.Parameters.AddWithValue("IsGroupingPrint", IsGroupingPrint);
                cmd.Parameters.AddWithValue("BuyStatusForMe", BuyStatusForMe);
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


        public static DataRow InsertRowSaveWithChair(string Discount, Int16 PatmentType, string IpAddress, string Description, int? UserId, int ChairCount, int EventId, int EventDayId, int BlockId, string CustomerInfo, int? PaymentId, string Chair, byte BuyStatusForMe, ref string Message)
        {

            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveWithChair";
                #region Command

                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ChairCount", ChairCount);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                //cmd.Parameters.AddWithValue("Name", Name);
                //cmd.Parameters.AddWithValue("LastName", LastName);
                //cmd.Parameters.AddWithValue("Mobile", Mobile);
                //cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                //cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("CustomerInfo", CustomerInfo);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PatmentType", PatmentType);
                cmd.Parameters.AddWithValue("Chair", Chair);
                cmd.Parameters.AddWithValue("Discount", Discount);
                cmd.Parameters.AddWithValue("BuyStatusForMe", BuyStatusForMe);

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


        public static DataRow InsertRowAdminLessChair(int PriceId, string Discount, Int16 PatmentType, string IpAddress, string Description, int? UserId, int ChairCount, int EventId, int EventDayId, int BlockId, string CustomerInfo, int? PaymentId, bool IsGroupingPrint, string CreditPaymentDes, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveAdminLessChair";
                #region Command
                cmd.Parameters.AddWithValue("EdbId ", PriceId);
                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ChairCount", ChairCount);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                //cmd.Parameters.AddWithValue("Name", Name);
                //cmd.Parameters.AddWithValue("LastName", LastName);
                //cmd.Parameters.AddWithValue("Mobile", Mobile);
                //cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                //cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("CustomerInfo", CustomerInfo);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("Discount", Discount);
                cmd.Parameters.AddWithValue("PatmentType", PatmentType);
                cmd.Parameters.AddWithValue("IsGroupingPrint", IsGroupingPrint);
                cmd.Parameters.AddWithValue("CreditPaymentDescription", CreditPaymentDes);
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





        public static DataRow InsertRowAdminWithChair(string Discount, Int16 PatmentType, string IpAddress, string Description, int? UserId, int ChairCount, int EventId, int EventDayId, int BlockId, string CustomerInfo, int? PaymentId, string Chair, string CreditPaymentDes, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SaveAdminWithChair";
                #region Command

                cmd.Parameters.AddWithValue("IpAddress", IpAddress);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ChairCount", ChairCount);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                //cmd.Parameters.AddWithValue("Name", Name);
                //cmd.Parameters.AddWithValue("LastName", LastName);
                //cmd.Parameters.AddWithValue("Mobile", Mobile);
                //cmd.Parameters.AddWithValue("NationalCode", NationalCode);
                //cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("CustomerInfo", CustomerInfo);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("Chair", Chair);
                cmd.Parameters.AddWithValue("Discount", Discount);
                cmd.Parameters.AddWithValue("PatmentType", PatmentType);
                cmd.Parameters.AddWithValue("CreditPaymentDescription", CreditPaymentDes);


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
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_OnlineSelect";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataTable SelectPrice(int BlockId, int? UserId, bool HallIsLessChair, int EventDayId, int EventId, int ChairCount)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SelectEventDayBlockPrice";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("HallIsLessChair", HallIsLessChair);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("ChairCount", ChairCount);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectPriceForDiscountByCountTicket(int EventId, int EventDayId, int BlockId, int CountTicket, string ChairList)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_DiscountByCountTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("Count", CountTicket);
                cmd.Parameters.AddWithValue("chair", ChairList);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectPriceForDiscountByUserGroupTicket(int EventId, int EventDayId, int BlockId, int CountTicket, string ChairList)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_DiscountByUserGroupTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("Count", CountTicket);
                cmd.Parameters.AddWithValue("chair", ChairList);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataSet Update(int Id, Int16 PayStatus, string Description, string BankTransactionCode, string bankparam, bool Delete = false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_UpdatePaymentStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("BankTransactionCode", BankTransactionCode);
                cmd.Parameters.AddWithValue("BankParam", bankparam);
                cmd.Parameters.AddWithValue("Delete", Delete);
                return Function.ExecuteSPSet(cmd);

                #endregion
            }
        }
        public static DataSet GetInfoAndUpdateSaleStatistic(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetInfoUpdateIsBuy";
                #region Command Parameters
                cmd.Parameters.AddWithValue("lId", Id);

                return Function.ExecuteSPSet(cmd);

                #endregion
            }
        }

        public static DataRow UpdateV2(int Id, Int16 PayStatus, string Description, string BankTransactionCode, string bankparam, bool Delete = false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_Update_V2";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("BankTransactionCode", BankTransactionCode);
                cmd.Parameters.AddWithValue("BankParam", bankparam);
                cmd.Parameters.AddWithValue("Delete", Delete);
                DataTable DtData = Function.ExecuteSP(cmd);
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

        public static DataTable UpdateForFishPayment(int TicketId, int OrderPaymentId, Int16 StatusPay)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByFish_UpdatePaymentStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("OrderPaymentId", OrderPaymentId);
                cmd.Parameters.AddWithValue("StatusPay", StatusPay);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable UpdateForHall(int Id, Int16 PayStatus, string Description, string BankTransactionCode, string bankparam, bool Delete = false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_UpdatePaymentStatusHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("BankTransactionCode", BankTransactionCode);
                cmd.Parameters.AddWithValue("BankParam", bankparam);
                cmd.Parameters.AddWithValue("Delete", Delete);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable UpdateForHallByPaymentwithOrder(int Id, Int64 NewPrice)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByOrder_UpdatePaymentStatusHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("PriceForPaymentByOrder", NewPrice);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable UpdateEntryStatus(int TicketId, bool Enter, int? ChairId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_UpdateEntryStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("ChairId", ChairId);
                cmd.Parameters.AddWithValue("Enter", Enter);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable UpdatePayment(int Id, Int16 PayStatus, string Description)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Description", Description);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataTable Search(int TicketId, string Mobile, ref string Message)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_Search";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("Mobile", Mobile);

                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                DataTable DtData = Function.ExecuteSP(cmd);
                Message = cmd.Parameters["@Message"].Value.ToString();

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectforDownload(int TicketId, int? UserId, int Start, int Count)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectById";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("Count", Count);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllTicket(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectAll";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);



                #endregion
            }
        }
        public static int SelectAllTicket_GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectAll_Count";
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

        public static bool CheckStatusChair(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CheckForRepeatChairSelect";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToBoolean(DtData.Rows[0]["Allow"]);
                    else
                        return false;
                }
                else
                    return false;
            }
        }
        public static DataSet SelectforDownload(int TicketId, int? UserId, string TrackingCodeQuery, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectForTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("TrackingCodeQuery", TrackingCodeQuery);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetTicketForDownload(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetTicketInfoByOrderId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet SelectforDownloadDemo(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectForTicketDemo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataTable SelectforDownloadFreeInfo(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectByIdFreeInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int GetCount(int TicketId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_CountById";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);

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


        public static DataSet SelectforDownload(int EventId, string XmlEventDay)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectForDownload";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("XmlEventDay", XmlEventDay);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }


        public static DataTable GetTransactionBank(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BankTransactionList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable ReportFreeChair(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetFreeBlock";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet GetTransactionBank_Detail(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BankTransaction_Detail";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable GetBankInfo()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BankInfo_Select";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCountTransactionBank(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.BankTransactionList_Count";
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
        public static int GetCountFreeChairReport(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetFreeBlock_Count";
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
        public static DataTable SelectAllTicketHall(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_Hall_SelectAll";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);



                #endregion
            }
        }
        public static int SelectAllTicketHall_GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.TicketHallSelectAll_Count";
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

        public static DataTable GetCarsNameForExpert(int userId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.TicketCustomerDetails_GetICarsNameUserId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("userId", userId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetExpertises()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetExpertises";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow ExpertiseRequestCreateFull(
            int userId,
            int carDetailId,
            long totalPrice,
            int paymentType,
            int? bankId,
            string expertiseItemsJson)
        {
            lock (updateStatusLock)
            {
                // جدول خروجی با دو ستون
                DataTable resultTable = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ExpertiseRequest_CreateFull";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", userId);
                cmd.Parameters.AddWithValue("CarDetailId", carDetailId);
                cmd.Parameters.AddWithValue("TotalPrice", totalPrice);
                cmd.Parameters.AddWithValue("PaymentType", paymentType);
                cmd.Parameters.AddWithValue("BankId", (object)bankId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("ExpertiseItems", (object)expertiseItemsJson ?? DBNull.Value);

                #endregion
                resultTable = Function.ExecuteSP(cmd);
                if (resultTable != null && resultTable.Rows.Count > 0)
                    return resultTable.Rows[0];
                else
                    return null;
            }
        }

        public static DataRow GetPaymentInfo(int paymentId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Concert].[ExpertisePayment_GetInfo]";
                cmd.Parameters.AddWithValue("@PaymentId", paymentId);

                DataTable dt = Function.ExecuteSP(cmd);

                if (dt != null && dt.Rows.Count > 0)
                    return dt.Rows[0];
                else
                    return null;
            }
        }
        public static DataTable Expert_SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Expert_OrderPayment_OnlineSelect";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable ExpertisePaymentConfirm(int Id,  string refId, string statusMessage, string statusCode)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ExpertisePaymentConfirm";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PaymentId", Id);
                cmd.Parameters.AddWithValue("RefId", refId);
                cmd.Parameters.AddWithValue("StatusMessage", statusMessage);
                cmd.Parameters.AddWithValue("StatusCode", statusCode);
                return Function.ExecuteSP(cmd);

                #endregion
            }
        }
        public static void ExpertisePaymentFail(int Id, string statusMessage, string statusCode)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ExpertisePaymentFail";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PaymentId", Id);
                 cmd.Parameters.AddWithValue("StatusMessage", statusMessage);
                cmd.Parameters.AddWithValue("StatusCode", statusCode);
                Function.ExecuteSP(cmd);

                #endregion
            }
        }



    }
}