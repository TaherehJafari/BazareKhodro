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
public class FormBuilder
{
    private static object updateStatusLock = new object();

    public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectAll(bool? FormPayment, bool? ShowIndex)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormPayment", FormPayment);
            cmd.Parameters.AddWithValue("ShowIndex ", ShowIndex );

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }





    public static int GetCount(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_Count";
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
            cmd.CommandText = "FB_FormBuilder_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataRow InsertRow(string Title, string Description, short LabelPlace, short DescPlace, string Class, bool IsShow, Int16? RepeatColumn, bool IsAccess, bool Editable, bool IsShowIndex, int CreatBy, DateTime CreatDate, Int16 FormType,bool IsQuestionForm, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("Description", Description);
            cmd.Parameters.AddWithValue("LabelPlace", LabelPlace);
            cmd.Parameters.AddWithValue("DescPlace", DescPlace);
            cmd.Parameters.AddWithValue("Class", Class);
            cmd.Parameters.AddWithValue("IsShow", IsShow);
            cmd.Parameters.AddWithValue("RepeatColumn", RepeatColumn);
            cmd.Parameters.AddWithValue("IsAccess", IsAccess);
            cmd.Parameters.AddWithValue("Editable", Editable);
            cmd.Parameters.AddWithValue("IsShowIndex", IsShowIndex);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            cmd.Parameters.AddWithValue("FormType", FormType);
            cmd.Parameters.AddWithValue("IsQuestionForm", IsQuestionForm);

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
            cmd.CommandText = "FB_FormBuilder_Delete";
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



    public static DataRow UpdateField(int Id,int Idfrorm)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_UpdateField";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Idfrorm", Idfrorm);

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

    public static DataTable SelectData(int? FormId, bool? IsShowIndex)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilder_SelectData";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("IsShowIndex", IsShowIndex);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable ExportToExcel(int FormId,int? Start,int? End)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_ExportExel";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataSet SelectFields(int? FormId, string ComponentId, bool? ShowAdminSearch=null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFileds_SelectUser";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("ComponentId", ComponentId);
            cmd.Parameters.AddWithValue("ShowAdminSearch", ShowAdminSearch);


            return Function.ExecuteSPSet(cmd);
            #endregion
        }
    }
    public static DataTable SelectFieldsAdmin(int? FormId, string ComponentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFileds_SelectAdmin";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("ComponentId", ComponentId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
   
}