using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Newsletter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
            //StringBuilder sb = new StringBuilder();
            //sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            //if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
            //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            //return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 14))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 14);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            if (Request.QueryString["Id"] != "")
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
        DataTable Dt_Newsletter = Newsletter.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Newsletter.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_Newsletter.Rows[0]["Name"]);
            txtEmail.Text = Function.GetNullString(Dt_Newsletter.Rows[0]["Email"]);
            txtMobile.Text = Function.GetNullString(Dt_Newsletter.Rows[0]["Mobile"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = Newsletter.InsertRow(txtName.Text, txtEmail.Text, txtMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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