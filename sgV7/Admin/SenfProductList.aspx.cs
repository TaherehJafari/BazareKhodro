using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfProductList : System.Web.UI.Page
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
            Bindgrid(true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid(true);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfProducerProduct.ProductCount(new object[] { "StoreTitle", Function.GetNullString(txtTitle.Text),
            "Status",Function.GetIntegerValue(ddlStatus.SelectedItem.Value)});
        int Start = ((grdProductList.PageIndex == 0 ? 1 : grdProductList.PageIndex) * grdProductList.PageSize) - grdProductList.PageSize;
        int End = ((grdProductList.PageIndex == 0 ? 1 : grdProductList.PageIndex) * grdProductList.PageSize);
        int Pages = totalPages % grdProductList.PageSize == 0 ? totalPages / grdProductList.PageSize : totalPages / grdProductList.PageSize + 1;
        custPager.TotalPages = Pages;
        grdProductList.DataSource = SenfProducerProduct.SelectAll(Start, End, new object[] { "StoreTitle", Function.GetNullString(txtTitle.Text),
            "Status",Function.GetIntegerValue(ddlStatus.SelectedItem.Value)});
        grdProductList.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }
    protected void grdProductList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProductList.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdProductList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdProductList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdProductList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfProducerProduct.DeleteRow(Convert.ToInt32(grdProductList.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SenfProductAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfProducerProduct.DeleteRow(Convert.ToInt32(grdProductList.DataKeys[row.RowIndex].Values[0]));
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
        if (e.CommandName == "AcceptRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfProducerProduct.SetStatus(Convert.ToInt32(grdProductList.DataKeys[row.RowIndex].Values[0]), 1);
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : تایید انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : تایید انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        if (e.CommandName == "DenyRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfProducerProduct.SetStatus(Convert.ToInt32(grdProductList.DataKeys[row.RowIndex].Values[0]), 0);
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : عدم تایید انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : عدم تایید انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdProductList.PageSize = e.CurrentPageSize;
        grdProductList.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = String.Empty;
        ddlStatus.SelectedValue = "2";
        Bindgrid(true);
    }
    protected string GetStatus(int State)
    {
        if (State == 0)
            return "تایید نشده";
        else if (State == 1)
            return "تایید شده";
        else if (State == 2)
            return "در حال بررسی";
        else
            return string.Empty;
    }
}