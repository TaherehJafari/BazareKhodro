using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AdvSpecialField
/// </summary>
public class AdvSpecialField
{
    private static object updateStatusLock = new object();
    public static DataTable SpecialValuesSelectedList(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialValues_SelectedList]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion 
        }
    }
    public static DataTable SelectAllWithType()
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[adv].[SpecialField_SelectAll]";
            #region Command Parameters

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectSpecialFieldShow(int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialFieldShow_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataSet SelectRow(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.SpecialField_SelectRow";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSPSet(cmd);
            #endregion
        }
    }
    public static DataTable SelectSpecialFieldResult(int? CategoryId, int? ParentId, int SfParentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialFieldResult_Select]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("ParentId", ParentId);
            cmd.Parameters.AddWithValue("SfParentId", SfParentId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectList(string Title, int? CategoryId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialField_List]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow DeleteRow(int Id, bool? ForImageDel = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialField_Delete]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("ForImageDel", ForImageDel);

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
    public static DataRow UpdateNumber(int Id, Int16 Type)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialField_UpdateNumber]";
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
    public static DataRow InsertRow(string Title, short Type, int CreatBy, DateTime CreatDate, string category, bool ShowSearch, bool ShowTopPage, bool ShowListAdvertise, int ParentId, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.SpecialField_SaveSubGroup";

            #region Command Parameters
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("Type", Type);
            cmd.Parameters.AddWithValue("CategoryXml", category);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            cmd.Parameters.AddWithValue("ShowSearch", ShowSearch);
            cmd.Parameters.AddWithValue("ShowTopPage", ShowTopPage);
            cmd.Parameters.AddWithValue("ShowListAdvertise", ShowListAdvertise);
            cmd.Parameters.AddWithValue("ParentId", ParentId);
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
    public static DataTable SpecialField_SelectDependence(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.[SpecialField_SelectDependence]";
            #region Command Parameters

            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectSpecialFieldParentResult(int? CategoryIdP, int? CategoryIdC)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.SpecialFieldResult_Parent_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategoryIdP", CategoryIdP);
            cmd.Parameters.AddWithValue("CategoryIdC", CategoryIdC);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SpecialField_Result(int Id, int? CategoryId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[adv].[SpecialField_Result]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SpecialValues_Dependence_Admin(int DependenceId, int SpecialFieldId, int? CategoryId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialField_Dependence_Admin]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);
            cmd.Parameters.AddWithValue("SpecialFieldId", SpecialFieldId);
            cmd.Parameters.AddWithValue("CategoryId", CategoryId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow InsertRow(string Title, int CreatBy, DateTime CreatDate, int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialField_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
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

    public static DataTable SelectCategoryParam(Int32? SpecialFieldId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.CategoryParam_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("SpecialFieldId", SpecialFieldId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectSpecialValues(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialValues_Select]";
            #region Command Parameters
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataRow SpecialValuesDelete(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialValues_delete]";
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
    public static int SpecialValueGetCount(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialValue_Count]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@Id", Id);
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
    public static DataRow UpdateNumber(int Id, Int16 Type, int SpecialFieldId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[Adv].[SpecialValue_UpdateNumber]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Type", Type);
            cmd.Parameters.AddWithValue("SpecialFieldId", SpecialFieldId);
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
    public static DataRow SpecialValueSave(string Value, int DetailId, int? Id, string DependenceId, string Image, string DetailResualt, string Link)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.SpecialValue_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("DetailId", DetailId);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);
            cmd.Parameters.AddWithValue("Image", Image);
            cmd.Parameters.AddWithValue("Link", Link);
            cmd.Parameters.AddWithValue("DetailResualt", Function.GetNullString(DetailResualt));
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
    public static DataTable SelectSpecialValueDependence(int SpecialValueId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Adv.SpecialValueDependence_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("SpecialValueId", SpecialValueId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
}