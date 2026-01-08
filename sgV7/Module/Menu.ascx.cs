using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;


public partial class Module_Menu : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        HtmlGenericControl ulAll = new HtmlGenericControl("ul");
       
        DataTable dt = Portal.Menu.SelectAllClient(ParentId, PublicId, IsShowIndex);
        VMenu.Controls.Add(BindMenuTop(ParentId == null ? 0 : ParentId, ulAll, dt));
        //}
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
                if (Convert.ToInt16(catSub["Type"]) != 4)
                {
                    HtmlGenericControl li = new HtmlGenericControl("li");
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

                    hl.Text = catSub["Title"].ToString();

                    li.Controls.Add(hl);
                   
                    ul.Controls.Add(li);

                    DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                    if (child.Length > 0)
                    {
                        HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                        ulchild.Controls.Add(new LiteralControl("<hr/>"));
                        li.Controls.Add(ulchild);
                        ParentId = Convert.ToInt32(catSub["Id"]);
                        BindMenuTop(ParentId, ulchild, subCategory);
                    }
                }
                else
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
            }
        }
        catch (Exception ex) { }
        return ul;
    }

    public HtmlGenericControl BindCategory(int? catId, HtmlGenericControl ul, DataTable subCategory, Boolean OnlyUserAccess)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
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
            hl.Text = category["Title"].ToString();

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
    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public int Category { get; set; }

    public Boolean? IsShowIndex { get; set; }
}