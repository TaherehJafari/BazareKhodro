using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_SignIN : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           
        }
    }

    public void checkSession(int UserId)
    {

        if (UserId != null)
        {
            Session.Clear();
            Session.Add("UserId", UserId.ToString());
            // Session.Add("UserType", UserType.ToString());
            //Session.Timeout = 30;

        }

    }
    protected void btnEnter_Click(object sender, EventArgs e)
    {
        DataTable userok = Portal.ShopUser.SelectUser(txtUserName.Text, txtPassword.Text);
        LabelNotice.Visible = true;

        if (userok.Rows.Count == 0)
        {
            LabelNotice.Visible = true;
            LabelNotice.Text = "رمز عبور یا شناسه کاربری ناصحیح است";
            // LabelNotice.ForeColor = Color.Red;
            //divloginFail.Visible = true;
            //divloginOk.Visible =false;
        }
        else
        {
            if (Convert.ToBoolean(userok.Rows[0]["Active"].ToString()) == true)
            {
                //checkSession(Convert.ToInt32(userok.Rows[0]["Id"].ToString()), Convert.ToInt32(userok.Rows[0]["UserType"].ToString()));
                checkSession(Convert.ToInt32(userok.Rows[0]["Id"].ToString()));

                LabelNotice.Visible = true;

                if (Request.Cookies["RefererCookie"] != null)
                {
                    string Referer = Request.Cookies["RefererCookie"].Value.ToString();
                    Response.Cookies["RefererCookie"].Expires = DateTime.Now.AddDays(-1);
                    Response.Redirect(Referer);
                }
                else
                {
                    DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "AfterLogin" });
                    if (dt.Rows.Count > 0)
                        Response.Redirect("~/" + dt.Rows[0]["Value1"].ToString());
                    else
                        Response.Redirect("~/Default.aspx");
                }

            }
            else
                LabelNotice.Text = "نام کاربری شما غیرفعال می باشد ";
        }



    }
    protected void lbEditProfile_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Register.aspx?Reg=1");
    }
}