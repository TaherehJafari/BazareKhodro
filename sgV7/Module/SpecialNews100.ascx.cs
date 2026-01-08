using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
public partial class Module_SpecialNews100 : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {

        DataTable dt = null;
        if (BoxId == null)
            dt = News.SelectAllClient(null, Top, Start, ",Summary", CategoryId);
        else
        {
            Int16 PublicIdBox = 0;
            dt = BoxSettings.SelectAllTableClient(BoxId,Start,ref PublicIdBox);
        }
        if (dt.Rows.Count > 0)
        {
            Portal.HelperCode.AddCss("~/Themes/ModuleCss/News.css", this.Page, "News.css");
            RpNews.DataSource = dt;
            RpNews.DataBind();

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
            hf.NavigateUrl = (GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));

        }
    }
    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? BoxId { get; set; }
    public string Param { get; set; }
    public int? CategoryId { get; set; }

 

}