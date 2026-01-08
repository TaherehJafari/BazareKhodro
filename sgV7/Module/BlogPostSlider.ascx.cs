using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text.RegularExpressions;

public partial class Module_BlogPostSlider : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Mode == 2)
        {
            string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
            myScript += "  $(document).ready(function () { $('#MultiSlide" + BoxId != null ? BoxId.ToString() : (Type == null ? "" : Type.ToString()) + "').carousel({   interval: 5000});});";
            myScript += "\n\n </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey" + BoxId != null ? BoxId.ToString() : Type.ToString(), myScript, false);
        }
        Int16 PublicIdBox = 0;
        DataTable dt = null;
        if (BoxId == null)
            dt = News.SelectAllClient(null, Top, Start, Param, CategoryId);
        else
            dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);

        if (dt.Rows.Count > 0)
        {
            // Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPosts.css", this.Page, "BlogPosts.css");
            count = dt.Rows.Count;
            RpNews.DataSource = dt;
            RpNews.DataBind();

        }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!]", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }

    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {

            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsLink"]) == true)
                hf.NavigateUrl =GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

        }
    }
    public Int16 mode = 1;//حالت  اول کل پست مطالب بدون اسلاید حالت دوم به صورت اسلایدی
    public Int16 Mode
    {
        get
        {
            return mode;
        }
        set
        {
            mode = value;
        }
    }
    public Int16 type = 4;
    public Int16 Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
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



}