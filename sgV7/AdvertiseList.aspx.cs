using System; 
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Portal;

public partial class AdvertiseList : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        mdAdvSearchParam.SetSearchParams += new Module_AdvertiseSearchParam.ParentLoadEvent(ReloadList);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            Page.Title = "همه آگهی ها";
            BindDrp();
            lblRegProvince.Text = Resources.Resource.Province;
            lblRegCity.Text = Resources.Resource.City;
            BindProvince();
            if (RouteData.Values["CId"] != null && RouteData.Values["CId"].ToString() != "AdvertiseList.aspx" && RouteData.Values["CId"].ToString() != "NewAdvertise.aspx")
            {
                mdAdvSearchParam.Visible = true;
                mdAdvSearchParam.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
                CategoryWithSubCategory.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
                AdvertiseCategory_DropDown.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
                DataTable dtCat = AdvCategory.SelectRow(Convert.ToInt32(RouteData.Values["CId"]));
                if(dtCat.Rows.Count>0)
                {
                    Page.Title = dtCat.Rows[0]["Title"].ToString();
                    Page.MetaKeywords = dtCat.Rows[0]["Keyword"].ToString() == string.Empty ? dtCat.Rows[0]["Title"].ToString() : dtCat.Rows[0]["Keyword"].ToString();
                    Page.MetaDescription = dtCat.Rows[0]["Description"].ToString() == string.Empty ? dtCat.Rows[0]["Title"].ToString() : dtCat.Rows[0]["Description"].ToString();
                }
            }
            else
            {
                mdAdvSearchParam.Visible = false;
            }

            if (Request["SearchAdvertise"] != null || Request["Search"] != null)
            {
                if (Request["cn"] == null)
                    Response.Redirect(Page.GetRouteUrl("Home", null), false);

                if(Request["SearchAdvertise"] != null && Request["SearchAdvertise"].ToString() != string.Empty)
                {
                    drpProvince.SelectedValue = Request["SearchAdvertise"].ToString().Split('/').Where(x => x.Split('-')[0] == "استان").Select(z => z.Split('_')[1]).FirstOrDefault();
                    drpProvince_SelectedIndexChanged(null, null);

                    drpCity.SelectedValue = Request["SearchAdvertise"].ToString().Split('/').Where(x => x.Split('-')[0] == "شهر").Select(z => z.Split('_')[1]).FirstOrDefault();
                    if(drpCity.SelectedItem.Value != null &&  drpCity.SelectedItem.Value != "-1")
                    {
                        drpCity_SelectedIndexChanged(null, null);
                        drpRegion.SelectedValue = Request["SearchAdvertise"].ToString().Split('/').Where(x => x.Split('-')[0] == "منطقه").Select(z => z.Split('_')[1]).FirstOrDefault();

                    }
                }
                
                mdAdvSearchParam.UrlParam = Request["Search"].ToString();
                ViewState["Search"] = mdAdvSearchParam.SearchParams;
                ViewState["Count"] = Request["cn"];
            }
            BindRepeater(false, false, true);
        }
    }
    protected void ReloadList()
    {
        CategoryWithSubCategory.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
        AdvertiseCategory_DropDown.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
        ViewState["Search"] = mdAdvSearchParam.SearchParams;
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    #region BindProvince
    public void BindProvince()
    {
        try
        {
            DataTable Dt_Province = Province.SelectParent(0);
            if (Dt_Province.Rows.Count > 0)
            {
                drpProvince.DataSource = Dt_Province;
                drpProvince.DataTextField = "Name";
                drpProvince.DataValueField = "Id";
                drpProvince.DataBind();
                drpProvince.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
            }
            else
            {
            }
        }
        catch { }
    }
    #endregion BindProvince
    private void BindDrp()
    {
        DataTable dt = Portal.TbPublic.SelectAllValueMultiLanguage(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", 20 });
        drpSortType.DataSource = dt;
        drpSortType.DataTextField = "PName";
        drpSortType.DataValueField = "Value";
        drpSortType.DataBind();

        ListItem lstRemove = drpSortType.Items.FindByValue("6");
        drpSortType.Items.Remove(lstRemove);
        drpSortType.SelectedValue = "4";
    }
    private void BindRepeater(Boolean Urgent = false, Boolean HasImage = false, Boolean IsPostBack = false)
    {
        Plc_Product.Controls.Clear();
        int? Id = null;
        if (RouteData.Values["CId"] != null && RouteData.Values["CId"].ToString() != "AdvertiseList.aspx" && RouteData.Values["CId"].ToString() != "NewAdvertise.aspx")
        {
            Id = Convert.ToInt32(RouteData.Values["CId"]);
            mdAdvSearchParam.Visible = true;
            mdAdvSearchParam.CategoryId = Convert.ToInt32(Id);
        }
        else
        {
            mdAdvSearchParam.Visible = false;
        }

        int totalPages = 0;
        DataTable dt = new DataTable();
        int? UserID = null;
        if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
            UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
        totalPages = Advertisment.GetSortTypeCount(Id, Convert.ToInt16(drpSortType.SelectedValue), Function.GetNullString(ViewState["Search"]), 
            Function.GetIntegerValue(ViewState["Count"]), UserID, Urgent, HasImage, Convert.ToInt32(drpProvince.SelectedItem.Value), 
            Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpRegion.SelectedItem.Value), Request["ST"]);
        if (totalPages != 0)
        {
            Module_Advertise mdAdv = (Module_Advertise)Page.LoadControl("~/Module/Advertise.ascx");
            mdAdv.CategoryId = Id;
            mdAdv.Start = ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize);
            mdAdv.Type = Convert.ToInt16(drpSortType.SelectedValue);
            mdAdv.Sort = Convert.ToInt16(drpSort.SelectedValue);
            mdAdv.Urgent = Urgent;
            mdAdv.HasImage = HasImage;
            mdAdv.Search = Function.GetNullString(ViewState["Search"]);
            mdAdv.CountSearch = Function.GetIntegerValue(ViewState["Count"]);
            mdAdv.count = PagingControl1.PageSize;
            mdAdv.ShowCompare = true;
            mdAdv.sUserId = null;
            mdAdv.AdminMode = false;
            mdAdv.ProvinceId = Convert.ToInt32(drpProvince.SelectedItem.Value);
            mdAdv.CityId = Convert.ToInt32(drpCity.SelectedItem.Value);
            mdAdv.RegionId = Convert.ToInt32(drpRegion.SelectedItem.Value);
            mdAdv.DataBind();

            Plc_Product.Controls.Add(mdAdv);

            lblmsg.Visible = false;
            PagingControl1.TotalRecordsCount = totalPages;
            PagingControl1.BuildPages();
        }
        else
        {
            lblmsg.Visible = true;
            lblmsg.Text = Resources.Resource.NotFindAdvertise;
            PagingControl1.Visible = false;
        }

        UpdatePanel.Update();
    }
    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
            }
        }

        return base.OnBubbleEvent(source, e);
    }
    private void BindMeta()
    {
        //meta
        string Search = "";
        string SearchProduct = "";
        DataTable dt = AdvCategory.SelectRow(Convert.ToInt32(RouteData.Values["CId"]));

        if (dt.Rows.Count > 0)
        {
            lblDescript.Text = dt.Rows[0]["Description"].ToString();

            if (Request["Search"] != null)
            {

                string Title = "";
                string[] serveralChoice = Request["Search"].ToString().Split('/');
                for (int i = 0; i < serveralChoice.Length; i++)
                {
                    Title = serveralChoice[i].ToString().Split('_')[0].Replace("-", " ");
                    if (Title != "")
                        Search += Title + ",";
                }
                if (Search != "")
                    Search = "," + Search;
            }

            if (Request["SearchProduct"] != null)
            {
                string Title = "";
                string[] OneChoice = Request["SearchProduct"].ToString().Split('/');
                for (int i = 0; i < OneChoice.Length; i++)
                {
                    Title = OneChoice[i].ToString().Split('_')[0].Replace("-", " ");
                    if (Title != "")
                        SearchProduct += Title + ",";
                }
                if (SearchProduct != "")
                    SearchProduct = "," + " با " + SearchProduct;
            }

            string SiteMap = BindMap(Convert.ToInt32(RouteData.Values["CId"]), SearchProduct, Search);

            if (Search != "" || SearchProduct != "")
            {
                if (Search != "")
                    Search = Search.Substring(1, Search.Length - 1);

                if (SearchProduct != "")
                    SearchProduct = SearchProduct.Substring(1, SearchProduct.Length - 1);

                Page.MetaKeywords = SiteMap + dt.Rows[0]["Keyword"].ToString() + "," + Search + SearchProduct;
                Page.Title = dt.Rows[0]["Title"].ToString() + " " + Search.Replace(",", " ") + SearchProduct.Replace(",", " ");
            }
            else
            {
                Page.MetaKeywords = SiteMap + dt.Rows[0]["Keyword"].ToString();
                Page.Title = dt.Rows[0]["Title"].ToString();
            }
        }
    }
    public string BindMap(int Id, string SearchProduct, string Search)
    {
        string Keyword = "";
        DataTable items = AdvCategory.GetParent(Id);
        for (int i = 0; i < items.Rows.Count; i++)
        {
            HyperLink hf = new HyperLink();
            hf.NavigateUrl = GetRouteUrl("Category", new { CategoryId = items.Rows[i]["Id"].ToString() });
            hf.Text = items.Rows[i]["Title"].ToString();
            Keyword += items.Rows[i]["Title"].ToString() + ",";
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.InnerHtml = "»";
            //hf.CssClass = "Title";
            span.Attributes.Add("class", "Sp");

            string Head = "";
            // if (items.Rows[i]["IdParent"].ToString() == "0")

            if (i != items.Rows.Count - 1)
                Head = "h2";
            else
            {
                Head = "h1";
                if (Search != "" || SearchProduct != "")
                {
                    hf.NavigateUrl = Request.Url.ToString();
                    hf.Text = items.Rows[i]["Title"].ToString() + " " + Search.Replace(",", " ") + SearchProduct.Replace(",", " ");
                }
            }

            HtmlGenericControl h2 = new HtmlGenericControl(Head);
            h2.Controls.Add(hf);
            PlcSiteMap.Controls.Add(h2);

            // PlcSiteMap.Controls.Add(hf);
            if (i != items.Rows.Count - 1)
                PlcSiteMap.Controls.Add(span);
        }
        return Keyword;
    }
    protected void btnUrgent_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn.CommandArgument == "Checked")
        {
            ViewState["Urgent"] = false;
            btn.CommandArgument = "UnChecked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "UnChecked");
            BindRepeater(false, (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
        }
        else
        {
            ViewState["Urgent"] = true;
            btn.CommandArgument = "Checked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "Checked");
            BindRepeater(true, (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
        }
    }
    protected void HasImage_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn.CommandArgument == "Checked")
        {
            ViewState["HasImage"] = false;
            BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), false);
            btn.CommandArgument = "UnChecked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "UnChecked");
        }
        else
        {
            ViewState["HasImage"] = true;
            BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), true);
            btn.CommandArgument = "Checked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "Checked");
        }
    }
    protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected void drpCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpCity.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpCity.SelectedItem.Value) > 0)
        {
            DataTable dtRegion = Province.SelectParent(Convert.ToInt32(drpCity.SelectedItem.Value));
            drpRegion.DataSource = dtRegion;
            drpRegion.DataTextField = "Name";
            drpRegion.DataValueField = "Id";
            drpRegion.DataBind();
            drpRegion.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
        }
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpProvince.SelectedItem.Value) > 0)
        {
            DataTable dtProvience = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedItem.Value));
            drpCity.DataSource = dtProvience;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
            drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
        }
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected void drpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
}