using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Module_ChangePass : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnEnter_Click(object sender, EventArgs e)
    {


        DataTable userok = ShopUser.updatePass(txtOldPass.Text, txtPassword.Text, Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));
        LabelNotice.Visible = true;

        if (userok.Rows.Count > 0)
        {
            if (Convert.ToBoolean(userok.Rows[0]["Isvalid"]) == true)
            {
                LabelNotice.Text = Resources.Resource.PasswordSuccessfullyRegistered;
            }
            else
            {
                LabelNotice.Text = Resources.Resource.ThePasswordNotCorrect;
            }
        }

    }
}