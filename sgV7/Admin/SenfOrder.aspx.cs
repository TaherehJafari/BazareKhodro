using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfOrder : System.Web.UI.Page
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
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 44))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 44);
            //        ViewState.Add("Permission", dtpermisson);
            //    }
            //}
            #region Bind Payment
            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataSource = dt;
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("لیست تمام وضعیت ها", ""));
            //drpStatus.SelectedValue = "0";
            #endregion Bind Payment

            Bindgrid(false);
        }
    }
    protected void grdSenfOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSenfOrder.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfOrder.GetCount(Function.GetNullString(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), Function.GetInteger16Value(drpStatus.SelectedValue));

        int Start = ((grdSenfOrder.PageIndex == 0 ? 1 : grdSenfOrder.PageIndex) * grdSenfOrder.PageSize) - grdSenfOrder.PageSize;
        int End = ((grdSenfOrder.PageIndex == 0 ? 1 : grdSenfOrder.PageIndex) * grdSenfOrder.PageSize);
        int Pages = totalPages % grdSenfOrder.PageSize == 0 ? totalPages / grdSenfOrder.PageSize : totalPages / grdSenfOrder.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSenfOrder.DataSource = SenfOrder.SelectAll(Start, End, Function.GetNullString(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), 
            Function.GetInteger16Value(drpStatus.SelectedValue));
        grdSenfOrder.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdSenfOrder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToBoolean(grdSenfOrder.DataKeys[e.Row.RowIndex][1]) == false)
            {
                e.Row.Style.Add("background-color", "#E9BACD");
            }
        }
    }
    #region Opretion
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSenfOrder.PageSize = e.CurrentPageSize;
        grdSenfOrder.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    protected void grdSenfOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSenfOrder.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSenfOrder.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfOrder.DeleteRow(Convert.ToInt32(grdSenfOrder.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "Order")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfOrder.DeleteRow(Convert.ToInt32(grdSenfOrder.DataKeys[row.RowIndex].Values[0]));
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