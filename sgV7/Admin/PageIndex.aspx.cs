using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_PageIndex : System.Web.UI.Page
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
        grdPageIndex.PageSize = e.CurrentPageSize;
        grdPageIndex.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = PageIndex.GetCount(new object[] {});

        int Start = ((grdPageIndex.PageIndex == 0 ? 1 : grdPageIndex.PageIndex) * grdPageIndex.PageSize) - grdPageIndex.PageSize;
        int End = ((grdPageIndex.PageIndex == 0 ? 1 : grdPageIndex.PageIndex) * grdPageIndex.PageSize);
        int Pages = totalPages % grdPageIndex.PageSize == 0 ? totalPages / grdPageIndex.PageSize : totalPages / grdPageIndex.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdPageIndex.DataSource = PageIndex.SelectAll(Start + 1, End, new object[] { });
        grdPageIndex.DataBind();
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
    protected void grdPageIndex_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPageIndex.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdPageIndex_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPageIndex.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPageIndex.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    PageIndex.DeleteRow(Convert.ToInt32(grdPageIndex.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.PageIndex.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPageIndex('{0}','{1}')", e.CommandArgument, grdPageIndex.DataKeys[row.RowIndex].Values[1]), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = PageIndex.DeleteRow(Convert.ToInt32(grdPageIndex.DataKeys[row.RowIndex].Values[0]));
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