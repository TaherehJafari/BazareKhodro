using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class User
    {
        private static object updateStatusLock = new object();

        public static DataTable SelectOneFormAdmin( params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.User_SelectOneFormAdmin";
                #region Command Parameters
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
                cmd.CommandText = "User_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataSet SelectAllForManager(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.User_List_ForManager";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataTable SelectUser(string Username, string Pasword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", Username);
                cmd.Parameters.AddWithValue("Password", Pasword);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectRow(int? Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow SaveBaner(int Id, int BanerSize, string MarketerBaner, params object[] Parameters)
        {
            lock(updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SP_User_SaveBaner";
                #region Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("BanerSize", BanerSize);
                cmd.Parameters.AddWithValue("MarketerBaner", MarketerBaner);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion Parameters
                DataTable dtData = Function.ExecuteSP(cmd);

                if(dtData != null)
                {
                    if (dtData.Rows.Count > 0)
                        return dtData.Rows[0];
                    else
                        return null;
                }
                else return null;
            }
        }

        public static DataRow InsertRow(string UserName, string Password, string Name, string LastName, bool Active, int IdParent, string Mobile, 
            string CompanyName, string CompanyLogo, string UserTypeId,bool IsMan, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", UserName);
                cmd.Parameters.AddWithValue("Password", Password);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("Active", Active);
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("CompanyName", CompanyName);
                cmd.Parameters.AddWithValue("CompanyLogo", CompanyLogo);
                cmd.Parameters.AddWithValue("UserTypeId", UserTypeId);
                cmd.Parameters.AddWithValue("IsMan", IsMan); 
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


        public static DataRow UpdatePassword( string NPassword, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "User_UpdatePass";
                #region Command Parameters
                cmd.Parameters.AddWithValue("NPassword", NPassword);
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
                cmd.CommandText = "User_Delete";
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

        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Users_Count";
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

        public static int GetCountForManager(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.User_List_ForManager_Count";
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

    }
}