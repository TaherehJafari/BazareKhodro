using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_SiteInfo : System.Web.UI.Page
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
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSiteInfo.PageSize = e.CurrentPageSize;
        grdSiteInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = SiteInfo.GetCount(new object[] {});

        int Start = ((grdSiteInfo.PageIndex == 0 ? 1 : grdSiteInfo.PageIndex) * grdSiteInfo.PageSize) - grdSiteInfo.PageSize;
        int End = ((grdSiteInfo.PageIndex == 0 ? 1 : grdSiteInfo.PageIndex) * grdSiteInfo.PageSize);
        int Pages = totalPages % grdSiteInfo.PageSize == 0 ? totalPages / grdSiteInfo.PageSize : totalPages / grdSiteInfo.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdSiteInfo.DataSource = SiteInfo.SelectAll(Start + 1, End, new object[] { });
        grdSiteInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdSiteInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSiteInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdSiteInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSiteInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSiteInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SiteInfo.DeleteRow(Convert.ToInt32(grdSiteInfo.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SiteInfoAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = SiteInfo.DeleteRow(Convert.ToInt32(grdSiteInfo.DataKeys[row.RowIndex].Values[0]));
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
    #endregion

}