using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ListLink : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {

                int totalPages = Portal.Links.GetCount(new object[] { });
                int PageIndex = 1;

                if (RouteData.Values.Count > 0)
                {
                    if (RouteData.Values["Page"] != null)
                    {
                        PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
                    }
                }
                int Start = ((PageIndex * 20) - 20);
                int End = PageIndex * 20;

                LisALLLink.Start = Start + 1;
                LisALLLink.Top = End;
            
                    PageId.Link = "ListLink";
                    PageId.totalPages = totalPages;
                    PageId.NumberPage = 9;
                    PageId.PgSize = 20;
          
            }
            catch(Exception ex)
            {}
        }
    }
  
}