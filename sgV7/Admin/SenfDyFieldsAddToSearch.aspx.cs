using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfDyFieldsAddToSearch : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            rptFields.DataSource =  SenfFetchInfo.SelectToSetSearch(Convert.ToInt32(Request["Id"]));
            rptFields.DataBind();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string strChecked = string.Empty; 
        foreach (RepeaterItem rptItem in rptFields.Items)
        {
            CheckBox chk = rptItem.FindControl("chkDy") as CheckBox;
            if(chk.Checked)
            {
                HiddenField hfVal = rptItem.FindControl("hfValue") as HiddenField;
                strChecked += hfVal.Value + ",";
            }
        }
        if (strChecked.Length > 0)
            strChecked = strChecked.Remove(strChecked.Length - 1, 1);
        DataRow drRet = SenfResDynamicFields.SetSearchFields(Convert.ToInt32(Request["Id"]), strChecked);
        if (drRet != null)
        {
            if (Convert.ToBoolean(drRet["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}