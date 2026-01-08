using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShoppingTransaction : System.Web.UI.Page
{
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        if (Money.IndexOf("-") != -1)
        {
            Money = Money.Substring(Money.IndexOf("-") + 1, Money.Length-1);
        }
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
        Value += dtPrice.Rows[0]["Name"].ToString();
        return Value;
    }
    #endregion splitMoney
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                Bindgrid();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdShopUser.PageSize = e.CurrentPageSize;
        grdShopUser.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void grdShopUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdShopUser.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = OrderPayment.GetCountCient(Convert.ToInt32(Session["UserId"].ToString()));
        int Start = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize) - grdShopUser.PageSize;
        int End = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize);
        int Pages = totalPages % grdShopUser.PageSize == 0 ? totalPages / grdShopUser.PageSize : totalPages / grdShopUser.PageSize + 1;
        custPager.TotalPages = Pages;
        grdShopUser.DataSource = OrderPayment.SelectShopUserTransaction(Start + 1, End, Function.GetNotNullIntegerValue(Session["UserId"].ToString()));
        grdShopUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
    }
}