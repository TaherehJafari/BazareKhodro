using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MemoPDesignAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtTemplate.SettingsHtmlEditing.AllowFormElements = true;
        if (!IsPostBack)
        {
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty && Request["Id"].ToString() != "0")
            {
                DataTable dt = MemoPackageTemplate.SelectAll(null, null, new object[] { "Id", Request["Id"] });
                if (dt != null && dt.Rows.Count > 0)
                {
                    txtTitle.Text = dt.Rows[0]["Title"].ToString();
                    txtTemplate.Html = dt.Rows[0]["PTemplate"].ToString();
                    IsActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"].ToString());
                }
            }
        }
    }

    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = MemoPackageTemplate.Save(txtTitle.Text, txtTemplate.Html, IsActive.Checked, new object[] { "Id", Request["Id"] });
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

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}