using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FormBuilderQuestion
/// </summary>
public class FormBuilderQuestion
{

    private static object updateStatusLock = new object();
    public static DataRow InsertRow(int FormBuilderInfoId, string Text, int AdminId, int IdParent,int? Form_TypeSendId=null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.FormBuilderQuestion_save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormBuilderInfoId", FormBuilderInfoId);
            cmd.Parameters.AddWithValue("Text", Text);
            cmd.Parameters.AddWithValue("AdminId", AdminId);
            cmd.Parameters.AddWithValue("IdParent", IdParent);
            cmd.Parameters.AddWithValue("Form_TypeSendId", Form_TypeSendId);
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

    public static DataTable SelectAll(int? Start, int? End,int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormBuilderQuestion_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}
    