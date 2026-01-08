using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_BlogPostsTitleAndPic : System.Web.UI.UserControl
{
  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                Int16 PlId = 0;
                DataTable dt =new DataTable();
               if(BoxId==null)
                   dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId", PublicId, "BlogPostCategoryId", CategoryId });
                           else
                   dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PlId);
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{

                //}

                if(dt.Rows.Count>0)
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
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!]", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }





    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HtmlGenericControl sortImagedv = e.Item.FindControl("dvimage") as HtmlGenericControl;
            if (((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString().ToString().ToLower().StartsWith("http"))
                sortImagedv.Attributes.Add("style", "background-image:url(" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() + ")");
            else
                sortImagedv.Attributes.Add("style", "background-image:url(" + "/Upload/BlogPosts/large/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() + ")");

            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsLink"]) == true)
                hf.NavigateUrl = (GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] })); 
          
        }
    }
    public int? PublicId { get; set; }
    public int? BoxId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
    public int? CategoryId { get; set; }

    public int? count { get; set; }

    private Int16 columcount =1;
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