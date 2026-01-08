using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_GalleryWithZoomImage : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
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