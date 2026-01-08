using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Temp203Index : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //DataTable dt = ProductOff.ProductOffTimerListClient(0, 1, new object[] { });

            //if (dt.Rows.Count > 0)
            //{
            //    Module_ProductOffTimer1 timer = (Module_ProductOffTimer1)Page.LoadControl("~/Module/ProductOffTimer1.ascx");
            //    pnlTimer.Controls.Add(timer);
            //}
        }
    }
}