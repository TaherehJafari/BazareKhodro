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


public partial class Temp128Index : System.Web.UI.Page
{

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

                if (dt.Rows.Count > 0)
                {
                    Module_ProductOffTimer1 timer = (Module_ProductOffTimer1)Page.LoadControl("~/Module/ProductOffTimer1.ascx");
                    pnlTimer.Controls.Add(timer);
                }
            }
            DataTable dtNews = Portal.News.SelectAllClient(null, 4, 0, ",Summary", null);


            if (dtNews.Rows.Count > 0)
            {
                //Portal.HelperCode.AddCss("~/Themes/ModuleCss/News.css", this.Page, "News.css");
                RpNews.DataSource = dtNews;
                RpNews.DataBind();

            }

            try
            {
                DataTable dt = new DataTable();
                dt = Portal.Image.SelectAllClient(3, null, 6);

                if (dt.Rows.Count > 0)
                {
                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }
            }
            catch
            {

            }
        }
       
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl = Page.GetRouteUrl("News", new { Title =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

        }
    }

   
}