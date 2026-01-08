using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;


public partial class Module_MenuResponsiveWithCenterLogo : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            
        }
        //Portal.HelperCode.AddCss("~/Themes/ModuleCss/MenuMultiResponsive.css", this.Page, "News.css");

        //if (!Page.ClientScript.IsClientScriptIncludeRegistered("MenuMultiResponsive"))
        //{
        //    Page.ClientScript.RegisterClientScriptInclude("MenuMultiResponsive", "/Themes/ModuleJs/MenuMultiResponsive.js");
        //}
        HtmlGenericControl ulAll = new HtmlGenericControl("ul");
        DataTable dt = Portal.Menu.SelectAllClient(ParentId, PublicId, IsShowIndex);
 BindMenuTop(ParentId == null ? 0 : ParentId,UlRight,UlLeft, dt);


    }








    static public string UrlDecode(string decode)
    {
        if (decode == null) return null;
        decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");
        return HttpUtility.UrlDecode(decode);
    }

    public void BindMenuTop(int? catId, HtmlGenericControl ulRight,HtmlGenericControl ulLeft, DataTable subCategory)
    {
        try
        {

            string CatId = "=" + catId.ToString();
            var subCategoryResult = subCategory.Select("IdParent" + CatId);

            int i = 1;
            foreach (DataRow catSub in subCategoryResult)
            {


                if (Convert.ToInt16(catSub["Type"]) == 1 || Convert.ToInt16(catSub["Type"]) == 2 || Convert.ToInt16(catSub["Type"]) == 3 || Convert.ToInt16(catSub["Type"]) == 7)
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
                            hl.NavigateUrl =Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(catSub["Title"].ToString()), Id = catSub["Id"] });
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
                    DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                    if (showTitle == true)
                    {
                        span.InnerText = catSub["Title"].ToString();
                        hl.Controls.Add(span);
                        if (child.Length > 0)
                        {
                            HtmlGenericControl spancurect = new HtmlGenericControl("span");
                            spancurect.Attributes.Add("class", "caret");
                            hl.Controls.Add(spancurect);

                        }
                    }
                    li.Controls.Add(hl);
                    Boolean righteuse = false;
                    if (catId == 0)
                    {
                        if (i % 2 == 0)
                        {
                            ulLeft.Controls.Add(li);
                            righteuse = false;
                        }
                        else
                        {
                            righteuse = true;
                            ulRight.Controls.Add(li);
                        }

                    }

                    else
                    {
                        if (ulLeft != null)
                        {
                            righteuse = false;
   ulLeft.Controls.Add(li);

                        }
                         

                            if (ulRight != null)
                            {
                                ulRight.Controls.Add(li);
                                righteuse = true;
                            }
                    
                    }


                   
                    if (child.Length > 0)
                    {
                        HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                        ulchild.Attributes.Add("class", "dropdown-menu");
                        li.Controls.Add(ulchild);
                        ParentId = Convert.ToInt32(catSub["Id"]);
           
                  
                        if (righteuse==true)
                            BindMenuTop(ParentId, ulchild, null, subCategory);
                        else
                            BindMenuTop(ParentId, null, ulchild, subCategory);
              
                 
                    }
                }
                if (Convert.ToInt16(catSub["Type"]) == 4)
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

                    BindCategory(ParentIdCategory, ulRight, ulLeft, dtCategory, OnlyUserAccess);//

                }


                if (Convert.ToInt16(catSub["Type"]) == 5)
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

                    BindCategoryNews(ParentIdCategory,  ulRight, ulLeft, dtCategoryNews, OnlyUserAccess);//
                }



               if (Convert.ToInt16(catSub["Type"]) == 6)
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


                   BindCategoryPost(ParentIdCategory,  ulRight, ulLeft, dtCategoryNews, OnlyUserAccess);//
               }

               i += 1;
            }
        }
        catch (Exception ex) { }

    }


    public void BindCategoryNews(int? catId,   HtmlGenericControl ulRight, HtmlGenericControl ulLeft, DataTable subCategory, Boolean OnlyUserAccess)
    {
        int i = 1;
        var subCategoryResult = subCategory.Select("ParentId=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            HtmlGenericControl span = new HtmlGenericControl("span");

            HyperLink hl = new HyperLink();

                hl.NavigateUrl =Page.GetRouteUrl("ListNews", new { Category = category["Id"] });


                DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());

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
                if (child.Length > 0)
                {
                    HtmlGenericControl spancurect = new HtmlGenericControl("span");
                    spancurect.Attributes.Add("class", "caret");
                    hl.Controls.Add(spancurect);

                }

            }
            li.Controls.Add(hl);

            Boolean righteuse = false;
            if (catId == 0)
            {
                if (i % 2 == 0)
                {
                    ulLeft.Controls.Add(li);
                    righteuse = false;
                }
                else
                {
                    righteuse = true;
                    ulRight.Controls.Add(li);
                }

            }

            else
            {
                if (ulLeft != null)
                {
                    righteuse = false;
                    ulLeft.Controls.Add(li);

                }


                if (ulRight != null)
                {
                    ulRight.Controls.Add(li);
                    righteuse = true;
                }

            }
      

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu");
                li.Controls.Add(ulCategory);
                int? oldCat = catId;
                catId = Convert.ToInt32(category["Id"]);
              

                if (righteuse == true)
                    BindCategoryNews(catId, ulCategory, null, subCategory, OnlyUserAccess);
                else
                    BindCategoryNews(catId, null, ulCategory, subCategory, OnlyUserAccess);
                catId = oldCat;
            }
            i += 1;
        }


    }


    public void BindCategoryPost(int? catId,  HtmlGenericControl ulRight, HtmlGenericControl ulLeft, DataTable subCategory, Boolean OnlyUserAccess)
    {
        int i = 1;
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
            DataRow[] child = subCategory.Select("ParentId=" + category["Id"].ToString());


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

                if (child.Length > 0)
                {
                    HtmlGenericControl spancurect = new HtmlGenericControl("span");
                    spancurect.Attributes.Add("class", "caret");
                    hl.Controls.Add(spancurect);

                }
            }
            li.Controls.Add(hl);

            Boolean righteuse = false;
            if (catId == 0)
            {
                if (i % 2 == 0)
                {
                    ulLeft.Controls.Add(li);
                    righteuse = false;
                }
                else
                {
                    righteuse = true;
                    ulRight.Controls.Add(li);
                }

            }

            else
            {
                if (ulLeft != null)
                {
                    righteuse = false;
                    ulLeft.Controls.Add(li);

                }


                if (ulRight != null)
                {
                    ulRight.Controls.Add(li);
                    righteuse = true;
                }

            }
        

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu");
                li.Controls.Add(ulCategory);
               
                int? oldCat = catId;
          catId = Convert.ToInt32(category["Id"]);

                if (righteuse == true)
                    BindCategoryPost(catId, ulCategory, null, subCategory, OnlyUserAccess);
                else
                    BindCategoryPost(catId, null, ulCategory, subCategory, OnlyUserAccess);
                catId = oldCat;
               
            }
            i += 1;
        }


    }

    public void BindCategory(int? catId, HtmlGenericControl ulRight, HtmlGenericControl ulLeft, DataTable subCategory, Boolean OnlyUserAccess)
    {

        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        int i = 1;

        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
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
            DataRow[] child = subCategory.Select("IdParent=" + category["Id"].ToString());
            if (showTitle == true)
            {
                span.InnerText = category["Title"].ToString();
                hl.Controls.Add(span);
                if (child.Length > 0)
                {
                    HtmlGenericControl spancurect = new HtmlGenericControl("span");
                    spancurect.Attributes.Add("class", "caret");
                    hl.Controls.Add(spancurect);

                }
            }
            li.Controls.Add(hl);
            Boolean righteuse = false;
            if (catId == 0)
            {
                if (i % 2 == 0)
                {
                    ulLeft.Controls.Add(li);
                    righteuse = false;
                }
                else
                {
                    righteuse = true;
                    ulRight.Controls.Add(li);
                }

            }

            else
            {
                if (ulLeft != null)
                {
                    righteuse = false;
                    ulLeft.Controls.Add(li);

                }


                if (ulRight != null)
                {
                    ulRight.Controls.Add(li);
                    righteuse = true;
                }

            }
        

            if (child.Length > 0)
            {

                HtmlGenericControl ulCategory = new HtmlGenericControl("ul");
                ulCategory.Attributes.Add("class", "dropdown-menu");
                li.Controls.Add(ulCategory);

                int? oldCat = catId;
                catId = Convert.ToInt32(category["Id"]);


                if (righteuse == true)
                    BindCategory(catId, ulCategory, null, subCategory, OnlyUserAccess);
                else
                    BindCategory(catId, null, ulCategory, subCategory, OnlyUserAccess);
                catId = oldCat;
            }
            i += 1;
        }
 

    }
    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public int Category { get; set; }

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



    private bool isShowIndex = true;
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


}