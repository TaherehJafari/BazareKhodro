using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_CategoryWithSubCategory : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Plctree.Controls.Add(BindMenuTop());
    }


    public HtmlGenericControl BindMenuTop()
    {
        HtmlGenericControl ul = new HtmlGenericControl("ul");
        int? IdSelect = null;
        int Number = 0;
        ul.Attributes.Add("Id", "menu-group-0");
        ul.Attributes.Add("class", "nav menu");
        try
        {
            if (Type == 1)//دسته بندی محصولات
            {
                DataTable dtCategory = Portal.Category.SelectAllClient(null, null, null, null, CategoryId);
                int ParentIdCategory = 0;

                if (dtCategory.Rows.Count > 0)
                {
                    BindCategory(ParentIdCategory, ref ul, dtCategory, "menu-group-0", Number);//
                }
            }
            if (Type == 2)//دسته بندی اخبار
            {
                DataTable dtCategoryNews = Portal.NewsCategory.SelectAllClient(CategoryId);
                if (dtCategoryNews.Rows.Count > 0)
                {
                    int ParentIdCategory = 0;
                    BindCategoryNews(ParentIdCategory, ref ul, dtCategoryNews, "menu-group-0", Number);
                }
                else
                {
                    HtmlGenericControl Caegorydiv = (HtmlGenericControl)Parent.FindControl("Categorydiv");
                    HtmlGenericControl MyDiv = (HtmlGenericControl)Parent.FindControl("News");
                    MyDiv.Attributes.Add("class", "col-md-12");
                    Caegorydiv.Visible = false;
                }
            }
            if (Type == 3)//دسته بندی بلاگ پست
            {
                DataTable dtCategoryNews = Portal.BlogPostCategory.SelectAllClient(CategoryId);
                if (dtCategoryNews.Rows.Count > 0)
                {
                    int ParentIdCategory = 0;
                    BindCategoryPost(ParentIdCategory, ref ul, dtCategoryNews, "menu-group-0", Number);//
                }
                else
                {
                    HtmlGenericControl Caegorydiv = (HtmlGenericControl)Parent.FindControl("Categorydiv");
                    HtmlGenericControl MyDiv = (HtmlGenericControl)Parent.FindControl("News");
                    MyDiv.Attributes.Add("class", "col-md-12");
                    Caegorydiv.Visible = false;
                }
            }
            if (Type == 4) //دسته بندی منو
            {
                DataTable dtCategoryNews;
                if (CategoryId != null)
                    dtCategoryNews = Portal.Menu.SelectAllClient((int)CategoryId);
                else
                    dtCategoryNews = Portal.Menu.SelectAllClient(null, 1, null);
                if (dtCategoryNews.Rows.Count > 0)
                {
                    int ParentIdCategory = 0;
                    BindCategoryMenu(ParentIdCategory, ul, dtCategoryNews, "menu-group-0", Number);//
                }
                else
                {
                    HtmlGenericControl Categorydiv = (HtmlGenericControl)Parent.FindControl("Categorydiv");
                    HtmlGenericControl Menudiv = (HtmlGenericControl)Parent.FindControl("Menumain");
                    Menudiv.Attributes.Add("class", "col-md-12");
                    Categorydiv.Visible = false;
                }
            }
            if (Type == 5) //دسته بندی آگهی
            {
                DataTable dtCategory = AdvCategory.SelectAllClient(null, null, null, null, CategoryId);
                int ParentIdCategory = 0;

                if (dtCategory.Rows.Count > 0)
                {
                    BindCategoryAdv(ParentIdCategory, ref ul, dtCategory, "menu-group-0", Number);//
                }
            }
        }
        catch (Exception ex) { }
        return ul;
    }

    public HtmlGenericControl BindCategoryMenu(int? catId, HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");

            if (CategoryId != null)
            {
                if (Convert.ToBoolean(category["CheckSelect"]))
                {
                    if (category["Id"].ToString() == CategoryId.ToString())
                        li.Attributes.Add("class", "item-" + category["Id"] + " current active");
                    else
                        li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent  active");

                }
                else
                    li.Attributes.Add("class", "item-" + category["Id"]);
            }
            else
                li.Attributes.Add("class", "item-" + category["Id"]);



            //<li class="item-1 deeper parent
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");

            HyperLink hl = new HyperLink();


            if (Convert.ToBoolean(category["NewTab"]))
            {
                span.InnerText = category["Title"].ToString();
                hl.Target = "_blank";
            }
            if (Convert.ToInt16(category["Type"]) == 1)
            {
                span.InnerText = category["Title"].ToString();
                hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title =Encrypt.EncodeText(category["Title"].ToString()), Id = category["Id"] });
            } if (Convert.ToInt16(category["Type"]) == 2)
            {
                Uri uc = new Uri(category["PageId"].ToString());
                hl.NavigateUrl = "/" + uc.Segments[uc.Segments.Count() - 1];
                span.InnerText = category["Title"].ToString();
            }
            if (Convert.ToInt16(category["Type"]) == 3)
            {
                if (!Convert.ToBoolean(category["OpenIframe"]))
                    hl.NavigateUrl = category["PageId"].ToString().ToLower().StartsWith("http") ? category["PageId"].ToString() : (category["PageId"].ToString().ToLower().StartsWith("/") ? category["PageId"].ToString() : "http://" + category["PageId"].ToString());
                else
                    hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title =Encrypt.EncodeText(category["Title"].ToString()), Id = category["Id"] });
                span.InnerText = category["Title"].ToString();
            }

            if (Convert.ToInt16(category["Type"]) == 7)
            {
                span.InnerText = category["Title"].ToString();
            }


            if (Convert.ToInt16(category["Type"]) == 4)//محصولات
            {
                DataTable dtCategory = Portal.Category.SelectAllClient(null, null, null, null, null);
                int ParentIdCategory = 0;
                BindCategory(ParentIdCategory, ref ul, dtCategory, "menu-group-0", Number);//
            }


            if (Convert.ToInt16(category["Type"]) == 5)//دسته بندی اخبار
            {

                DataTable dtCategoryNews = Portal.NewsCategory.SelectAllClient();
                if (dtCategoryNews.Rows.Count > 0)
                {

                    int ParentIdCategory = 0;
                    BindCategoryNews(ParentIdCategory, ref ul, dtCategoryNews, "menu-group-0", Number);

                }
            }


            if (Convert.ToInt16(category["Type"]) == 6)//دسته بندی پست مطالب
            {
                DataTable dtCategoryNews = Portal.BlogPostCategory.SelectAllClient();
                if (dtCategoryNews.Rows.Count > 0)
                {
                    int ParentIdCategory = 0;
                    BindCategoryPost(ParentIdCategory, ref ul, dtCategoryNews, "menu-group-0", Number);//

                }
            }


            DataRow[] child = subCategory.Select("IdParent=" + category["Id"].ToString());

            if (child.Length > 0)
            {
                Number += 1;
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                //  data-toggle="collapse" data-parent="#menu-group-1" href="#sub-item-1" class="sign"
                spanicon.Attributes.Add("data-toggle", "collapse");
                spanicon.Attributes.Add("data-parent", "#" + Idul);
                spanicon.Attributes.Add("href", "#sub-item-" + category["Id"].ToString());
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");
                //string ss = category["Id"].ToString();

                //if (category["Id"].ToString() == CategoryId.ToString())

                //    liIcon.Attributes.Add("class", "glyphicon glyphicon-minus icon-white");
                //else
                //    liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");


                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }
            else
            {
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                //liIcon.Attributes.Add("class", "glyphicon glyphicon-play");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }


            if (category["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = "~/Upload/NewsCategory/" + category["Image"].ToString();
                img.ToolTip = category["Title"].ToString();
                hl.Controls.Add(img);

            }
            hl.Controls.Add(span);
            li.Controls.Add(hl);

            ul.Controls.Add(li);


            if (child.Length > 0)
            {

                li.Attributes.Add("class", li.Attributes["class"] + " parent");
                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                if (category["Id"].ToString() == CategoryId.ToString())
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse in");
                else
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse");

                ulCategory.Attributes.Add("Id", "sub-item-" + category["Id"].ToString());
                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                // class="children nav-child unstyled small collapse" id="sub-item-1"
                BindCategoryMenu(catId, ulCategory, subCategory, ulCategory.ID, Number);
            }
        }
        return ul;

    }
    
    public HtmlGenericControl BindCategoryNews(int? catId, ref HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");

            if (CategoryId != null)
            {
                if (Convert.ToBoolean(category["CheckSelect"]))
                {
                    if (category["Id"].ToString() == CategoryId.ToString())
                        li.Attributes.Add("class", "item-" + category["Id"] + " current active");
                    else
                        li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");

                }
                else
                    li.Attributes.Add("class", "item-" + category["Id"]);
            }
            else
                li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");



            //<li class="item-1 deeper parent
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");
            HyperLink hl = new HyperLink();

            hl.NavigateUrl = "/ListNews/?Category=" + category["Id"];
              //  Page.GetRouteUrl("ListNews", new { Category = category["Id"] });





            span.InnerText = category["Title"].ToString();

            DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());

            if (child.Length > 0)
            {
                Number += 1;

                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                //  data-toggle="collapse" data-parent="#menu-group-1" href="#sub-item-1" class="sign"
                spanicon.Attributes.Add("data-toggle", "collapse");
                spanicon.Attributes.Add("data-parent", "#" + Idul);
                spanicon.Attributes.Add("href", "#sub-item-" + category["Id"].ToString());
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }
            else
            {
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                //liIcon.Attributes.Add("class", "glyphicon glyphicon-play");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }


            if (category["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = "~/Upload/NewsCategory/" + category["Image"].ToString();
                img.ToolTip = category["Title"].ToString();
                hl.Controls.Add(img);

            }
            hl.Controls.Add(span);
            li.Controls.Add(hl);

            ul.Controls.Add(li);


            if (child.Length > 0)
            {

                li.Attributes.Add("class", li.Attributes["class"] + " parent");
                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                if (category["Id"].ToString() == CategoryId.ToString() || CategoryId == null)
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse in");
                else
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse");
                ulCategory.Attributes.Add("Id", "sub-item-" + category["Id"].ToString());
                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                // class="children nav-child unstyled small collapse" id="sub-item-1"
                BindCategoryNews(catId, ref ulCategory, subCategory, ulCategory.ID, Number);
            }
        }
        return ul;

    }

    public HtmlGenericControl BindCategoryPost(int? catId, ref HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());

                      if (CategoryId != null)
            {
                if (Convert.ToBoolean(category["CheckSelect"]))
                {
                    if (category["Id"].ToString() == CategoryId.ToString())
                        li.Attributes.Add("class", "item-" + category["Id"] + " current active");
                    else
                        li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");

                }
                else
                    li.Attributes.Add("class", "item-" + category["Id"]);
            }
            else
                          li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");

            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");
            HyperLink hl = new HyperLink();

            hl.NavigateUrl ="/Post/?Category="+ category["Id"];





            span.InnerText = category["Title"].ToString();

          
            if (child.Length > 0)
            {
                Number += 1;
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                //  data-toggle="collapse" data-parent="#menu-group-1" href="#sub-item-1" class="sign"
                spanicon.Attributes.Add("data-toggle", "collapse");
                spanicon.Attributes.Add("data-parent", "#" + Idul);
                spanicon.Attributes.Add("href", "#sub-item-" + category["Id"].ToString());
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");

                liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");

                //else
                //    liIcon.Attributes.Add("class", "glyphicon glyphicon-minus icon-white");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }
            else
            {
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                //liIcon.Attributes.Add("class", "glyphicon glyphicon-play");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }


            if (category["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = "~/Upload/BlogPostCategory/" + category["Image"].ToString();
                img.ToolTip = category["Title"].ToString();
                hl.Controls.Add(img);

            }
            hl.Controls.Add(span);
            li.Controls.Add(hl);

            ul.Controls.Add(li);


            if (child.Length > 0)
            {

                li.Attributes.Add("class", li.Attributes["class"] + " parent");
                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                if (category["Id"].ToString() == CategoryId.ToString() || CategoryId==null)
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse in");
                else
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse");

                ulCategory.Attributes.Add("Id", "sub-item-" + category["Id"].ToString());
                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                // class="children nav-child unstyled small collapse" id="sub-item-1"
                BindCategoryPost(catId, ref ulCategory, subCategory, ulCategory.ID, Number);
            }

        }
        return ul;

    }
    
    public HtmlGenericControl BindCategory(int? catId, ref HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");

            if (CategoryId != null)
            {
                if (Convert.ToBoolean(category["CheckSelect"]))
                {
                    if (category["Id"].ToString() == CategoryId.ToString())
                        li.Attributes.Add("class", "item-" + category["Id"] + " current active");
                    else
                        li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");

                }
                else
                    li.Attributes.Add("class", "item-" + category["Id"]);
            }
            else
                li.Attributes.Add("class", "item-" + category["Id"]);


            //<li class="item-1 deeper parent
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");
            HyperLink hl = new HyperLink();

            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 1)
            {
                hl.NavigateUrl = Page.GetRouteUrl("Category", new { CategoryId = category["Id"] });
                if (hl.NavigateUrl.EndsWith("/"))
                    hl.NavigateUrl = hl.NavigateUrl.Remove(hl.NavigateUrl.Length - 1, 1);
            }

            if (Convert.ToInt32(category["RedirectLink"].ToString()) == 2)
            {
                hl.NavigateUrl = Page.GetRouteUrl("ListProduct", new { ListProductId = category["Id"] });
                if (hl.NavigateUrl.EndsWith("/"))
                    hl.NavigateUrl = hl.NavigateUrl.Remove(hl.NavigateUrl.Length - 1, 1);
            }

            span.InnerText = category["Title"].ToString();

            DataRow[] child = subCategory.Select("IdParent=" + category["Id"].ToString());

            if (child.Length > 0)
            {
                Number += 1;
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                //  data-toggle="collapse" data-parent="#menu-group-1" href="#sub-item-1" class="sign"
                spanicon.Attributes.Add("data-toggle", "collapse");
                spanicon.Attributes.Add("data-parent", "#" + Idul);
                spanicon.Attributes.Add("href", "#sub-item-" + category["Id"].ToString());
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);

            }
            else
            {
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                //liIcon.Attributes.Add("class", "glyphicon glyphicon-play");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);
            }

            hl.Controls.Add(span);
            li.Controls.Add(hl);
            ul.Controls.Add(li);

            if (child.Length > 0)
            {
                li.Attributes.Add("class", li.Attributes["class"] + " parent");
                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                if (category["Id"].ToString() == CategoryId.ToString())
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse in");
                else
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse");

                ulCategory.Attributes.Add("Id", "sub-item-" + category["Id"].ToString());
                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                // class="children nav-child unstyled small collapse" id="sub-item-1"
                BindCategory(catId, ref ulCategory, subCategory, ulCategory.ID, Number);
            }
        }
        return ul;

    }
    
    public HtmlGenericControl BindCategoryAdv(int? catId, ref HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");

            if (CategoryId != null)
            {
                if (Convert.ToBoolean(category["CheckSelect"]))
                {
                    if (category["Id"].ToString() == CategoryId.ToString())
                        li.Attributes.Add("class", "item-" + category["Id"] + " current active");
                    else
                        li.Attributes.Add("class", "item-" + category["Id"] + " deeper parent active");
                }
                else
                    li.Attributes.Add("class", "item-" + category["Id"]);
            }
            else
                li.Attributes.Add("class", "item-" + category["Id"]);
            
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");
            HyperLink hl = new HyperLink();
            hl.NavigateUrl = Page.GetRouteUrl("AdvertiseList", new { CId = category["Id"] });
            span.InnerText = category["Title"].ToString();

            DataRow[] child = subCategory.Select("IdParent=" + category["Id"].ToString());
            if (child.Length > 0)
            {
                Number += 1;
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("data-toggle", "collapse");
                spanicon.Attributes.Add("data-parent", "#" + Idul);
                spanicon.Attributes.Add("href", "#sub-item-" + category["Id"].ToString());
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                liIcon.Attributes.Add("class", "glyphicon glyphicon-plus icon-white");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);
            }
            else
            {
                HtmlGenericControl spanicon = new HtmlGenericControl("span");
                spanicon.Attributes.Add("class", "sign");
                HtmlGenericControl liIcon = new HtmlGenericControl("i");
                //liIcon.Attributes.Add("class", "glyphicon glyphicon-play");
                spanicon.Controls.Add(liIcon);
                hl.Controls.Add(spanicon);
            }

            hl.Controls.Add(span);
            li.Controls.Add(hl);

            ul.Controls.Add(li);

            if (child.Length > 0)
            {
                li.Attributes.Add("class", li.Attributes["class"] + " parent");
                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                if (category["Id"].ToString() == CategoryId.ToString())
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse in");
                else
                    ulCategory.Attributes.Add("class", "children nav-child unstyled small collapse");

                ulCategory.Attributes.Add("Id", "sub-item-" + category["Id"].ToString());
                li.Controls.Add(ulCategory);
                catId = Convert.ToInt32(category["Id"]);
                BindCategoryAdv(catId, ref ulCategory, subCategory, ulCategory.ID, Number);
            }
        }
        return ul;
    }
    #region Type
    /// <summary>
    /// Type:1=====>>CategoryProduct
    /// Type:2=====>>News
    /// Type:3=====>>BogPost
    /// Type:5=====>>Advertise

    /// </summary>
    public int Type { get; set; }
    public int? CategoryId { get; set; }

    #endregion Type
}