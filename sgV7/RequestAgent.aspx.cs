using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RequestAgent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (Request.QueryString["Reg"] != null)
            {

                DataTable user = Portal.RequestAgent.SelectRow(Convert.ToInt32(Request.QueryString["Reg"].ToString()));

               txtName.Text = user.Rows[0]["Name"].ToString();
                txtFamily.Text = user.Rows[0]["LastName"].ToString();
                txtTell.Text = user.Rows[0]["Tell"].ToString();

                txtActiveType.Text = user.Rows[0]["ActiveType"].ToString();

                txtEmail.Text = user.Rows[0]["Email"].ToString();
                txtFax.Text = user.Rows[0]["Fax"].ToString();
                txtAddress.Text = user.Rows[0]["Address"].ToString();
                txtDescription.Text = user.Rows[0]["Description"].ToString();

            }

        }

    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        string msg = "ثبت اطلاعات ناموفق بود";

        try
        {
            //  if (dtceckUser != null)
            {

                DataRow Dr_Save = Portal.RequestAgent.InsertRow(txtName.Text, txtFamily.Text, txtActiveType.Text, txtTell.Text, txtEmail.Text, txtFax.Text,txtAddress.Text,txtDescription.Text, DateTime.Now, new object[] { });


                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {

                        txtName.Text = "";
                        txtFamily.Text = "";
                        txtActiveType.Text = "";

                        txtTell.Text = "";
                        txtEmail.Text = "";
                        txtFax.Text = "";

                        txtAddress.Text = "";
                        txtDescription.Text = "";
                        
                        lblMassage.Visible = true;
                        lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";

                        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='Default.aspx';", true);
                        // Response.Redirect("~/AIndex.aspx");
                       // Response.Redirect(Page.GetRouteUrl("Home"));
                    }

                    else
                    {
                        lblMassage.Visible = true;
                        lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";
                        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='Default.aspx';", true);
                        //Response.Redirect("~/AIndex.aspx");
                        Response.Redirect(Page.GetRouteUrl("Home"));
                    }
                }


                else
                {
                    lblMassage.Visible = true;
                    lblMassage.Text = "ثبت اطلاعات با مشکل مواجه شده است.";
                    lblMassage.ForeColor = System.Drawing.Color.Red;
                    //Response.Write("<script type='text/javascript'>alert('نام کاربری و رمز عبور تکراری است')</script>"); 
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "نام کاربری و رمز عبور تکراری است"), true);
                }
            }

        }
        catch
        {
            lblMassage.Visible = true;
            lblMassage.Text = " لطفا با مدیریت سایت تماس حاصل فرمایید و بعدا مراجعه کنید";
            lblMassage.ForeColor = System.Drawing.Color.Red;
            // Response.Write("<script type='text/javascript'>alert('لطفا با مدیریت سایت تماس حاصل فرمایید و بعدا مراجعه کنید')</script>"); 
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  لطفا با مدیریت سایت تماس حاصل فرمایید و بعدا مراجعه کنید"), true);
        }
    }
}