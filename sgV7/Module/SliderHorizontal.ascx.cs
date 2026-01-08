using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_SliderHorizontal : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Int16 PublicIdBox = 0;
            DataTable dt = new DataTable();
            if (BoxId == null)
            {
                dt = Portal.Image.SelectAllClient(PublicId, FkId, Top, null, true);
            }
            else
                dt = BoxSettings.SelectAllTableClient(BoxId, null, ref PublicIdBox);

            if (dt.Rows.Count > 0)
            {
                repListImage.DataSource = dt;
                repListImage.DataBind();

                repListImageSmall.DataSource = dt;
                repListImageSmall.DataBind();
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

    protected void repListImage_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }
}