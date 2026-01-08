using System;
using System.Web.UI.WebControls;
using Portal;
using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_NewsSummeryAndDate : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillNEWS();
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
            HtmlGenericControl sortImagedv = e.Item.FindControl("dvimage") as HtmlGenericControl;
             if (((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString().ToString().ToLower().StartsWith("http"))
            sortImagedv.Attributes.Add("style", "background-image:url(" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() + ")");
             else
                sortImagedv.Attributes.Add("style", "background-image:url(" + "/Upload/News/Large/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() + ")");
             
            
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl = GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
            HyperLink hf2 = (HyperLink)e.Item.FindControl("Url2");
            hf2.NavigateUrl = GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

        }
    }
    public string getBackgroundImage(string iipServ, string path)
    {
        return "url('" + iipServ + "?FIF=/IIPServer/images/" + path + "&WID=40&CVT=PNG)'";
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