using System;
using System.Web.UI;
using System.Data;
using Portal;
using System.Text;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_Comment : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 21))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 21);
                    ViewState.Add("Permission", dtpermisson);
                    //if (!Check(3))
                    //    Response.Redirect("NoAccess.aspx");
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
        DataTable Dt_Comment = Comment.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Comment.Rows.Count > 0)
        {
             txtDescription.Text = Function.GetNullString(Dt_Comment.Rows[0]["Text"]);
            txtEmail.Text = Function.GetNullString(Dt_Comment.Rows[0]["Email"]);
            txtName.Text = Function.GetNullString(Dt_Comment.Rows[0]["Name"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Comment.Rows[0]["IsShow"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = Comment.InsertRow(txtDescription.Text, null,null,null,null,null,txtName.Text, txtEmail.Text, ChbIsShow.Checked,false, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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