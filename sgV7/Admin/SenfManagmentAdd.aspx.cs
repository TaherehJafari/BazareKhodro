using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfManagmentAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Id"] != null)
            {
                DataTable dtRet = BuySenfManagment.SelectAll(new object[] { "Id", Request["Id"] });
                if (dtRet != null && dtRet.Rows.Count > 0)
                {
                    txtKeyword1.Text = dtRet.Rows[0]["DynamicKeyword"].ToString();
                    txtDescription1.Text = dtRet.Rows[0]["DynamicDesc"].ToString();
                    txtText1.Html = dtRet.Rows[0]["Description"].ToString();
                }
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = BuySenfManagment.InsertRow(txtText1.Html, txtKeyword1.Text, txtDescription1.Text, new object[] { "Id", Request["Id"] });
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