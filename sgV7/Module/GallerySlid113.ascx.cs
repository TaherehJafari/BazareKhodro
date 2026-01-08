using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_GallerySlid113 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
       

            DataTable dtParent = Portal.GalleryImage.SelectRow(ParentId);
            if (dtParent.Rows.Count > 0)
            {
                lblDescription.Text = dtParent.Rows[0]["Description"].ToString();
            }

            DataTable dt = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
            //sss
            if (dt.Rows.Count > 0)
            {
                RpImage.DataSource = dt;
                RpImage.DataBind();
            }
       

    }
    public int ParentId { get; set; }
    
}