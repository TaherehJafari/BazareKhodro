using Portal;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

public partial class Module_BlogPosts_TopImage : System.Web.UI.UserControl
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
            if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsLink"]) == true)
                hf.NavigateUrl = (GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));

        }
    }


    //          try
    //            {





    //                Int16 PlId = 0;
    //    DataTable dt = new DataTable();
    //                if (BoxId == null)
    //                    dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId", PublicId, "BlogPostCategoryId", CategoryId
    //});
    //                else
    //                    dt = BoxSettings.SelectAllTableClient(BoxId, ref PlId);


    //                if (dt.Rows.Count > 0)
    //                {
    //                  //  Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPosts.css", this.Page, "BlogPosts.css");
    //                    //RpNews.DataSource = dt;
    //                    //RpNews.DataBind();

    //                   // ListView1.DataSource = dt;
    //                    //ListView1.DataBind();



    //                        HtmlGenericControl div1 = new HtmlGenericControl("div");
    //div1.Attributes.Add("class", "col-md-4");
    //                        HtmlGenericControl div2 = new HtmlGenericControl("div");
    //div2.Attributes.Add("class", "col-md-4");
    //                        HtmlGenericControl div3 = new HtmlGenericControl("div");
    //div3.Attributes.Add("class", "col-md-4");
    //                        int a = 0;
    //int b = 1;
    //int c = 2;

    //                        for (int j =0; j<dt.Rows.Count; j++)
    //                        {

    //                            Literal l = new Literal();
    //                            if (Convert.ToBoolean(dt.Rows[j]["IsLink"]) == true)
    //                                l.Text = "<a href=\"" + GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(dt.Rows[j]["Title"].ToString()), Id = dt.Rows[j]["Id"] }) + "\" class=\"link-post\">";

    //                            l.Text = l.Text + " <section class=\"post-block\" data-wow-duration=\"1s\" data-wow-delay=\"0.1s\">" +
    //                    "<div class=\"service-box svbox_type1 custom_icon\">" 
    //                        ;

    //                            if (dt.Rows[j]["Image"].ToString() != "")
    //                                l.Text += "   <figure class=\"icon\"> <img class=\"img-responsive img-respnsive-blog\" src=\"/Upload/BlogPosts/Large/" + dt.Rows[j]["Image"].ToString() + "\"  alt=\"" + dt.Rows[j]["Title"].ToString() + "\" /> </figure>";

    //                            l.Text += "<div class=\"service-box_body\">" +
    //                                 "<div class=\"service-box_txt link-yellow\">" +
    //                                   "  <h3>" +
    //     dt.Rows[j]["Title"].ToString() +
    //                                   "  </h3>" +"<p>"+
    //                             dt.Rows[j]["Summary"].ToString() +"</p>"+
    //                               "  </div>" +
    //                           "  </div>" +
    //                       "  </div>" +
    //                    " </section>";
    //                            if (Convert.ToBoolean(dt.Rows[j]["IsLink"]) == true)
    //                                l.Text = l.Text + "</a>";

    //                            if (j == a || j + 3 == a)
    //                            {
    //                                div1.Controls.Add(l);
    //                                a += 3;
    //                            }

    //                            if (j + 3 == b || j==b)
    //                            {
    //                                div2.Controls.Add(l);
    //                                b += 3;
    //                            }

    //                            if (j + 3 == c || j==c)
    //                            {
    //                                div3.Controls.Add(l);
    //                                c += 3;
    //                            }





    //                    }
    //                        PlcItem.Controls.Add(div1);
    //                        PlcItem.Controls.Add(div2);
    //                        PlcItem.Controls.Add(div3);





    //                }
    //            }
    //            catch
    //            {

    //            }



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


}