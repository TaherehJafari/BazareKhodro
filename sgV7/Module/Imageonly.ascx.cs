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

public partial class Module_Imageonly : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Cssclass == null)
                Cssclass = "img-responsive Image";
          

            Int16 PublicIdBox = 0;
             DataTable dt=new DataTable();
            if (BoxId == null)
            {
                dt = Portal.Image.SelectAllClient(PublicId, FkId, Top,null,true);
            }
            else
                dt = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox);

            if (dt.Rows.Count > 0)
            {
                rpImage.DataSource = dt;
                rpImage.DataBind();
            }
            else

            {

                PlaceHolder plc = (PlaceHolder)Parent.FindControl("PlcBannerImage");
                if (plc != null)
                    plc.Visible = false;
            }
        }
        catch
        {
        
        }
    }

    
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
    public int? FkId { get; set; }
    public string Cssclass {get;set; }
   
}