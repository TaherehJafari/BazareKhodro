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
using System.Web.Routing;
using System.Web.Services;

public partial class ListProduct : System.Web.UI.Page
{
    public static string DynamicValue ="0";
    private int? GeneratedPId
    {
        get
        {
            if (ViewState["GeneratedPId"] != null && ViewState["GeneratedPId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["GeneratedPId"].ToString());
            else
                return null;
        }
        set { ViewState["GeneratedPId"] = value; }
    }
    //private bool ShowAllDetail
    //{
    //    get
    //    {
    //        if (ViewState["ShowAllDetail"] != null && ViewState["ShowAllDetail"].ToString() != string.Empty)
    //            return Convert.ToBoolean(ViewState["ShowAllDetail"].ToString());
    //        else
    //            return false;
    //    }
    //    set { ViewState["ShowAllDetail"] = value; }
    //}

    protected int? ProvId
    {
        get
        {
            if (ViewState["ProvId"] != null && ViewState["ProvId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProvId"].ToString());
            else
                return null;
        }
        set { ViewState["ProvId"] = value; }
    }
    protected int? Id
    {
        get
        {
            if (ViewState["Id"] != null && ViewState["Id"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["Id"].ToString());
            else
                return null;
        }
        set { ViewState["Id"] = value; }
    }

    private int? CityId
    {
        get
        {
            if (ViewState["CityId"] != null && ViewState["CityId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["CityId"].ToString());
            else
                return null;
        }
        set { ViewState["CityId"] = value; }
    }
    private string ProvName
    {
        get
        {
            if (ViewState["ProvName"] != null && ViewState["ProvName"].ToString() != string.Empty)
                return ViewState["ProvName"].ToString();
            else
                return null;
        }
        set { ViewState["ProvName"] = value; }
    }
    private string CityName
    {
        get
        {
            if (ViewState["CityName"] != null && ViewState["CityName"].ToString() != string.Empty)
                return ViewState["CityName"].ToString();
            else
                return null;
        }
        set { ViewState["CityName"] = value; }
    }

    public static DataTable dtProductDetail;
    protected string ArrayStore = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "callMyJSFunction()", true);
        this.ArrayStore = Request.Form["ArrayStore"];

        string GeneratedUrl = string.Empty;
        DataTable dtGePageInfo = new DataTable();
        if ((RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().ToLower() != "compare" && RouteData.Values["DyanamicId"].ToString().Length > 0) || (RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString().Length > 0))
            dtProductDetail = ProductDetail.DetailValues_SelectedbyProduct(Function.GetIntegerValue(RouteData.Values["DyanamicId"]), Int32.Parse(RouteData.Values["ListProductId"].ToString()));
        if (!IsPostBack)
        {
            ViewState["ShowAll"] = false;
            ViewState["SetPageInfo"] = false;

            DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ListProduct", true);
            if (dtsetting != null && dtsetting.Rows.Count > 0)
            {
                if (dtsetting.Select("Value = 1").Count() > 0)
                {
                    //ShowAllDetail = false;
                    spnCatHor.Visible = false;
                    r.Visible = true;
                    rightside.Attributes.Add("class", "rightside col-md-3 col-sm-4 col-xs-12 listCategory show1");
                    rightside.Visible = true;
                    drpSort.Visible = true;
                    drpSortType.Visible = true;
                    repeaterSort.Visible = false;
                    r.Attributes.Add("class", "Sitemap1 col-lg-5 col-md-5 col-sm-12 col-xs-12 noPad show1");
                    lisprod.Attributes.Add("class", "ListProduct-pg container  fullPage");
                }
                else if (dtsetting.Select("Value = 2").Count() > 0)
                {
                    //if(RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString().Length>0)
                    spnCatHor.Visible = true;
                    r.Visible = true;
                    //ShowAllDetail = true;
                    listitem.Attributes.Remove("class");
                    r.Attributes.Add("class", "Sitemap1 col-lg-5 col-md-5 col-sm-12 col-xs-12 noPad hide1");


                    Sitemap.Attributes.Add("class", "Sitemap col-lg-5 col-md-5 col-sm-12 col-xs-12 noPad margin");
                    listitem.Attributes.Add("class", "listitems col-md-12");
                    paged2.Attributes.Add("class", "paged2 col-md-8 col-lg-8");
                    paged1.Attributes.Add("class", "paged1 col-md-4 col-lg-4");
                    lisprod.Attributes.Add("class", "ListProduct-pg container  fullPage");
                    drpSort.Visible = false;
                    rightside.Visible = false;
                    rightside.Attributes.Add("class", "rightside col-md-3 col-sm-4 col-xs-12 listCategory hide1");
                    drpSortType.Visible = false;
                    repeaterSort.Visible = true;
                }
            }

            if ((Request["PId"] != null) || (RouteData.Values["ProvienceId"] != null && RouteData.Values["ProvienceId"].ToString() != string.Empty))
            {
                ProvId = (Request["PId"] != null) ? Convert.ToInt32(Request["PId"]) : Convert.ToInt32(RouteData.Values["ProvienceId"]);
                ///new
                //if ((Request.Cookies["ProvIdCookie"] != null))
                //{
                //    Response.Cookies["CookieName"].Expires = DateTime.Now.AddDays(-30);
                //}
                //HttpCookie cookie = new HttpCookie("ProvIdCookie", ProvId.ToString());
                //cookie.Expires= DateTime.Now.AddDays(1);
                //HttpContext.Current.Request.Cookies.Add(cookie);
                HttpCookie ProvIdCookie = new HttpCookie("ProvIdCookie");
                ProvIdCookie.Value = ProvId.ToString();
                ProvIdCookie.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Add(ProvIdCookie);
                ///
                if ((Request["CId"] != null) || RouteData.Values["CId"] != null)
                {
                    CityId = (Request["CId"] != null) ? Convert.ToInt32(Request["CId"]) : Convert.ToInt32(RouteData.Values["CId"]);
                    ddlProvience.Visible = false;
                }
            }
            if (Request.ApplicationPath.TrimEnd('/') != string.Empty)
            {
                if (ProvId != null)
                    GeneratedUrl = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "").Replace(Request.ApplicationPath.TrimEnd('/'), "").Replace(ProvId + "/", "");
                else
                    GeneratedUrl = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "").Replace(Request.ApplicationPath.TrimEnd('/'), "");
            }
            else
            {
                if (ProvId != null)
                {
                    GeneratedUrl = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "").Replace("/" + ProvId, "");
                    if (CityId != null)
                        GeneratedUrl = GeneratedUrl.Replace("CId=" + CityId + "&", "");
                }

                else
                {
                    if (RouteData.Values["SearchDyanamicName"] != null && RouteData.Values["SearchDyanamicName"].ToString().Length > 0)
                    // && RouteData.Values["DyanamicId"].ToString().ToLower() != "compare" && 
                    //RouteData.Values["cnDyanamic"].ToString().ToLower() != "compare" && 
                    //RouteData.Values["SearchDyanamicName"].ToString().ToLower() != "compare"
                    {

                        string[] param = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Split('/');
                        string newUrl = param[0] + "//" + param[2] + "/" + param[3] + "/" + param[4] + "/" + param[5] + "/cccc" + "/" + param[7];
                        GeneratedUrl = newUrl.Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "");
                    }
                    else
                        GeneratedUrl = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "");
                }

            }
            if (GeneratedUrl.Contains(".aspx"))
                GeneratedUrl = GeneratedUrl.Replace(".aspx", "");
            if (dtProductDetail == null || dtProductDetail.Rows.Count == 0)
                divdynamic.Visible = false;
            else
                divdynamic.Visible = true;

