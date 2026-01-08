using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_BimeType : System.Web.UI.Page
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
            if (Request.QueryString["Id"] != "")
              BindData();
        }
    }

    public void BindData()
    {
        DataTable Dt_BimeType = BimeType.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BimeType.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_BimeType.Rows[0]["Title"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_BimeType.Rows[0]["IsShow"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = BimeType.InsertRow(txtTitle.Text, Convert.ToInt32(Session["Admin"]), DateTime.Now, ChbIsShow.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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