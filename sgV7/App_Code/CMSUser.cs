using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

/// <summary>
/// Summary description for CMSUser
/// </summary>
public class CMSUser
{
    private static object updateStatusLock = new object();
    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "ShopUser_List";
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
            cmd.CommandText = "ShopUser_Count";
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

    public static bool EmailIsValid(string Email)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "ShopUser_EmailIsValid";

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

    public static DataTable updatePass(string OldPass, string newPass, int usrId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "shopuser_updatePass";
            #region Command Parameters
            cmd.Parameters.AddWithValue("OldPass", OldPass);
            cmd.Parameters.AddWithValue("newPass", newPass);
            cmd.Parameters.AddWithValue("usrId", usrId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "ShopUser_SelectRowDetail";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectUser(string username, string password)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "shopUser_selectUser";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserName", username);
            cmd.Parameters.AddWithValue("Password", password);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow InsertRow(string Name, string LastName, string Password, int ProvinceId, string Email, string Mobile, string Tell, string Adress, string PostalCode, bool Active, DateTime CereatDate, string Description, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "ShopUser_Register";
            #region Command Parameters
            // cmd.Parameters.AddWithValue("UserType", UserType);
            cmd.Parameters.AddWithValue("Name", Name);
            cmd.Parameters.AddWithValue("LastName", LastName);
            //cmd.Parameters.AddWithValue("UserName",UserName);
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
            cmd.CommandText = "ShopUser_Delete";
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
            cmd.CommandText = "CustomDetail_SelectUserId";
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
            cmd.CommandText = "customDetail_SelectName";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", userId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

   
    public static DataTable SelectUserType(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "ShopUser_SelectUserType";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

       
}