using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CreateLink : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
    
    protected void btnCreateLink_Click(object sender, EventArgs e)
    {
        if (Session["UserId"] != null)
        {
            string UserId = "";
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = info[0];
            }
            else
                UserId = Session["UserId"] != null ? Session["UserId"].ToString() : null;

            DataTable user = ShopUser.SelectRow(Convert.ToInt32(UserId));

            if (user.Rows.Count > 0)
            {
                lblUrl.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/Register.aspx?ref=" + user.Rows[0]["Email"].ToString();
                dvUrl.Visible = true;
            }
        }
        else
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}