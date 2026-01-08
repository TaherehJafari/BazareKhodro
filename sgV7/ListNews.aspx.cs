using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListNews : System.Web.UI.Page
{
    //private static string _SearchParam = string.Empty;
    //protected static string SearchParam
    //{
    //    get { return _SearchParam; }
    //    set { _SearchParam = value; }
    //}
    private bool _IsSearch = false;
    protected bool IsSearch
    {
        get { return _IsSearch; }
        set { _IsSearch = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            //{
            //     this.Master.FindControl("PanelChild").Visible = true;
            //     this.Master.FindControl("PanelMain").Visible = false;
            //     this.Master.FindControl("PanelFooter").Visible = false;
            //    if (Request.UrlReferrer != null)
            //    {
            //        if (Request.UrlReferrer.ToString().Contains("?") && Request.Url.PathAndQuery.ToString().Contains("?"))
            //        {
            //            if (Request.UrlReferrer.PathAndQuery.Split('?')[1] ==
            //                Request.Url.PathAndQuery.Split('?')[1])
            //                txtSearchHolder3.Text = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
            //            else
            //            {
            //                txtSearchHolder3.Text = string.Empty;
            //                Session["LNSParam"] = null;
            //            }
            //        }
            //        else
            //        {
            //            try
            //            {
            //                int i = 0;
            //                if (Request.UrlReferrer.PathAndQuery.Split('/').Length != 2 &&
            //                   (Request.UrlReferrer.PathAndQuery.Split('/')[1] != "ListNews.aspx" || Request.UrlReferrer.PathAndQuery.Split('/')[1] != "ListNews"))
            //                    i = Convert.ToInt32(Request.UrlReferrer.PathAndQuery.Split('/')[2]);
            //                int j = Convert.ToInt32(Request.Url.PathAndQuery.Split('/')[2]);

            //                txtSearchHolder3.Text = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
            //            }
            //            catch
            //            {
            //                txtSearchHolder3.Text = string.Empty;
            //                Session["LNSParam"] = null;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        txtSearchHolder3.Text = string.Empty;
            //        Session["LNSParam"] = null;
            //    }
            //    FillSearchHolder3();
            //}
            //else
            //{
               // this.Master.FindControl("ContentPlaceHolder3").Visible = false;
                if (Request.UrlReferrer != null)
                {
                    if (Request.UrlReferrer.ToString().Contains("?") && Request.Url.PathAndQuery.ToString().Contains("?"))
                    {
                        if (Request.UrlReferrer.PathAndQuery.Split('?')[1] ==
                            Request.Url.PathAndQuery.Split('?')[1])
                            txtSearch.Text = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
                        else
                        {
                            txtSearch.Text = string.Empty;
                            Session["LNSParam"] = null;
                        }
                    }
                    else
                    {
                        try
                        {
                            int i = 0;
                            if (Request.UrlReferrer.PathAndQuery.Split('/').Length != 2 &&
                               (Request.UrlReferrer.PathAndQuery.Split('/')[1] != "ListNews.aspx" || Request.UrlReferrer.PathAndQuery.Split('/')[1] != "ListNews"))
                                i = Convert.ToInt32(Request.UrlReferrer.PathAndQuery.Split('/')[2]);
                            int j = Convert.ToInt32(Request.Url.PathAndQuery.Split('/')[2]);

                            txtSearch.Text = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
                        }
                        catch
                        {
                            txtSearch.Text = string.Empty;
                            Session["LNSParam"] = null;
                        }
                    }
                }
                else
                {
                    txtSearch.Text = string.Empty;
                    Session["LNSParam"] = null;
                }
                FillSearch();
            //}
               
        }
    }

    private void FillSearch()
    {
        int totalPages = Portal.News.GetCount(new object[] { "IsShow", true, "NewsCategoryId", Request.QueryString["Category"],
            "Title", txtSearch.Text, "KeyWordSearch",
            ((txtSearch.Text != string.Empty) ? true : false)});
        int PageIndex = 1;
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Page"] != null)
            {
                PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
            }
        }
        int Start = ((PageIndex * 20) - 20);
        int End = 20;

        LisALLtNews.Start = Start;
        LisALLtNews.Top = End;

        bool ShowShow = true;
        DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "News", true);
        if (dtsetting != null && dtsetting.Rows.Count > 0)
        {
            if (dtsetting.Rows[0]["Value"].ToString() == "1")
            {
                Categorydiv.Visible = false;
                ShowShow = false;
                News.Attributes.Add("class", "col-md-12");
            }
        }

        if (Request.QueryString["Category"] != null)
        {
            int Id = Convert.ToInt32(Request.QueryString["Category"]);
            DataTable dt = Portal.NewsCategory.SelectRow(Id);
            if (dt.Rows.Count > 0)
            {
                lblTitle.Text = dt.Rows[0]["Title"].ToString();
                Page.Title = dt.Rows[0]["Title"].ToString();
                Page.MetaKeywords = dt.Rows[0]["Title"].ToString();
                Page.MetaDescription = dt.Rows[0]["Description"].ToString();
                txtSearch.Attributes.Add("placeholder", dt.Rows[0]["Title"].ToString());
            }

            if (ShowShow == true)
                CategoryWithSubCategory.CategoryId = Id;
            LisALLtNews.CategoryId = Id;
        }
        else
        {
            lblTitle.Text = Resources.Resource.News;
            txtSearch.Attributes.Add("placeholder", Resources.Resource.News);
        }

        LisALLtNews.Title = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
        if (IsSearch || (Session["LNSParam"] != null && Session["LNSParam"].ToString() != string.Empty))
            LisALLtNews.IsSearch = true;
        else
            LisALLtNews.IsSearch = false;

        PageId.Link = "ListNews";
        PageId.totalPages = totalPages;
        PageId.PgSize = 20;
        PageId.NumberPage = totalPages % PageId.PgSize == 0 ? totalPages / PageId.PgSize : totalPages / PageId.PgSize + 1;
        if (!PageId.RoutinLoad)
            PageId.GetPagingDone(PageId.totalPages, PageId.PgSize, PageId.NumberPage);

        if (IsSearch)
            LisALLtNews.FillNEWS();
    }
    //private void FillSearchHolder3()
    //{
    //    int totalPages = Portal.News.GetCount(new object[] { "IsShow", true, "NewsCategoryId", Request.QueryString["Category"],
    //        "Title", txtSearchHolder3.Text, "KeyWordSearch",
    //        ((txtSearchHolder3.Text != string.Empty) ? true : false)});
    //    int PageIndex = 1;
    //    if (RouteData.Values.Count > 0)
    //    {
    //        if (RouteData.Values["Page"] != null)
    //        {
    //            PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
    //        }
    //    }
    //    int Start = ((PageIndex * 20) - 20);
    //    int End = 20;

    //    LisALLtNewsHolder3.Start = Start;
    //    LisALLtNewsHolder3.Top = End;

    //    bool ShowShow = true;
    //    DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "News", true);
    //    if (dtsetting != null && dtsetting.Rows.Count > 0)
    //    {
    //        if (dtsetting.Rows[0]["Value"].ToString() == "1")
    //        {
    //            CategorydivHolder3.Visible = false;
    //            ShowShow = false;
    //            NewsHolder3.Attributes.Add("class", "col-md-12");
    //        }
    //    }

    //    if (Request.QueryString["Category"] != null)
    //    {
    //        int Id = Convert.ToInt32(Request.QueryString["Category"]);
    //        DataTable dt = Portal.NewsCategory.SelectRow(Id);
    //        if (dt.Rows.Count > 0)
    //        {
    //            lblTitleHolder3.Text = dt.Rows[0]["Title"].ToString();
    //            Page.Title = dt.Rows[0]["Title"].ToString();
    //            Page.MetaKeywords = dt.Rows[0]["Title"].ToString();
    //            Page.MetaDescription = dt.Rows[0]["Description"].ToString();
    //            txtSearchHolder3.Attributes.Add("placeholder", dt.Rows[0]["Title"].ToString());
    //        }

    //        if (ShowShow == true)
    //            CategoryWithSubCategoryHolder3.CategoryId = Id;
    //        LisALLtNewsHolder3.CategoryId = Id;
    //    }
    //    else
    //    {
    //        lblTitleHolder3.Text = Resources.Resource.News;
    //        txtSearchHolder3.Attributes.Add("placeholder", Resources.Resource.News);
    //    }

    //    LisALLtNewsHolder3.Title = ((Session["LNSParam"] == null) ? string.Empty : Session["LNSParam"].ToString());
    //    if (IsSearch || (Session["LNSParam"] != null && Session["LNSParam"].ToString() != string.Empty))
    //        LisALLtNewsHolder3.IsSearch = true;
    //    else
    //        LisALLtNewsHolder3.IsSearch = false;

    //    PageId.Link = "ListNews";
    //    PageId.totalPages = totalPages;
    //    PageId.PgSize = 20;
    //    PageId.NumberPage = totalPages % PageId.PgSize == 0 ? totalPages / PageId.PgSize : totalPages / PageId.PgSize + 1;
    //    if (!PageId.RoutinLoad)
    //        PageId.GetPagingDone(PageId.totalPages, PageId.PgSize, PageId.NumberPage);

    //    if (IsSearch)
    //        LisALLtNewsHolder3.FillNEWS();
    //}
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["LNSParam"] = txtSearch.Text;
        PageId.RoutinLoad = false;
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Page"] != null)
            {
                RouteData.Values.Remove("Page");
            }
        }
        IsSearch = true;
        FillSearch();
    }
    //protected void btnSearchHolder3_Click(object sender, EventArgs e)
    //{
    //    Session["LNSParam"] = txtSearchHolder3.Text;
    //    PageId.RoutinLoad = false;
    //    if (RouteData.Values.Count > 0)
    //    {
    //        if (RouteData.Values["Page"] != null)
    //        {
    //            RouteData.Values.Remove("Page");
    //        }
    //    }
    //    IsSearch = true;
    //    FillSearchHolder3();
    //}
}