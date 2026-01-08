using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;

public partial class Admin_SectionAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 6))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 6);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");


                }

            }
           
            bindDrp();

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
    public void bindDrp()
    {
        DataTable Dt_Section = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SectionView" });
        if (Dt_Section.Rows.Count > 0)
        {
            drpSortBy.DataSource = Dt_Section;
            drpSortBy.DataTextField = "Name";
            drpSortBy.DataValueField = "Value";
            drpSortBy.DataBind();
            drpSortBy.SelectedIndex = 0;
        }
    }
    public void BindData()
    {
        DataTable Dt_Section = Section.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Section.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Section.Rows[0]["Title"]);
            drpSortBy.SelectedValue = Function.GetNullString(Dt_Section.Rows[0]["SortBy"]);
            drpSortType.SelectedValue = Function.GetNullString(Dt_Section.Rows[0]["SortType"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Section.Rows[0]["IsShow"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = Section.InsertRow(txtTitle.Text.Replace("ی", "ی").Replace("ک", "ک"), Convert.ToInt32(Session["Admin"]), DateTime.Now, ChbIsShow.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "SortBy",drpSortBy.SelectedValue, "SortType",drpSortType.SelectedValue });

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