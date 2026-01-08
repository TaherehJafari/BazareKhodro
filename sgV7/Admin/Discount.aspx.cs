using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_discount : System.Web.UI.Page
{
    /// <summary>
    ///  این صفحه برای کد تخفیف در خرید فروشگاه نوشته شده  
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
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
    public void bindDrp()
    {
        DataTable dtType = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DiscountType" });
        drpDiscountType.DataSource = dtType;
        drpDiscountType.DataTextField = "Name";
        drpDiscountType.DataValueField = "Value";
        drpDiscountType.DataBind();
        drpDiscountType.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
       
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            bindDrp();
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdDiscount.PageSize = e.CurrentPageSize;
        grdDiscount.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = DiscountCode.GetCount(new object[] { "Code", Function.GetNullString(txtCod.Text), "Type", Function.GetNullString(drpDiscountType.SelectedValue) });

        int Start = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize) - grdDiscount.PageSize;
        int End = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize);
        int Pages = totalPages % grdDiscount.PageSize == 0 ? totalPages / grdDiscount.PageSize : totalPages / grdDiscount.PageSize + 1;
        custPager.TotalPages = Pages;
        grdDiscount.DataSource = DiscountCode.SelectAll(Start + 1, End, new object[] { "Code", Function.GetNullString(txtCod.Text), "Type", Function.GetNullString(drpDiscountType.SelectedValue) });
        grdDiscount.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); 
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtCod.Text = "";
        drpDiscountType.SelectedIndex = 0;
        Bindgrid();
    }

    protected void grdDiscount_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDiscount.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdDiscount.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdDiscount.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    DiscountCode.DeleteRow(Convert.ToInt32(grdDiscount.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDiscount('{0}','{1}')", e.CommandArgument, "DiscountAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = DiscountCode.DeleteRow(Convert.ToInt32(grdDiscount.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    if (!string.IsNullOrEmpty(Dr_Delete[1].ToString()))
                        Message = Dr_Delete[1].ToString();
                    else
                        Message = "خطا : حذف انجام نشد";
                }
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
    protected void rdPostPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
}