using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;


public partial class Module_Link : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Int16 PublicIdBox = 0;
        DataTable ddata = null;
        if(BoxId==null)
            ddata = Links.SelectAllClient(Start, Top == 0 ? (int?)null : Top, new object[] { });
        else
            ddata = BoxSettings.SelectAllTableClient(BoxId,Start,ref PublicIdBox);

        if (ddata.Rows.Count>0)
        {
          
            Portal.HelperCode.AddCss("~/Themes/ModuleCss/Link.css", this.Page, "Link.css");

            RpLink.DataSource = ddata;

                RpLink.DataBind();

        }

    }
    public int Top { get; set; }
    public int Start { get; set; }

    protected void RpLink_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url"); 
            hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Link"].ToString().Trim().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["Link"].ToString().Trim() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Link"].ToString().Trim();

        }
    }

    public int? BoxId { get; set; }
}