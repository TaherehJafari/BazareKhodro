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

public partial class Module_imageWithHover : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            if (!IsPostBack)
            {
                Int16 PublicIdBox = 0;
                if (BoxId == null)
                {
                    dt = Portal.Image.SelectAllClient(PublicId, FkId, Top);
                }
                else
                    dt = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox);

                if (dt.Rows.Count > 0)
                {

                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }
            }

           
                Portal.HelperCode.AddCss("~/Themes/ModuleCss/imageWithHover.css", this.Page, "imageWithHover.css");
           
        }
        catch
        {


        }
    }
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }

    public int? FkId { get; set; }
}