            dtGePageInfo = GeneratePages.SelectAll(null, null, new object[] { "GeneratedUrl", GeneratedUrl, "CategoryId", RouteData.Values["ListProductId"] != null ? RouteData.Values["ListProductId"].ToString() : null, "ProductDetailId", RouteData.Values["DyanamicId"] != null ? RouteData.Values["DyanamicId"].ToString() : null });// dtProductDetail!=null && dtProductDetail.Rows.Count>0?dtProductDetail.Rows[0]["ProductDetailId_Fk"].ToString():null
            if (dtGePageInfo != null && dtGePageInfo.Rows.Count > 0)
                GeneratedPId = Convert.ToInt32(dtGePageInfo.Rows[0]["Id"]);

            if (Request.QueryString["SearchProduct"] != null || Request.QueryString["Search"] != null)
            {
                if (Request["cn"] == null)
                    Response.Redirect(Page.GetRouteUrl("Home", null), false);

                string[] aa = Request["Search"].ToString().Split('/');
                XDocument doc = new XDocument();
                doc.Add(new XElement("root", new object[] { (Request["Search"] != null && Request["Search"] != "" ?
                    Request["Search"].ToString().Split('/').Select(x => new XElement("it", new XElement("Id", x.Split('_')[1].ToString()))) : null),
                    (Request["SearchProduct"] != null ? Request["SearchProduct"].ToString().Split('/').Select(x => new XElement("it", new
                    XElement("Pd", x.Split('_')[1].ToString()))) : null) }));
                ViewState["Search"] = doc.ToString().Replace("\n", "").Replace("\r", "");
                ViewState["Count"] = Request["cn"];
            }
            if (RouteData.Values.Count > 0)
            {
                DataTable dt = new DataTable();
                Id = -1;

                if (RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString() != string.Empty)
                {
                    if (!RouteData.Values["ListProductId"].ToString().Contains("ProId"))
                    {
                        dt = Portal.Category.SelectRow(Convert.ToInt32(RouteData.Values["ListProductId"]));
                        MenuCategories1.CategoryId = Convert.ToInt32(RouteData.Values["ListProductId"]);

                        Id = Convert.ToInt32(RouteData.Values["ListProductId"]);
                        BindKeyword(Convert.ToInt32(Id));
                    }
                }

                DataTable dtSenfSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SenfSetting" });
                DataRow[] drSetting = dtSenfSetting.Select("Value1=True");
                string strTitle = "";
                string url = "";
                if (drSetting[0]["Value"].ToString() == "1")
                {
                    DataTable dtSenf = new DataTable();
                    if (dtGePageInfo != null && dtGePageInfo.Rows.Count > 0)
                    {
                        dtSenf = dtGePageInfo;
                        if (RouteData.Values["SearchDyanamicName"] != null && RouteData.Values["SearchDyanamicName"].ToString().Length > 0)
                        {
                            Page.Title = dtGePageInfo.Rows[0]["PageTitle"].ToString().Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));
                            Page.MetaDescription = dtGePageInfo.Rows[0]["PageDesc"].ToString().Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));
                            Page.MetaKeywords = dtGePageInfo.Rows[0]["PageKeywords"].ToString().Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));
                        }

                        else
                        {
                            url = Regex.Replace(Request.Url.ToString().Trim(), @"\s+", " ").Replace(" ", "-").Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "");
                            if (url == dtGePageInfo.Rows[0]["GeneratedUrl"].ToString())
                            {
                                Page.Title = dtGePageInfo.Rows[0]["PageTitle"].ToString();
                                Page.MetaDescription = dtGePageInfo.Rows[0]["PageDesc"].ToString();
                                Page.MetaKeywords = dtGePageInfo.Rows[0]["PageKeywords"].ToString();
                            }
                            else
                            {
                                Page.Title = dt.Rows[0]["Title"].ToString();
                                Page.MetaDescription = dt.Rows[0]["MetaDescription"].ToString();
                                Page.MetaKeywords = dt.Rows[0]["Keyword"].ToString();

                            }
                        }
                        ViewState["SetPageInfo"] = true;
                        strTitle = Convert.ToBoolean(ViewState["SetPageInfo"]) ? (dtGePageInfo.Rows[0]["PageTitle"].ToString() + " ") : (dt.Rows.Count > 0 ? (dt.Rows[0]["Title"].ToString() + " ") : string.Empty);


                    }
                    else if (Id > 0)
                        dtSenf = CategorySenfExtera.SelectAll(null, null, new object[] { "CategoryId", Id });
                    strTitle = Convert.ToBoolean(ViewState["SetPageInfo"]) ? (dtGePageInfo.Rows[0]["PageTitle"].ToString() + " ") : (dt.Rows.Count > 0 ? (dt.Rows[0]["Title"].ToString() + " ") : string.Empty);
                    string tt = string.Empty;
                    if (dtSenf != null && dtSenf.Rows.Count > 0)
                    {
                        if (ProvId == null)
                        {
                            if (RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().Length > 0)
                            {

                                if (dtProductDetail.AsEnumerable().Any(p => Regex.Replace(p.Field<string>("ValueName").ToString().Trim(), @"\s+", " ").Replace(" ", "-").Equals(Regex.Replace(RouteData.Values["SearchDyanamicName"].ToString(), @"\s+", " ").Replace(" ", "-"))))
                                {
                                    hfTitle.Value = RouteData.Values["SearchDyanamicName"].ToString();
                                    lblHTML1.Text = dtSenf.Rows[0]["Html1"].ToString().Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));//Replace("-", " ")
                                    lblHTML2.Text = dtSenf.Rows[0]["Html2"].ToString().Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));//Replace("-", " ")
                                    strTitle = strTitle.Replace("cccc", " " + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " "));
                                    var result = dtProductDetail.AsEnumerable().Where(p => Regex.Replace(p.Field<string>("ValueName").ToString().Trim(), @"\s+", " ").Replace(" ", "-") == Regex.Replace(RouteData.Values["SearchDyanamicName"].ToString(), @"\s+", " ").Replace(" ", "-")).ToList();
                                    ViewState["DetailValueId"] = result[0][0];
                                }
                                else
                                {
                                    lblHTML1.Text = dtSenf.Rows[0]["Html1"].ToString();
                                    lblHTML2.Text = dtSenf.Rows[0]["Html2"].ToString();
                                }
                            }
                            else
                            {
                                lblHTML1.Text = dtSenf.Rows[0]["Html1"].ToString();
                                lblHTML2.Text = dtSenf.Rows[0]["Html2"].ToString();
                            }
                        }
                        else
                        {
                            DataTable dtProv = new DataTable();
                            if (CityId != null)
                            {
                                dtProv = SenfProcedures.GetParent(Convert.ToInt32(CityId));
                                ddlProvience.Visible = false;
                                tt = dtProv.AsEnumerable().Where(myRow => myRow.Field<int>("IdParent") != 0).Select(myRow => myRow.Field<string>("Title")).FirstOrDefault();
                                CityName = tt;
                            }
                            else
                            {
                                dtProv = SenfProcedures.GetParent(Convert.ToInt32(ProvId));
                                tt = dtProv.AsEnumerable().Where(myRow => myRow.Field<int>("IdParent") == 0).Select(myRow => myRow.Field<string>("Title")).FirstOrDefault();
                                ProvName = tt;
                            }
                            lblHTML1.Text = dtSenf.Rows[0]["DynamicHtml1"].ToString().Replace("aaaa", tt);
                            lblHTML2.Text = dtSenf.Rows[0]["DynamicHtml2"].ToString().Replace("aaaa", tt);
                            Page.Title = strTitle + (tt == string.Empty ? string.Empty : " در " + tt);
                            try
                            {
                                Page.MetaDescription = dtSenf.Rows[0]["Description1"].ToString().Replace("aaaa", tt);
                                Page.MetaKeywords = dtSenf.Rows[0]["Keywords1"].ToString().Replace("aaaa", tt);
                            }
                            catch (Exception ex)
                            {
                                Page.MetaDescription = dtSenf.Rows[0]["DynamicDesc"].ToString().Replace("aaaa", tt);
                                Page.MetaKeywords = dtSenf.Rows[0]["DynamicKeywords"].ToString().Replace("aaaa", tt);
                            }
                            ViewState["SetPageInfo"] = true;
                        }

                        if (Convert.ToBoolean(dtSenf.Rows[0]["ShowCity"]))
                        {
                            BindDropDown(strTitle);
                            ddlProvience.Visible = true;
                        }
                        else
                        {
                            ddlProvience.Visible = false;
                            divLabel.Visible = false;
                        }
                        if (((RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().ToLower() != "compare") ||
                            (dtGePageInfo != null && dtGePageInfo.Rows.Count > 0 && dtGePageInfo.Rows[0]["ProductDetailId"] != null && dtGePageInfo.Rows[0]["ProductDetailId"].ToString() != "")) ||
                            RouteData.Values["ListProductId"] != null)
                        {
                            string title = (RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().ToLower() != "compare" && RouteData.Values["DyanamicId"].ToString().Length > 0) ? dtGePageInfo.Rows.Count>0? dtGePageInfo.Rows[0]["PageTitle"].ToString(): strTitle.Length > 0 ? strTitle : dt.Rows[0]["Title"].ToString() : strTitle.Length > 0 ? strTitle : dt.Rows[0]["Title"].ToString();
                            BindDropDownDynamic(title);
                            divdynamic.Visible = true;
                            divLabel.Visible = true;
                        }
                        else
                            divdynamic.Visible = false;
                    }
                    else
                        ddlProvience.Visible = false;

                    hlLink.Text = strTitle + (tt == string.Empty ? string.Empty : " در " + tt);
                    // hlLink.Text = strTitle.Length>0?strTitle: dt!=null && dt.Rows.Count>0? dt.Rows[0]["Title"].ToString():"" + (tt == string.Empty ? string.Empty : " در " + tt);//strTitle.Length>0?strTitle:dt.Rows[0]["Title"].ToString() + (tt == string.Empty ? string.Empty : " در " + tt);
                    hlSeller.Text = "فروشندگان " + strTitle + (tt == string.Empty ? string.Empty : " در " + tt);
                    hlPrice.Text = "قیمت " + strTitle + (tt == string.Empty ? string.Empty : " در " + tt);
                    hlSeller2.Text = "واحدهای صنفی فعال در زمینه " + strTitle + (tt == string.Empty ? string.Empty : " در " + tt);
                    hlLink.NavigateUrl = Request.Url.ToString();

                    hlSeller.NavigateUrl = Request.Url.ToString();
                    DataTable dtProducer = senfProducer.GetProducersByCategory(Convert.ToInt32(Id), new object[] { "ProvienceId", ProvId, "SearchProperty", ViewState["Search"], "CheckTime", true });
                    rptSelller.DataSource = dtProducer;
                    rptSelller.DataBind();

                    hlPrice.NavigateUrl = Request.Url.ToString();
                    DataTable dtProducerPro = senfProducer.GetProducersAndProductsByCategory(Convert.ToInt32(Id), new object[] { "Count", Function.GetIntegerValue(ViewState["Count"]),
                        "ProvienceId", ProvId, "SearchProperty", ViewState["Search"], "CheckTime", true, "ChckPrice", true });
                    rptSenfPrice.DataSource = dtProducerPro;
                    rptSenfPrice.DataBind();

                    hlSeller2.NavigateUrl = Request.Url.ToString();
                    GetListByKeyword(1);
                }
                else
                {
                    divPrice.Visible = divproducers.Visible = divproducers2.Visible = ddlProvience.Visible = false;
                }

                BindDrp();
                BindRepeater(false, true, 4);//4 default

            }
        }
        if (RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString() != string.Empty)
        {
            Module_CategoryWithSubCategoryHorizontal Module_CategoryHorizontal = (Module_CategoryWithSubCategoryHorizontal)Page.LoadControl("~/Module/CategoryWithSubCategoryHorizontal.ascx");
            Module_CategoryHorizontal.CategoryId = Function.GetIntegerValue(RouteData.Values["ListProductId"].ToString());
            Module_CategoryHorizontal.Type = 1;
            Module_CategoryHorizontal.DataBind();
            plcCatHor.Controls.Add(Module_CategoryHorizontal);
        }
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString() != string.Empty && !RouteData.Values["ListProductId"].ToString().Contains("ProId"))
            {
                Id = Convert.ToInt32(RouteData.Values["ListProductId"]);

                #region بایند مشخصات یک دسته بندی محصول
                DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
                if (dtSreachProperty.Rows.Count > 0)
                {
                    repProductDetail.DataSource = dtSreachProperty;
                    repProductDetail.DataBind();
                    plcSearch.Visible = true;
                }
                else
                {
                    plcSearch.Visible = false;
                }
                #endregion
            }
        }


        string oldAddress = Request.Url.ToString().Replace(Request.Url.Scheme, "").Replace("://", "").Replace(Request.Url.Authority, "");
        if ((oldAddress != GeneratedUrl && oldAddress.Replace(".aspx", "") != GeneratedUrl) && GeneratedUrl.Length > 0 && ProvId == null && (RouteData.Values["DyanamicId"] == null || RouteData.Values["DyanamicId"].ToString() == ""))
        {
            Response.Redirect(dtGePageInfo.Rows[0]["GeneratedUrl"].ToString());
        }
        if (Regex.Replace(oldAddress.Trim(), @"\s+", " ").Replace(" ", "-") != oldAddress)
            Response.Redirect(Regex.Replace(oldAddress.Trim(), @"\s+", " ").Replace(" ", "-"));

        if ((GeneratedUrl.ToLower().Contains("listproducts") && dtProductDetail != null && dtProductDetail.Rows.Count > 0 && RouteData.Values["DyanamicId"] == null || (RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().Length == 0)))
        {
            if (GeneratedUrl.Remove(0, 1).Contains("/"))
                Response.Redirect(Page.GetRouteUrl("ListProduct", new { ListProductId = Id }));
            else
                Response.Redirect("~/ListProduct");

        }
        if (oldAddress == "/ListProduct.aspx")
            Response.Redirect("~/ListProduct");

    }

   

    protected void lnkPage_Click(object sender, EventArgs e)
    {
        LinkButton ctrl = ((LinkButton)sender);
        int pageIndex = int.Parse(ctrl.CommandArgument);
        GetListByKeyword(pageIndex);
    }
    protected void GetListByKeyword(int pageIndex)
    {
        int totalPages = 0;
        int Id = (RouteData.Values["ListProductId"].ToString() != string.Empty) ? Convert.ToInt32(RouteData.Values["ListProductId"]) : -1;
        DataTable dtProducerKeyword = new DataTable();
        if (Convert.ToBoolean(ViewState["SetPageInfo"]) && GeneratedPId != null && Convert.ToInt32(GeneratedPId) > 0)
        {
            dtProducerKeyword = GeneratePages.GetListCompanyByKeyword(Convert.ToInt32(GeneratedPId), ProvId, CityId, pageIndex, 10);
        }
        else
            dtProducerKeyword = SenfProcedures.GetListCompanyByKeyword(Id, ProvId, CityId, pageIndex, 10, new object[] { "SearchProperty", ViewState["Search"] });

        if (dtProducerKeyword != null)
        {
            DataColumnCollection columns = dtProducerKeyword.Columns;
            if (columns != null)
            {
                if (!columns.Contains("City"))
                {
                    grdProduct.Columns[2].Visible = false;
                }
                if (!columns.Contains("CatGroup"))
                {
                    grdProduct.Columns[1].Visible = false;
                }
            }
            grdProduct.DataSource = dtProducerKeyword;
            grdProduct.DataBind();
        }

        DataTable dtc = new DataTable();
        if (Convert.ToBoolean(ViewState["SetPageInfo"]))
            dtc = GeneratePages.GetCountCompanyByKeyword(Convert.ToInt32(GeneratedPId), ProvId, null);
        else
            dtc = SenfProcedures.GetCountCompanyByKeyword(Id, ProvId, null);
        if (dtc != null)
            if (dtc.Rows.Count > 0 && dtc.Rows[0]["SCount"].ToString() != string.Empty)
                totalPages = Convert.ToInt32(dtc.Rows[0]["SCount"].ToString());
        if (totalPages != 0 && totalPages > 10)
        {
            PopulatePager(totalPages, pageIndex, 9);
            Paging.Visible = true;
        }
        else
        {
            Paging.Visible = false;
        }
    }
    private void PopulatePager(int recordCount, int currentPage, int CountPage)
    {
        double dblPageCount = (double)((decimal)recordCount / 20);
        int pageCount = (int)Math.Ceiling(dblPageCount);

        int StartPage = (currentPage % CountPage != 0 ? currentPage - (currentPage % CountPage) : currentPage - CountPage) + 1;
        int End = StartPage + CountPage < pageCount ? StartPage + CountPage : pageCount;

        if (End > 1)
        {
            List<ListItem> pages = new List<ListItem>();
            if (pageCount > 0)
            {
                pages.Add(new ListItem("شروع", "1", currentPage > 1));
                pages.Add(new ListItem("قبلی", (currentPage - 1).ToString(), currentPage > StartPage));

                for (int i = StartPage; i <= End; i++)
                {
                    pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
                }

                pages.Add(new ListItem("بعدی", (currentPage + 1).ToString(), currentPage < End));
                pages.Add(new ListItem("پایان", pageCount.ToString(), currentPage < pageCount));
            }
            rptPager.DataSource = pages;
            rptPager.DataBind();
        }
    }
    protected void grdProduct_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("HpCompany");
            hf.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("SenfCompany", new { TitleCompany = getText(((System.Data.DataRowView)(e.Row.DataItem)).Row["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), IdCompany = ((System.Data.DataRowView)(e.Row.DataItem)).Row["Id"] }));
        }
    }
    protected void ddlProvience_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlProvience.SelectedItem.Value != "")
        {
            int Id = (Request["ListProductId"] != null) ? Convert.ToInt32(Request["ListProductId"]) : Convert.ToInt32(RouteData.Values["ListProductId"]);
            string strSearch = string.Empty;
            if (Request.QueryString["SearchProduct"] != null || Request.QueryString["Search"] != null)
                strSearch = Request.Url.ToString().Split('?')[1].Replace("search=", "");

            //string dddd = Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = ddlProvience.SelectedItem.Value, search = Request["Search"], cn = Request["cn"] });

            if (ProvId == null)
                Response.Redirect(Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = ddlProvience.SelectedItem.Value, search = Request["Search"], cn = Request["cn"] }));
            else
                Response.Redirect(Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = ProvId, CId = ddlProvience.SelectedItem.Value, search = Request["Search"], cn = Request["cn"] }));
        }
    }
    public void BindDropDown(string Title)
    {
        DataTable dtOstan = SenfProcedures.SelectAllParent(ProvId == null ? 0 : ProvId, 1);
        foreach (DataRow dr in dtOstan.Rows)
            dr["Title"] = Title + dr["Title"];
        ddlProvience.DataSource = dtOstan;
        ddlProvience.DataTextField = "Title";
        ddlProvience.DataValueField = "Id";
        ddlProvience.DataBind();
        if (ProvId == null)
            ddlProvience.Items.Insert(0, new ListItem("انتخاب استان", ""));
        else
            ddlProvience.Items.Insert(0, new ListItem("انتخاب شهرستان", ""));

        rptLbels.DataSource = dtOstan;
        rptLbels.DataBind();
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
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        string xmlValue = "";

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
                   // DynamicValue = drpValueList.SelectedValue;
                    xmlValue += "<it><Id>" + drpValueList.SelectedValue + "</Id></it>";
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
                        xmlValue += "<it><Id>" + chValueList.Items[j].Value + "</Id></it>";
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
                xmlValue += "<it><Pd>" + hfAttribute.Value + "</Pd></it>";
                count++;
            }
        }

        ViewState["Search"] = "<root>" + xmlValue + "</root>";
        ViewState["Count"] = count;
        BindRepeater();
        UpdatePanel.Update();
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

                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in chValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });
                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            {
                                chValueList.ClearSelection();
                                item.Selected = true;
                            }

                        }
                    }
                }
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 5)
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drp");
                DataTable dt = null;

                if (ViewState["Search"] != null )
                {
                    if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsDependence"].ToString()) == true)
                    {
                        dt = Portal.ProductDetail.DetailValues_Dependence(ViewState["Search"].ToString(), Convert.ToInt32((((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString())));
                        drpValueList.Items.Clear();
                        drpValueList.DataSource = dt;
                        drpValueList.DataTextField = "ValueName";
                        drpValueList.DataValueField = "Id";
                        drpValueList.DataBind();
                    }
                }

                if (dt == null || dt.Rows.Count == 0)
                {
                    dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                    drpValueList.DataSource = dt;
                    drpValueList.DataTextField = "ValueName";
                    drpValueList.DataValueField = "Id";
                    drpValueList.DataBind();
                }

                drpValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    drpValueList.SelectedIndexChanged += drpValueList_SelectedIndexChanged;
                    drpValueList.AutoPostBack = true;
                }
                drpValueList.Visible = true;
                drpValueList.ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in drpValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });

                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            {
                                drpValueList.ClearSelection();
                                item.Selected = true;
                                break;
                            }
                        }
                    }
                }
                if ( DynamicValue!="0") //Request.Cookies["DetailValueId"] != null &&
                {
                    foreach (ListItem item in drpValueList.Items)
                    {
                        if(item.Value.ToString()== DynamicValue )//Request.Cookies["DetailValueId"].Value.ToString())
                       {
                            drpValueList.ClearSelection();
                            item.Selected = true;
                            break;
                        }
                    }

                }
            }

            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 2)
            {
                CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chb");

                chbOneValue.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                chbOneValue.Visible = true;

                if (Request["SearchProduct"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        var node = (from i in Request["SearchProduct"].Split('/') where i.Split('_')[1].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() select new { i });

                        if (node.Count() > 0 != null)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            chbOneValue.Checked = true;
                    }
                }
            }
        }
    }
    //protected void repeaterSort_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    //    {

    //        HiddenField hfsortType= (HiddenField)e.Item.FindControl("hfsortType");
    //       // BindRepeater((Boolean)ViewState["ShowAll"],true,Int16.Parse(hfsortType.Value));
    //    }
    //}
    protected void repeaterSort_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        BindRepeater((Boolean)ViewState["ShowAll"], true, Int16.Parse(e.CommandArgument.ToString()));
    }
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;

        if (control.SelectedValue != "")
        {
            string st = "<root><it><Id>" + control.SelectedValue + "</Id></it></root>";
            bindDependence(Convert.ToInt32(control.ID), st);
        }
        //else
        //{
        //    DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(control.ID));
        //    control.DataSource = dt;
        //    control.DataTextField = "ValueName";
        //    control.DataValueField = "Id";
        //    control.DataBind();
        //}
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
        //else
        //{
        //    DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(control.ID));
        //    control.DataSource = dt;
        //    control.DataTextField = "ValueName";
        //    control.DataValueField = "Id";
        //    control.DataBind();
        //}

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
    private void BindDrp()
    {
        DataTable dt = Portal.TbPublic.SelectAllValueMultiLanguage(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", 13 });
        drpSortType.DataSource = dt;
        drpSortType.DataTextField = "Name";
        drpSortType.DataValueField = "Value";
        drpSortType.DataBind();
        drpSortType.SelectedValue = "4";
        repeaterSort.DataSource = dt;
        repeaterSort.DataBind();
    }
    private void BindRepeater(Boolean IsShow = false, Boolean IsPostBack = false, Int16? SortType = 4)
    {
        

        int? Id = null;
        int? ProducerId = null;
        if (RouteData.Values["ListProductId"] != null && RouteData.Values["ListProductId"].ToString() != string.Empty)
        {
            if (RouteData.Values["ListProductId"].ToString().Contains("ProId"))
            {
                ProducerId = Convert.ToInt32(RouteData.Values["ListProductId"].ToString().Remove(0, 6));
            }
            else
            {
                Id = Convert.ToInt32(RouteData.Values["ListProductId"]);
                if (!Convert.ToBoolean(ViewState["SetPageInfo"]))
                    BindMeta();
            }
        }
        int totalPages = 0;

        DataTable dt = new DataTable();
        int? UserID = null;
        if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
            UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
        // totalPages = Portal.Product.GetSortTypeCount(Id, Convert.ToInt16(drpSortType.SelectedValue), IsShow, Function.GetNullString(ViewState["Search"]), Function.GetIntegerValue(ViewState["Count"]), ProducerId, UserID, 1, Function.GetIntegerValue(RouteData.Values["DyanamicId"]), Function.GetIntegerValue(ViewState["DetailValueId"]));
        totalPages = Portal.Product.GetSortTypeCount(Id, SortType == null ? 4 : SortType, IsShow, Function.GetNullString(ViewState["Search"]), Function.GetIntegerValue(ViewState["Count"]), ProducerId, UserID, 1, Function.GetIntegerValue(RouteData.Values["DyanamicId"]), Function.GetIntegerValue(ViewState["DetailValueId"]));

        mdProduct.CategoryId = Id;
        mdProduct.ProducerId = ProducerId;
        mdProduct.Start = ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize);
        mdProduct.Type = SortType; // Convert.ToInt16(drpSortType.SelectedValue);//
        mdProduct.Sort = Convert.ToInt16(drpSort.SelectedValue);
        mdProduct.IsShow = IsShow;
        mdProduct.Search = Function.GetNullString(ViewState["Search"]);
        mdProduct.CountSearch = Function.GetIntegerValue(ViewState["Count"]);
        mdProduct.count = PagingControl1.PageSize;
        mdProduct.ShowCompare = true;
        mdProduct.ProductDetailIddy = Function.GetIntegerValue(RouteData.Values["DyanamicId"]);
        mdProduct.DetailValueIddy = Function.GetIntegerValue(ViewState["DetailValueId"]);
        mdProduct.IsReload = true;
        mdProduct.BindData();
        mdProduct.DataBind();

        if (totalPages != 0)
        {
            // Module_Product Product = (Module_Product)Page.LoadControl("~/Module/Product.ascx");
            //Product.GetAllDetail = ShowAllDetail;
            //Product.ColumCss = 4;
            //Product.ColumCount = 3;
            //if (IsPostBack == false)
            //    Product.BindData();
            //Plc_Product.Controls.Add(Product);

            lblmsg.Visible = false;
            PagingControl1.TotalRecordsCount = totalPages;
            //build control
            PagingControl1.BuildPages();
            //   GetPagingDone(PageIndex, totalPages, 20, 9,Id);
        }
        else
        {
            lblmsg.Visible = true;
            lblmsg.Text = Resources.Resource.NotFindProduct;
            //"موردی یافت نشد";
            PagingControl1.Visible = false;
        }
        UpdatePanel.Update();
    }
    protected string ShowButton(string contactWays, int State)
    {
        string showBtn = "none";
        string[] strSplit = contactWays.Split('-');
        foreach (string str in strSplit)
            if (str == State.ToString())
                showBtn = "inline";

        return showBtn;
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
        }

        return base.OnBubbleEvent(source, e);
    }
    private void BindMeta()
    {
        string Search = "";
        string SearchProduct = "";
        DataTable dt = Portal.Category.SelectRow(Convert.ToInt32(RouteData.Values["ListProductId"]));

        if (dt.Rows.Count > 0)
        {
            //lblDescript.Text = dt.Rows[0]["Description"].ToString();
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

            string SiteMap = BindMap(Convert.ToInt32(RouteData.Values["ListProductId"]), SearchProduct, Search);
            if (Search != "" || SearchProduct != "")
            {
                if (Search != "")
                    Search = Search.Substring(1, Search.Length - 1);

                if (SearchProduct != "")
                    SearchProduct = SearchProduct.Substring(1, SearchProduct.Length - 1);

                Page.MetaKeywords = SiteMap + dt.Rows[0]["Keyword"].ToString() + "," + Search + SearchProduct;
                Page.Title = dt.Rows[0]["TagTitle"].ToString() + " " + Search.Replace(",", " ") + SearchProduct.Replace(",", " ") + (!string.IsNullOrEmpty(CityName) ? (" در " + CityName) : (!string.IsNullOrEmpty(ProvName) ? (" در " + ProvName) : string.Empty));
                Page.MetaDescription = SiteMap.Replace(",", " ") + Search.Replace(",", " ") + SearchProduct.Replace(",", " ") + "فروش ویژه " + Function.GetNullString(dt.Rows[0]["Title"].ToString()) + " " + "فروش " + Function.GetNullString(dt.Rows[0]["Title"].ToString()) + " " + "تخفیف " + Function.GetNullString(dt.Rows[0]["Title"].ToString());
            }
            else
            {
                Page.MetaKeywords = dt.Rows[0]["Keyword"].ToString();
                Page.Title = dt.Rows[0]["TagTitle"].ToString() + (!string.IsNullOrEmpty(CityName) ? (" در " + CityName) : (!string.IsNullOrEmpty(ProvName) ? (" در " + ProvName) : string.Empty));
                if (!string.IsNullOrEmpty(dt.Rows[0]["MetaDescription"].ToString()))
                    Page.MetaDescription = dt.Rows[0]["MetaDescription"].ToString();
                else
                    Page.MetaDescription = SiteMap.Replace(",", " ") + "فروش ویژه " + Function.GetNullString(dt.Rows[0]["Title"].ToString()) + " " + "فروش " + Function.GetNullString(dt.Rows[0]["Title"].ToString()) + " " + "تخفیف " + Function.GetNullString(dt.Rows[0]["Title"].ToString());
            }
        }
    }
    public string BindMap(int Id, string SearchProduct, string Search)
    {
        string Keyword = "";
        DataTable items = Portal.Category.GetParent(Id);
        string prevPId = "0";
        for (int i = 0; i < items.Rows.Count; i++)
        {
            DataRow dr = items.Select("IdParent = " + prevPId).FirstOrDefault();
            prevPId = dr["Id"].ToString();
            HyperLink hf = new HyperLink();
            int len = GetRouteUrl("ListProduct", new { ListProductId = dr["Id"].ToString() }).Length;
            string end = GetRouteUrl("ListProduct", new { ListProductId = dr["Id"].ToString() }).Substring(len - 1, 1);
            if (end == "/")
                hf.NavigateUrl = GetRouteUrl("ListProduct", new { ListProductId = dr["Id"].ToString() }).Substring(0, GetRouteUrl("ListProduct", new { ListProductId = dr["Id"].ToString() }).Length - 1);
            else
                hf.NavigateUrl = GetRouteUrl("ListProduct", new { ListProductId = dr["Id"].ToString() });
            hf.Text = dr["Title"].ToString();
            Keyword += dr["Title"].ToString() + ",";
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.InnerHtml = "»";
            span.Attributes.Add("class", "Sp");

            string Head = "";
            // if (items.Rows[i]["IdParent"].ToString() == "0")

            //if (i != items.Rows.Count - 1)
            //    Head = "h2";
            //else
            {
                Head = "p";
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
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    protected void btnShowProduct_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn.CommandArgument == "Checked")
        {
            ViewState["ShowAll"] = false;
            BindRepeater(false);
            btn.CommandArgument = "UnChecked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "UnChecked");
        }
        else
        {
            ViewState["ShowAll"] = true;
            BindRepeater(true);
            btn.CommandArgument = "Checked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "Checked");
        }
    }
    protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindRepeater((Boolean)ViewState["ShowAll"], false, Int16.Parse(drpSortType.SelectedValue));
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
        }
    }
    #endregion BindKeyword
    public void BindDropDownDynamic(string Title)
    {
        DataTable dtdynamic = dtProductDetail;
        if (dtProductDetail != null && dtProductDetail.Rows.Count > 0)
        {
            var result = dtProductDetail.AsEnumerable()
                                     .GroupBy(r => new { Col1 = r["ProductDetailId_Fk"], Col2 = r["PageTitle"], Col3 = r["GeneratedUrl"] })
                                    .Select(g =>
                                    {
                                        var row = dtProductDetail.NewRow();

                                        row["ProductDetailId_Fk"] = g.Key.Col1;
                                        row["PageTitle"] = g.Key.Col2;
                                        row["GeneratedUrl"] = g.Key.Col3;
                                        return row;

                                    })
                                    .CopyToDataTable();
            DataColumnCollection columns = result.Columns;
            if (!columns.Contains("DynamicId") || !columns.Contains("Title"))
            {
                result.Columns["ProductDetailId_Fk"].ColumnName = "DynamicId";
                result.Columns["PageTitle"].ColumnName = "Title";
            }

            rpDynamicParam.DataSource = result;
            rpDynamicParam.DataBind();
            foreach (DataRow dr in dtdynamic.Rows)
            {
                hfTitle.Value = Title;
                if (Title != "")
                    dr["ValueName"] = (dr["PageTitle"].ToString().Contains("cccc")) ? dr["PageTitle"].ToString().Replace("cccc", " " + dr["ValueName"].ToString().Trim()) : Title + " " + dr["ValueName"].ToString().Trim();
                else
                    dr["ValueName"] = dr["ValueName"].ToString().Trim();
                //Title.Replace("cccc", Regex.Replace(dr["ValueName"].ToString().Trim(), @"\s+", " ").Replace(" ", "-"));


            }
            dtdynamic.Columns["ValueName"].ColumnName = "Title";
            //dtdynamic.Columns["Id"].ColumnName = "DynamicValueId";
            //dtdynamic.Columns["ProductDetailId_Fk"].ColumnName = "Id";
            // string ss = Regex.Replace(dtdynamic.Rows[52]["Title"].ToString().Trim().Replace(dtdynamic.Rows[52]["PageTitle"].ToString().Trim().Replace("cccc", ""), "").Trim(), @"\s+", " ").Trim().Replace(" ", "-");
            if (RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().Length > 0)
            {
                var lstdependence = dtdynamic.AsEnumerable().Where(p => (p.Field<Int32>("ProductDetailId_Fk").ToString() == RouteData.Values["DyanamicId"].ToString() && p.Field<Int32>("DependenceId").ToString() == "0") || (Int32.Parse(p.Field<Int32>("DependenceId").ToString()) > 0 && p.Field<string>("Title").Contains(RouteData.Values["SearchDyanamicName"].ToString())));
                if (lstdependence != null && lstdependence.Count() > 0)
                {
                    var dtwithDependenc = lstdependence.CopyToDataTable();
                    rptLbelsDynamic.DataSource = dtwithDependenc;
                }
                else
                    rptLbelsDynamic.DataSource = dtdynamic;
            }
            else
                rptLbelsDynamic.DataSource = dtdynamic;

            rptLbelsDynamic.DataBind();
        }

    }
    protected void ddlDynamic_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddlDynamic = (DropDownList)sender;
        //RepeaterItem item = (RepeaterItem)ddlDynamic.NamingContainer;
        //if (item != null)
        //{
        //    DropDownList list = (DropDownList)item.FindControl("ddlDynamic");
        //    if (list != null)
        //    {

        //    }
        //}
        if (ddlDynamic.SelectedItem.Value != "")
        {
            var route = RouteData.Route as Route;
            int Id = (Request["ListProductId"] != null) ? Convert.ToInt32(Request["ListProductId"]) : Convert.ToInt32(RouteData.Values["ListProductId"]);
            string strSearch = string.Empty;
            if (Request.QueryString["SearchProduct"] != null || Request.QueryString["Search"] != null)
                strSearch = Request.Url.ToString().Split('?')[1].Replace("search=", "");
            //dtProductDetail.Columns[0].ColumnName = "Id";
            DataRow[] dValue = dtProductDetail.Select("Id=" + Int32.Parse(ddlDynamic.SelectedItem.Value));//DynamicValueId
            if (Request.Cookies["DetailValueId"] == null || DynamicValue=="0")
            {
                HttpCookie DetailValueId = new HttpCookie("DetailValueId");
                DetailValueId.Value = ddlDynamic.SelectedItem.Value;
                DetailValueId.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Add(DetailValueId);
                DynamicValue= ddlDynamic.SelectedItem.Value;
            }
            else
            {
                DynamicValue = ddlDynamic.SelectedItem.Value;
                Response.Cookies["DetailValueId"].Value = ddlDynamic.SelectedItem.Value;
                Response.Cookies["DetailValueId"].Expires = DateTime.Now.AddDays(1);
            }
            Response.Redirect(Page.GetRouteUrl("ListProducts", new { ListProductId = Id, DyanamicId = dValue[0][1].ToString(), SearchDyanamicName = Regex.Replace(ddlDynamic.SelectedItem.Text.Trim().Replace(dValue[0][4].ToString().Replace("cccc", ""), "").Trim(), @"\s+", " ").Replace(" ", "-"), cnDyanamic = (RouteData.Values["cnDyanamic"] != null && RouteData.Values["cnDyanamic"].ToString().Length > 0) ? RouteData.Values["cnDyanamic"].ToString() : "1" }));

        }
    }
    protected void rpDynamicParam_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HiddenField hfid = (HiddenField)e.Item.FindControl("hfDynamicId");
            HiddenField hfDynamicTitle = (HiddenField)e.Item.FindControl("hfDynamicTitle");
            DropDownList ddlDynamic = (DropDownList)e.Item.FindControl("DropDownListdynamic");
            string Title = hfDynamicTitle.Value;
            var DepenceTile = (dynamic)null; //
            if (RouteData.Values["SearchDyanamicName"] != null && RouteData.Values["SearchDyanamicName"].ToString().Length > 0)//
                DepenceTile = dtProductDetail.AsEnumerable().Where(p => p.Field<string>("ValueName").ToString() == RouteData.Values["SearchDyanamicName"].ToString()).FirstOrDefault();//
            var dtdynamic = dtProductDetail.AsEnumerable().Where(p => p.Field<Int32>("ProductDetailId_Fk").ToString() == hfid.Value).CopyToDataTable();
            if (Int32.Parse(dtdynamic.Rows[0]["DependenceId"].ToString()) > 0 && DepenceTile != null)
            {
                DataRow[] result = dtdynamic.Select("ValueName LIKE '%" + DepenceTile["ValueName"].ToString() + "%'");
                if(result.Any())
                dtdynamic = result.CopyToDataTable();
            }
            DataRow[] SelectedId = (dynamic)null;
            if (RouteData.Values["SearchDyanamicName"] != null && RouteData.Values["SearchDyanamicName"].ToString().Length > 0)
                SelectedId = dtdynamic.Select("ValueName LIKE '%" + RouteData.Values["SearchDyanamicName"].ToString().Replace("-", " ").Replace("\"", "") + "%'");
            foreach (DataRow dr in dtdynamic.Rows)
            {
                if (Title != "")
                    dr["ValueName"] = (Title.Contains("cccc")) ? Title.Replace("cccc", " " + dr["ValueName"].ToString().Trim()) : Title + " " + dr["ValueName"].ToString().Trim();
                else
                    dr["ValueName"] = dr["ValueName"].ToString().Trim();
            }

            dtdynamic.Columns["ValueName"].ColumnName = "Title";
            ddlDynamic.DataSource = dtdynamic;
            ddlDynamic.DataTextField = "Title";
            ddlDynamic.DataValueField = "Id";
            ddlDynamic.DataBind();
            ddlDynamic.ClearSelection();
            ddlDynamic.Items.Insert(0, new ListItem("انتخاب " + dtdynamic.Rows[0]["ProductDetailTitle"], ""));
            if (SelectedId != null && SelectedId.Any())
            {
                //seleteddataTable= SelectedId.CopyToDataTable();
                //if(seleteddataTable.Rows.Count>0)
                if (SelectedId[0]["ProductDetailId_Fk"].ToString() == RouteData.Values["DyanamicId"].ToString())
                    ddlDynamic.SelectedValue = SelectedId[0]["Id"].ToString();
              

            }
            
            //((DropDownList)e.Item.FindControl("DropDownListdynamic")).DataSource = (DataRowView)e.Item.DataItem;//Or any other datasource.
            //((DropDownList)e.Item.FindControl("DropDownListdynamic")).DataBind();
            //HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            //if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
            //    hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            //if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
            //{
            //    string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
            //    hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
            //}
        }
    }
    public string GetUrl(string Id, string Title)
    {
        //Regex.Replace(Eval("Title").ToString().Trim().Replace(hfTitle.Value.ToString().Replace("cccc", ""), "").Trim(), @"\s+", " ").Replace(" ", "-"),
        string result = "";
        if ((RouteData.Values["DyanamicId"] != null && RouteData.Values["DyanamicId"].ToString().Length > 0))
            result = Page.GetRouteUrl("ListProducts", new { ListProductId = Id, DyanamicId = RouteData.Values["DyanamicId"].ToString(), SearchDyanamicName = RouteData.Values["SearchDyanamicName"].ToString(), cnDyanamic = RouteData.Values["cnDyanamic"].ToString() });

        else if (RouteData.Values["ListProductId"] != null && dtProductDetail.Rows.Count > 0)
        {
            var dt = dtProductDetail.Select("Id=" + Id).CopyToDataTable();
            string additioal = dt.Rows[0]["PageTitle"].ToString().Replace("cccc", "");
            result = Page.GetRouteUrl("ListProducts", new { ListProductId = dt.Rows[0]["CategoryId"], DyanamicId = Id, SearchDyanamicName = Regex.Replace(dt.Rows[0]["GeneratedUrl"].ToString().Replace("cccc", Title.Replace(additioal, "")).Trim(), @"\s+", " ").Replace(" ", "-"), cnDyanamic = "1" });
            //result = Page.GetRouteUrl("ListProducts", new { SearchDyanamicName = Regex.Replace(dt.Rows[0]["GeneratedUrl"].ToString().Replace("cccc", Title.Replace(additioal, "")).Trim(), @"\s+", " ").Replace(" ", "-") });

            // result = dt.Rows[0]["GeneratedUrl"].ToString().Replace("cccc",Title.Replace(additioal,""));
        }

        else if (ProvId == null)
            result = Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = Eval("Id"), search = Request["Search"], cn = Request["cn"] });

        else
            result = Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = ProvId, CId = Eval("Id"), search = Request["Search"], cn = Request["cn"] });

        return result;
    }
   
    
}
