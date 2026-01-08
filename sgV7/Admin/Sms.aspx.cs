using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_SmsAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 33))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 33);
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
        DataTable dt = SettingsPost.SelectRow(1);
        if (dt.Rows.Count > 0)
        {
            txtNumber.Text = dt.Rows[0]["Number"].ToString();
            txtPassword.Text = dt.Rows[0]["Password"].ToString();
            txtUserName.Text = dt.Rows[0]["UserName"].ToString();
            txtUrl.Text = dt.Rows[0]["Adress"].ToString();


        }

        DataTable dtp = TbPublic.SelectAll(null, null, new object[] { "Keyword", "SmsSeting" });
        if (dtp.Rows.Count > 0)
        {

            string[] sp = dtp.Rows[0]["Description"].ToString().Split(',');
            txtSetUser.Text = sp[0].ToString();
            txtSetPass.Text = sp[1].ToString();
            txtSetSender.Text = sp[2].ToString();
            txtSetRecive.Text = sp[3].ToString();
            txtSetText.Text = sp[4].ToString();

        }

    }



    protected void btnSaveInfo_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = SettingsPost.InsertRow(txtUserName.Text, txtPassword.Text, txtUrl.Text, txtNumber.Text, 1);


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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Portal.TbPublic.Update(txtSetUser.Text + "," + txtSetPass.Text + "," + txtSetSender.Text + "," + txtSetRecive.Text + "," + txtSetText.Text, "SmsSeting");
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SuccessSubmit('{0}')", "  ثبت رکورد با موفقیت انجام شد"), true);
        pnlSearch.Style.Add("display", "inline");
   
    
    }
}