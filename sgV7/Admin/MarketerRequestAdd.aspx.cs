using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerRequestAdd : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty && Request["Id"].ToString() != "0")
            {
                ddlStatus.DataSource = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumPayStatus));
                ddlStatus.DataValueField = "Id";
                ddlStatus.DataTextField = "Desc";
                ddlStatus.DataBind();

                lblPrice.Visible = divCheck.Visible = true;
                ddlMonthBenefit.Visible = false;

                DataTable dtEdit = Marketer.SelectRequestList(null, null, Convert.ToInt32(Session["Admin"]), new object[] { "Id", Request["Id"] });
                if (dtEdit.Rows.Count > 0)
                {
                    ddlStatus.SelectedValue = dtEdit.Rows[0]["RStatus"].ToString();
                    lblPrice.Text = dtEdit.Rows[0]["RequestedPrice"].ToString() + " " + dtEdit.Rows[0]["priceType"].ToString() + " از ماه : " +
                        dtEdit.Rows[0]["Month"].ToString() + " - سال : " + dtEdit.Rows[0]["Year"].ToString();
                    try
                    {
                        txtPayedDate.Text = Function.ConvertToShamsi(DateTime.Parse(dtEdit.Rows[0]["PayedDate"].ToString()));
                    }
                    catch { }
                    txtPayedPrice.Text = dtEdit.Rows[0]["PayedPrice"].ToString();
                    txtDescription.Text = dtEdit.Rows[0]["Description"].ToString();
                }
            }
            else
            {
                string strMonth = Function.ConvertToShamsi(DateTime.Now).Split('/')[1];
                ddlMonthBenefit.DataSource = Marketer.MarketerNotPayedBenefit(Convert.ToInt32(Session["Admin"]), new object[] { "CurrentMonth", strMonth });
                ddlMonthBenefit.DataTextField = "PDesc";
                ddlMonthBenefit.DataValueField = "YearMonth";
                ddlMonthBenefit.DataBind();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string year = "-1", month = "-1";
        bool setPayed = false;
        int requestStatus = (int)EnumHelper.EnumPayStatus.NotChecked;
        if (divCheck.Visible)
        {
            requestStatus = Convert.ToInt32(ddlStatus.SelectedItem.Value);
            if (Convert.ToInt32(ddlStatus.SelectedItem.Value) == Convert.ToInt32(EnumHelper.EnumPayStatus.Payed))
            {
                setPayed = true;
            }
        }
        else
        {
            year = ddlMonthBenefit.SelectedItem.Value.Split('-')[0];
            month = ddlMonthBenefit.SelectedItem.Value.Split('-')[1];
        }
        DataRow Dr_Save = Marketer.MarketerPayRequestSave(Convert.ToInt32(Session["Admin"]), DateTime.Now, requestStatus, year, month,
            new object[] { "ChangeRecive", setPayed, "Description", txtDescription.Text, "PayedPrice", txtPayedPrice.Text.Replace(",",""),
                "PayedDate", txtPayedDate.Text == string.Empty? null:Function.ConvertToMiladi(txtPayedDate.Text), "Id", Request["Id"] });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", "SuccessSubmit();", true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}