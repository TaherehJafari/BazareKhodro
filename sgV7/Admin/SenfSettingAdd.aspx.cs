using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfSettingAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if(Request["Id"] != null)
            {
                DataTable dtRet = SenfCategory.SelectAll(null, null, new object[] { "Id", Request["Id"] });
                if (dtRet != null && dtRet.Rows.Count > 0)
                {
                    txtTitle.Text = dtRet.Rows[0]["Title"].ToString();
                    txtKeyword.Text = dtRet.Rows[0]["Keyword"].ToString();
                    txtDescription.Text = dtRet.Rows[0]["Description"].ToString();
                    txtKeyword1.Text = dtRet.Rows[0]["Keyword1"].ToString();
                    txtDescription1.Text = dtRet.Rows[0]["Description1"].ToString();
                    chkVisible.Checked = Convert.ToBoolean(dtRet.Rows[0]["Visible"].ToString());
                    chkShowCity.Checked = Convert.ToBoolean(dtRet.Rows[0]["ShowCity"].ToString());
                    txtText1.Html = dtRet.Rows[0]["Text1"].ToString();
                    txtText2.Html = dtRet.Rows[0]["Text2"].ToString();
                    txtText3.Html = dtRet.Rows[0]["Text3"].ToString();
                }
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = SenfCategory.Save(Convert.ToInt32(Request["Id"]), txtTitle.Text, chkVisible.Checked, txtKeyword.Text, txtDescription.Text, 
            txtKeyword1.Text, txtDescription1.Text, txtText1.Html, txtText2.Html, txtText3.Html, new object[] { "ShowCity", chkShowCity .Checked});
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