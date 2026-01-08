using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductOff
/// </summary>
namespace Portal
{
    public class ProductOff
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOff_List";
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
                cmd.CommandText = "Shop.ProductOff_Count";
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

        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOff_Delete";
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

        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOff_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(string Title, bool IsShow, bool ShowIndex, int? CreatBy, DateTime CreatDate, string Value, short? Type, DateTime StartDate, DateTime EndDate, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOff_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("IsShow", IsShow);
                cmd.Parameters.AddWithValue("ShowIndex", ShowIndex);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("EndDate", EndDate);
                cmd.Parameters.AddWithValue("StartDate", StartDate);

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

        public static DataTable ProductOffDetailList(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffDetail_List";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow ProductOffDetailInsertRow(short? Type, int ProductOff, int? CreatBy,  int? CategoriId, string Productsxml, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffDetail_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("ProductOff", ProductOff);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CategoriId", CategoriId);
                cmd.Parameters.AddWithValue("Productsxml", Productsxml);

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

        public static DataRow ProductOffTimerInsertRow(int ProductOff, int? CreatBy, int? ProductId, string Productsxml, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffTimer_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductOff", ProductOff);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("Productsxml", Productsxml);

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

        public static DataTable ProductOffTimerList(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffTimer_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int ProductOffTimerCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffTimer_Count";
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

        public static DataTable ProductOffTimerListClient(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductOffTimer_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    }
        
}