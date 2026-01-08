using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;

public partial class Module_NewsTemp222 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillNEWS();
            if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp223Master")
                divNews.Attributes.Add("class", "featured");


        }
        if (IsSearch)
            FillNEWS();
    }
    

    public void FillNEWS()
    {
        Int16 PublicIdBox = 0;
        DataTable dt = null;
        if (BoxId == null)
            dt = News.SelectAllClient(null, Top, Start, Param, CategoryId, new object[] { "Title", Title, "KeyWord", (IsSearch ? true : false) });
        else
            dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);

        if (dt != null)
        {
            count = dt.Rows.Count;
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
            HyperLink hf223 = (HyperLink)e.Item.FindControl("Url223");
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            {
              
                hf.Visible = true;
                hf223.Visible = false;
                hf.NavigateUrl = GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
            }
            else if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp223Master")
            {

                hf223.Visible = true;
                hf.Visible = false;
                hf223.NavigateUrl = GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            }

        }
    }
    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? BoxId { get; set; }
    public string Param { get; set; }
    public int? CategoryId { get; set; }

    public int? count { get; set; }
    private Int16 columcount = 1;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 12;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }

    public bool IsSearch { get; set; }
    public string Title { get; set; }
}