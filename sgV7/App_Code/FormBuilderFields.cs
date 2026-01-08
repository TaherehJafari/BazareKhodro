using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FormBuilderFields
/// </summary>
public class FormBuilderFields
{
    private static object updateStatusLock = new object();

    public static DataRow DeleteRow(int Id, int IdForm)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("IdForm", IdForm);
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

    public static DataRow ChangeNumber(int Id, int IdForm,int ChangeNumber)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_ChangeNumber";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("IdForm", IdForm);
            cmd.Parameters.AddWithValue("ChangeNumber", ChangeNumber);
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
    public static DataRow EditNumber(int Id, int ChangeNumber)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FormBuilderFields_EditNumber";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("ChangeNumber", ChangeNumber);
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
    

    public static DataTable SelectDetailValue(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValue_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectGroupStatus(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderGroupStatus_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow UpdateNumber(int Id, Int16 Type, int IdForm)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_UpdateNumber";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Type", Type);
            cmd.Parameters.AddWithValue("IdForm", IdForm);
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


    public static DataRow UpdateNumberDetail(int Id, Int16 Type)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderDetailValues_UpdateNumber";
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
     
    public static DataTable SelectAll(string Title,int? formId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_List";
            #region Command Parameters

            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("formId", formId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectDependency(string ComponentId, int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFileds_SelectDependency";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ComponentId", ComponentId);
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectMultiList(int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_MultiList";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable Selectdependence(string ComponentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFileds_SelectAllDependence";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ComponentId", ComponentId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataRow InsertRow(string Title, string Desc, string PlaceHolder,string Class, short? LabelPlace, short? DescPlace, bool IsDependence,// int? Group,
        short Fieldtype, bool IsShow, bool IsHidden, bool IsRequired, bool IsUniq, bool Showmod, int CreatBy, DateTime CreatDate, int ParentId, Int16? RepeatColumn,bool ShowInBrief, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_SaveDetail";

            #region Command Parameters
            cmd.Parameters.AddWithValue("Label", Title);
            cmd.Parameters.AddWithValue("Description", Desc);
            cmd.Parameters.AddWithValue("PlaceHolder", PlaceHolder);
            cmd.Parameters.AddWithValue("LabelPlace", LabelPlace);
            cmd.Parameters.AddWithValue("DescPlace", DescPlace);
            cmd.Parameters.AddWithValue("IsDependence", IsDependence);
          //  cmd.Parameters.AddWithValue("GroupComponentId", Group);
            cmd.Parameters.AddWithValue("Type", Fieldtype);
            cmd.Parameters.AddWithValue("IsShow", IsShow);
            cmd.Parameters.AddWithValue("Class", Class);
            cmd.Parameters.AddWithValue("IsHidden", IsHidden);
            cmd.Parameters.AddWithValue("IsRequired", IsRequired);
            cmd.Parameters.AddWithValue("IsUniq", IsUniq);
            cmd.Parameters.AddWithValue("ShowMod", Showmod);
            cmd.Parameters.AddWithValue("CreatBy", CreatBy);
            cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            cmd.Parameters.AddWithValue("ParentId", ParentId);
            cmd.Parameters.AddWithValue("RepeatColumn", RepeatColumn);
            cmd.Parameters.AddWithValue("ShowInBrief", ShowInBrief);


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

    public static DataRow InsertRow(string Title, int CreatBy, DateTime CreatDate, int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_Save";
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

    public static DataTable SelectAllDetailValues(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValues_SelectOne";
          
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable DetailValues_SelectAll(int? Start, int? End, int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValues_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("Id", Id);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
   
    public static int DetailValue_GetCount(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValues_Count";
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
    
    public static DataTable GroupStatus_SelectAll(int? Start, int? End, int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderGroupStatus_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            cmd.Parameters.AddWithValue("Id", Id);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int GroupStatus_GetCount(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FB_FormBuilderGroupStatus_Count";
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

    public static DataRow DetailValue_delete(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValues_delete";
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
    public static DataRow GroupStatus_delete(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderGroupStatus_delete";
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

    public static DataRow DetailValue_Save(string Value, int DetailId, int? Id, string DependenceId, int? HideValue=null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderValue_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("DetailId", DetailId);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);
            cmd.Parameters.AddWithValue("HideValue", HideValue);

            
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
    
    public static DataRow GroupSHowStatus_Save(Boolean Value, int DetailId, int? Id, string DependenceId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderGroup_ShowStatus";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("DetailId", DetailId);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);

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
    
    public static DataTable SelectFormParam(Int32? FBFieldsId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderParam_Select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FBFieldsId", FBFieldsId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    
    public static DataTable SelectAllWithType(int? FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_SelectALL";
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);           
        }
    }
    public static DataTable SelectALLGroup(int FBFieldsId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_SelectALLGroup";

            #region Command Parameters
            cmd.Parameters.AddWithValue("FieldsId", FBFieldsId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow UpdateGroup(int Id, int GroupId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_UpdateGroup";
            #region Command Parameters

            cmd.Parameters.AddWithValue("GroupId", GroupId);
            cmd.Parameters.AddWithValue("FieldsId", Id);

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

    public static DataTable DetailValuesForm_SelectAll(int? Id, int? FormId, string DependenceId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderDetailValues_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GroupStatus_select(string Id, int? FormId, int? DependenceId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderGroupStatus_select";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DependenceId", DependenceId);
            cmd.Parameters.AddWithValue("FormId", FormId);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataRow UpdateDefaultValue(int Id, short DefaultType, string DefaultValue)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_UpdateDefaultValue";
            #region Command Parameters

            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("DefaultType", DefaultType);
            cmd.Parameters.AddWithValue("DefaultValue", DefaultValue);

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

    public static int GetLevelProvinc(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_GetLevelpRrovince";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@Id", Id);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Function.GetNotNullIntegerValue(DtData.Rows[0]["Level"]);
                else
                    return 0;
            }
            else
                return 0;
        }
    }
    public static int GetLevelcategory(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.FB_FormBuilderFields_GetLevelcategory";
            #region Command Parameters
            cmd.Parameters.AddWithValue("@Id", Id);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["Level"]);
                else
                    return 0;
            }
            else
                return 0;
        }
    }

    public static DataTable SelectLevelValprovinc(int level, int? parentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_GetLevelVal";

            #region Command Parameters
            cmd.Parameters.AddWithValue("level", level);
            cmd.Parameters.AddWithValue("parentId", parentId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectLevelValCategory(int level, int? parentId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.FB_FormBuilderFields_GetLevelVal";

            #region Command Parameters
            cmd.Parameters.AddWithValue("level", level);
            cmd.Parameters.AddWithValue("parentId", parentId);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectValueParentsProvinc(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Fb_FormBuildeFields_GetValueParents";

            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable SelectValueParentsCategory(int level, int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.Fb_FormBuildeFields_GetValueParents";

            #region Command Parameters
            cmd.Parameters.AddWithValue("level", level);
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    
}