using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;


public partial class Module_BlogPostMultiResponsive : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            
        }
        //Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPostMenuMultiResponsive.css", this.Page, "News.css");

        //if (!Page.ClientScript.IsClientScriptIncludeRegistered("BlogPostMenuMultiResponsive"))
        //{
        //    Page.ClientScript.RegisterClientScriptInclude("BlogPostMenuMultiResponsive", "/Themes/ModuleJs/BlogPostMenuMultiResponsive.js");
        //}
        DataTable dtCategoryNews = Portal.BlogPostCategory.SelectAllClient();
        int ParentIdCategory = 0;

        HtmlGenericControl li = new HtmlGenericControl("li");
        HtmlGenericControl ulAll = new HtmlGenericControl("ul");
        Boolean OnlyUserAccess = false;



        VMenu.Controls.Add(BindCategoryPost(ParentIdCategory, ulAll, dtCategoryNews, OnlyUserAccess));//


    }








    static public string UrlDecode(string decode)
    {
        if (decode == null) return null;
        decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");
        return HttpUtility.UrlDecode(decode);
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
       
                span.InnerText = category["Title"].ToString();
                hl.Controls.Add(span);
  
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









  


}