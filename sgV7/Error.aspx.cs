using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Error : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        if (Request.RawUrl != string.Empty)//Request.UrlReferrer != null)
        {
            //var shortUrl = Request.UrlReferrer.ToString().Replace(Request.UrlReferrer.GetLeftPart(UriPartial.Authority), "");
            DataRow drUrl = RandomURL.GetUrlString(Request.RawUrl.Remove(0, 1));
            if (drUrl != null)
            {
                Response.Redirect(Request.Url.GetLeftPart(UriPartial.Authority) + drUrl["UrlString"]);
            } 
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }
}