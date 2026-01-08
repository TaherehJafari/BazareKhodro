using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerAdd : System.Web.UI.Page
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
            drpUserType.DataSource = UserType.SelectAll(new object[] { "IsMarketer", true });
            drpUserType.DataTextField = "Name";
            drpUserType.DataValueField = "Id";
            drpUserType.DataBind();

            if (Request["Id"] != null)
            {
                DataTable dtMarketer = Marketer.MarketerGetAllInfo(new object[] { "Id", Request["Id"] });
                lblCategory.Text = dtMarketer.Rows[0]["CategoryTitle"].ToString();
                lblProduct.Text = dtMarketer.Rows[0]["ProductTitle"].ToString();
                txtFrom.Text = dtMarketer.Rows[0]["ProductStartCnt"].ToString();
                txtTo.Text = dtMarketer.Rows[0]["ProductEndCnt"].ToString();
                txtPrice.Text = dtMarketer.Rows[0]["Commission"].ToString();
                txtPercentage.Text = dtMarketer.Rows[0]["Percentage"].ToString();
                drpUserType.SelectedValue = dtMarketer.Rows[0]["UserTypeId"].ToString();
            }
            else
            {
                if (Request["ProductId"] != null)
                {
                    DataTable dtPro = Product.SelectAll(Convert.ToInt32(Session["Admin"]), null, null, new object[] { "Id", Request["ProductId"].ToString() });
                    lblProduct.Text = dtPro.Rows[0]["Title"].ToString();
                    lblCategory.Text = dtPro.Rows[0]["CatTitle"].ToString();
                }
                else if (Request["CatId"] != null)
                {
                    DataTable dtCat = Category.SelectAll(null, null, new object[] { "Id", Request["CatId"].ToString() });
                    lblCategory.Text = dtCat.Rows[0]["Title"].ToString();
                }
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Marketer.Save(Function.GetIntegerValue(Request["Id"]), Function.GetIntegerValue(Request["CatId"]), Function.GetIntegerValue(Request["ProductId"]),
            Convert.ToInt32(drpUserType.SelectedItem.Value), Convert.ToInt32(txtFrom.Text), Convert.ToInt32(txtTo.Text), Function.GetIntegerValue(txtPrice.Text.Replace(",", "")),
            Function.GetIntegerValue(txtPercentage.Text));
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}