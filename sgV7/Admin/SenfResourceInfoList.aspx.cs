using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfResourceInfoList : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            ddlType.DataSource = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumSenfType));
            ddlType.DataValueField = "Id";
            ddlType.DataTextField = "Desc";
            ddlType.DataBind();
            ddlType.Items.Insert(0, new ListItem("همه موارد", "-1"));
            Bindgrid(true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid(true);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfResourceInfo.ResourceInfoCount(new object[] { "Title", Function.GetNullString(txtTitle.Text),
            "Type",Function.GetIntegerValue(ddlType.SelectedItem.Value)});
        int Start = ((grdSenfToFetch.PageIndex == 0 ? 1 : grdSenfToFetch.PageIndex) * grdSenfToFetch.PageSize) - grdSenfToFetch.PageSize;
        int End = ((grdSenfToFetch.PageIndex == 0 ? 1 : grdSenfToFetch.PageIndex) * grdSenfToFetch.PageSize);
        int Pages = totalPages % grdSenfToFetch.PageSize == 0 ? totalPages / grdSenfToFetch.PageSize : totalPages / grdSenfToFetch.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSenfToFetch.DataSource = SenfResourceInfo.SelectAll(Start, End, new object[] { "Title", Function.GetNullString(txtTitle.Text),
            "Type",Function.GetIntegerValue(ddlType.SelectedItem.Value)});
        grdSenfToFetch.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }
    protected void grdSenfToFetch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
    }
    protected void grdSenfToFetch_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSenfToFetch.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSenfToFetch.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfResourceInfo.DeleteRow(Convert.ToInt32(grdSenfToFetch.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfInfoFetchAdd.aspx"), true);
        }
        else if (e.CommandName == "ShowDemo")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfFetchInfoDemo.aspx"), true);
        }
        else if (e.CommandName == "RowSetting")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfInfoFetchSetting.aspx"), true);
        }
        else if (e.CommandName == "AddField")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfAddFetchField.aspx"), true);
        }
        else if (e.CommandName == "SetSearch")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfDyFieldsAddToSearch.aspx"), true);
        }
        else if (e.CommandName == "AddDynField")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfAddDynamicFields.aspx"), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfResourceInfo.DeleteRow(Convert.ToInt32(grdSenfToFetch.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSenfToFetch.PageSize = e.CurrentPageSize;
        grdSenfToFetch.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid(false);
    }
}