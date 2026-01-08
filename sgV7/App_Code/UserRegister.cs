using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class UserRegister
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.UserAmlak_List";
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
                cmd.CommandText = "Amlak.UserAmlak_Count";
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
                cmd.CommandText = "Amlak.UserAmlak_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow InsertRow(int? UserType, string Name, string LastName, int? ProvinceId, string Email, string Mobile, string Tell, string Adress, string PostalCode, bool Active, DateTime CereatDate,string userName,string password, string Business, string ActiveType, string Website, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.UserRegister_Save";
                #region Command Parameters
                //cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("UserType", UserType);
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("LastName", LastName);
                cmd.Parameters.AddWithValue("ProvinceId", ProvinceId);
                cmd.Parameters.AddWithValue("Email", Email);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("Tell", Tell);
                cmd.Parameters.AddWithValue("Adress", Adress);
                cmd.Parameters.AddWithValue("PostalCode", PostalCode);
                cmd.Parameters.AddWithValue("Active", Active);
                cmd.Parameters.AddWithValue("CereatDate", CereatDate);
                cmd.Parameters.AddWithValue("UserName", userName);
                cmd.Parameters.AddWithValue("Password", password);
                cmd.Parameters.AddWithValue("Business", Business);
                cmd.Parameters.AddWithValue("ActiveType", ActiveType);
                cmd.Parameters.AddWithValue("Website", Website);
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
                cmd.CommandText = "Amlak.UserAmlak_Delete";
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

        public static DataTable SelectUser(string username, string password)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.UserRegister_SelectUser";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserName", username);
                cmd.Parameters.AddWithValue("Password", password);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
    }
}