using Portal;
using System;
using System.Data;
using System.Web.UI;

public partial class Admin_PageSetting : System.Web.UI.Page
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
            txtScript.SettingsHtmlEditing.AllowFormElements = true;
            bindPosition();
            if (Request.QueryString["Id"] != "")
                BindData();

            if (Request.QueryString["Type"] != "")
            {
                drpPageType.SelectedValue = Request.QueryString["Type"].ToString();
                drpPageType.Enabled = false;
            }
        }
    }
    protected void txtScript_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = true;
    }

    public void BindData()
    {
        DataTable Dt_PageSetting = PageSetting.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_PageSetting.Rows.Count > 0)
        {
            drpPageType.SelectedValue = Function.GetNullString(Dt_PageSetting.Rows[0]["PageType"]);
            txtScript.Html = Function.GetNullString(Dt_PageSetting.Rows[0]["Script"]);
            drpPosition.SelectedValue = Function.GetNullString(Dt_PageSetting.Rows[0]["Position"]);
            ChbEnable.Checked = Function.GetNotNullBooleanValue(Dt_PageSetting.Rows[0]["Enable"]);
            drpCss.SelectedValue = Function.GetNullString(Dt_PageSetting.Rows[0]["CssColum"]);

        }
    }



    public void bindPosition()
    {
        
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PositionScript" });
        drpPosition.DataSource = dtPosition;
        drpPosition.DataTextField = "Name";
        drpPosition.DataValueField = "Value";
        drpPosition.DataBind();
        drpPosition.SelectedIndex = 0;

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = PageSetting.InsertRow(Convert.ToInt16(drpPageType.SelectedValue),Function.GetIntegerValue(Request.QueryString["FkId"]), txtScript.Html,Convert.ToInt16(drpPosition.SelectedValue), ChbEnable.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "CssColum", drpCss.SelectedValue});

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1]), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

}