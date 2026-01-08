using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for FormBuilder
/// </summary>
public class FormPrice
{
    private static object updateStatusLock = new object();


    public static DataRow InsertRow(int FormId, string Description, string formula, int? FormBuilderInfoId,int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_Insert";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("formula", formula);
            cmd.Parameters.AddWithValue("FormBuilderInfoId", FormBuilderInfoId);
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



    public static void Delete(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
           
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);

          
        }
    }


    public static DataSet SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSPSet(cmd);
            #endregion
        }
    }


    public static DataTable SelectAll(int FormId, int? FormBuilderInfoId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("FormBuilderInfoId", FormBuilderInfoId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectAll(int FormId, string Data, int? FormPriceId = null, int? FormBuilderInfoId=null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_SelectPrice";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Data", Data);
            cmd.Parameters.AddWithValue("FormPriceId", FormPriceId);
            cmd.Parameters.AddWithValue("FormBuilderInfoId", FormBuilderInfoId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectAll(int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormPrice_SelectbyForm";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


}