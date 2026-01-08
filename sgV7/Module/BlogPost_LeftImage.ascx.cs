using Portal;
using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class BlogPost_LeftImage : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Int16 PlId = 0;
        DataTable dt = new DataTable();
        if (BoxId == null)
            dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId", PublicId, "BlogPostCategoryId", CategoryId });
        else
            dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PlId);

        RpBlogPost.DataSource = dt;
        RpBlogPost.DataBind();

        RpBlogPostImage.DataSource = dt;
        RpBlogPostImage.DataBind();
    }
    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {

            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsLink"]) == true)
                hf.NavigateUrl = (GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));

        }
    }

    public int? PublicId { get; set; }
    public int? BoxId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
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