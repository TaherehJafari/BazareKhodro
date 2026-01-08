using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class BankInfo
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
         


        public static DataTable SelectAll(Int16 TypePayment)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_ListPayment";
                #region Command Parameters
                cmd.Parameters.AddWithValue("TypePayment", TypePayment);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_Count";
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


		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }






        public static DataTable SelectRowByField(int PaymentId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_SelectByField";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow Update(string Payment, bool Active, string Description, int PaymentId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Payment_Update";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Payment", Payment);
                cmd.Parameters.AddWithValue("Active", Active);
                cmd.Parameters.AddWithValue("Description", Description);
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






 public static DataRow InsertRow(short BankId,string AccountNumber,string CardNumber,string PinCode,string Password,string Terminal,string Owner, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("BankId",BankId);
					cmd.Parameters.AddWithValue("AccountNumber",AccountNumber);
					cmd.Parameters.AddWithValue("CardNumber",CardNumber);
					cmd.Parameters.AddWithValue("PinCode",PinCode);
					cmd.Parameters.AddWithValue("Password",Password);
					cmd.Parameters.AddWithValue("Terminal",Terminal);
                    cmd.Parameters.AddWithValue("Owner", Owner);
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

        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_Delete";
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

        public static DataTable SelectPayment(int TypeId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BankInfo_Payment";
                cmd.Parameters.AddWithValue("Type", TypeId);
                #region Command Parameters
   
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
       

    }
}