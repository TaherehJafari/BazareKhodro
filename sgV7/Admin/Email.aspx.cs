using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_EmailAdd : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 29))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 29);
                    ViewState.Add("Permission", dtpermisson);
                    btnSaveInfo.Visible = Check(3); ;
                }
            }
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
    protected void BindData()
    {
        DataTable dt = SettingsPost.SelectRow(2);
        if (dt.Rows.Count > 0)
        {

            txtPassword.Text = dt.Rows[0]["Password"].ToString();
            txtUserName.Text = dt.Rows[0]["UserName"].ToString();
            txtUrl.Text = dt.Rows[0]["Adress"].ToString();

        }
    }

    protected void btnSaveInfo_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = SettingsPost.InsertRow(txtUserName.Text, txtPassword.Text, txtUrl.Text, null, 2);


        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SuccessSubmit('{0}')", "  ثبت رکورد با موفقیت انجام شد"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SuccessSubmit('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SuccessSubmit('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }


}
