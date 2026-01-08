using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_UserCreditStatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {


            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        if (!IsPostBack)
        {
            //------------------------------statusDoneProject------------------------------------------
            DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypePaymentorder" });
            drpStatus.DataSource = dt;
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            //------------------------------------
            DataRow Dr_Status = Credit.SelectOne(Convert.ToInt32(Request.QueryString["Id"]));
            drpStatus.SelectedValue = Dr_Status["Status"].ToString();
            lblFish.Text = Dr_Status["FishNumber"].ToString();
            lblPrice.Text = Dr_Status["CreditValue"].ToString();
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Credit.UpdateStatus(Convert.ToInt32(drpStatus.SelectedValue), Convert.ToInt32(Request.QueryString["Id"]));
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

        }
    }
    
}