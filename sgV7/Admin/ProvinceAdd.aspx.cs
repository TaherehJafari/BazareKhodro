using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_Province : System.Web.UI.Page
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
        DataTable Dt_Province = Province.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Province.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_Province.Rows[0]["Name"]);
            chbVisible.Checked = Convert.ToBoolean(Dt_Province.Rows[0]["IsVisible"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = Province.InsertRow(txtName.Text, Function.GetNotNullIntegerValue(Request.QueryString["IdParent"]), 
                Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, 
                new object[] { "Id", Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"], "IsVisible", chbVisible.Checked });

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
}