using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Post : System.Web.UI.Page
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
            if (Request.UrlReferrer != null)
            {
                if (Request.UrlReferrer.ToString().Contains("?") && Request.Url.PathAndQuery.ToString().Contains("?"))
                {
                    if (Request.UrlReferrer.PathAndQuery.Split('?')[1] ==
                        Request.Url.PathAndQuery.Split('?')[1])
                        txtSearch.Text = ((Session["PSParam"] == null) ? string.Empty : Session["PSParam"].ToString());
                    else
                    {
                        txtSearch.Text = string.Empty;
                        Session["PSParam"] = null;
                    }
                }
                else
                {
                    try
                    {
                        int i = 0;
                        if (Request.UrlReferrer.PathAndQuery.Split('/').Length != 2 &&
                           (Request.UrlReferrer.PathAndQuery.Split('/')[1] != "Post.aspx" || Request.UrlReferrer.PathAndQuery.Split('/')[1] != "Post"))
                            i = Convert.ToInt32(Request.UrlReferrer.PathAndQuery.Split('/')[2]);
                        int j = Convert.ToInt32(Request.Url.PathAndQuery.Split('/')[2]);

                        txtSearch.Text = ((Session["PSParam"] == null) ? string.Empty : Session["PSParam"].ToString());
                    }
                    catch
                    {
                        txtSearch.Text = string.Empty;
                        Session["PSParam"] = null;
                    }
                }
            }
            else
            {
                txtSearch.Text = string.Empty;
                Session["PSParam"] = null;
            }
            FillSearch();
        }
    }

    private void FillSearch()
    {
        int totalPages = Portal.BlogPosts.GetCount(new object[] { "IsShow", true, "BlogPostCategoryId", Request.QueryString["Category"],
            "Title", txtSearch.Text, "KeywordTitle", string.Empty, "KeyWordSearch",(txtSearch.Text!=string.Empty?true:false) });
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

        DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "BlogPost", true);
        bool ShowType = true;

        bool ShowShow = true;
        if (dtsetting.Rows.Count > 0)
        {
            int Type = Convert.ToInt32(dtsetting.Rows[0]["Value"].ToString());

            if (Type == 1 || Type == 3 || Type == 6 || Type == 8 || Type == 10)
            {
                Categorydiv.Visible = false;
                ShowShow = false;
                News.Attributes.Add("class", "col-md-12");
            }

            switch (Type)
            {
                case 3:
                case 4:
                    Module_BlogPosts100 BlogImage = (Module_BlogPosts100)Page.LoadControl("~/Module/BlogPosts100.ascx");
                    BlogImage.Start = Start;
                    BlogImage.Top = End;
                    BlogImage.Title = txtSearch.Text;
                    if (IsSearch || txtSearch.Text != string.Empty)
                        BlogImage.IsSearch = true;
                    else
                        BlogImage.IsSearch = false;
                    if (Request.QueryString["Category"] != null)
                        BlogImage.CategoryId = Convert.ToInt32(Request.QueryString["Category"]);
                    PlcPost.Controls.Add(BlogImage);
                    BlogImage.DataBind();
                    ShowType = false;
                    break;
                case 5:
                case 6:
                    Module_BlogPosts_TopImage BlogTopImage = (Module_BlogPosts_TopImage)Page.LoadControl("~/Module/BlogPosts-TopImage.ascx");
                    BlogTopImage.Start = Start;
                    BlogTopImage.Top = End;
                    BlogTopImage.Title = txtSearch.Text;
                    if (IsSearch || txtSearch.Text != string.Empty)
                        BlogTopImage.IsSearch = true;
                    else
                        BlogTopImage.IsSearch = false;
                    if (Request.QueryString["Category"] != null)
                        BlogTopImage.CategoryId = Convert.ToInt32(Request.QueryString["Category"]);
                    PlcPost.Controls.Add(BlogTopImage);
                    BlogTopImage.DataBind();
                    ShowType = false;
                    break;
                case 7:
                case 8:
                    Module_BlogPosts113 BlogPosts113 = (Module_BlogPosts113)Page.LoadControl("~/Module/BlogPosts113.ascx");
                    BlogPosts113.Start = Start;
                    BlogPosts113.Top = End;
                    BlogPosts113.Title = txtSearch.Text;
                    if (IsSearch || txtSearch.Text != string.Empty)
                        BlogPosts113.IsSearch = true;
                    else
                        BlogPosts113.IsSearch = false;
                    if (Request.QueryString["Category"] != null)
                        BlogPosts113.CategoryId = Convert.ToInt32(Request.QueryString["Category"]);
                    PlcPost.Controls.Add(BlogPosts113);
                    BlogPosts113.DataBind();
                    ShowType = false;
                    break;

                case 9:
                case 10:
                    Module_BlogPosts_TopTitleAndImage TopTitleAndImage = (Module_BlogPosts_TopTitleAndImage)Page.LoadControl("~/Module/BlogPosts-TopTitleAndImage.ascx");
                    TopTitleAndImage.Start = Start;
                    TopTitleAndImage.Top = End;
                    TopTitleAndImage.Title = txtSearch.Text;
                    if (IsSearch || txtSearch.Text != string.Empty)
                        TopTitleAndImage.IsSearch = true;
                    else
                        TopTitleAndImage.IsSearch = false;
                    if (Request.QueryString["Category"] != null)
                        TopTitleAndImage.CategoryId = Convert.ToInt32(Request.QueryString["Category"]);
                    PlcPost.Controls.Add(TopTitleAndImage);
                    TopTitleAndImage.DataBind();
                    ShowType = false;
                    break;
            }
        }
        if (ShowType == true)
        {
            Module_BlogPosts Blog = (Module_BlogPosts)Page.LoadControl("~/Module/BlogPosts.ascx");
            Blog.Start = Start;
            Blog.Top = End;
            Blog.Title = txtSearch.Text;
            if (IsSearch || txtSearch.Text != string.Empty)
                Blog.IsSearch = true;
            else
                Blog.IsSearch = false;
            if (Request.QueryString["Category"] != null)
                Blog.CategoryId = Convert.ToInt32(Request.QueryString["Category"]);
            PlcPost.Controls.Add(Blog);
            Blog.DataBind();
        }

        if (Request.QueryString["Category"] != null)
        {
            int Id = Convert.ToInt32(Request.QueryString["Category"]);
            DataTable dt = Portal.BlogPostCategory.SelectRow(Id);
            if (dt.Rows.Count > 0)
            {
                lblTitle.Text = dt.Rows[0]["Title"].ToString();
                //ViewState["SearchText"] = dt.Rows[0]["Title"].ToString();
                txtSearch.Attributes.Add("placeholder", dt.Rows[0]["Title"].ToString());
                Page.Title = dt.Rows[0]["Title"].ToString();
                Page.MetaKeywords = dt.Rows[0]["Title"].ToString();
                Page.MetaDescription = dt.Rows[0]["Description"].ToString();
            }
            if (ShowShow == true)
                CategoryWithSubCategory.CategoryId = Id;
        }
        else
        {
            lblTitle.Text = Resources.Resource.BlogPosts;
            txtSearch.Attributes.Add("placeholder", Resources.Resource.BlogPosts);
        }

        PageId.Link = "Post";
        PageId.PgSize = 20;
        PageId.NumberPage = totalPages % PageId.PgSize == 0 ? totalPages / PageId.PgSize : totalPages / PageId.PgSize + 1;
        PageId.totalPages = totalPages;
        if (!PageId.RoutinLoad)
            PageId.GetPagingDone(PageId.totalPages, PageId.PgSize, PageId.NumberPage);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Session["PSParam"] = txtSearch.Text;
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
}