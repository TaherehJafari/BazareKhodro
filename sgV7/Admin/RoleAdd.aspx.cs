using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_RoleAdd : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 56))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 56);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")
                divLevelAccess.Visible = true ;
            else
                divLevelAccess.Visible = false;

            ddlTheme.DataSource = AdminTheme.SelectAll();
            ddlTheme.DataValueField = "Id";
            ddlTheme.DataTextField = "Name";
            ddlTheme.DataBind();
            string dd = Request.QueryString["Id"];
            if (Request.QueryString["Id"].Length != 0)
                BindData();
        }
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
    public void BindData()
    {
        DataTable Dt_Role = Roles.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Role.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Role.Rows[0]["RoleName"]);
            ddlTheme.SelectedValue = Dt_Role.Rows[0]["ThemeId"].ToString();
            drpLevel.SelectedValue= Dt_Role.Rows[0]["LevelAccess"].ToString();
        }
    }
  
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
         DataRow Dr_Save = Roles.InsertRow(txtTitle.Text, Convert.ToInt32(ddlTheme.SelectedItem.Value), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Level", Int32.Parse(drpLevel.SelectedValue) });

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