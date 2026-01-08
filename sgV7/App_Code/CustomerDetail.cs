using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class CustomerDetail
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CustomerDetail_List";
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
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CustomerDetail_Count";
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

        public static DataTable SelectRowWithUserName(string UserName)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_SelectRowWithUserName";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", UserName);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

		public static DataTable SelectRow(int? Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CustomerDetail_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRowByUserId(int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.CustomerDetail_SelectByUserId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        

        public static DataRow InsertRow(string Name, string LastName, int? ProvinceId, string Email, string Mobile, string Tell, string Adress, string PostalCode, bool Active, DateTime CereatDate, string Description, DateTime? BrithDayDate,string NationalCode, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CustomerDetail_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Name",Name);
					cmd.Parameters.AddWithValue("LastName",LastName);
					cmd.Parameters.AddWithValue("ProvinceId",ProvinceId);
					cmd.Parameters.AddWithValue("Email",Email);
					cmd.Parameters.AddWithValue("Mobile",Mobile);
					cmd.Parameters.AddWithValue("Tell",Tell);
					cmd.Parameters.AddWithValue("Adress",Adress);
					cmd.Parameters.AddWithValue("PostalCode",PostalCode);
					cmd.Parameters.AddWithValue("Active",Active);
					cmd.Parameters.AddWithValue("CereatDate",CereatDate);
					cmd.Parameters.AddWithValue("Description",Description);
                    cmd.Parameters.AddWithValue("BrithDayDate", BrithDayDate);
                    cmd.Parameters.AddWithValue("NationalCode", NationalCode); 
                   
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
                cmd.CommandText = "Shop.CustomerDetail_Delete";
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

        
            public static DataTable SelectUserShopCustomer(int Id,int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.customerDetail_SelectUserShop";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
    }
}