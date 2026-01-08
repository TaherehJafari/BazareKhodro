using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvCheckProblemReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if(Request["Id"]!=null)
            {
                DataTable dtRet = AdvReportProblem.SelectAll(null, null, new object[] { "Id", Request["Id"], "SetVisited", true});
                if(dtRet!=null&& dtRet.Rows.Count>0)
                {
                    hlOpenAdv.NavigateUrl = "AdvertiseCheck.aspx?Id=" + dtRet.Rows[0]["AdvertiseId"].ToString() + "&IdParent=" + dtRet.Rows[0]["CategoryId"].ToString();
                    lblAdvTitle.Text = dtRet.Rows[0]["Title"].ToString(); 
                    lblProblemTitle.Text = dtRet.Rows[0]["Reason"].ToString();
                    lblDescription.Text = dtRet.Rows[0]["Description"].ToString();
                    lblRUserName.Text = dtRet.Rows[0]["UserName"].ToString();
                    lblPhoneNumber.Text = dtRet.Rows[0]["PhoneNumber"].ToString();
                    lblAdvUserName.Text = dtRet.Rows[0]["advUserName"].ToString();
                    txtResponse.Text = dtRet.Rows[0]["Response"].ToString();
                }
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AdvReportProblem.SetAdminResponse(Convert.ToInt32(Request["Id"]), txtResponse.Text);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}