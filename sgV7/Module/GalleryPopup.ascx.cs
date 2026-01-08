using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_GalleryPopup : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (Type == null || Type == 1)
        {
            DataTable dt = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
            //sss
            if (dt.Rows.Count > 0)
            {
                RpImage.DataSource = dt;
                RpImage.DataBind();
            }
        }
        else
        {
            Int16 PublicIdBox = 0;
            DataTable dt = new DataTable();
             dt = Portal.Image.SelectAllClient(PublicId, FkId, null, null, true);
            RpImage.DataSource = dt;
            RpImage.DataBind();

        }
        
    }
    public int ParentId { get; set; }
    public int? Type { get; set; }
    public int? PublicId { get; set; }
    public int? FkId { get; set; }
}