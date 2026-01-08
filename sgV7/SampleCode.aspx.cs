using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SampleCode : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {

          DataTable dt=  Portal.Template.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
            if(dt.Rows.Count>0)
            {
                LblCode.Text = dt.Rows[0]["Html"].ToString();
                LblDescription.Text = dt.Rows[0]["Description"].ToString();
              }
        
        }
    }
}