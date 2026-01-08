using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Event
    {
               
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll_custom(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_List_Custome";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int SelectAll_custom_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_List_Custom_Count";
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
        public static DataTable SelectInfoForEvent(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetInfoForSansOrBlok";
                #region Command Parameters
                 Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet SelectForCancelTicket(int FactorId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetInfoForCancelTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FactorId", FactorId);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }
        public static DataSet SelectForCinema(int EventId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ListByCinema";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                Function.SetCommandParameters(ref cmd, Parameters);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }
        public static DataSet SelectForOnlinetheater(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetInfoForFilm";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }
        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_UpdateRow";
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

        public static DataRow GetReserveDateForOnlineTheater(int UserId, int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReserveDateForOnlineTheater";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("EventId", EventId);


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


        //public static DataRow InsertRowCancelTicket(int FactorId, string DescriptionAdmin,Int16 type,Int16 CancelCount=0, params object[] Parameters)
        public static DataRow InsertRowCancelTicket( params object[] Parameters)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CancelTicket_Save";
                #region Command Parameters
                //cmd.Parameters.AddWithValue("FactorId", FactorId);
                //cmd.Parameters.AddWithValue("DescriptionAdmin", DescriptionAdmin);
                //cmd.Parameters.AddWithValue("Type", type);
                //cmd.Parameters.AddWithValue("CountCancel", CancelCount);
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




        public static DataRow SelectRowByField(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SelectRowByField";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
       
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
        public static DataTable SelectAllCancel(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetListCancelTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllWithManager(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_Manager_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int SelectCancelTicket_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CancelTicket_Count";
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

        public static string SelectEventMessage(int EventId ,Int16 PaymentId)
        {
            
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetEventMessage";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["Message"].ToString();
                    else
                        return "";
                }
                else return "";
            }
        }


        public static bool CheckExistEventDay(params object[] Parameters)
        {
            bool result = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CheckExistsEventDay";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return result = Convert.ToBoolean(DtData.Rows[0]["Result"].ToString());
                    else
                        return false;
                }
                else return false;
            }
        }
        public static int SelectAllWithManager_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_Manager_List_Count";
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
        public static DataTable SelectAllClient(bool? IsCoomingSong, bool? ShowMainPage, int? Top, int? Start, bool? EventDayTime = null, bool? ShowEventDay = null, bool? ShowPrice = null, int? CategoryId = null, bool? ShowEvent = null,int? BoxId=null,bool? showcity=false, bool ShowCategory =false,string EventName="",int? HallId=null,string ActiveDate=null,int? SubCityId=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IsCoomingSong", IsCoomingSong);
                cmd.Parameters.AddWithValue("ShowMainPage", ShowMainPage);
                cmd.Parameters.AddWithValue("Top", Top);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("EventDayTime", EventDayTime);
                cmd.Parameters.AddWithValue("ShowEventDay", ShowEventDay);
                cmd.Parameters.AddWithValue("ShowPrice", ShowPrice);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ShowEvent", ShowEvent);
                cmd.Parameters.AddWithValue("BoxId", BoxId);
                cmd.Parameters.AddWithValue("ShowCity", showcity);
                cmd.Parameters.AddWithValue("ShowCategory", ShowCategory);
                cmd.Parameters.AddWithValue("EventName", EventName);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("ActiveDate", ActiveDate);
                cmd.Parameters.AddWithValue("SubCityId", SubCityId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClientByEventDayId(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.Event_ListClientByEventDayId";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion
                return Function.ExecuteSP(cmd);
                
            }
        }

        public static DataTable SelectAllClientEventDayByEventDayDate(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Concert].[GetEventDay_ByEventDayDate]";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion
                return Function.ExecuteSP(cmd);

            }
        }

        //public static DataTable SelectAllClientWithEventDay(int? Top, int? Start)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.EventWithEventDay_ListClient";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Top", Start);
        //        cmd.Parameters.AddWithValue("Start", Start);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}




        public static DataSet SelectAll(int EventId, int? EventDayId,ref string Msg,int? UserId=null )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SelectEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("UserId", UserId);

                cmd.Parameters.Add("@Msg", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                DataSet dt= Function.ExecuteSPSet(cmd);
                Msg = cmd.Parameters["@Msg"].Value.ToString();
   
                return dt;
                #endregion
            }
        }



        public static DataTable CkeckDiscount(int? Count, bool BuyType,int? PriceId,string Chair,  string DiscountCode, int EventId, int EventDayId, int BlockId ,ref string Msg, int? AdminCode = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CkeckDiscount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);

                cmd.Parameters.AddWithValue("AdminCode", AdminCode);
                cmd.Parameters.AddWithValue("DiscountCode", DiscountCode);
                cmd.Parameters.AddWithValue("PriceId", PriceId);
                cmd.Parameters.AddWithValue("BuyType", BuyType);

                cmd.Parameters.AddWithValue("Chair", Chair);
                cmd.Parameters.AddWithValue("Count", Count);



                cmd.Parameters.Add("@Msg", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                DataTable dt = Function.ExecuteSP(cmd);
                Msg = cmd.Parameters["@Msg"].Value.ToString();

                return dt;
                #endregion
            }
        }


        public static DataRow InsertRow(int? hallId, int eventcatId, string eventName, string eventDes, DateTime sellStartDate, string SellStartTime, DateTime SellEndDate, string SelEndTime, string TicketFooter, string TicketHeader, bool IsActive, bool ShowInMainPage, bool ShowPrice, Int16 HowDisplay, string AlarmMessage, bool IsBuyWithOrder,bool IsUseOtherPayment,bool ShowManager,bool ShowRemainderTicket, string linkAddress = "", bool BuyForMembers = false, bool ShowPriceInHelp=false,bool ReceiveCustomerInfoSeparately=false, int? CustomCurrency=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                              
                
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", hallId);
                cmd.Parameters.AddWithValue("EventCatId", eventcatId);
                cmd.Parameters.AddWithValue("EventName", eventName);
                cmd.Parameters.AddWithValue("EventDes", eventDes);
                cmd.Parameters.AddWithValue("SellStartDate", sellStartDate);
                cmd.Parameters.AddWithValue("SellStartTime", SellStartTime);
                cmd.Parameters.AddWithValue("SellEndDate", SellEndDate);
                cmd.Parameters.AddWithValue("SelEndTime", SelEndTime);
                cmd.Parameters.AddWithValue("TicketHeader", TicketHeader);
                cmd.Parameters.AddWithValue("TicketFooter", TicketFooter);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("ShowInMainPage", ShowInMainPage);
                cmd.Parameters.AddWithValue("ShowPrice", ShowPrice);
                cmd.Parameters.AddWithValue("HowToDisplay", HowDisplay);
                cmd.Parameters.AddWithValue("LinkAddress", linkAddress);
                cmd.Parameters.AddWithValue("Alarm", AlarmMessage);
                cmd.Parameters.AddWithValue("BuyForMembers", BuyForMembers);
                cmd.Parameters.AddWithValue("ShowPriceInHelp", ShowPriceInHelp);
                cmd.Parameters.AddWithValue("CustomCurrency", CustomCurrency);
                cmd.Parameters.AddWithValue("IsBuyWithOrder", IsBuyWithOrder);
                cmd.Parameters.AddWithValue("IsUseOtherPayment", IsUseOtherPayment);
                cmd.Parameters.AddWithValue("ShowManager", ShowManager); 
                cmd.Parameters.AddWithValue("ShowRemainderTicket", ShowRemainderTicket); 
                cmd.Parameters.AddWithValue("ReceiveCustomerInfoSeparately", ReceiveCustomerInfoSeparately);
               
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


        public static DataRow InsertEventMessage(int EventId,Int16 PaymentId,string Message, params object[] Parameters)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InsertMessageForEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("Message", Message);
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
                cmd.CommandText = "Concert.Event_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        //public static DataTable GetReportAll(int? Start, int? End, int AdminId, int EventId)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //       // cmd.CommandText = "Concert.Event_GetReportAll";
        //        cmd.CommandText = "Concert.Event_GetReportAllNew";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Start", Start);
        //        cmd.Parameters.AddWithValue("End", End);
        //        cmd.Parameters.AddWithValue("AdminId", AdminId);
        //        cmd.Parameters.AddWithValue("EventId", EventId);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        public static DataSet GetReportAll(int? Start, int? End, int EventId,int? AdminId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
               cmd.CommandText = "Concert.Event_GetReportAll";
              
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataSet GetPrefigurationReport(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_PrefigurationReport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataSet GetReportEvent(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReportUser";

                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
               
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetReportEventUser(int EventId, int step)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReportUsers";

                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("step", step);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetReportEventForBlock(int EventId, int? AdminId=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportBlockStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable GetReport(int? Start, int? End,int AdminId,int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetReportByPrice(int? Start, int? End, int AdminId, int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReport_chairPrice";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet GetReportDetail(int? Start, int? End, object EventDayId, object EventId, object BlockId,object ChairTypeId, string Name = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetReportDetailAdmin(int? Start, int? End, object EventDayId, object EventId, object BlockId, object AdminId, object ChairTypeId, string Name = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReportForAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static int ReportGetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReport_Count";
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
        public static int ReportDetailGetCount(object eId, object edId, object bId,object ChairTypeId, string Name)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReport_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("EventId", eId);
                cmd.Parameters.AddWithValue("BlockId", bId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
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
        public static int ReportDetailAdminGetCount(object eId, object edId, object bId, object ChairTypeId, string Name,int? AdminId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReportAdmin_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("EventId", eId);
                cmd.Parameters.AddWithValue("BlockId", bId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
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
        public static int ReportFactorGetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportByFactor_Count";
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
        public static int GetEventReportFactorByCustomer_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_GetCustomerInfo_Count";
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
        public static int ReportShoppingListCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ShoppingList_Count";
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
        public static int ReportForEntryGetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportForEntry_Count";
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
        public static int ReportGetCountByPrice(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReportByPrice_Count";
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
        public static int ReportGetCountByTimePrice(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetReportByTimePrice_Count";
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
        public static DataTable GetEventParentChild(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetParentChild";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
           
        }
        public static DataTable GetEventReportFactor(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportByFactor";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataSet GetEventReportFactorByCustomerInfo(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetTicketsWithCustomers";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }

        }
        public static DataTable GetEventReportFactorByCustomer(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_GetCustomerInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetShoppingListReport(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportForShoppingList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetEventReportForEntry(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportForEntry";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataSet GetEventReportForEntryByCustomerDetail(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportForEntryByCustomerDetail";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }

        }
        public static DataTable GetEventReportForEntryToExcel(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_ReportForEntryForExcel";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetChairListForEntry(int TicketId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventReport_GetChairListForEntry";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetEventReportFactorByMobile( params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetReportUserByMobile";
                #region Command Parameters
                 Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        //public static DataTable GetEventInfo(int EventId ,int HallId, int BlockID ,int EventDayId)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.GetInfoEvent";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("EventId", EventId);
        //        cmd.Parameters.AddWithValue("HallId", HallId);
        //        cmd.Parameters.AddWithValue("BlockID", BlockID);
        //        cmd.Parameters.AddWithValue("EventDayId", EventDayId);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        public static int GetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_Count";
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
                cmd.CommandText = "Concert.Event_CheckForAllowEditOrDel";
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
       
        //public static int CheckForContinu(params object[] Parameters)
        //{
        //    int Allow = 0;
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.Event_CheckIsOkForCountinu";
        //        #region Command Parameters

        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        DataTable DtData = Function.ExecuteSP(cmd);
        //        #endregion

        //        if (DtData != null)
        //        {
        //            if (DtData.Rows.Count > 0)
        //                return Allow = Convert.ToInt32(DtData.Rows[0]["Allow"]);
        //            else
        //                return 0;
        //        }
        //        else return 0;
        //    }
        //}
        public static int CheckForDelEvent(params object[] Parameters)
        {
            int Allow = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CheckForDel";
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
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_Delete";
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
        public static DataRow DeleteImage(int PositionId,int ProductId )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_DelImage";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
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
        public static bool checkForExistChairType(params object[] Parameters)
        {
           
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_CheckForExistChairType";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    string ssss = DtData.Rows[0]["IsExistChairType"].ToString();
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["IsExistChairType"].ToString()=="1";
                    else
                        return false;
                }
                else return false;
            }
        }
        public static void updateStatus(int eId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_UpdateActiveStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("eId", eId);
                cmd.Parameters.AddWithValue("IsActive", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static void updateSoldout(int eId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_UpdateSoldOutStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("eId", eId);
                cmd.Parameters.AddWithValue("IsSoldOut", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static void updateStatusShowInMainPage(int eId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_UpdateShowInMainPageStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("eId", eId);
                cmd.Parameters.AddWithValue("IsActive", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static void updateStatusShowFinishSans(int eId, bool status)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_UpdateShowFinishSansStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("eId", eId);
                cmd.Parameters.AddWithValue("IsActive", status);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static DataSet GetGeneralReport(int EventId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetGeneralReport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataSet GetGeneralReportPart2(int EventId,int EventDayId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                //cmd.CommandText = "Concert.Event_GetGeneralReportPart2";
                cmd.CommandText = "Concert.Event_GetGeneralReportPart2";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow GetCurrency(int? EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetCurrency";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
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
        public static void updateFishNumber(int OrderPaymentId,string FishNumber,DateTime? date,string Fishimage,string DateTemp)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPayment_UpdateFishNumber";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FishNumber", FishNumber);
                cmd.Parameters.AddWithValue("Date", date);
                cmd.Parameters.AddWithValue("FishImage", Fishimage);
                cmd.Parameters.AddWithValue("DateTemp", DateTemp);
                cmd.Parameters.AddWithValue("Id", OrderPaymentId);
                #endregion
                Function.ExecuteSP(cmd);

            }

        }
        public static int TicketReserveByFishGetCount(DateTime? SendDate, string TrackingCode, string UserName, Int16? PayStatus)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByFish_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("SendDate", SendDate);
                cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                cmd.Parameters.AddWithValue("UserName", UserName);
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);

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
        public static DataTable OrderPaymentByFish_SelectAll(int Start, int Count, DateTime? SendDate, int? TrackingCode, string UserName, Int16? PayStatus)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByFish_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("SendDate", SendDate);
                cmd.Parameters.AddWithValue("TrackingCode", TrackingCode);
                cmd.Parameters.AddWithValue("UserName", UserName);
                cmd.Parameters.AddWithValue("PayStatus", PayStatus);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectCityHasActiveEvent(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CityHasActiveConcert";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllBankInfo(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Payment_GetList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRowPaymentForEvent(int EventId,string PaymentList)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InsertPaymentWayForEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("Data", PaymentList);
                //Function.SetCommandParameters(ref cmd, Parameters);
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
        public static DataRow UpdateMessageAfterBuyTicket(int EventId, string Message,int PaymentId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.UpdateMessageForAfterBuyTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("MessageForAfterGetTicket", Message);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);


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
        public static DataTable SelectCustomePayment(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CustomePaymentList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow_EventAccess(int EventId, int? EventDayId, int? BlockId, DateTime StartDate,DateTime  ExpireDate, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventAccessByUserGroup_Insert";//"Concert.EventAccess_Insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("ExpireDate", ExpireDate);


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
        public static DataRow InsertRow_EventAccessChair(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SaveEventAccessChair";
                #region Command Parameters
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
        public static int EventAccessGetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventAccess_ListCount";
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
        public static DataTable EventAccess_SelectAll(int? Start = null, int? End = null, int? EventId = null, int? Id = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventAccess_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static bool GetUserGroupAccessForEventLessChair(params object[] Parameters)
        {
            bool allow = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetUserGroupAccessForEventLessChair";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return allow = Convert.ToBoolean(DtData.Rows[0]["AllowAccess"]);
                    else
                        return false;
                }
                else return false;
            }
        }
        public static DataTable EventDayBlockInfo(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayBlock_SelectByEventId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable CheckReserveByQRCode(int ChairId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CheckChairByQRCode";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ChairId", ChairId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow_EventAccessChair(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_SaveEventAccessChair";
                #region Command Parameters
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

        public static DataTable GetOrderPaymentByPosResult(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByPosResult";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);

                #endregion
            }
        }
        public static DataTable EventAccess_SelectRow(int EventAccessId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventAccess_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", EventAccessId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int ReportDetailGetCountFree(object edId, object bId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReport_FreeChair_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", edId);
                cmd.Parameters.AddWithValue("BlockId", bId);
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

        public static DataSet GetReportDetailFree(int? Start, int? End, object EventDayId, object BlockId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Event_GetDetailReport_FreeChair";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDayId", EventDayId);
                cmd.Parameters.AddWithValue("BlockId", BlockId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
    }
}