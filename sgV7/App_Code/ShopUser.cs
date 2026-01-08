using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class ShopUser
    {
        private static object updateStatusLock = new object();
        public static DataRow LevelUpgrade(int LevelID, int UserId, int PaymentId, string Description)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Level_Upgrade";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("LevelID", LevelID);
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

        public static DataTable UpgradeToLevel(int UserId, int ProductId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[User_UpperLevels]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            } 
        }
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            } 
        }

        public static DataTable SelectAll(int Id )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
  
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_Count";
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
        public static int GetCountForConfirmation(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.GetUserForApplyByAdmin_count";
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
        public static DataTable SelectAllConfirmation(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.GetUserForApplyByAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable InsertUserByConfirmAdmin(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.shopUser_Insert_byFormInfo";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static bool EmailIsValid(string Email)
                {
                    lock (updateStatusLock)
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandText = "Shop.ShopUser_EmailIsValid";

                        cmd.Parameters.AddWithValue("Email", Email);
                        DataTable DtData = Function.ExecuteSP(cmd);
                        if (DtData != null)
                        {
                            if (DtData.Rows.Count > 0)
                                return Convert.ToBoolean(DtData.Rows[0]["IsValid"]);
                        }
                        return false;
                    }
                }

         public static bool PrivateCodIsValid(string PrivateCod)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.ShopUser_PrivateCodeIsValid";

                 cmd.Parameters.AddWithValue("PrivateCod", PrivateCod);
                 DataTable DtData = Function.ExecuteSP(cmd);
                 if (DtData != null)
                 {
                     if (DtData.Rows.Count > 0)
                         return Convert.ToBoolean(DtData.Rows[0]["IsValid"]);
                 }
                 return false;
             }
         }

        public static DataTable updatePass(string OldPass, string newPass, int usrId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.shopuser_updatePass";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OldPass", OldPass);
                cmd.Parameters.AddWithValue("newPass", newPass);
                cmd.Parameters.AddWithValue("usrId", usrId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_SelectRowDetail";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectUser(string username, string password, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.shopUser_selectUser";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", username);
                cmd.Parameters.AddWithValue("Password", password);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(string Name, string LastName, string Password, int? ProvinceId, string Email, string Mobile, string Tell, 
            string Adress, string PostalCode, bool Active, DateTime CereatDate, string Description, Int16? IntroductionMehthod, 
            int? LevelId, string Xml, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_Register";
                #region Command Parameters
                // cmd.Parameters.AddWithValue("UserType", UserType);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);  
                cmd.Parameters.AddWithValue("Password", Password);
                cmd.Parameters.AddWithValue("ProvinceId", ProvinceId);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("Tell", Tell);
                cmd.Parameters.AddWithValue("Adress", Adress);
                cmd.Parameters.AddWithValue("PostalCode", PostalCode);
                cmd.Parameters.AddWithValue("Active", Active);
                cmd.Parameters.AddWithValue("CereatDate", CereatDate);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("IntroductionMehthod", IntroductionMehthod);
                cmd.Parameters.AddWithValue("LevelId", LevelId);
                cmd.Parameters.AddWithValue("Xml", Xml);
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

        public static DataRow CheckUserNam(string UserName)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.ShopUser_CheckUserName";
                #region Command Parameters
                // cmd.Parameters.AddWithValue("UserType", UserType);
                cmd.Parameters.AddWithValue("UserName", UserName);
             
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
                cmd.CommandText = "Shop.ShopUser_Delete";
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

        public static DataTable SelectUserProvice(int? userId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CustomDetail_SelectUserId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", userId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectName(int? userId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.customDetail_SelectName";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", userId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow ChangePassword(string UserName, string Password)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_ChangePassword";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", UserName);
                cmd.Parameters.AddWithValue("Password", Password);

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
        
        public static DataRow InsertCustomOrder(string Name, string LastName, int? ProvinceId, string Mobile, string Tell, string Adress, string PostalCode, 
            int? UserId, bool IsProfileInfo, int? PaymentId, int PaymentType, int? TransferId, DateTime PaymentDate, string PaymentNumber, Int64 Price, 
            Int64 PriceAll, Int64 RealPrice, int? DiscountId, string CusDescription)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderCustomer_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("DiscountId", DiscountId);
                cmd.Parameters.AddWithValue("RealPrice", RealPrice);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("ProvinceId", ProvinceId);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("Tell", Tell);
                cmd.Parameters.AddWithValue("Adress", Adress);
                cmd.Parameters.AddWithValue("PostalCode", PostalCode);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("IsProfileInfo", IsProfileInfo);
                cmd.Parameters.AddWithValue("PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("PaymentType", PaymentType);
                cmd.Parameters.AddWithValue("TransferId", TransferId);
                cmd.Parameters.AddWithValue("PaymentDate", PaymentDate);
                cmd.Parameters.AddWithValue("PaymentNumber", PaymentNumber);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("PriceAll", PriceAll);
                cmd.Parameters.AddWithValue("CusDescription", CusDescription);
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

        public static DataTable SelectUserType(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ShopUser_SelectUserType";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

       
    }
}
