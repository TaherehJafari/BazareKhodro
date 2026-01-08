using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ProductsListOfCategories : System.Web.UI.UserControl
{
    //Type!=0 and CategoryId!=null====>>>نمایش محبوب ترین و پرفروشترین و جدیدترین کالاها د ر صفحه لیست دسته بندی محصولات   
    //type=0 and ProductId!=null  ====>>> محصولات مرتبط در صفحه ی جزئیات محصولات
    public int? CategoryId { get; set; }
    public short? Type { get; set; }
    public int? count { get; set; }
    public int? ProductId { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindRepeater();
        }
    }
    private void BindRepeater()
    {
        DataTable dt = new DataTable();
        int? UserID = null;
        if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
            UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
        dt = Portal.Product.SelectListSortType(UserID, CategoryId, 0, Type == null ? 4 : (Int16?)Type, 2, false, null, null, count, 1, null, null, ProductId);    

            //(CategoryId,(1, count , new object[] { "Sort", 2, "SortType", Type, "ParentId", CategoryId });
        if (dt.Rows.Count > 0)
        {
            contentslider.Attributes.Add("class", "content-slider" + (Type == null ? "" : Type.ToString()));
            string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
            myScript += "  $(document).ready(function () { $('.content-slider" + (Type == null ? "" : Type.ToString()) + "').lightSlider({  keyPress: true });});";
            myScript += "\n\n </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey" + Type.ToString(), myScript, false);

            Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");
            Portal.HelperCode.AddCss("~/Themes/Public/shop/css/lightslidercat.css", this.Page, "lightslidercat.css");

            if (!Page.ClientScript.IsClientScriptIncludeRegistered("lightslider"))
            {
                Page.ClientScript.RegisterClientScriptInclude("lightslider", "/Themes/Public/scripts-main/lightslider.js");
            }
            repListProduct.DataSource = dt;
            repListProduct.DataBind();
        }
        else
        {
            PlaceHolder PlcProductList = (PlaceHolder)Parent.FindControl("PlcProductList");

            if (PlcProductList != null)
                PlcProductList.Visible = false;
        }   
    }

    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            hfImg.NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
        }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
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

}