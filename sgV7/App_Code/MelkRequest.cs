using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class MelkRequest
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertRow(int UserId, int? provinceId, string regionId, int? MelkType, string AssignmentTypeId_fk, int? AgeId_fk, int? NumberBedroomId_fk, decimal meter, double? LowPricemortgage, double? HighPricemortgage, double? LowPriceRent, double? HighPriceRent, double? LowPriceAll, double? HighPriceAll, int? UnitPricemortgage, int? UnitPriceRent, int? UnitPriceAll, DateTime date,int status, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("provinceId", provinceId);
                cmd.Parameters.AddWithValue("RegionId", regionId);
                cmd.Parameters.AddWithValue("MelkType_Id", MelkType);
                cmd.Parameters.AddWithValue("AssignmentTypeId_fk", AssignmentTypeId_fk);
                cmd.Parameters.AddWithValue("AgeId_fk", AgeId_fk);
                cmd.Parameters.AddWithValue("NumberBedroomId_fk", NumberBedroomId_fk);
                cmd.Parameters.AddWithValue("Meter", meter);
                cmd.Parameters.AddWithValue("LowPricemortgage", LowPricemortgage);
                cmd.Parameters.AddWithValue("highPricemortgage", HighPricemortgage);
                cmd.Parameters.AddWithValue("LowPriceRent", LowPriceRent);
                cmd.Parameters.AddWithValue("highPriceRent", HighPriceRent);
                cmd.Parameters.AddWithValue("LowPriceAll", LowPriceAll);
                cmd.Parameters.AddWithValue("highPriceAll", HighPriceAll);
               // cmd.Parameters.AddWithValue("Description", Description);
               // cmd.Parameters.AddWithValue("UnitLowPricemortgage", UnitLowPricemortgage);
                cmd.Parameters.AddWithValue("UnitPricemortgage", UnitPricemortgage);
               // cmd.Parameters.AddWithValue("UnitLowPriceRent", UnitLowPriceRent);
                cmd.Parameters.AddWithValue("UnitPriceRent", UnitPriceRent);
                cmd.Parameters.AddWithValue("UnitPriceAll", UnitPriceAll);
               // cmd.Parameters.AddWithValue("UnithighPriceAll", UnitHighPriceAll);
                cmd.Parameters.AddWithValue("CreateDate", date);
                cmd.Parameters.AddWithValue("Status", status);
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
      
        public static DataTable SelectRow(int userId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("userId", userId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable Selectone(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_SelectOne";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_Delete";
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
                cmd.CommandText = "Amlak.MelkRequest_Count";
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

        public static DataRow UpdateShow(int status, int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkRequest_UpdateStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Status", status);
                cmd.Parameters.AddWithValue("Id", Id);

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
    } 
}