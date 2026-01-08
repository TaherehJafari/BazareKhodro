using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
//using Microsoft.AspNet.FriendlyUrls;

public partial class Module_MenuImage : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (!IsPostBack)
        //{

            //HtmlGenericControl ulAll = new HtmlGenericControl("ul");
            //DataTable dt = Portal.Menu.SelectAll(null, null, new object[] { "IsShow", true, "PositionId", PublicId, "Client", true, "IdParent", ParentId == 0 ? (int?)null : ParentId,"ShowIndex", IsShowIndex });
            //VMenu.Controls.Add(BindMenuTop(ParentId, ulAll, dt));

        //}

    }








    static public string UrlDecode(string decode)
{
    if (decode == null) return null;
    // Fix MS BS
    decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");

    return HttpUtility.UrlDecode(decode);
}
    public HtmlGenericControl BindMenuTop(int? catId, HtmlGenericControl ul, DataTable subCategory)
    {
        try
        {
            if (IsShowIndex == null)
                IsShowIndex = true;
           
            //= "=0";
            //if (catId != 0)
               string CatId =CatId = "=" + catId.ToString();
            var subCategoryResult = subCategory.Select("IdParent" + CatId);

            foreach (DataRow catSub in subCategoryResult)
            {
                if ((Convert.ToBoolean(catSub["ShowIndex"]) == false))
                    if ((IsShowIndex == true))
                        continue;
                HtmlGenericControl li = new HtmlGenericControl("li");
                HyperLink hl = new HyperLink();

                HtmlGenericControl span = new HtmlGenericControl("span");
                Image img = new Image();

                if (Convert.ToBoolean(catSub["NewTab"]))
                    hl.Target = "_blank";
                if (Convert.ToInt16(catSub["Type"]) == 1)
                    hl.NavigateUrl =HttpUtility.UrlDecode(HttpUtility.UrlDecode(Page.GetRouteUrl("Menu", new { Title = catSub["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), Id = catSub["Id"] }), Response.ContentEncoding));
             //   hl.Text = HttpUtility.UrlDecode(Page.GetRouteUrl("Menu", new { Title = catSub["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), Id = catSub["Id"] }), System.Text.Encoding.UTF8);
       
       //  hl.NavigateUrl =HttpUtility.UrlDecode(FriendlyUrl.Href("~/Menu", catSub["Id"], catSub["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-')));
               
                    if (Convert.ToInt16(catSub["Type"]) == 2)
                    {
                        Uri uc=new Uri(catSub["PageId"].ToString());
                    hl.NavigateUrl =HttpUtility.UrlDecode(GetRouteUrl(uc.Segments[uc.Segments.Count()-1],null));
                    }
                if (Convert.ToInt16(catSub["Type"]) == 3)
                {
                
                    hl.NavigateUrl =catSub["PageId"].ToString();
                    hl.Target = "_blank";
                }

                span.InnerHtml = catSub["Title"].ToString();
                hl.Controls.Add(span);
                if (catSub["Image"].ToString() != "")
                {
                    img.ImageUrl = "~/Upload/Menu/Small/" + catSub["Image"].ToString();
                    hl.Controls.Add(img);
               
                
                }

     
                //  hl.Text = catSub["Title"].ToString();

                li.Controls.Add(hl);

                ul.Controls.Add(li);
       
                DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                if (child.Length > 0)
                {
                    HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                    li.Controls.Add(ulchild);
                    ParentId = Convert.ToInt32(catSub["Id"]);
                    BindMenuTop(ParentId, ulchild, subCategory);
                }
            }
        }
        catch(Exception ex) { }
        return ul;
    }
    public int PublicId { get; set; }
    public int ParentId { get; set; }

    public Boolean? IsShowIndex { get; set; }


}