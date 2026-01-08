using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Module_CountdownTimer2 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string dd= DateTime.Now.AddDays(2).ToString("MMM dd, yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            hfServerValue.Value = dd;
        }
    }
}