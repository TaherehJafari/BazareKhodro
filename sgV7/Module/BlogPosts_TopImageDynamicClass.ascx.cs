using Portal;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

public partial class Module_BlogPosts_TopImageDynamicClass : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillBlogPost();
        }
        if (IsSearch)
            FillBlogPost();
    }

    private void FillBlogPost()
    {
        try
        {
            Int16 PlId = 0;
            DataTable dt = new DataTable();
            if (BoxId == null)
                dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId", PublicId,
                    "BlogPostCategoryId", CategoryId, "Title", Title, "KeywordTitle", string.Empty, "KeyWord", (IsSearch?true:false) });
            else
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PlId);

            if (dt.Rows.Count > 0)
            {
                count = dt.Rows.Count;
                //    Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPosts.css", this.Page, "BlogPosts.css");
                RpNews.DataSource = dt;
                RpNews.DataBind();
            }
        }
        catch
        {
        }
    }

    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.Text = "خواندن مطلب";
            if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsLink"]) == true)
                hf.NavigateUrl = (GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));

        }
    }


    



    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!]", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }
    public bool IsSearch { get; set; }
    public string Title { get; set; }
    public int? PublicId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
    public int? CategoryId { get; set; }
    public int? BoxId { get; set; }
    public int? count { get; set; }
    private Int16 columcount = 3;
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

    private Int16 columcss = 4;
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

    public string HyperlinkClass { get; set; }

}