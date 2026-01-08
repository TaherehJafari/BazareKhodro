using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;


public partial class Module_HorizontalMenu : System.Web.UI.UserControl
{
    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public string MainElement { get; set; }
    public string ElementId { get; set; }
    public string ElementClass { get; set; }
    public string  Direction { get; set; }
    public string iClass { get; set; }

    public string ActiveElementClass { get; set; }
    public bool IsShowIndex
    {
        get
        {
            return isShowIndex;
        }
        set
        {
            isShowIndex = value;
        }
    }
    private bool isShowIndex = true;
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
    private bool showTitle = true;

   


    protected void Page_Load(object sender, EventArgs e)
    {
        if (MainElement==null || MainElement.Length == 0)
            MainElement = "div";
        if (ElementClass==null || ElementClass.Length == 0)
            ElementClass = "btn-group btn-group-justified";
        if (ElementId==null || ElementId.Length == 0)
            ElementId = "";
        HtmlGenericControl divAll = new HtmlGenericControl(MainElement);
          divAll.Attributes.Add("class", ElementClass);
        if (ElementId.Length > 0)
            divAll.Attributes.Add("id", ElementId);
        if(Direction!=null && Direction.Length > 0)
            divAll.Attributes.Add("dir", Direction);
        DataTable dt = Portal.Menu.SelectAllClient(ParentId, PublicId, IsShowIndex); 
        VMenu.Controls.Add(BindMenuTop(ParentId == null ? 0 : ParentId, divAll, dt));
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
            int index = 0;
            foreach (DataRow catSub in subCategoryResult)
            {
                index++;
                if (Convert.ToInt16(catSub["MenuType"]) == Convert.ToInt16(Portal.EnumHelper.MenuType.MegaMenu))
                    GenerateMenuWithDesc(catId, ul, subCategory, catSub);
                if (Convert.ToInt16(catSub["MenuType"]) == Convert.ToInt16(Portal.EnumHelper.MenuType.ParentChild))
                    GenerateMenuMultiResponsive(ul, subCategory, catSub, index);
            }
        }
        catch (Exception ex) { }
        return ul;
    }

    private void GenerateMenuMultiResponsive(HtmlGenericControl ul, DataTable subCategory, DataRow catSub, int index)
    {
        if (Convert.ToInt16(catSub["Type"]) == 1 || Convert.ToInt16(catSub["Type"]) == 2 || Convert.ToInt16(catSub["Type"]) == 3 || Convert.ToInt16(catSub["Type"]) == 7)
        {
            // HtmlGenericControl li = new HtmlGenericControl("li");
            //li.Attributes.Add("class", "dropdown");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (index == 1)
                hl.Attributes.Add("class", "btn active menu-irem-number-" + index);
            else
                hl.Attributes.Add("class", "btn  menu-irem-number-" + index);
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
            ul.Controls.Add(hl);

            /// ul.Controls.Add(li);


        }

        if (Convert.ToInt16(catSub["Type"]) == 4)
        {
            int ParentIdCategory = 0;

            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl ulAll = new HtmlGenericControl("ul");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (Convert.ToBoolean(catSub["NewTab"]))
                hl.Target = "_blank";
            if (showTitle == true)
            {
                span.InnerText = catSub["Title"].ToString();
                hl.Controls.Add(span);
            }

            Boolean OnlyUserAccess = false;
            if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
            {
                if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    OnlyUserAccess = true;
                }
            }

            li.Controls.Add(hl);
            ul.Controls.Add(li);

            DataTable dtCategory = Portal.Category.SelectAllClient(null);
            if (dtCategory.Rows.Count > 0)
            {
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");
                HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                ulchild.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulchild.Attributes.CssStyle.Add("opacity", "1");
                ulchild.Style.Add(HtmlTextWriterStyle.Display, "none");

                li.Controls.Add(ulchild);
                BindCategory(ParentIdCategory, ulchild, dtCategory, OnlyUserAccess);
            }
        }

        if (Convert.ToInt16(catSub["Type"]) == 5)
        {
            int ParentIdCategory = 0;

            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl ulAll = new HtmlGenericControl("ul");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (Convert.ToBoolean(catSub["NewTab"]))
                hl.Target = "_blank";
            if (showTitle == true)
            {
                span.InnerText = catSub["Title"].ToString();
                hl.Controls.Add(span);
            }

            Boolean OnlyUserAccess = false;
            if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
            {
                if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    OnlyUserAccess = true;
                }
            }
            li.Controls.Add(hl);
            ul.Controls.Add(li);

            DataTable dtCategoryNews = Portal.NewsCategory.SelectAllClient();
            if (dtCategoryNews.Rows.Count > 0)
            {
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");
                HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                ulchild.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulchild.Attributes.CssStyle.Add("opacity", "1");
                ulchild.Style.Add(HtmlTextWriterStyle.Display, "none");

                li.Controls.Add(ulchild);
                BindCategoryNews(ParentIdCategory, ulchild, dtCategoryNews, OnlyUserAccess);//
            }
        }

        if (Convert.ToInt16(catSub["Type"]) == 6)
        {
            int ParentIdCategory = 0;

            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl ulAll = new HtmlGenericControl("ul");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (Convert.ToBoolean(catSub["NewTab"]))
                hl.Target = "_blank";
            if (showTitle == true)
            {
                span.InnerText = catSub["Title"].ToString();
                hl.Controls.Add(span);
            }

            Boolean OnlyUserAccess = false;
            if (Function.GetNotNullBooleanValue(catSub["Access"].ToString()) == true)
            {
                if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    OnlyUserAccess = true;
                }
            }

            li.Controls.Add(hl);
            ul.Controls.Add(li);

            DataTable dtCategoryPost = Portal.BlogPostCategory.SelectAllClient();
            if (dtCategoryPost.Rows.Count > 0)
            {
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");
                HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                ulchild.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulchild.Attributes.CssStyle.Add("opacity", "1");
                ulchild.Style.Add(HtmlTextWriterStyle.Display, "none");

                li.Controls.Add(ulchild);

                BindCategoryPost(ParentIdCategory, ulchild, dtCategoryPost, OnlyUserAccess);
            }
        }
    }

    private void GenerateMenuWithDesc(int? catId, HtmlGenericControl ul, DataTable subCategory, DataRow catSub)
    {
        bool Iscreated = false;
        if (((Convert.ToInt16(catSub["Type"]) == 7 || Convert.ToInt16(catSub["Type"]) == 1 || Convert.ToInt16(catSub["Type"]) == 2 || Convert.ToInt16(catSub["Type"]) == 3) && catId != 0) || (catId == 0 && Convert.ToInt16(catSub["PositionId"]) == 2))        // || (catId == 0 && Convert.ToInt16(catSub["PositionId"]) == 2 )        && Convert.ToInt16(catSub["Type"]) != 3 && Convert.ToInt16(catSub["Type"]) != 2 && Convert.ToInt16(catSub["Type"]) !=1
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            HtmlGenericControl span = new HtmlGenericControl("span");
            Iscreated = true;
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
            if (iClass != null && iClass.Length > 0)
            {
                HtmlGenericControl i = new HtmlGenericControl("i");
                i.Attributes.Add("class", iClass);
                hl.Controls.Add(i);
                //li.Attributes.Add("class", LiClass);
            }
            li.Controls.Add(hl);
            if (ul.Controls.Count == 0 && ActiveElementClass!=null)/////////////////////////////////////////
               li.Attributes.Add("class", ActiveElementClass);
           
            ul.Controls.Add(li);
           
        }

        if ((Convert.ToInt16(catSub["Type"]) == 7 || Convert.ToInt16(catSub["Type"]) == 1) && catId == 0 && !Iscreated)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes["class"] = "dropdown megamenu-fw";
            HyperLink hl = new HyperLink();
            hl.Attributes.Add("class", "dropdown-toggle");
            hl.Attributes["data-toggle"] = "dropdown";

            Image img = new Image();

            HtmlGenericControl ulSubDiv = new HtmlGenericControl("ul");
            ulSubDiv.Attributes["class"] = "dropdown-menu megamenu-content animated fadeOutUp";
            HtmlGenericControl lides = new HtmlGenericControl("li");
            HtmlGenericControl divRow = new HtmlGenericControl("div");
            divRow.Attributes.Add("class", "row");

            HtmlGenericControl divMenu = new HtmlGenericControl("div");
            divMenu.Attributes.Add("class", "col-menu col-sm-10");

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
            hl.Controls.Add(DivTitle);
            li.Controls.Add(hl);
            if (dr.Count() > 0)
            {
                DataTable dtSubDiv = dr.CopyToDataTable();
                DataTable dt = Portal.Menu.SelectRow(Convert.ToInt32(catSub["Id"]));
                divMenu.InnerHtml = dt.Rows[0]["Description"].ToString();

                HtmlGenericControl ulinto = new HtmlGenericControl("ul");
                ulinto.Attributes.Add("class", "menu-col");
                //HtmlGenericControl li4 = new HtmlGenericControl("li");

                //li4.Attributes["class"] = "col-menu col-sm-4";
                //li4.Controls.Add(BindMenuTop(ParentId, ulinto, dtSubDiv));
                //divRow.Controls.Add(li4);

                HtmlGenericControl div4 = new HtmlGenericControl("div");
                div4.Attributes.Add("class", "col-menu col-sm-2");
                div4.Controls.Add(BindMenuTop(ParentId, ulinto, dtSubDiv));
                divRow.Controls.Add(div4);

                divRow.Controls.Add(divMenu);
                lides.Controls.Add(divRow);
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

            BindCategory(ParentIdCategory, ul, dtCategory, OnlyUserAccess);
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

    public HtmlGenericControl BindCategoryNews(int? catId, HtmlGenericControl ul, DataTable subCategory, Boolean OnlyUserAccess)
    {
        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl span = new HtmlGenericControl("span");
            HyperLink hl = new HyperLink();

            hl.NavigateUrl = Page.GetRouteUrl("ListNews", new { Category = category["Id"] });

            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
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
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");

                ul.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ul.Attributes.CssStyle.Add("opacity", "1");
                ul.Style.Add(HtmlTextWriterStyle.Display, "none");

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulCategory.Attributes.CssStyle.Add("opacity", "1");
                ulCategory.Style.Add(HtmlTextWriterStyle.Display, "none");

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
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();

            hl.NavigateUrl = Page.GetRouteUrl("Post", new { Category = category["Id"] });

            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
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
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");

                ul.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ul.Attributes.CssStyle.Add("opacity", "1");
                ul.Style.Add(HtmlTextWriterStyle.Display, "none");

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulCategory.Attributes.CssStyle.Add("opacity", "1");
                ulCategory.Style.Add(HtmlTextWriterStyle.Display, "none");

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
            li.Attributes.Add("class", "dropdown");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();
            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 1)
                hl.NavigateUrl = Page.GetRouteUrl("Category", new { CategoryId = category["Id"] });

            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 2)
                hl.NavigateUrl = Page.GetRouteUrl("ListProduct", new { ListProductId = category["Id"] });

            if (Session["UserId"] == null)
            {
                if (OnlyUserAccess == true)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
                {
                    hl.NavigateUrl = "/AccessDeny.aspx";
                }
            }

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
                hl.Attributes.Add("class", "dropdown-toggle");
                hl.Attributes.Add("data-toggle", "dropdown");

                ul.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ul.Attributes.CssStyle.Add("opacity", "1");
                ul.Style.Add(HtmlTextWriterStyle.Display, "none");

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu animated fadeOutUp");
                ulCategory.Attributes.CssStyle.Add("opacity", "1");
                ulCategory.Style.Add(HtmlTextWriterStyle.Display, "none");

                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                BindCategory(catId, ulCategory, subCategory, OnlyUserAccess);
            }
        }
        return ul;
    }


}