using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_InsertTemplateForm : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (IsPostBack)
        {
            DataTable dt = Portal.Template.SelectAll(null, null, new object[] { });
            ASPxGridView1.DataSource = Portal.Template.SelectAll(null, null, new object[] { });
            ASPxGridView1.DataBind();
        }

    }
}