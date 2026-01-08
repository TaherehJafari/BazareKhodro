
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for InstallmentPaymentManage
/// </summary>
namespace Portal
{
    public class InstallmentPayment
    {
        private static object updateStatusLock = new object();
        public static int InstallmentPaymentGetCount(int UserGroupAccessId)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPayment_ListCount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", UserGroupAccessId);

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
        public static DataTable InstallmentPayment_SelectAll(int? Start, int? End, int? HallAccessId, int? Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPayment_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", HallAccessId);
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InstallmentPaymentSave(int UserGroupAccessLevelId, int UserGroupId,int CountSelected, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPayment_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallAccessId", UserGroupAccessLevelId);
                cmd.Parameters.AddWithValue("UserGroupId", UserGroupId);
                cmd.Parameters.AddWithValue("CountSelected", CountSelected);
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
        public static DataRow InstallmentPaymentInfoSave(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPaymentInfo_Save";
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
        public static DataSet InstallmentPayment_SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPayment_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }
        public static DataTable InstallmentPaymentInfo_SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPaymentInfo_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.InstallmentPayment_Delete";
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

        public static DataTable InstallmentPayment_CancelInfo(int TicketId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CancelInstallmentPaymentInfo";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
              
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataSet Ticket_UpdateConfirmInstallPaymentStatus(int TicketId, Int16 ConfirmInstallPaymentStatus)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Ticket_UpdateConfirmInstallPaymentStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("ConfirmInstallPaymentStatus", ConfirmInstallPaymentStatus);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                
             
                #endregion
            }
        }
    }
}