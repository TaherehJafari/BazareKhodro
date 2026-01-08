using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_Category_SubCategoryChieldProduct : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
     //dt = Portal.Category.SelectAllClient(RouteData.Values["CategoryId"] != null ? Convert.ToInt32(RouteData.Values["CategoryId"]) : 0, ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize), PagingControl1.PageSize);




        RpCategory.DataSource = dt;
        RpCategory.DataBind();
    }
    protected void repListCategory_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Module_Product ModuleInfoBox = (Module_Product)e.Item.FindControl("Product");

            ModuleInfoBox.CategoryId = Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"]);
            ModuleInfoBox.count = MaxProduct;
            ModuleInfoBox.DataBind();
            //Repeater repListProduct = (Repeater)e.Item.FindControl("repListProduct");
            //repListProduct.DataSource = Portal.Product.SelectListSortType(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"]), 0, 4, 2, false, null, null, MaxProduct);
            //repListProduct.DataBind();

            PlaceHolder PlcSiteMap = (PlaceHolder)e.Item.FindControl("PlcSiteMap");
            BindMap(PlcSiteMap, Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"]));
        }
    }

    protected void RpCategory_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater repListProduct = (Repeater)e.Item.FindControl("RpSubCategoryWithChield");
            repListProduct.DataSource = Portal.Category.SelectLastChilds(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"]));
            repListProduct.DataBind();
        }
    }

    public void BindMap(PlaceHolder PlcSiteMap , int CategoryId)
    {
        DataTable items = Portal.Category.GetParent(CategoryId);
        for (int i = 0; i < items.Rows.Count; i++)
        {
            HyperLink hf = new HyperLink();
            hf.NavigateUrl =GetRouteUrl("Category", new { CategoryId = items.Rows[i]["Id"].ToString() });
            hf.Text = items.Rows[i]["Title"].ToString();
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.InnerHtml = " » ";
            //hf.CssClass = "Title";
            if (i == items.Rows.Count - 1)
                hf.Attributes.Add("class", "lastChildli");
            span.Attributes.Add("class", "Sp");
            PlcSiteMap.Controls.Add(hf);
            if (i != items.Rows.Count - 1)
                PlcSiteMap.Controls.Add(span);
        }
    }

    public DataTable dt { get; set; }
    public int MaxProduct { get; set; }
    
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

    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            hfImg.NavigateUrl =Page.GetRouteUrl("ProductDetail", new { Name =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
        }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#\ ]", RegexOptions.IgnoreCase); return r.Replace(html, "-");
    }

}