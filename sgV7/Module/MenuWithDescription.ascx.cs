using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_MenuWithDescription : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {

        }
    
        HtmlGenericControl ulAll = new HtmlGenericControl("ul");
        DataTable dt = Portal.Menu.SelectAllClient(ParentId, PublicId, IsShowIndex);
        ulAll.Attributes.Add("class", "nav navbar-nav");

        VMenu.Controls.Add(BindMenuTop(ParentId == null ? 0 : ParentId, ulAll, dt));


    }

    static public string UrlDecode(string decode)
    {
        if (decode == null) return null;
        decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");
        return HttpUtility.UrlDecode(decode);
    }

    public HtmlGenericControl BindMenuTop(int? catId, HtmlGenericControl ul, DataTable subCategory)
    {
        try
        {


            string CatId = "=" + catId.ToString();
            var subCategoryResult = subCategory.Select("IdParent" + CatId);

            foreach (DataRow catSub in subCategoryResult)
            {


                if ((Convert.ToInt16(catSub["Type"]) == 7 || Convert.ToInt16(catSub["Type"]) == 1 || Convert.ToInt16(catSub["Type"]) == 2 || Convert.ToInt16(catSub["Type"]) == 3) && catId != 0)
                {
                    HtmlGenericControl li = new HtmlGenericControl("li");
                    HtmlGenericControl span = new HtmlGenericControl("span");


                    HyperLink hl = new HyperLink();

                    if (Convert.ToBoolean(catSub["NewTab"]))
                        hl.Target = "_blank";
                    if (Convert.ToInt16(catSub["Type"]) == 1)
                        hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(catSub["Title"].ToString()), Id = catSub["Id"] });
                    if (Convert.ToInt16(catSub["Type"]) == 2)
                    {
                        Uri uc = new Uri(catSub["PageId"].ToString());
                        hl.NavigateUrl = "/" + uc.Segments[uc.Segments.Count() - 1];
                    }
                    if (Convert.ToInt16(catSub["Type"]) == 3)
                    {
                        if (!Convert.ToBoolean(catSub["OpenIframe"]))
                            hl.NavigateUrl = catSub["PageId"].ToString().ToLower().StartsWith("http") ? catSub["PageId"].ToString() : (catSub["PageId"].ToString().ToLower().StartsWith("/") ? catSub["PageId"].ToString() : "http://" + catSub["PageId"].ToString());
                        else
                            hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(catSub["Title"].ToString()), Id = catSub["Id"] });
                    }

                    if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
                    {
                        if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                        {
                            hl.NavigateUrl = "/AccessDeny.aspx";

                        }
                    }




                    if (catSub["Image"].ToString() != "")
                    {
                        Image img = new Image();
                        img.Attributes.Add("class", "icon-menu");
                        img.ImageUrl = "~/Upload/Menu/Small/" + catSub["Image"].ToString();
                        img.ToolTip = catSub["Title"].ToString();
                        hl.Controls.Add(img);

                    }
                    if (showTitle == true)
                    {
                        span.InnerText = catSub["Title"].ToString();
                        hl.Controls.Add(span);
                    }
                    li.Controls.Add(hl);

                    ul.Controls.Add(li);

                    //DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                    //if (child.Length > 0)
                    //{
                    //    HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                    //    li.Controls.Add(ulchild);
                    //    ParentId = Convert.ToInt32(catSub["Id"]);
                    //    BindMenuTop(ParentId, ulchild, subCategory);
                    //}
                }


                if ((Convert.ToInt16(catSub["Type"]) == 7 || Convert.ToInt16(catSub["Type"]) == 1) && catId == 0)
                {

                    HtmlGenericControl li = new HtmlGenericControl("li");
                    li.Attributes["class"] = "dropdown mega-dropdown";
                    HyperLink hl = new HyperLink();
                    hl.Attributes["class"] = "dropdown-toggle main-a";
                    hl.Attributes["data-toggle"] = "dropdown";
                    Image img = new Image();

                    // hl.NavigateUrl = "#";
                    //HttpUtility.UrlDecode(HttpUtility.UrlDecode(Page.GetRouteUrl("Menu", new { Title = catSub["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), Id = catSub["Id"] }), Response.ContentEncoding));



                    HtmlGenericControl lides = new HtmlGenericControl("li");
                    HtmlGenericControl ulSubDiv = new HtmlGenericControl("ul");
                    ulSubDiv.Attributes["class"] = "dropdown-menu mega-dropdown-menu";
                    lides.Attributes["class"] = "col-sm-8";



                    ParentId = Convert.ToInt32(catSub["Id"]);
                    DataRow[] dr = subCategory.Select("IdParent=" + ParentId);





                    hl.Text = catSub["Title"].ToString();

                    if (catSub["Image"].ToString() != "")
                    {
                        img.Attributes.Add("class", "icon-menu");
                        img.ImageUrl = "~/Upload/Menu/Small/" + catSub["Image"].ToString();
                        hl.Controls.Add(img);
                    }

                    HtmlGenericControl DivTitle = new HtmlGenericControl("span");

                    DivTitle.InnerHtml = catSub["Title"].ToString();
                    DivTitle.Attributes["class"] = "submenu_Title";
                    hl.Controls.Add(DivTitle);
                    HtmlGenericControl sp = new HtmlGenericControl("span");
                    sp.Attributes["class"] = "caret";
                    hl.Controls.Add(sp);
                    li.Controls.Add(hl);
                    if (dr.Count() > 0)
                    {
                        DataTable dtSubDiv = dr.CopyToDataTable();
                        //liSubDiv.Controls.Add(BindMenuTop(ParentId, ulSubDiv, dtSubDiv));

                        DataTable dt = Portal.Menu.SelectRow(Convert.ToInt32(catSub["Id"]));
                        lides.InnerHtml = dt.Rows[0]["Description"].ToString();

                        HtmlGenericControl ulinto = new HtmlGenericControl("ul");
                        HtmlGenericControl li4 = new HtmlGenericControl("li");

                        li4.Attributes["class"] = "col-sm-4";
                        li4.Controls.Add(BindMenuTop(ParentId, ulinto, dtSubDiv));
                        ulSubDiv.Controls.Add(li4);
                        ulSubDiv.Controls.Add(lides);


                    }
                    li.Controls.Add(ulSubDiv);
                    ul.Controls.Add(li);
                }


                if (Convert.ToInt16(catSub["Type"]) == 4 && catId != 0)
                {

                    DataTable dtCategory = Portal.Category.SelectAllClient(null);
                    int ParentIdCategory = 0;

                    HtmlGenericControl li = new HtmlGenericControl("li");
                    HtmlGenericControl ulAll = new HtmlGenericControl("ul");
                    Boolean OnlyUserAccess = false;


                    if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
                    {
                        if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                        {
                            OnlyUserAccess = true;

                        }
                    }

                    BindCategory(ParentIdCategory, ul, dtCategory, OnlyUserAccess);//

                }


                if (Convert.ToInt16(catSub["Type"]) == 5 && catId != 0)
                {

                    DataTable dtCategoryNews = Portal.NewsCategory.SelectAllClient();
                    int ParentIdCategory = 0;

                    HtmlGenericControl li = new HtmlGenericControl("li");
                    HtmlGenericControl ulAll = new HtmlGenericControl("ul");
                    Boolean OnlyUserAccess = false;


                    if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
                    {
                        if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                        {
                            OnlyUserAccess = true;

                        }
                    }

                    BindCategoryNews(ParentIdCategory, ul, dtCategoryNews, OnlyUserAccess);//
                }



                if (Convert.ToInt16(catSub["Type"]) == 6 && catId != 0)
                {

                    DataTable dtCategoryNews = Portal.BlogPostCategory.SelectAllClient();
                    int ParentIdCategory = 0;

                    HtmlGenericControl li = new HtmlGenericControl("li");
                    HtmlGenericControl ulAll = new HtmlGenericControl("ul");
                    Boolean OnlyUserAccess = false;


                    if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
                    {
                        if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                        {
                            OnlyUserAccess = true;

                        }
                    }

                    BindCategoryPost(ParentIdCategory, ul, dtCategoryNews, OnlyUserAccess);//
                }

            }
        }
        catch (Exception ex) { }
        return ul;
    }


    public HtmlGenericControl BindCategoryNews(int? catId, HtmlGenericControl ul, DataTable subCategory, Boolean OnlyUserAccess)
    {
        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();

            hl.NavigateUrl = Page.GetRouteUrl("ListNews", new { Category = category["Id"] });




            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    // hl.Attributes.Add("notAccess", "1");
                    // hl.NavigateUrl = "#";

                    hl.NavigateUrl = "/AccessDeny.aspx";

                }
            }



            if (category["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = "~/Upload/NewsCategory/" + category["Image"].ToString();
                img.ToolTip = category["Title"].ToString();
                hl.Controls.Add(img);

            }
            if (showTitle == true)
            {
                span.InnerText = category["Title"].ToString();
                hl.Controls.Add(span);
            }
            li.Controls.Add(hl);

            ul.Controls.Add(li);
            DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");

                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                BindCategoryNews(catId, ulCategory, subCategory, OnlyUserAccess);
            }
        }
        return ul;
    }


    public HtmlGenericControl BindCategoryPost(int? catId, HtmlGenericControl ul, DataTable subCategory, Boolean OnlyUserAccess)
    {

        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();

            hl.NavigateUrl = Page.GetRouteUrl("Post", new { Category = category["Id"] });




            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    // hl.Attributes.Add("notAccess", "1");
                    // hl.NavigateUrl = "#";

                    hl.NavigateUrl = "/AccessDeny.aspx";

                }
            }



            if (category["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = "~/Upload/BlogPostCategory/" + category["Image"].ToString();
                img.ToolTip = category["Title"].ToString();
                hl.Controls.Add(img);

            }
            if (showTitle == true)
            {
                span.InnerText = category["Title"].ToString();
                hl.Controls.Add(span);
            }
            li.Controls.Add(hl);

            ul.Controls.Add(li);
            DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");

                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                BindCategoryPost(catId, ulCategory, subCategory, OnlyUserAccess);
            }
        }
        return ul;

    }

    public HtmlGenericControl BindCategory(int? catId, HtmlGenericControl ul, DataTable subCategory, Boolean OnlyUserAccess)
    {

        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 1)
                hl.NavigateUrl = Page.GetRouteUrl("Category", new { CategoryId = category["Id"] });


            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 2)
                hl.NavigateUrl =Page.GetRouteUrl("ListProduct", new { ListProductId = category["Id"] });


            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    // hl.Attributes.Add("notAccess", "1");
                    // hl.NavigateUrl = "#";

                    hl.NavigateUrl = "/AccessDeny.aspx";

                }
            }



            //if (category["Image"].ToString() != "")
            //{
            //    Image img = new Image();
            //    img.Attributes.Add("class", "icon-menu");
            //    img.ImageUrl = "~/Upload/Category/Small/" + category["Image"].ToString();
            //    img.ToolTip = category["Title"].ToString();
            //    hl.Controls.Add(img);

            //}
            if (showTitle == true)
            {
                span.InnerText = category["Title"].ToString();
                hl.Controls.Add(span);
            }
            li.Controls.Add(hl);

            ul.Controls.Add(li);
            DataRow[] child = subCategory.Select("IdParent=" + category["Id"].ToString());

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");

                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                BindCategory(catId, ulCategory, subCategory, OnlyUserAccess);
            }
        }
        return ul;

    }
    private bool showTitle = true;
    public bool ShowTitle
    {
        get
        {
            return showTitle;
        }
        set
        {
            showTitle = value;
        }
    }


    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public int Category { get; set; }
    public Boolean? IsShowIndex { get; set; }

}