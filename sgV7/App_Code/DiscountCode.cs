using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DiscountCode
/// </summary>
public class DiscountCode
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow UpdateRow(int Id, Int16 Type)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_UpdateRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Type", Type);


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

    public static DataTable SelectCategoryParam(Int32? DiscountId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountParam_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("DiscountId", DiscountId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_Count";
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

    public static DataTable GetDynamicCod()
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_CreateNew";
            #region Command Parameters

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable CheckForApply(string Code, int UserId, Int64 FactorPrice)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_CheckForApply";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Code", Code);
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("FactorPrice", FactorPrice);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow InsertRow(string Code, string Type, string Value, string CategorieId, bool Prerequisite, string PrerequisitePrice, string StartDate,
        string EndDate, int? MaxCount, bool OnceEachCustomer, bool IsShow, string Description,  int? CreatBy, DateTime CreatDate, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.DiscountCode_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Code", Code);
            cmd.Parameters.AddWithValue("Type", Type);
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("CategoryXml", CategorieId);
            cmd.Parameters.AddWithValue("Prerequisite", Prerequisite);
            cmd.Parameters.AddWithValue("PrerequisitePrice", PrerequisitePrice);
            cmd.Parameters.AddWithValue("StartDate", StartDate);
            cmd.Parameters.AddWithValue("EndDate", EndDate);
            cmd.Parameters.AddWithValue("MaxCount", MaxCount);
            cmd.Parameters.AddWithValue("OnceEachCustomer", OnceEachCustomer);
            cmd.Parameters.AddWithValue("IsShow", IsShow);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
          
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
            cmd.CommandText = "Shop.DiscountCode_Delete";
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
}