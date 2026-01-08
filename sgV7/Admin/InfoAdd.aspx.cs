using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public partial class Admin_Info : System.Web.UI.Page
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

            txtDescroption.SettingsHtmlEditing.AllowFormElements = true;
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 12))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 12);
            //        ViewState.Add("Permission", dtpermisson);
            //        if (!Check(3))
            //            Response.Redirect("NoAccess.aspx");


            //    }
            //}
            PageLoad();
            if (Request.QueryString["Id"] != "")
                BindData();
           
        }
    }
    protected void txtDescriprion_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = true;
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Info" });
        drpPublic.DataSource = dt;
        drpPublic.DataTextField = "Name";
        drpPublic.DataValueField = "Value";
        drpPublic.DataBind();
        txtTitle.Text = drpPublic.SelectedItem.Text;
    }

    public void BindData()
    {
        DataTable Dt_Info = Info.SelectByfield(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Info.Rows.Count > 0)
        {
            drpPublic.SelectedValue = Function.GetNullString(Dt_Info.Rows[0]["PublicId"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Info.Rows[0]["IsShow"]);
            chbTitle.Checked = Function.GetNotNullBooleanValue(Dt_Info.Rows[0]["ShowTitle"]);

            txtTitle.Text = Function.GetNullString(Dt_Info.Rows[0]["Title"]);
            txtDescroption.Html = Function.GetNullString(Dt_Info.Rows[0]["Descroption"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            
            DataRow Dr_Save = Info.InsertRow(Function.GetIntegerValue(drpPublic.Text),txtDescroption.Html, ChbIsShow.Checked, txtTitle.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) ,"ShowTitle",chbTitle.Checked});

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


    protected void drpPublic_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTitle.Text = drpPublic.SelectedItem.Text;
    }
}