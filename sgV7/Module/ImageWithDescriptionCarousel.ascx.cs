using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Portal;
using System.Web.Routing;
using System.Web.UI.HtmlControls;

public partial class Module_ImageWithDescriptionCarousel : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
                   

            Int16 PublicIdBox = 0;
             DataTable dt=new DataTable();
            if (BoxId == null)
            {
                dt = Portal.Image.SelectAllClient(PublicId, null, Top,null,true);
            }
            else
                dt = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox);

            if (dt.Rows.Count > 0)
            {
                rpImage.DataSource = dt;
                rpImage.DataBind();
            }
         
        }
        catch
        {
        
        }
    }

    protected void rpImage_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            
            //if (ShowTitle != null && (bool)ShowTitle)
            //{
            //    HtmlGenericControl divTitle = e.Item.FindControl("divTitle") as HtmlGenericControl;
            //    divTitle.Visible = true;
            //}
            

        }
    }
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
    
    public bool? ShowTitle { get; set; }
 




}