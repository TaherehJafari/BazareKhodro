using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

public partial class Category : System.Web.UI.Page
{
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
        try
        {
            bool ShowSearch = true; 
            bool ShowTree = true;

            if (!IsPostBack)
            {
                DataTable dtSetting = Portal.TbPublic.SelectAllValue("Value1,Keyword", "'CategorySettingTree','CategorySettingSearch'");
                if (dtSetting.Rows.Count > 0)
                {
                    if (dtSetting.Select("Keyword='CategorySettingTree'").Count() > 0)
                        ShowTree = Convert.ToBoolean(dtSetting.Select("Keyword='CategorySettingTree'")[0]["Value1"]);
                    {
                        if (dtSetting.Select("Keyword='CategorySettingSearch'").Count() > 0)
                            ShowSearch = Convert.ToBoolean(dtSetting.Select("Keyword='CategorySettingSearch'")[0]["Value1"]);
                    }
                }
                if (RouteData.Values.Count > 0)
                {
                    if (Function.GetNullString(RouteData.Values["CategoryId"]) != null)
                    {
                        MenuCategories.CategoryId = Convert.ToInt32(RouteData.Values["CategoryId"]);

                        BindKeyword(Convert.ToInt32(RouteData.Values["CategoryId"]));
                    }
                    DataTable dt = null;
                    bool ShowSubGroup = false;
                    if (RouteData.Values["CategoryId"] == null)
                        ShowSubGroup = true;
                    else
                    {

                        dt = Portal.Category.SelectRow(Convert.ToInt32(RouteData.Values["CategoryId"]));
                        if ((!Convert.ToBoolean(dt.Rows[0]["FavoritProduct"]) && !Convert.ToBoolean(dt.Rows[0]["Newer"]) && !Convert.ToBoolean(dt.Rows[0]["MaxSeller"])) || Convert.ToBoolean(dt.Rows[0]["ShowSubCategories"]))//اگر در تنظیمات موردی تعیین نکرده بصورت پیش فرض زیردسته هارا نمایش دهد که صفحه خالی نباشد 
                        {
                            ShowSubGroup = true;
                        }
                    }
                    if (ShowSubGroup == true)
                    {
                        //زیر دسته را مشخص کرده و تنظیماتی را انجام نداده
                        ////if (RouteData.Values["CategoryId"] == null)
                        ////{
                        //////DataTable dtsetting=Portal.TbPublic.SelectAll(null, 2, null, null, "Category", true);
                        DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "Category", true);

                        if (dtsetting.Rows.Count > 0)
                        {
                            //DataRow[] DR2 = dtsetting.Select("Value = 2");
                            if (dtsetting.Select("Value = 2").Count() > 0)
                            {
                                ViewState["Type"] = 2;
                                ViewState["ShowProduct"] = true;
                                ViewState["MaxProduct"] = dtsetting.Rows[0]["value1"];
                            }
                            else if (dtsetting.Select("Value = 3").Count() > 0)
                            {
                                ViewState["Type"] = 3;
                                ViewState["ShowProduct"] = true;
                                ViewState["MaxProduct"] = dtsetting.Rows[0]["value1"];
                            }
                        }
                    }
                    if (dt != null)
                        if (Convert.ToBoolean(dt.Rows[0]["ShowProduct"]))
                        {
                            ViewState["ShowProduct"] = true;
                            ViewState["MaxProduct"] = dt.Rows[0]["MaxProduct"];
                        }

                    BindRepeater();


                    if (RouteData.Values["CategoryId"] != null)
                    {
                        Banner.DataBind();
                        Tablighat.DataBind();

                        HtmlMeta taggraph = new HtmlMeta();
                        taggraph.Name = "og:title";
                        taggraph.Content = Function.GetNullString(dt.Rows[0]["TagTitle"].ToString());
                        Page.Header.Controls.Add(taggraph);

                        lblDescript.Text = dt.Rows[0]["Description"].ToString();
                        Page.MetaKeywords = dt.Rows[0]["Keyword"].ToString();
                        Page.Title = Function.GetNullString(dt.Rows[0]["TagTitle"].ToString());
                        Page.MetaDescription = getText(Function.GetNullString(dt.Rows[0]["Title"].ToString()));
                        BindPanel();
                        Tablighat.Visible = true;
                        Banner.Visible = true;
                    }
                }
                if (ShowTree == false && ShowSearch == false)
                {
                    LeftBox.Visible = false;
                    categories.Attributes.Add("class", categories.Attributes["Class"].Replace("9", "12"));
                }
                else
                {
                    if (ShowTree == true)
                    {
                        MenuCategories.Visible = true;
                        TreeBox.Visible = true;
                    }
                    else
                    {
                        MenuCategories.Visible = false;
                        TreeBox.Visible = false;
                    }
                }
            }
            if (ShowSearch == true)
            {

                if (RouteData.Values["CategoryId"] != null)
                {

                    #region بایند مشخصات یک دسته بندی محصول
                    int Id = Convert.ToInt32(RouteData.Values["CategoryId"]);
                    DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
                    if (dtSreachProperty.Rows.Count > 0)
                    {
                        repProductDetail.DataSource = dtSreachProperty;
                        repProductDetail.DataBind();
                        SearchBox.Visible = true;

                    }
                    else
                    {
                        ShowSearch = false;
                        plcSearch.Visible = false;

                    }
                    #endregion
                }
                else
                    ShowSearch = false;
            }
        }
        catch (Exception ex)
        {
            Response.Redirect("~\\");
        }
    }
    public int? GetId()
    {
        int? Id = null;
        if (RouteData.Values.Count > 0)
        {
            Id = Convert.ToInt32(RouteData.Values["CategoryId"]);
        }
        return Id;
    }
    private void BindPanel()
    {
        DataTable dt = Portal.Category.selectProperties(new object[] { "Id", Function.GetIntegerValue(RouteData.Values["CategoryId"]) });

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            HtmlGenericControl div = new HtmlGenericControl("div");
            div.Attributes.Add("class", "panel panel-info");

            HtmlGenericControl divTitle = new HtmlGenericControl("div");
            divTitle.InnerText = dt.Rows[i]["nam"].ToString();
            divTitle.Attributes.Add("class", "panel-heading");

            div.Controls.Add(divTitle);

            HtmlGenericControl divProductList = new HtmlGenericControl("div");
            divProductList.Attributes.Add("class", "panel-body");

            Module_Product ProductsListOfCategoriesFavorit = (Module_Product)Page.LoadControl("~/Module/Product.ascx");
            ProductsListOfCategoriesFavorit.CategoryId = Convert.ToInt32(RouteData.Values["CategoryId"]);
            ProductsListOfCategoriesFavorit.count = dt.Rows[i]["count"].ToString() == "" ? 5 : Convert.ToInt32(dt.Rows[i]["count"]);
            ProductsListOfCategoriesFavorit.Type = Convert.ToInt16(dt.Rows[i]["Type"]);
            ProductsListOfCategoriesFavorit.Mode = 2;
            ProductsListOfCategoriesFavorit.ShowCompare = false;
            divProductList.Controls.Add(ProductsListOfCategoriesFavorit);

            div.Controls.Add(divProductList);
            pnlProduct.Controls.Add(div);
        }
    }
    public enum ItemTypes
    {
        NewerOrder = 1,
        FavoritProductOrder = 3,
        MaxSellerOrder = 4
    }
    private void BindRepeater()
    {
        int totalCount = 0;
        DataTable dt = new DataTable();

        totalCount = Portal.Category.GetCount(new object[] { "IdParent", RouteData.Values["CategoryId"] != null ? RouteData.Values["CategoryId"] : "0" });

        //bind repeater 

        dt = Portal.Category.SelectAllClient(RouteData.Values["CategoryId"] != null ? Convert.ToInt32(RouteData.Values["CategoryId"]) : 0, ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize), PagingControl1.PageSize);

        //Set number of records

        if (totalCount > 0)
        {
            PagingControl1.TotalRecordsCount = totalCount;
            //build control
            PagingControl1.BuildPages();
        }
        else
            PagingControl1.Visible = false;
        // if (dt.Rows.Count == 0)
        //  categorylists.Visible = false;
        if (Convert.ToBoolean(ViewState["ShowProduct"]) == true)
        {
            if (ViewState["Type"] != null)
            {
                if (ViewState["Type"].ToString() == "3" || ViewState["Type"].ToString() == "5")
                {
                    Module_Category_SubCategoryChieldProduct SubCategoryWithChield = (Module_Category_SubCategoryChieldProduct)Page.LoadControl("~/Module/Category_SubCategoryChieldProduct.ascx");
                    SubCategoryWithChield.dt = dt;
                    SubCategoryWithChield.MaxProduct = Convert.ToInt32(ViewState["MaxProduct"]);
                    CategoryMain.Controls.Add(SubCategoryWithChield);
                }
                else
                {
                    Module_Category_SubCategoryWithChield SubCategoryWithChield = (Module_Category_SubCategoryWithChield)Page.LoadControl("~/Module/Category_SubCategoryWithChield.ascx");
                    SubCategoryWithChield.dt = dt;
                    SubCategoryWithChield.MaxProduct = Convert.ToInt32(ViewState["MaxProduct"]);
                    CategoryMain.Controls.Add(SubCategoryWithChield);
                }
            }
            else
            {
                Module_Category_SubCategoryWithChield SubCategoryWithChield = (Module_Category_SubCategoryWithChield)Page.LoadControl("~/Module/Category_SubCategoryWithChield.ascx");
                SubCategoryWithChield.dt = dt;
                SubCategoryWithChield.MaxProduct = Convert.ToInt32(ViewState["MaxProduct"]);
                CategoryMain.Controls.Add(SubCategoryWithChield);

            }
        }
        else
        {
            Module_Category_SubCategory SubCategoryWithChield = (Module_Category_SubCategory)Page.LoadControl("~/Module/Category_SubCategory.ascx");
            SubCategoryWithChield.dt = dt;

            CategoryMain.Controls.Add(SubCategoryWithChield);
        }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#\ ]", RegexOptions.IgnoreCase); return r.Replace(html, "-");
    }
    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            else if (string.Equals(e.CommandName, "Search", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();

            }
        }

        return base.OnBubbleEvent(source, e);
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        string xmlValue = "";
        string xmlValueDetail = "";
        int count = 0;
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");

            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (hfType.Value == "5")
            {


                DropDownList drpValueList = (DropDownList)ri.FindControl(hfAttribute.Value);
                if (drpValueList.SelectedValue != "")
                {
                    xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + drpValueList.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpValueList.SelectedValue + "/";
                    count++;
                }

            }



            if (hfType.Value == "3")
            {
                CheckBoxList chValueList = (CheckBoxList)ri.FindControl(hfAttribute.Value);

                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + chValueList.Items[j].Text.Trim().Replace(" ", "-") + "_" + chValueList.Items[j].Value + "/";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
            if (hfType.Value == "2")
            {
                CheckBox chValueList = (CheckBox)ri.FindControl(hfAttribute.Value);


                xmlValueDetail += lblTitle.Text.Trim().Replace(" ", "-") + "_" + hfAttribute.Value + "/";
                count++;
            }

        }
        Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/ListProduct/" + RouteData.Values["CategoryId"] + "?search=" + (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "") + "&cn=" + count.ToString());
    }

    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;

        if (control.SelectedValue != "")
        {
            string st = "<root><it><Id>" + control.SelectedValue + "</Id></it></root>";
            bindDependence(Convert.ToInt32(control.ID), st);
        }
    }
    protected void chboxValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList control = (CheckBoxList)sender;

        string st = "<root>";
        foreach (ListItem i in control.Items)
            if (i.Selected)
                st += "<it><Id>" + i.Value + "</Id></it>";

        st += "</root>";
        bindDependence(Convert.ToInt32(control.ID), st);
    }
    protected void bindDependence(int hfAttribute, string SelectedValue)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(hfAttribute);
        foreach (RepeaterItem item in repProductDetail.Items)
        {
            if (item.ItemType == ListItemType.AlternatingItem || item.ItemType == ListItemType.Item)
            {
                foreach (DataRow dr in dtDependence.Rows)
                {
                    Control cl = (Control)item.FindControl(dr["Id"].ToString());
                    if (cl != null)
                    {
                        if (cl.GetType() == typeof(DropDownList))
                        {
                            DropDownList drpValueList = (DropDownList)cl;
                            string select = drpValueList.SelectedValue;

                            DataTable dt = Portal.ProductDetail.DetailValues_Dependence(SelectedValue, Convert.ToInt32(dr["Id"].ToString()));
                            drpValueList.Items.Clear();
                            drpValueList.DataSource = dt;
                            drpValueList.DataTextField = "ValueName";
                            drpValueList.DataValueField = "Id";
                            drpValueList.DataBind();
                            drpValueList.Visible = true;

                            drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));

                            if (select != "")
                            {
                                DataRow[] drs = dt.Select("Id=" + select);
                                if (drs.Length > 0)
                                    drpValueList.SelectedValue = select;
                            }

                        }

                        if (cl.GetType() == typeof(CheckBoxList))
                        {
                            CheckBoxList chValueList = (CheckBoxList)cl;


                            DataTable dt = Portal.ProductDetail.DetailValues_Dependence(SelectedValue, Convert.ToInt32(dr["Id"].ToString()));
                            chValueList.DataSource = dt;
                            chValueList.DataTextField = "ValueName";
                            chValueList.DataValueField = "Id";
                            chValueList.DataBind();
                            chValueList.Visible = true;
                        }
                    }
                }
            }
        }
    }
    protected void repProductDetail_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 3)
            {
                CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chbl");
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
                chValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    chValueList.AutoPostBack = true;
                    chValueList.SelectedIndexChanged += chboxValueList_SelectedIndexChanged;
                }
                chValueList.Visible = true;
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 5)
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drp");

                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
                drpValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    drpValueList.SelectedIndexChanged += drpValueList_SelectedIndexChanged;
                    drpValueList.AutoPostBack = true;
                }
                drpValueList.Visible = true;
                drpValueList.ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();



            }

            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 2)
            {


                CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chb");

                chbOneValue.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                chbOneValue.Visible = true;
            }
        }
    }
    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 3)
            {
                CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chbl");
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
                chValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    chValueList.AutoPostBack = true;
                    chValueList.SelectedIndexChanged += chboxValueList_SelectedIndexChanged;
                }
                chValueList.Visible = true;
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 5)
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drp");
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                drpValueList.Items.Clear();
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    drpValueList.SelectedIndexChanged += drpValueList_SelectedIndexChanged;
                    drpValueList.AutoPostBack = true;
                }
                drpValueList.Visible = true;
                drpValueList.ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();


                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
            }

            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 2)
            {
                CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chb");
                chbOneValue.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                chbOneValue.Visible = true;
            }
        }
    }

    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.Category, Id);
        if (dt.Rows.Count > 0)
        {
            plcKeyword.Visible = true;
            rpKeyword.DataSource = dt;
            rpKeyword.DataBind();

        }
        else
            plcKeyword.Visible = false;
    }

    protected void rpKeyword_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");


            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
                hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
            {
                string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
                hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
            }

            //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();



        }
    }

    #endregion BindKeyword


    //public void BindMap()
    //{
    //    DataTable items = Portal.Category.GetParent(Convert.ToInt32(RouteData.Values["CategoryId"]));
    //    for (int i = 0; i < items.Rows.Count; i++)
    //    {
    //        HyperLink hf = new HyperLink();
    //        hf.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("Category", new { CategoryId = items.Rows[i]["Id"].ToString()  }));
    //        hf.Text = items.Rows[i]["Title"].ToString();
    //        HtmlGenericControl span = new HtmlGenericControl("span");
    //        span.InnerHtml = "»";
    //        //hf.CssClass = "Title";
    //        span.Attributes.Add("class", "Sp");
    //        PlcSiteMap.Controls.Add(hf);
    //        if (i != items.Rows.Count - 1)
    //            PlcSiteMap.Controls.Add(span);            
    //    }
    //}
}