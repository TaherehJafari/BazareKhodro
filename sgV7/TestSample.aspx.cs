using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TestSample : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lbl.Text = string.Format(Resources.Resource.ActiveForm, "شسشس", "1395/01", ("" != "" ? Resources.Resource.Hours + "10:001" : ""));

    }
}