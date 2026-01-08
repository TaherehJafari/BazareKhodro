using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AdvType
/// </summary>
public class AdvType
{
    private static object updateStatusLock = new object();

    public static DataTable SelectAll(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand(); 
            cmd.CommandText = "Adv.S_AType_Select";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable ParamSelectAll(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand(); 
            cmd.CommandText = "Adv.S_ATypeParam_Select";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable Delete(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.S_AType_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable Save(string Name, string Value, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.S_AType_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Name", Name);
            cmd.Parameters.AddWithValue("Value", Value);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static void DeleteImage(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.S_AType_DeleteImage";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            Function.ExecuteSP(cmd);
            #endregion
        }
    }
}