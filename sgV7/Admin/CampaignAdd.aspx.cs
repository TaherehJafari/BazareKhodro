using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CampaignAdd : System.Web.UI.Page
{
    private string _Mode
    {
        get { return ViewState["Mode"].ToString(); }
        set { ViewState["Mode"] = value; }
    }
    private Guid _Id
    {
        get { return (Guid)ViewState["Id"]; }
        set { ViewState["Id"] = value; }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
    }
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty && Request["Id"].ToString() != "0")
            {
                _Id = Guid.Parse(Request["Id"]);
                _Mode = "Update";
                DataTable dtRet = Campaign.SelectAll(null, null, new object[] { "Id", Request["Id"].ToString() });
                txtName.Text = dtRet.Rows[0]["Name"].ToString();
                txtPrice.Text = Helper.SplitMoney(dtRet.Rows[0]["Price"].ToString());
                txtDestinationUrl.Text = dtRet.Rows[0]["Url"].ToString();
            }
            else
            {
                _Id = Guid.NewGuid();
                _Mode = "Insert";
            }
            lblAdLink.Text = "http://www." + Request.Url.Host + "/RedirectTo.aspx?ID=" + _Id;
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string Url = txtDestinationUrl.Text.Replace("http://", "").Replace("https://", "");
        string[] str = Url.Split('/');
        if (str[0].Contains("www.") || str[0].Contains(".com") || str[0].Contains(".net") || str[0].Contains(".org") || 
            str[0].Contains(".ir") || str[0].Contains(Request.Url.Host))
            Url = Url.Replace(str[0].ToString(), "");
        DataRow drRet = Campaign.Save(_Mode, _Id, txtName.Text, Url, txtPrice.Text.Replace(",", ""), Convert.ToInt32(Session["Admin"]));

        if (drRet != null)
        {
            if (Convert.ToBoolean(drRet[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}