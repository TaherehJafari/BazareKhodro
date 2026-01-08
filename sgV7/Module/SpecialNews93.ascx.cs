using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Module_SpecialNews93 : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataTable dt = News.SelectAllClient(null, Top, Start, Param, CategoryId);
                if (dt.Rows.Count>0)
                {
                    Top =(int) dt.Rows.Count;
                    RpNews.DataSource = dt;
                RpNews.DataBind();
            
                }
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
            hf.NavigateUrl =(GetRouteUrl("News", new { Title =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] })); 
                
        }
    }
    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? BoxId { get; set; }
    public string Param { get; set; }
    public int? CategoryId { get; set; }
 

}