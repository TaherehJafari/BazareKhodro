using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Galleryswiperslide : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HallId == null && PositionId==null)//خواندن تصاویر از گالری تصاویر
        {

            DataTable dtParent = Portal.GalleryImage.SelectRow(ParentId);
            if (dtParent.Rows.Count > 0)
            {
                //lblDescription.Text = dtParent.Rows[0]["Description"].ToString();
            }

            DataTable dt = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
            //sss
            if (dt.Rows.Count > 0)
            {
                RpImage.DataSource = dt;
                RpImage.DataBind();
            }
        }
        else //خواندن تصاویر از جدول image
        {

            DataTable dt = Portal.Image.SelectAllClient(PositionId, HallId, null, null, null);

            if (dt.Rows.Count > 0)
            {
                //dt.Columns.Add("Description", typeof(System.Int32));
                RpImage.DataSource = dt;
                RpImage.DataBind();
            }
        }

    }
    public int ParentId { get; set; }
    public int? HallId { get; set; }
    public int? PositionId { get; set; }
}