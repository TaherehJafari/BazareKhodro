using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;


public partial class Module_SpecialNews : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                RpNews.DataSource = News.SelectAll(Start, Top == 0 ? (int?)null : Top, new object[] { "IsShow", true });
                RpNews.DataBind();
            }
            catch
            { 
            
            }
        
        }
    }

    protected void RpNews_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl =HttpUtility.UrlDecode(GetRouteUrl("News", new { Title = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] })); 
                
        }
    }
    public int Top { get; set; }
    public int Start { get; set; }

}