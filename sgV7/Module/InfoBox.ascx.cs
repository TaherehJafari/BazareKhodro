using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_InfoBox : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
               
                Int16 PublicIdBox = 0;
                DataTable Dt_Info = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox); 
                if (Dt_Info.Rows.Count > 0)
                {
                    rpInfo.DataSource = Dt_Info;
                    rpInfo.DataBind();
                }
               
            }
            catch
            { 
            
            }
        }
    }

    public int BoxId { get; set; }
    public string InfoBoxClass { get; set; }


    protected void rpInfo_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
              HtmlGenericControl divmain = e.Item.FindControl("Main") as HtmlGenericControl;
            if (InfoBoxClass != null)
                divmain.Attributes.Add("class", InfoBoxClass);
            else
                divmain.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12 info-box");
           
        }
    }

    
}