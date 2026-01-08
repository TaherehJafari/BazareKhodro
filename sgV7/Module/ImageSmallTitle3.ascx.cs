using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Module_ImageSmallTitle3 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            Int16 PublicIdBox = 0;
            DataTable dt = new DataTable();
            if (BoxId == null)
                dt = Portal.Image.SelectAllClient(PublicId, null, Top);
            else
                dt = BoxSettings.SelectAllTableClient(BoxId, null, ref PublicIdBox);

            if (dt.Rows.Count > 0)
            {
               rpImageSmall.DataSource = dt;
                rpImageSmall.DataBind();
            }
        }
        catch
        {

        }
    }
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
}