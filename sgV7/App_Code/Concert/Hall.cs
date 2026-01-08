using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Hall
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_List";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable PlaceHall_GetTotalAmountAndPrice(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallPlace_GetTotalAmountAndPrice";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllForAdmin(int? Start, int? End,params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ListForAdmin";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet GetReportForHallStatus(int? Start, int? End,int HallId, int? AdminId = null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ReportHallStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static int GetReportForHallStatus_Count(int HallId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ReportHallStatus_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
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
        public static int SelectAllForAdmin_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ListForAdmin_Count";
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
        public static DataTable SelectAllByName(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallListByName";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
      
        public static DataTable SelectAllHallWithEventDay(int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.Hall_GetListForEventDay";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventId", EventId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllHallWithParent(int Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "concert.Hall_GetHallWithParent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

     
        public static DataRow SaleStatisticsHallInsert(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_SaleStatisticsHall_Save";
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
        public static DataRow SaleStatisticsHallUpdate(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SaleStatictiHall_Update";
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


     

        public static DataRow SaleStatisticsHallAdd(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.SaleStatictiHall_Add";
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
        public static DataRow InsertHallSansStatictic(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_Save";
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
        public static DataRow InsertRow2(string name, string description, Int16 type,Int32 IdParent,Int16? hallType,Int16? gender, bool? ReserveByLogin,int UserId, bool? IsInstallmentPayment=null,int? ConsultantId=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Type", type);
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("HallType", hallType);
                cmd.Parameters.AddWithValue("Gender", gender);
                cmd.Parameters.AddWithValue("ReserveByLogin", ReserveByLogin);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("IsInstallmentPayment", IsInstallmentPayment);
                cmd.Parameters.AddWithValue("ConsultantId", ConsultantId);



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
        public static DataRow InsertRow(string name, string address, string tel, string hallmap, bool isactive, bool hallIsWithChair, string description, Int16 type, Int16? hallType, Int16? gender, bool? ReserveByLogin, Int32 UserId, bool? IsInstallmentPayment = null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Address", address);
                cmd.Parameters.AddWithValue("Tell", tel);
                cmd.Parameters.AddWithValue("HallMap", hallmap);
                cmd.Parameters.AddWithValue("IsActive", isactive);
                cmd.Parameters.AddWithValue("HallIsLessChair", hallIsWithChair);
                //cmd.Parameters.AddWithValue("CityId", cityId);
                //cmd.Parameters.AddWithValue("SubCityId", subcityId);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Type", type);
                cmd.Parameters.AddWithValue("HallType", hallType);
                cmd.Parameters.AddWithValue("Gender", gender);
                cmd.Parameters.AddWithValue("ReserveByLogin", ReserveByLogin);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("IsInstallmentPayment", IsInstallmentPayment);
              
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
        public static DataRow UpdateHallImageMap(int HallId, string HallImageMap, params object[] Parameters)
     {
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "concert.Hall_UpdateHallImageMap";
             #region Command Parameters
             cmd.Parameters.AddWithValue("HallId", HallId);
             cmd.Parameters.AddWithValue("hallImage", HallImageMap);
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
             cmd.CommandText = "Concert.Hall_SelectOne";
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
             cmd.CommandText = "Concert.Hall_Count";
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

        public static int HallSportReportForAllPayment_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportReportForAllPayment_Count";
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
        public static int PlaceReport_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.PlaceReport_Count";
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

        public static DataTable HallSportReportForAllPayment(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportReportForAllPayment";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable HallReportStatus(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallReportStatus";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int HallReportStatus_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallReportStatus_Count";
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
        public static DataTable PlaceReport(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.PlaceReport";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow GetType(params object[] Parameters)
        {
           
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetType";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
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
     public static int CheckForChangeHall(params object[] Parameters)
     {
         int Allow = 0;
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.Hall_CheckAllowForChange";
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
     public static bool CheckForHallIsLessChair(params object[] Parameters)
     {
        
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.Hall_CheckForIsLessChair";
             #region Command Parameters

             Function.SetCommandParameters(ref cmd, Parameters);
             DataTable DtData = Function.ExecuteSP(cmd);
             #endregion

             if (DtData != null)
             {
                 if (DtData.Rows.Count > 0)
                     return bool.Parse(DtData.Rows[0]["HallIsLessChair"].ToString());
                 else
                     return false;
             }
             else return false;
         }
     }
     public static DataRow DeleteRow(int Id, params object[] Parameters)
     {
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.Hall_Delete";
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
        public static DataRow HallSportDeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportInfo_Delete";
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
        public static DataRow ChangeOrderHall(int BlockId, params object[] Parameters)
     {
         lock (updateStatusLock)
         {


             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.Hall_ChangeOrderwithEvent";
             #region Command Parameters
             cmd.Parameters.AddWithValue("BlockId", BlockId);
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
     public static DataRow ChangeOrderHallStep1Save(int BlockId,int CountAddedChair)
     {
         lock (updateStatusLock)
         {


             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.Hall_ChangeOrderSave";
             #region Command Parameters
             cmd.Parameters.AddWithValue("BlockId", BlockId);
             cmd.Parameters.AddWithValue("CountAllChair", CountAddedChair);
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



        public static DataTable HallSans_Select(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable HallSport_Select(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportInfo_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable HallSans_SelectByHallId(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_SelectByHallId";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable CancelTicketHall_GetInfoToSendSmsForAdmin(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CancelTicket_GetInfoForAdmin";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRowCancelTicket(params object[] Parameters)
        {
            lock (updateStatusLock)
            {


                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_CancelTicket_Save";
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


        public static DataSet Hall_GetHallSportInfo(int Id, ref string Msg, int? UserId = null,bool? IsNewYear=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetInfoForHallSport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", Id);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("IsNewYear", IsNewYear);
                
                cmd.Parameters.Add("@Msg", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                DataSet dt = Function.ExecuteSPSet(cmd);
                Msg = cmd.Parameters["@Msg"].Value.ToString();
                 return dt;
                #endregion
            }
        }
        public static DataSet HallCounselingCentersReport(int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CounselingCenters_Report ";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                DataSet dt = Function.ExecuteSPSet(cmd);
               
                return dt;
                #endregion
            }
        }
        public static DataTable UpdateOrderPayment(int Id, Int16 PayStatus, string Description, string BankTransactionCode, string bankparam, bool Delete = false)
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
        public static DataTable OrderPaymentByPos_GetInfo(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByPos_GetInfo";
                #region Command Parameters
                 cmd.Parameters.AddWithValue("OrderPaymentId", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable Hall_GetHallSports(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallSports";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int HallSansGetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_Count";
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
        public static bool GetPaymentByPosStatus(params object[] Parameters)
        {
            bool Status = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByPos_checkStatus";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Status = Convert.ToBoolean(DtData.Rows[0]["IsSend"]);
                    else
                        return false;
                }
                else return false;
            }
        }
        public static DataRow InsertRowHallSansSetting(int HallSansId, Int64 Price, DateTime StartDate,DateTime EndDate ,bool isactive)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_SettingInsert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("IsActive", isactive);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                              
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
        public static DataRow InsertRowHallSport(int HallId,Int16 Time, Int64 Price, DateTime StartDate, DateTime EndDate, string Manager,string DefaultCaption,bool HasSans,string ManagerMobile, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportInfo_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("Time", Time);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("Manager", Manager);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("DefaultCaption", DefaultCaption);
                cmd.Parameters.AddWithValue("HasSans", HasSans);
                cmd.Parameters.AddWithValue("ManagerMobile", ManagerMobile);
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
        public static DataTable HallSport_SelectAll(int? Start, int? End,int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSport_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable HallSport_SelectInfo(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSport_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable HallSans_GetHallSansListId(int BulkInsertSessionID)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetHallSansIdByBulkInsertSessionID";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BulkInsertSessionID", BulkInsertSessionID);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable HallSansDate_GetHallSansDateList(int BulkInsertSessionID)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.GetHallSansDateByBulkInsertSessionID";
                #region Command Parameters
                cmd.Parameters.AddWithValue("BulkInsertSessionID", BulkInsertSessionID);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int HallSportInfoGetCount(int HallId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSport_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);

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
        public static DataTable GetLastHallSansId()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSans_GetHallSnasId";
                #region Command Parameters
                #endregion
                return Function.ExecuteSP(cmd);
            }
        }

        public static DataSet SelectforDownload(int TicketId, int? UserId, string TrackingCodeQuery)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectForTicketReserveHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("TrackingCodeQuery", TrackingCodeQuery);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static bool checkForExistManager(params object[] Parameters)
        {

            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_CheckForExistManager";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                  
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0]["IsExistManager"].ToString() == "1";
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
                cmd.CommandText = "Concert.Hall_Manager_List_Count";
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
        public static DataTable SelectAllWithManager(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_Manager_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllForAccessSeller(int HallId,int UserId,int ManagerId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_SetAccessForSeller";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ManagerId", ManagerId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll_Hall(int UserId,int HallType, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetSportHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("HallType", HallType);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll_HallCounselingCenter(int UserId,int? Parent=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallCounselingCenter";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Parent", Parent);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetHallParentChild(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetParentChild";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetHallCounselingParentChild(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallCounseling_GetParentChild";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetReportForHallSans(int HallId, int HallSportId, int? AdminId = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ReportHallSansStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataSet GetReportDetail(int? Start, int? End, int?  HallSansId, int HallId,int HallSportId , int? ChairTypeId, string Name = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetDetailReport";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable GetHallSportsInfoForHall(int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallSportInfoForHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetHallSports(int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallSportForHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        
        public static int HallReportDetailGetCount(object HallId,  object HallSportId, object HallSansId, object ChairTypeId, string Name)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetDetailReport_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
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
        public static int HallReportDetailAdminGetCount(object HallId, object HallSportId, object HallSansId, object ChairTypeId, string Name, int? AdminId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetDetailReportHallSansForAdminCount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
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
        public static DataSet GetReportDetailAdmin(int? Start, int? End,  int HallId, int HallSportId,int? HallSansId, object AdminId, object ChairTypeId, string Name = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetDetailReportHallSansForAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSportId", HallSportId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("ChairTypeId", ChairTypeId);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static int SelectCancelTicket_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_CancelTicket_Count";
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

        public static DataTable SelectAllCancel(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand(); 
                cmd.CommandText = "Concert.Hall_GetListCancelTicket";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable CkeckDiscount(string HallSansDateList, string DiscountCode, int HallId, int HallSansId, DateTime? StartDate, int? CountSession, ref string Msg, int? AdminCode = null,int? UserCode=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_CkeckDiscount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("HallSansId", HallSansId);
                cmd.Parameters.AddWithValue("AdminCode", AdminCode);
                cmd.Parameters.AddWithValue("DiscountCode", DiscountCode);
                cmd.Parameters.AddWithValue("HallSansDates", HallSansDateList);
                cmd.Parameters.AddWithValue("StartDate", StartDate);
                cmd.Parameters.AddWithValue("CountSession", CountSession);
                cmd.Parameters.AddWithValue("UserCode", UserCode);
                Function.SetCommandParameters(ref cmd, Parameters);
                cmd.Parameters.Add("@Msg", SqlDbType.NVarChar, 200);
                cmd.Parameters["@Msg"].Direction = ParameterDirection.Output;
                DataTable dt = Function.ExecuteSP(cmd);
                Msg = cmd.Parameters["@Msg"].Value.ToString();

                
                return dt;
                #endregion
            }
        }
        public static int ReportShoppingListCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ShoppingList_Count";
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

        public static DataTable GetShoppingListReport(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_ReportForShoppingList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataSet GetReportInstallmentPayment(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPaymentReport";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow DiscountHall_DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.DiscountHall_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("DiscountHallId ", Id);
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

        public static DataSet Hall_GetReportHallSport(int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSport_Report";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }

        public static DataTable ReservationSystemGetInfo(string FromDate="",string  ToDate="",bool IsSend=false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ReservationSystem_GetInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FromDate", FromDate);
                cmd.Parameters.AddWithValue("ToDate", ToDate);
                cmd.Parameters.AddWithValue("IsSend", IsSend);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable ReservationSystemGetInfoInstallmentPayment(string FromDate = "", string ToDate = "",int TicketId=0, bool IsSend = false)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ReservationSystem_GetInfoInstallmentPayment";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FromDate", FromDate);
                cmd.Parameters.AddWithValue("ToDate", ToDate);
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("IsSend", IsSend);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static string CheckForHallSportEndDate(params object[] Parameters)
        {

            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSportInfo_CheckEndDate";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0 && bool.Parse(DtData.Rows[0]["IsOK"].ToString()))
                        return DtData.Rows[0]["EndDateOfHallSport"].ToString();
                    else
                        return "";
                }
                else return "";
            }
        }
        public static int ConferenceHallReport_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ConferenceHallReport_Count";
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
        public static DataTable ConferenceHallReport(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ConferenceHallReport";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetHallSansForCheckBelit(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallReserveForCheckBelit";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetHallSansForCheckBelit_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Hall_GetHallReserveForCheckBelit_Count";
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

        public static DataSet SelectforDownload(int HallId, string XmlEventDay)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_SelectForDownloadForHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("XmlHallSansDate", XmlEventDay);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static int GetHallReportFactorByCustomer_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_GetCustomerInfoForHall_Count";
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

        public static DataTable GetHallReportFactorByCustomer(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_GetCustomerInfoForHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetEncouragingMembership(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Discount_GetEncouragingMembership";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                               
                #endregion
            }
        }

        public static bool GetPosPaymentStatud(int IdOrderPayment)
        {
            bool Ispay = false;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.OrderPaymentByPosStatus";
                #region Command Parameters

                cmd.Parameters.AddWithValue("OrderPaymentId", IdOrderPayment);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Ispay = Convert.ToBoolean(DtData.Rows[0]["Ispay"]);
                    else
                        return false;
                }
                else return false;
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

       
    }


}