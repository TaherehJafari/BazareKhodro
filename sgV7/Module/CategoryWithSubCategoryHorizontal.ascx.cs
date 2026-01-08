using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_CategoryWithSubCategoryHorizontal : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Plctree.Controls.Add(BindMenuTop());
    }


    public HtmlGenericControl BindMenuTop()
    {
        HtmlGenericControl ul = new HtmlGenericControl("ul");
        int Number = 0;
        ul.Attributes.Add("Id", "menu-group-0");
        ul.Attributes.Add("class", "nav menu");
       try
        {
                DataTable dtCategory = Portal.Category.SelectAllClient(CategoryId, null, null, null,null );
                int ParentIdCategory = 0;

                if (dtCategory.Rows.Count > 0)
                {
                    BindCategory(ParentIdCategory, ref ul, dtCategory, "menu-group-0", Number);//
                }
           
        }
        catch (Exception ex) { }
        return ul;
    }
        
    public HtmlGenericControl BindCategory(int? catId, ref HtmlGenericControl ul, DataTable subCategory, string Idul, int Number)
    {
        //var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategory.Rows)
        {
            HtmlGenericControl li = new HtmlGenericControl("li");
            li.Attributes.Add("class", "item-" + category["Id"]);
                  
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.Attributes.Add("class", "lbl");
            HyperLink hl = new HyperLink();

            hl.NavigateUrl = Page.GetRouteUrl("ListProduct", new { ListProductId = category["Id"] });
            if (hl.NavigateUrl.EndsWith("/"))
                    hl.NavigateUrl = hl.NavigateUrl.Remove(hl.NavigateUrl.Length - 1, 1);
        

            span.InnerText = category["Title"].ToString();

           
            hl.Controls.Add(span);
            li.Controls.Add(hl);
            ul.Controls.Add(li);

            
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