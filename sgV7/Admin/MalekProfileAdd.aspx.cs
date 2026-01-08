using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_MalekProfile : System.Web.UI.Page
{
    //------------------------------ایجاد مالک جدید------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            try
        {
            DataTable Dt_Melk = Function.AddFirstRow(Melk.SelectAll(null, null), "Id", "انتخاب نشده");
            drpMelk.DataSource = Dt_Melk;
            drpMelk.DataTextField = "Id";
            drpMelk.DataValueField = "Id";
            drpMelk.DataBind();
        }
        catch { }            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }

    public void BindData()
    {
        DataTable Dt_MalekProfile = MalekProfile.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_MalekProfile.Rows.Count > 0)
        {
            drpMelk.SelectedValue = Function.GetNullString(Dt_MalekProfile.Rows[0]["MelkId_fk"]);
            txtName.Text = Function.GetNullString(Dt_MalekProfile.Rows[0]["Name"]);
            txtFamily.Text = Function.GetNullString(Dt_MalekProfile.Rows[0]["Family"]);
            txtEmail.Text = Function.GetNullString(Dt_MalekProfile.Rows[0]["Email"]);
            txtMobile.Text = Function.GetNullString(Dt_MalekProfile.Rows[0]["Mobile"]);
            txtTell.Text = Function.GetNullString(Dt_MalekProfile.Rows[0]["Tell"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = MalekProfile.InsertRow(Function.GetIntegerValue(drpMelk.SelectedValue), txtName.Text, txtFamily.Text, txtEmail.Text, txtMobile.Text, txtTell.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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