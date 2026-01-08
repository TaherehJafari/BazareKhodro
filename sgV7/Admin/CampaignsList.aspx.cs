using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CampaignsList : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {

            }

            Bindgrid(false);
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdCampagin.PageSize = e.CurrentPageSize;
        grdCampagin.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Campaign.GetCount(new object[] { "Name", txtTitle.Text });
        int Start = ((grdCampagin.PageIndex == 0 ? 1 : grdCampagin.PageIndex) * grdCampagin.PageSize) - grdCampagin.PageSize;
        int End = ((grdCampagin.PageIndex == 0 ? 1 : grdCampagin.PageIndex) * grdCampagin.PageSize);
        int Pages = totalPages % grdCampagin.PageSize == 0 ? totalPages / grdCampagin.PageSize : totalPages / grdCampagin.PageSize + 1;
        custPager.TotalPages = Pages;
        grdCampagin.DataSource = Campaign.SelectAll(Start + 1, End, new object[] { "Name", txtTitle.Text });
        grdCampagin.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdCampagin_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCampagin.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdCampagin_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdCampagin.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdCampagin.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Campaign.DeleteRow(grdCampagin.DataKeys[i].Values[0].ToString());
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if(e.CommandName == "ShowAnnualChart")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "CampaignBenefitChart.aspx"), true);
        }
        if(e.CommandName == "ShowMembers")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "CampaignPieChart.aspx"), true);
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "CampaignAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = Campaign.DeleteRow(grdCampagin.DataKeys[row.RowIndex].Values[0].ToString());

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
}