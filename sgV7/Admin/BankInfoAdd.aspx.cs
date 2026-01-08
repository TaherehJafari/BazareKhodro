using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_BankInfo : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 37))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 37);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            BindDropDown();
            if (Request.QueryString["Id"] != "")
                BindData();
            drpbank_SelectedIndexChanged(null,null);
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    public void BindDropDown()
    {
      DataTable dt=TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Bank" });
      drpbank.DataSource = dt;
      drpbank.DataTextField = "Name";
      drpbank.DataValueField = "Value";
      drpbank.DataBind();
    }
    public void BindData()
    {
        DataTable Dt_BankInfo = BankInfo.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BankInfo.Rows.Count > 0)
        {
            drpbank.SelectedValue = Function.GetNullString(Dt_BankInfo.Rows[0]["BankId"]);
            txtAccountNumber.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["AccountNumber"]);
            txtCardNumber.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["CardNumber"]);
            txtPinCode.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["PinCode"]);
            txtPassword.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["Password"]);
            txtTerminal.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["Terminal"]);
            txtOwner.Text = Function.GetNullString(Dt_BankInfo.Rows[0]["AccountOwner"]);

        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = BankInfo.InsertRow(Convert.ToInt16(drpbank.SelectedValue), Function.GetNullString(txtAccountNumber.Text), Function.GetNullString(txtCardNumber.Text), Function.GetNullString(txtPinCode.Text), Function.GetNullString(txtPassword.Text), Function.GetNullString(txtTerminal.Text), Function.GetNullString(txtOwner.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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
    }

    protected void drpbank_SelectedIndexChanged(object sender, EventArgs e)
    {
        string BankId = drpbank.SelectedValue;
        switch (BankId)
        {
            case "1" :
            case "15":
                divAcountNumbr.Visible = true;
                lblAccountNumber.Text = "شماره حساب";
                divCardNumbr.Visible = true;
                divPinCode.Visible = true;
                divPassword.Visible = true;
                divTerminal.Visible = true;
                lblTerminal.Text = "شماره ترمینال";
                break;

            case "3":
                divAcountNumbr.Visible = true;
                lblAccountNumber.Text = "شماره حساب";
                divCardNumbr.Visible = true;
                divPinCode.Visible = true;
                divPassword.Visible = true;
                divTerminal.Visible = false;
       
                break;
            case "2":
            case "11":
                divAcountNumbr.Visible = true;
                lblAccountNumber.Text = "شماره حساب";
                divCardNumbr.Visible = true;
                divPinCode.Visible = true;
                divPassword.Visible = false;
                divTerminal.Visible = false;
                break;
            case "9":
            case"10":
            case "12":
            case "16":
                divAcountNumbr.Visible = false;
                divCardNumbr.Visible = false;
                divPinCode.Visible = true;
                divPassword.Visible = false;
                divTerminal.Visible = false;
                break;

            case "13":
            case "14":
                divAcountNumbr.Visible = true;
                lblAccountNumber.Text = "شماره ایبان(IBAN)";
                divOwner.Visible = true;
                lblOwner.Text = "نام صاحب حساب(Name)";
                divCardNumbr.Visible = false;
                divPinCode.Visible = false;
                divPassword.Visible = false;
                divTerminal.Visible = false;
                break;
            case "17":

                divAcountNumbr.Visible = false;
                lblAccountNumber.Text = "شماره ایبان(IBAN)";
                divOwner.Visible = false;
                lblOwner.Text = "نام صاحب حساب(Name)";
                divCardNumbr.Visible = false;
                divPinCode.Visible = true;
                lblPincode.Text = "کلید Secret_Key";
                divPassword.Visible = false;
                divTerminal.Visible = true;
                lblTerminal.Text = "کلید publishable_key";
                break;
            case "8":
                lblAccountNumber.Text = "شماره حساب";
                divAcountNumbr.Visible = true;
                divOwner.Visible = false;
                divCardNumbr.Visible = false;
                divPinCode.Visible = false;
                divPassword.Visible = true;
                divTerminal.Visible = true;
                lblTerminal.Text = "شماره ترمینال";

                break;
            case "18":

                divAcountNumbr.Visible = false;
                divCardNumbr.Visible = false;
                divPinCode.Visible = true;
                divPassword.Visible = true;
                divTerminal.Visible = true;
                break;

            default:
                {
                    divAcountNumbr.Visible = true;
                    lblAccountNumber.Text = "شماره حساب";
                    divCardNumbr.Visible = true;
                    divPinCode.Visible = false;
                    divPassword.Visible = false;
                    divTerminal.Visible = false;
                }
                break;
        }
      //  UpdatePanel.Update();

    }
}