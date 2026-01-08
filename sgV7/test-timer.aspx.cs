using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class test_timer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataTable dt = ProductOff.ProductOffTimerListClient(Start, Top == 0 ? 5 : Top, new object[] { });
                //TimeSpan timespan = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1) - DateTime.Now);

                if (dt.Rows.Count > 0)
                {

                    repListProduct.DataSource = dt;
                    repListProduct.DataBind();
                }
                else
                    TimerDiv.Visible = false;
            }
            catch
            {

            }
        }
    }

    public int Top { get; set; }
    public int Start { get; set; }


    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem))
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl = HttpUtility.UrlDecode(Page.GetRouteUrl("ProductDetail", new { Name = getText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }), Response.ContentEncoding);
            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            hfImg.NavigateUrl = HttpUtility.UrlDecode(Page.GetRouteUrl("ProductDetail", new { Name = getText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }), Response.ContentEncoding);

            //  FriendlyUrl.Href("~/News", ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"], ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'));
        }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
}