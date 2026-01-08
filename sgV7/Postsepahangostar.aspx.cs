using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Postsepahangostar : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            int totalPages = Portal.BlogPosts.GetCount(new object[] { "IsShow", true });
            int PageIndex = 1;
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Page"] != null)
                {
                    PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
                }
            }
            int Start = ((PageIndex * 20) - 20);
            int End = PageIndex *20;

            Blog.Start = Start + 1;
            Blog.Top = End;

            PageId.Link = "Post";
            PageId.totalPages = totalPages;
            PageId.NumberPage = 9;
            PageId.PgSize = 20;

        }
    }
}