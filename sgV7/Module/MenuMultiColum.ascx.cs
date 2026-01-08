using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;


public partial class Module_MenuMultiColum : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (!IsPostBack)
        //{
  
        BindMenuWithParent();
 

        //}

    }








    static public string UrlDecode(string decode)
    {
        if (decode == null) return null;
        decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");
        return HttpUtility.UrlDecode(decode);
    }
 



    public WebControl CreateElement(DataRow catSub, bool Parent, Int16 Type, bool Access)
    {

        HtmlGenericControl span = new HtmlGenericControl("span");


        string ImageUrl = "";
        HyperLink hl = new HyperLink();
        if (Type == 1 || Type == 2 || Type == 3 || Type == 7)
        {
            ImageUrl = "~/Upload/Menu/Small/";
            if (Convert.ToBoolean(catSub["NewTab"]))
                hl.Target = "_blank";
            if (Convert.ToInt16(catSub["Type"]) == 1)
                hl.NavigateUrl =Page.GetRouteUrl("Menu", new { Title =Encrypt.EncodeText( catSub["Title"].ToString()), Id = catSub["Id"] });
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
                    hl.NavigateUrl =Page.GetRouteUrl("Menu", new { Title =Encrypt.EncodeText( catSub["Title"].ToString()), Id = catSub["Id"] });
            }
        }
        if (Type == 4)
        {
          
            if (Convert.ToInt32(catSub["RedirectLink"].ToString()) == 1)
                hl.NavigateUrl = Page.GetRouteUrl("Category", new { CategoryId = catSub["Id"] });


            if (Convert.ToInt32(catSub["RedirectLink"].ToString()) == 2)
                hl.NavigateUrl = Page.GetRouteUrl("ListProduct", new { ListProductId = catSub["Id"] });

        }
        if (Type == 5)
        {
            ImageUrl = "~/Upload/NewsCategory/";

            hl.NavigateUrl = Page.GetRouteUrl("ListNews", new { Category = catSub["Id"] });

        }

        if (Type == 6)
        {
            ImageUrl = "~/Upload/BlogPostCategory/";

            hl.NavigateUrl = Page.GetRouteUrl("Post", new { Category = catSub["Id"] });

        }

        if (Access == true)
        {
            if (Session["UserId"] == null)//اگر دسترسی منو فقط برای کاربران عضو است و کاربر لاگین نکرده
            {
                hl.NavigateUrl = "/AccessDeny.aspx";

            }
        }

        span.InnerText = catSub["Title"].ToString();

        hl.Controls.Add(span);
        if (Parent == true && Type != 4)
        {
            if (catSub["Image"].ToString() != "")
            {
                Image img = new Image();
                img.Attributes.Add("class", "icon-menu");
                img.ImageUrl = ImageUrl + catSub["Image"].ToString();
                img.ToolTip = catSub["Title"].ToString();
                hl.Controls.Add(img);

            }
        }
        return hl;
    }

    public void BindMenuWithParent()
    {
        Int16 J = 1;
        try
        {

            DataTable subCategory = Portal.Menu.SelectAllClient(ParentId, PublicId, IsShowIndex);

     
            var subCategoryResult = subCategory.Select("IdParent=0");
            Int16 Type=1;
          
            foreach (DataRow catSub in subCategoryResult)
            {
                Type=Convert.ToInt16(catSub["Type"]);

                if (Type == 1 ||Type == 2 || Type == 3 || Type == 7)
                {

                    J += 1;
                    HtmlGenericControl dive = new HtmlGenericControl("div");

                    dive.Attributes.Add("class", "col-md-4 col-sm-4 text-center menu-block");

                        HtmlGenericControl h3 = new HtmlGenericControl("h3");

                        h3.Controls.Add(CreateElement(catSub, false, Type, Function.GetNotNullBooleanValue(catSub["Access"].ToString())));

                        if (catSub["Image"].ToString() != "")
                        {
                            Image img = new Image();
                            img.Attributes.Add("class", "img-responsive-cat");
                            img.ImageUrl = "~/Upload/Menu/Small/" + catSub["Image"].ToString();
                            img.ToolTip = catSub["Title"].ToString();
                            dive.Controls.Add(img);

                        }
                        dive.Controls.Add(h3);
                        DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                        int i = 1;
                        if (child.Length > 0)
                        {
                            foreach (DataRow childCat in child)
                            {
                                i += 1;
                                HtmlGenericControl h4 = new HtmlGenericControl("h4");

                                h4.Controls.Add(CreateElement(childCat, true, Convert.ToInt16(childCat["Type"]), Function.GetNotNullBooleanValue(childCat["Access"].ToString())));
                                dive.Controls.Add(h4);
                                if (i > repeatCount)
                                    break;
                            }
                        }
                        PlcMenu.Controls.Add(dive);
                        if (J > RepeatColum)
                            break;
                }

                #region CategoryProduct
                if (Type == 4)
                {

                    DataTable dtCategory = Portal.Category.SelectAllClient(null);
            

                    var Cat = dtCategory.Select("IdParent=" + 0);
                    foreach (DataRow category in Cat)
                    {
                        J += 1;
                        HtmlGenericControl dive = new HtmlGenericControl("div");
                        dive.Attributes.Add("class", "col-md-4 text-center");
                        HtmlGenericControl h3 = new HtmlGenericControl("h3");
                        h3.Controls.Add(CreateElement(category, false, Type, Function.GetNotNullBooleanValue(catSub["Access"].ToString())));

                        if (category["Image"].ToString() != "")
                        {
                            Image img = new Image();
                            img.Attributes.Add("class", "img-responsive-cat");
                            img.ImageUrl = "~/Upload/Category/Small/" + category["Image"].ToString();
                            img.ToolTip = category["Title"].ToString();
                            dive.Controls.Add(img);

                        }
                        dive.Controls.Add(h3);
                        DataRow[] child = dtCategory.Select("IdParent=" + category["Id"].ToString());
                        int i = 1;
                        if (child.Length > 0)
                        {
                            foreach (DataRow childCat in child)
                            {
                                i += 1;
                                HtmlGenericControl h4 = new HtmlGenericControl("h4");
                                h4.Attributes.Add("class", "list-cat");

                                h4.Controls.Add(CreateElement(childCat, true, Convert.ToInt16(catSub["Type"]), Function.GetNotNullBooleanValue(catSub["Access"].ToString())));
                                dive.Controls.Add(h4);
                                if (i > repeatCount)
                                    break;
                            }
                      
                        }
                        PlcMenu.Controls.Add(dive);
                        if (J > RepeatColum)
                            break;
                    }



                }
                #endregion CategoryProduct

                #region CategoryNews
                if (Convert.ToInt16(catSub["Type"]) == 5)
               {

                   DataTable dtCategory = Portal.NewsCategory.SelectAllClient();
             
                   var Cat = dtCategory.Select("ParentId=" + 0);
                   foreach (DataRow category in Cat)
                   {
                       J += 1;
                       HtmlGenericControl dive = new HtmlGenericControl("div");
                       dive.Attributes.Add("class", "col-md-4 text-center");
                       HtmlGenericControl h3 = new HtmlGenericControl("h3");
                       h3.Controls.Add(CreateElement(category, false, Type, Function.GetNotNullBooleanValue(catSub["Access"].ToString())));

                       if (category["Image"].ToString() != "")
                       {
                           Image img = new Image();
                           img.Attributes.Add("class", "img-responsive-cat");
                           img.ImageUrl = "~/Upload/NewsCategory/" + category["Image"].ToString();
                           img.ToolTip = category["Title"].ToString();
                           dive.Controls.Add(img);

                       }
                       dive.Controls.Add(h3);
                       DataRow[] child = dtCategory.Select("ParentId=" + category["Id"].ToString());
                       int i = 1;
                       if (child.Length > 0)
                       {
                           foreach (DataRow childCat in child)
                           {
                               i += 1;
                               HtmlGenericControl h4 = new HtmlGenericControl("h4");
                               h4.Attributes.Add("class", "list-cat");

                               h4.Controls.Add(CreateElement(childCat, true, Convert.ToInt16(catSub["Type"]), Function.GetNotNullBooleanValue(catSub["Access"].ToString())));
                               dive.Controls.Add(h4);
                               if (i > repeatCount)
                                   break;
                           }

                       }
                       PlcMenu.Controls.Add(dive);
                       if (J > RepeatColum)
                           break;
                   }



               }
               #endregion CategoryNews

               #region BlogPostCategory
               if (Convert.ToInt16(catSub["Type"]) == 6)
               {

                   DataTable dtCategory = Portal.BlogPostCategory.SelectAllClient();
             
                   var Cat = dtCategory.Select("ParentId=" + 0);
                   foreach (DataRow category in Cat)
                   {
                       J += 1;
                       HtmlGenericControl dive = new HtmlGenericControl("div");
                       dive.Attributes.Add("class", "col-md-4 text-center");
                       HtmlGenericControl h3 = new HtmlGenericControl("h3");
                       h3.Controls.Add(CreateElement(category, false, Type, Function.GetNotNullBooleanValue(catSub["Access"].ToString())));
                       if (category["Image"].ToString() != "")
                       {
                           Image img = new Image();
                           img.Attributes.Add("class", "img-responsive-cat");
                           img.ImageUrl = "~/Upload/BlogPostCategory/" + category["Image"].ToString();
                           img.ToolTip = category["Title"].ToString();
                           dive.Controls.Add(img);

                       }
                       dive.Controls.Add(h3);
                       DataRow[] child = dtCategory.Select("ParentId=" + category["Id"].ToString());
                       int i = 1;
                       if (child.Length > 0)
                       {
                           foreach (DataRow childCat in child)
                           {
                               i += 1;
                               HtmlGenericControl h4 = new HtmlGenericControl("h4");
                               h4.Attributes.Add("class", "list-cat");

                               h4.Controls.Add(CreateElement(childCat, true, Convert.ToInt16(catSub["Type"]), Function.GetNotNullBooleanValue(catSub["Access"].ToString())));
                               dive.Controls.Add(h4);
                               if (i > repeatCount)
                                   break;
                           }

                       }
                       PlcMenu.Controls.Add(dive);
                       if (J > RepeatColum)
                           break;
                   }



               }
               #endregion
               if (J > RepeatColum)
                   break;
            }
        }
        catch (Exception ex) { }

    }


    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public int Category { get; set; }

    //تعین سطح بعضی مواقع شبیه فوتر ها بدون پرند  یعنی سه ستون تو هر ستون یه تعدادی تکرار
    private bool haveParent = true;
    public bool HaveParent
    {
        get
        {
            return haveParent;
        }
        set
        {
            haveParent = value;
        }
    }



    private int repeatCount = 3;
    public int RepeatCount
    {
        get
        {
            return repeatCount;
        }
        set
        {
            repeatCount = value;
        }
    }

    private int repeatColum = 3;
    public int RepeatColum
    {
        get
        {
            return repeatColum;
        }
        set
        {
            repeatColum = value;
        }
    }




    public Boolean? IsShowIndex { get; set; }


}