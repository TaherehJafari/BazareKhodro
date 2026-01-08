using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Temp188Index : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        var shortUrl = Request.Url.ToString().Replace(Request.Url.GetLeftPart(UriPartial.Authority), "");
        DataRow drUrl = RandomURL.GetUrlString(shortUrl);
        if (drUrl != null)
        {
            Response.Redirect(Request.Url.GetLeftPart(UriPartial.Authority) + drUrl["UrlString"]);
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["mc"] != null && Request["mc"].ToString() != string.Empty)
            {
                Response.Cookies["cMarketerCode"].Value = Request["mc"].ToString();
                Response.Cookies["cMarketerCode"].Expires = DateTime.Now.AddDays(1);
            }
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "1")
            {
                DataTable dt = ProductOff.ProductOffTimerListClient(0, 1, new object[] { });

                if ((dt != null) && (dt.Rows.Count > 0))
                {
                    Module_ProductOffTimer1 timer = (Module_ProductOffTimer1)Page.LoadControl("~/Module/ProductOffTimer1.ascx");
                    pnlTimer.Controls.Add(timer);
                }
            }
        }
    }
    //protected void ReloadList()
    //{
    //    CategoryWithSubCategory.CategoryId = Convert.ToInt32(RouteData.Values["CId"]);
    //    ViewState["Search"] = mdAdvSearchParam.SearchParams;
    //}
}