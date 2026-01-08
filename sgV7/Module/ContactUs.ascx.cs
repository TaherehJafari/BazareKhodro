using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ContactUs : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
  DataRow Dr_Save = Portal.ContactUs.InsertRow(txtNameModule.Text,txtFamily.Text,txtEmailModule.Text, null, txtTitleModule.Text, txtContactModule.Text,DateTime.Now, new object[] { });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Resources.Resource.RegistrationWasSuccessful), true);
                txtContactModule.Text = "";
                txtEmailModule.Text = "";
              txtFamily.Text = "";
                //txtMobile.Text = "";
                txtNameModule.Text = "";
                txtTitleModule.Text = "";

            }
        }
    }
}