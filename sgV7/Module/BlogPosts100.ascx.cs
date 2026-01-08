using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;

public partial class Module_BlogPosts100 : System.Web.UI.UserControl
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

            RpNews.DataSource = dt;
            RpNews.DataBind();
        }
        catch
        {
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
                hf.NavigateUrl =GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }); 
          
        }
    }
    public int? PublicId { get; set; }
    public int? BoxId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
    public int? CategoryId { get; set; }
    public bool IsSearch { get; set; }
    public string Title { get; set; }
}