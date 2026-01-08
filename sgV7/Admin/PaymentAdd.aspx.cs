using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_Payment : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
                BindData();
            BindBank();
        }
    }

    public void BindData()
    {
   
        DataTable Dt_Payment = Payment.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Payment.Rows.Count > 0)
        {
  
           drpBank.SelectedValue = Function.GetNullString(Dt_Payment.Rows[0]["BankId"]);
            txtUserName.Text = Function.GetNullString(Dt_Payment.Rows[0]["UserName"]);
            txtPassword.Text = Function.GetNullString(Dt_Payment.Rows[0]["Password"]);
            txtValue.Text = Function.GetNullString(Dt_Payment.Rows[0]["Value"]);

            if (Request.QueryString["Payment"] == "1")
            {
                switch (Function.GetNullString(Dt_Payment.Rows[0]["BankId"]))
                {

                    case "1"://ملت
                        Password.Visible = true;
                        UserName.Visible = true;
                        Pin.Visible = true;
                        lblTxt.Text = "ترمینال";
                        break;

                    case "2"://پارسیان
                        Password.Visible = false;
                        UserName.Visible = false;
                        Pin.Visible = true;
                        lblTxt.Text = "پین کد";
                        break;

                    case "3"://تجارت
                        UserName.Visible = true;
                        Pin.Visible = false;
                        Password.Visible = false;

                        break;

                }
            }
            else
            {
                Pin.Visible = true;
                lblTxt.Text = "شماره حساب";

            }
        }
    }



    public void BindBank()
    {
        DataTable Dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Bank", "Value1",Request.QueryString["Payment"]=="1"?"Online":null });
        drpBank.DataSource = Dt;
        drpBank.DataTextField = "Name";
        drpBank.DataValueField = "Value";
        drpBank.DataBind();
        drpBank.Items.Insert(0, new ListItem("انتخاب کنید", "0"));


    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = Payment.InsertRow(Convert.ToInt16(Request.QueryString["Payment"]),Function.GetInteger16Value(drpBank.SelectedValue), txtUserName.Text, txtPassword.Text, txtValue.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }


    public void CleanTexbox()
    {
        txtPassword.Text = "";
        txtUserName.Text = "";
        txtValue.Text = "";
    
    }

    protected void drpBank_SelectedIndexChanged(object sender, EventArgs e)
    {
        CleanTexbox();
        if(Request.QueryString["Payment"]=="1")
        {
        switch (drpBank.SelectedValue)
        {
        
            case  "1"://ملت
                Password.Visible = true;
                UserName.Visible = true;
                Pin.Visible = true;
                lblTxt.Text = "ترمینال";
                break;

            case "2"://پارسیان
                      Password.Visible = false;
                UserName.Visible = false;
                Pin.Visible = true;
                lblTxt.Text = "پین کد";
                break;

            case "3"://تجارت
                UserName.Visible = true;
                Pin.Visible = false;
                Password.Visible = false;

                break;

        }
        }
        else
        {
            Pin.Visible = true;
            lblTxt.Text = "شماره حساب";
        
        }
             

    }
}