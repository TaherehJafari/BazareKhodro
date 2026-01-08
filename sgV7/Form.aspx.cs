using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["IdParent"] != null)
        {
           int  Id = Convert.ToInt32(Request.QueryString["IdParent"].ToString());

            Formsaz.IdForm = Id;
            Formsaz.CheckShowInBrief = null;
            if (Session["Admin"] != null)
                Formsaz.IsAdmin = true;
            else
                Formsaz.IsAdmin = false;
            Formsaz.DataBind();

        }
        


}
    public override void VerifyRenderingInServerForm(Control control)

    {

    }
}