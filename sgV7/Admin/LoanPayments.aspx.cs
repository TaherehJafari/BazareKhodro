using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_LoanPayments : System.Web.UI.Page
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

        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdOnlinePayment.PageSize = e.CurrentPageSize;
        grdOnlinePayment.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = LoanPayment.GetCount(new object[] { "NumberAccount", Function.GetNullString(txtNumberAccount.Text) });

        int Start = ((grdOnlinePayment.PageIndex == 0 ? 1 : grdOnlinePayment.PageIndex) * grdOnlinePayment.PageSize) - grdOnlinePayment.PageSize;
        int End = ((grdOnlinePayment.PageIndex == 0 ? 1 : grdOnlinePayment.PageIndex) * grdOnlinePayment.PageSize);
        int Pages = totalPages % grdOnlinePayment.PageSize == 0 ? totalPages / grdOnlinePayment.PageSize : totalPages / grdOnlinePayment.PageSize + 1;
        custPager.TotalPages = Pages;
        grdOnlinePayment.DataSource = LoanPayment.SelectAll(Start + 1, End, new object[] { "NumberAccount", Function.GetNullString(txtNumberAccount.Text) });
        grdOnlinePayment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdOnlinePayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOnlinePayment.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOnlinePayment.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOnlinePayment.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    LoanPayment.DeleteRow(Convert.ToInt32(grdOnlinePayment.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }


        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = LoanPayment.DeleteRow(Convert.ToInt32(grdOnlinePayment.DataKeys[row.RowIndex].Values[0]));
            string Message = "";

            //else
            //    if (Dr_Delete["countproduct"].ToString() == "1")
            //    Message = "برای محصول مورد نظر سفارش ثبت شده و شما قادر به حذف محصول نمی باشید";
            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                    // Message = "عملیات با موفقیت انجام شد";
                    Bindgrid();

                }
                //else
                //    Message = "خطا : حذف انجام نشد";
                //else if (!Convert.ToBoolean(Dr_Delete[0]))
                //{
                //    //Message = "خطا : حذف انجام نشد";
                //    Message = Dr_Delete[1].ToString();
                //}
                Message = Dr_Delete[1].ToString();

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