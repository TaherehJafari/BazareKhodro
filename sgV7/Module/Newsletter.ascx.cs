using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Newsletter : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if ((txtEmail.Text == "") && (txtMobile.Text == ""))
        {
            Page.ClientScript.RegisterStartupScript(e.GetType(), "Meessage", string.Format("success('{0}','{1}')", Resources.Resource.EnterMobileOrEmail, BtnSubmit.ClientID), true);


        }
        else
        {
            DataRow Dr_Save = Newsletter.InsertRow(txtName.Text, txtEmail.Text, txtMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

           if (Dr_Save != null)
           {
               if (Convert.ToBoolean(Dr_Save[0]))
                   Page.ClientScript.RegisterStartupScript(e.GetType(), "Meessage", string.Format("success('{0}','{1}')", Resources.Resource.RegistrationWasSuccessful, BtnSubmit.ClientID), true);
               else
               {
                   Page.ClientScript.RegisterStartupScript(e.GetType(), "Meessage", string.Format("Fail('{0}')", Dr_Save[1]), true);              
               }
           }
        }
    }


    private bool showEmail = true;//show Email
    public bool ShowEmail
    {
        get
        {
            return showEmail;
        }
        set
        {
            showEmail = value;
        }
    }


    private bool showMobile = true;//show Mobile
    public bool ShowMobile
    {
        get
        {
            return showMobile;
        }
        set
        {
            showMobile = value;
        }
    }

    private bool showName = true;//show Name
    public bool ShowName
    {
        get
        {
            return showName;
        }
        set
        {
            showName = value;
        }
    }
}