using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;

public partial class Admin_Info : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            txtDescriprion.SettingsHtmlEditing.AllowFormElements = true;
            PageLoad();
            BindData();
        }
    }



    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Info" });
        drpPublic.DataSource = dt;
        drpPublic.DataTextField = "Name";
        drpPublic.DataValueField = "Value";
        drpPublic.DataBind();
    
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Info.InsertRow(Function.GetIntegerValue(drpPublic.SelectedValue), txtDescriprion.Html.Replace("&#39;", "'"), ChbIsShow.Checked,Function.GetNullString(txtTitle.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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


    protected void drpPublic_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtDescriprion.Html = "";
        ChbIsShow.Checked =false;
        BindData();
    }

    public void BindData()
    {
        DataTable Dt_Info = Info.SelectRow(Convert.ToInt32(drpPublic.SelectedValue));
        if (Dt_Info.Rows.Count > 0)
        {
            drpPublic.SelectedValue = Function.GetNullString(Dt_Info.Rows[0]["PublicId"]);
            txtDescriprion.Html = Function.GetNullString(Dt_Info.Rows[0]["Descroption"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Info.Rows[0]["IsShow"]);
            txtTitle.Text = Function.GetNullString(Dt_Info.Rows[0]["Title"]);
        }
    }
}