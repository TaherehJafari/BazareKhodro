using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MemoPackageList : System.Web.UI.Page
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
            BindGrid();
    }
    private void BindGrid(bool Paging = true)
    {
        int totalPages = MemoPackage.GetCount();

        int Start = ((grdPackageList.PageIndex == 0 ? 1 : grdPackageList.PageIndex) * grdPackageList.PageSize) - grdPackageList.PageSize;
        int End = ((grdPackageList.PageIndex == 0 ? 1 : grdPackageList.PageIndex) * grdPackageList.PageSize);
        int Pages = totalPages % grdPackageList.PageSize == 0 ? totalPages / grdPackageList.PageSize : totalPages / grdPackageList.PageSize + 1;
        custPager.TotalPages = Pages;

        grdPackageList.DataSource = MemoPackage.SelectAll(Start, End);
        grdPackageList.DataBind(); ;
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
        UpdatePanel1.Update();
    }
    protected void grdPackageList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPackageList.PageIndex = e.NewPageIndex;
        BindGrid();
    }
    protected void grdPackageList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPackageList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPackageList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    MemoPackage.DeleteRow(Convert.ToInt32(grdPackageList.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            BindGrid();
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = MemoPackage.DeleteRow(Convert.ToInt32(grdPackageList.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    BindGrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "EditRow")
        {
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}')", e.CommandArgument, "MemoPackageAdd.aspx"), true);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}')", e.CommandArgument), true);
        }
    }
    protected void grdPackageList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");

            hf.Text = ((Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ||
                Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("https://")) ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/MemoOrder.aspx?PId=" +
                grdPackageList.DataKeys[e.Row.RowIndex].Values[0]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/MemoOrder.aspx?PId=" +
                grdPackageList.DataKeys[e.Row.RowIndex].Values[0])).ToString().TrimEnd().TrimStart();
            hf.NavigateUrl = hf.Text;
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPackageList.PageSize = e.CurrentPageSize;
        grdPackageList.PageIndex = e.CurrentPageNumber;
        BindGrid(false);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindGrid();
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        BindGrid();
    }
}