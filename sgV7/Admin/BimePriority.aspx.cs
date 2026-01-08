using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_BimePriority : System.Web.UI.Page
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
        grdBimePriority.PageSize = e.CurrentPageSize;
        grdBimePriority.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = BimePriority.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), });

        int Start = ((grdBimePriority.PageIndex == 0 ? 1 : grdBimePriority.PageIndex) * grdBimePriority.PageSize) - grdBimePriority.PageSize;
        int End = ((grdBimePriority.PageIndex == 0 ? 1 : grdBimePriority.PageIndex) * grdBimePriority.PageSize);
        int Pages = totalPages % grdBimePriority.PageSize == 0 ? totalPages / grdBimePriority.PageSize : totalPages / grdBimePriority.PageSize + 1;
        custPager.TotalPages = Pages;
        grdBimePriority.DataSource = BimePriority.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text),  });
        grdBimePriority.DataBind();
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
    protected void grdBimePriority_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBimePriority.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdBimePriority_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBimePriority.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBimePriority.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    BimePriority.DeleteRow(Convert.ToInt32(grdBimePriority.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "BimePriorityAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = BimePriority.DeleteRow(Convert.ToInt32(grdBimePriority.DataKeys[row.RowIndex].Values[0]));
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


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}