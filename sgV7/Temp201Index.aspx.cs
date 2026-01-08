using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;

public partial class Temp201Index : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dtImage = new DataTable();
        dtImage = Portal.Image.SelectAllClient(3, null, null,null,null, "Temp201Master");

        if (dtImage.Rows.Count > 0)
        {
            rpImage.DataSource = dtImage;
            rpImage.DataBind();
        }
    }
}