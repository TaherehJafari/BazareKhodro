using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_Concert_SearchParamAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 45))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 45);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                   
                }
            }
            bindPosition();

            if (Request.QueryString["Id"] != "")
            {
                BindData();

            }
            else
                rbUsedFor.Items[0].Selected = true;
        }
    }
    public void bindPosition()
    {
        DataTable dtSearchPanel = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SearchPanel" });
        chlSearchPanel.DataSource = dtSearchPanel;
        chlSearchPanel.DataTextField = "Name";
        chlSearchPanel.DataValueField = "Value";
        chlSearchPanel.DataBind();
        chlSearchPanel.SelectedIndex = 0;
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
        DataTable Dt_SearchParams = SearchParams.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_SearchParams.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_SearchParams.Rows[0]["Title"]);
            if (bool.Parse(Dt_SearchParams.Rows[0]["IsForEvent"].ToString()))
                rbUsedFor.Items[1].Selected = true;
            else
                rbUsedFor.Items[0].Selected = true;
            chlSearchPanel.SelectedValue = Dt_SearchParams.Rows[0]["SeachPanelId"].ToString();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = SearchParams.SearchParamInsertRow(txtTitle.Text, Function.GetNotNullIntegerValue(Session["Admin"]),Int32.Parse(chlSearchPanel.SelectedValue), Function.GetIntegerValue(Request.QueryString["Id"]),(bool)Function.GetBooleanValue(rbUsedFor.SelectedValue));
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