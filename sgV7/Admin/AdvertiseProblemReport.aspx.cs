using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvertiseProblemReport : System.Web.UI.Page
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
        grdProblemList.PageSize = e.CurrentPageSize;
        grdProblemList.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = AdvReportProblem.GetCount(new object[] {  });
        int Start = ((grdProblemList.PageIndex == 0 ? 1 : grdProblemList.PageIndex) * grdProblemList.PageSize) - grdProblemList.PageSize;
        int End = ((grdProblemList.PageIndex == 0 ? 1 : grdProblemList.PageIndex) * grdProblemList.PageSize);
        int Pages = totalPages % grdProblemList.PageSize == 0 ? totalPages / grdProblemList.PageSize : totalPages / grdProblemList.PageSize + 1;
        custPager.TotalPages = Pages;
        grdProblemList.DataSource = AdvReportProblem.SelectAll(Start + 1, End, new object[] {  });
        grdProblemList.DataBind();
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
    protected void grdProblemList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProblemList.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdProblemList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdProblemList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdProblemList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    AdvReportProblem.DeleteRow(grdProblemList.DataKeys[i].Values[0].ToString());
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "CheckRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdvCheck('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = AdvReportProblem.DeleteRow(grdProblemList.DataKeys[row.RowIndex].Values[0].ToString());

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