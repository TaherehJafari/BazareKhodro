using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvVisitRequestCheck : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Id"] != null)
            {
                DataTable dtRet = AdvVisitRequest.SelectAll(null, null, new object[] { "Id", Request["Id"], "SetVisited", true });
                if (dtRet != null && dtRet.Rows.Count > 0)
                {
                    hlOpenAdv.NavigateUrl = "AdvertiseCheck.aspx?Id=" + dtRet.Rows[0]["AdvertiseId"].ToString() + "&IdParent=" + dtRet.Rows[0]["CategoryId"].ToString();
                    lblAdvTitle.Text = dtRet.Rows[0]["Title"].ToString();
                    lblFullName.Text = dtRet.Rows[0]["FullName"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["FullName"].ToString();
                    lblRUserName.Text = dtRet.Rows[0]["UserName"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["UserName"].ToString();
                    lblNCode.Text = dtRet.Rows[0]["NCode"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["NCode"].ToString();
                    lblAddress.Text = dtRet.Rows[0]["Address"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["Address"].ToString();
                    lblMobile.Text = dtRet.Rows[0]["Mobile"].ToString();
                    lblPhoneNumber.Text = dtRet.Rows[0]["Phone"].ToString() == string.Empty ? "---" :  dtRet.Rows[0]["Phone"].ToString();
                    lblAdvUserName.Text = dtRet.Rows[0]["advUserName"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["advUserName"].ToString();
                    lblDescription.Text = dtRet.Rows[0]["Description"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["Description"].ToString();
                    lblVisitDate.Text = dtRet.Rows[0]["VisitRequestDate"].ToString() == string.Empty ? "---" : dtRet.Rows[0]["VisitRequestDate"].ToString();
                    txtResponse.Text = dtRet.Rows[0]["AdminDescription"].ToString();
                }
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AdvVisitRequest.SetAdminResponse(Convert.ToInt32(Request["Id"]), txtResponse.Text);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}