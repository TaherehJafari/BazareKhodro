using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_LevelDefinitionAdd : System.Web.UI.Page
{
    private int EditId
    {
        get {
            if (ViewState["EditId"].ToString() == string.Empty)
                return -1;
            else
                return Convert.ToInt32(ViewState["EditId"].ToString());
        }
        set {
            ViewState["EditId"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
            }

            rptPublic.DataSource = TbPublic.SelectAllValue("*", "AccessLevel");
            rptPublic.DataBind();
            if (Request["Id"].Length != 0)
                BindData();
        }
    }

    public void BindData()
    {
        DataTable DtLevels = Levels.SelectRow(Convert.ToInt32(Request["Id"]));
        if (DtLevels.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(DtLevels.Rows[0]["Title"]);
            txtPrice.Text = Function.GetNullString(DtLevels.Rows[0]["StartPrice"]);
            chkDefault.Checked = Function.GetNotNullBooleanValue(DtLevels.Rows[0]["IsDefault"]);
            string[] strPub = Function.GetNullString(DtLevels.Rows[0]["PublicIds"]).Split(',');
            foreach (RepeaterItem item in rptPublic.Items)
            {
                CheckBox chkPb = item.FindControl("chkProp") as CheckBox;
                foreach (string str in strPub)
                    if (chkPb.Attributes["PublicID"].ToString() == str)
                        chkPb.Checked = true;

            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string strPublic = string.Empty;
        foreach (RepeaterItem item in rptPublic.Items)
        {
            CheckBox chkPb = item.FindControl("chkProp") as CheckBox;
            if (chkPb.Checked)
                strPublic += chkPb.Attributes["PublicID"] + ",";
        }
        
        DataRow Dr_Save = Levels.InsertRow(txtTitle.Text, txtPrice.Text, chkDefault.Checked, strPublic, new object[] { "Id", Function.GetIntegerValue(Request["Id"]) });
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