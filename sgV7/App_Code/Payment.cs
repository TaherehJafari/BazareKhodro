using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Payment
    {
         private static object updateStatusLock = new object();
        //public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Shop.Payment_List";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Start", Start);
        //        cmd.Parameters.AddWithValue("End", End);
        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Payment_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectBank(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Bank_Type_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("type", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
            public static DataTable SelectBank()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SelectBankPayment_List";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }









            public static DataTable SelectByField(int PaymentId)
            {
                lock (updateStatusLock)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "Shop.BankInfo_SelectByField";
                    #region Command Parameters
                    cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                    return Function.ExecuteSP(cmd);
                    #endregion
                }
            }


            public static DataRow InsertRow(short TypePayment, short? BankId, string UserName, string Password, string Value, params object[] Parameters)
            {
                lock (updateStatusLock)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "Shop.Payment_Save";
                    #region Command Parameters
                    cmd.Parameters.AddWithValue("TypePayment", TypePayment);
                    cmd.Parameters.AddWithValue("BankId", BankId);
                    cmd.Parameters.AddWithValue("UserName", UserName);
                    cmd.Parameters.AddWithValue("Password", Password);
                    cmd.Parameters.AddWithValue("Value", Value);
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
        public static DataRow InsertpaymentOrder(int? PaymentId, int PaymentType, DateTime PaymentDate, string PaymentNumber, int Price, int ordId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.payment_SaveForOrder";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", ordId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PaymentType", PaymentType);
                cmd.Parameters.AddWithValue("PaymentDate", PaymentDate);
                cmd.Parameters.AddWithValue("PaymentNumber", PaymentNumber);
                cmd.Parameters.AddWithValue("Price", Price > 0 ? Price : 0);
                cmd.Parameters.AddWithValue("UserId", UserId);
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

//public static DataRow DeleteRow(int Id, params object[] Parameters)
//        {
//            lock (updateStatusLock)
//            {
//                SqlCommand cmd = new SqlCommand();
//                cmd.CommandText = "Shop.Payment_Delete";
//                #region Command Parameters
//                cmd.Parameters.AddWithValue("Id", Id);
//                Function.SetCommandParameters(ref cmd, Parameters);
//                #endregion
//                DataTable DtData = Function.ExecuteSP(cmd);
//               if (DtData != null)
//                {
//                    if (DtData.Rows.Count > 0)
//                        return DtData.Rows[0];
//                    else
//                        return null;
//                }
//                else return null;
//            }
//        }

      
    }
}