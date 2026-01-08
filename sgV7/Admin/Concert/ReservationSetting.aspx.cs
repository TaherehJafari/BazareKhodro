using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_RegistrationSetting : System.Web.UI.Page
{
    public int EditID
    {
        get
        {
            if (ViewState["EditID"] != null)
                return (int)ViewState["EditID"];
            else
                return 0;
        }
        set
        {
            ViewState["EditID"] = value;
        }
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx", true);
         
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumReservationField));
        if (!IsPostBack)
        {
            ddlFieldsName.DataSource = dtFields;
            ddlFieldsName.DataValueField = "Id";
            ddlFieldsName.DataTextField = "Desc";
            ddlFieldsName.DataBind();
            int i = 0;
            foreach (DataRow row in dtFields.Rows)
            {
                ddlFieldsName.Items.FindByValue(row["Id"].ToString()).Attributes.Add("data-default", row["Value"].ToString());
                HttpContext.Current.Session.Add("attr" + i++, row["Value"]);
            }
            
            txtShowText.Attributes.Add("placeholder", ddlFieldsName.SelectedItem.Text);
            Bindgrid();

            ScriptManager.RegisterStartupScript(this, typeof(Page), "SetFields", "SetChanges();", true);
        }
        else
        {
            int i = 0;
            foreach (DataRow row in dtFields.Rows)
            {
                ddlFieldsName.Items[i].Attributes["data-default"] = HttpContext.Current.Session["attr" + i].ToString();
                i++;
            }
        }
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        btnAdd.Visible = true;
        btnEditItem.Visible = btnCancel.Visible = false;
        EditID = 0;
        chkRequired.Checked = false;
        txtShowText.Text = "";
        txtDisplayOrder.Text = "";
        ddlFieldsName.SelectedIndex =  0;
        txtDescription.Text = "";
        ScriptManager.RegisterStartupScript(this, typeof(Page), "SetFields", "SetChanges();", true);
        Bindgrid();
    }

    protected void btnEditItem_Click(object sender, EventArgs e)
    {
       
        object[] strParams = new object[] { "Id", EditID , "OrderNumber",txtDisplayOrder.Text };
       
        DataRow Dr_Save = ReservationSetting.InsertRow(Convert.ToInt16(ddlFieldsName.SelectedItem.Value), chkRequired.Checked,  txtShowText.Text,"",txtDescription.Text, strParams);
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("RefreshPage()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ویرایش رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ویرایش رکورد با مشکل مواجه شده است"), true);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        btnRefresh_Click(null, null);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        var FieldName = ((EnumHelper.EnumReservationField)(Convert.ToInt16(ddlFieldsName.SelectedItem.Value))).ToString();
        //string FieldName = "";
        //switch (UserType)
        //{
        //    case EnumHelper.EnumReservationField.Name:
        //        FieldName = EnumHelper.EnumReservationField.Name.ToString();
        //        break;
            
        //}

        DataRow Dr_Save = ReservationSetting.InsertRow(Convert.ToInt16(ddlFieldsName.SelectedItem.Value), chkRequired.Checked,  txtShowText.Text, FieldName,txtDescription.Text,new  object[] { "OrderNumber",txtDisplayOrder.Text });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("RefreshPage()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void grdRegSetting_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdRegSetting.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdRegSetting.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    ReservationSetting.DeleteRow(Convert.ToInt32(grdRegSetting.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "EditRow")
        {
            EditID = Convert.ToInt32(e.CommandArgument);
            DataTable dtEdit = ReservationSetting.SelectAll(null, null, new object[] { "Id", EditID });
            txtShowText.Text = dtEdit.Rows[0]["UserShownText"].ToString();
            ddlFieldsName.SelectedValue = dtEdit.Rows[0]["FieldId"].ToString();
            chkRequired.Checked = Convert.ToBoolean(dtEdit.Rows[0]["IsMandatory"].ToString());
            txtDisplayOrder.Text = dtEdit.Rows[0]["OrderNumber"].ToString();
            txtDescription.Text = dtEdit.Rows[0]["Description"].ToString();

            btnAdd.Visible = false;
            btnEditItem.Visible = btnCancel.Visible = true;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "SetFields", "SetChanges();", true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = ReservationSetting.DeleteRow(Convert.ToInt32(grdRegSetting.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    if (Dr_Delete["Msg"].ToString().Contains("UnhandelError"))
                        Message = "خطا : حذف انجام نشد";
                    else
                        Message = Dr_Delete["Msg"].ToString();
                }
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }

    protected void grdRegSetting_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRegSetting.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdRegSetting.PageSize = e.CurrentPageSize;
        grdRegSetting.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = ReservationSetting.GetCount();

        int Start = ((grdRegSetting.PageIndex == 0 ? 1 : grdRegSetting.PageIndex) * grdRegSetting.PageSize) - grdRegSetting.PageSize;
        int End = ((grdRegSetting.PageIndex == 0 ? 1 : grdRegSetting.PageIndex) * grdRegSetting.PageSize);
        int Pages = totalPages % grdRegSetting.PageSize == 0 ? totalPages / grdRegSetting.PageSize : totalPages / grdRegSetting.PageSize + 1;
        custPager.TotalPages = Pages;
        grdRegSetting.DataSource = ReservationSetting.SelectAll(Start + 1, End);
        grdRegSetting.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void grdRegSetting_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblField = e.Row.FindControl("lblField") as Label;
            HiddenField hfType = e.Row.FindControl("hfType") as HiddenField;
            Int16 fID = Convert.ToInt16(lblField.Text);
            lblField.Text = EnumHelper.GetEnumDescription(typeof(EnumHelper.EnumReservationField), ((EnumHelper.EnumReservationField)fID).ToString());
            //if (fID == Convert.ToInt16(EnumHelper.EnumRegisterField.UserName))
            //    lblField.Text = lblField.Text + "-" + EnumHelper.GetEnumDescription(typeof(EnumHelper.EnumUserType), ((EnumHelper.EnumUserType)Convert.ToInt16(hfType.Value)).ToString());
            //else if (fID == Convert.ToInt16(EnumHelper.EnumRegisterField.Password))
            //    lblField.Text = lblField.Text + "-" + EnumHelper.GetEnumDescription(typeof(EnumHelper.EnumPasswordType), ((EnumHelper.EnumPasswordType)Convert.ToInt16(hfType.Value)).ToString());

           // Label lblFLevel = e.Row.FindControl("lblFieldLevel") as Label;
           // lblFLevel.Text = EnumHelper.GetEnumDescription(typeof(EnumHelper.EnumRegistrationLevel), ((EnumHelper.EnumRegistrationLevel)Convert.ToInt16(lblFLevel.Text)).ToString());
        }
    }

    static public int GetColumnIndexByHeaderText(GridView aGridView, String ColumnText)
    {
        TableCell Cell;
        for (int Index = 0; Index < aGridView.HeaderRow.Cells.Count; Index++)
        {
            Cell = aGridView.HeaderRow.Cells[Index];
            if (Cell.Text.ToString() == ColumnText)
                return Index;
        }
        return -1;
    }
}