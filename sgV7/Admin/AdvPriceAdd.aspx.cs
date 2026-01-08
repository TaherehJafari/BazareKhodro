using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvPriceAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 133))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 133);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            ddlAdvType.DataSource = AdvType.SelectAll();
            ddlAdvType.DataTextField = "TypeName";
            ddlAdvType.DataValueField = "Id";
            ddlAdvType.DataBind();

            ddlDuration.DataSource = AdvTimeSpan.SelectAll();
            ddlDuration.DataTextField = "Title";
            ddlDuration.DataValueField = "Id";
            ddlDuration.DataBind();

            if (Request.QueryString["Id"].Length != 0)
                BindData();
        }
    }
    public void BindData()
    {
        DataTable dtType = advPriceType.SelectAll(new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (dtType.Rows.Count > 0)
        {
            txtPrice.Text = Function.GetNullString(dtType.Rows[0]["Price"]);
            ddlAdvType.SelectedValue = Function.GetNullString(dtType.Rows[0]["ATypeId"]);
            ddlDuration.SelectedValue = Function.GetNullString(dtType.Rows[0]["TimeSpanId"]);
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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataTable DtSave = advPriceType.Save(Convert.ToInt32(ddlAdvType.SelectedItem.Value), Convert.ToInt32(ddlDuration.SelectedItem.Value), Convert.ToInt64(txtPrice.Text.Replace(",","")), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (DtSave != null)
        {
            if (Convert.ToBoolean(DtSave.Rows[0]["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}