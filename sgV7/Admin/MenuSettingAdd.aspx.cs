using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MenuSettingAdd : System.Web.UI.Page
{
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
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty)
            {
                DataTable dtDetail = PageDetail.SelectAll(Convert.ToInt32(Request["RoleId"]), null, null, new object[] { "Id", Convert.ToInt32(Request["Id"]) });
                if (dtDetail.Rows.Count > 0)
                {
                    if (dtDetail.Rows[0]["Url"].ToString() != string.Empty)
                    {
                        drpParentList.DataSource = PageDetail.SelectAll(Convert.ToInt32(Request["RoleId"]), null, null, new object[] { "ShowNullURL", true });
                        drpParentList.DataTextField = "Title";
                        drpParentList.DataValueField = "PageId";
                        drpParentList.DataBind();
                        drpParentList.Items.Insert(0, new ListItem("---", "0"));
                    }
                    else
                    {
                        drpParentList.Items.Insert(0, new ListItem("---", "0"));
                        drpParentList.DataBind();
                    }
                    if (dtDetail.Rows[0]["PageParentId"].ToString() != string.Empty)
                        drpParentList.SelectedValue = dtDetail.Rows[0]["PageParentId"].ToString();
                    txtCssClass.Text = dtDetail.Rows[0]["CssClass"].ToString();
                    txtOrder.Text = dtDetail.Rows[0]["DisplayOrder"].ToString();
                    rdbDirection.SelectedValue = dtDetail.Rows[0]["PositionId"].ToString();
                    if (dtDetail.Rows[0]["ShowInMainPage"].ToString() != string.Empty)
                        rdbShowInMainPanel.SelectedValue = Convert.ToInt32(dtDetail.Rows[0]["ShowInMainPage"]).ToString();
                    if (dtDetail.Rows[0]["Visible"].ToString() != string.Empty)
                        rdbVisibility.SelectedValue = Convert.ToInt32(dtDetail.Rows[0]["Visible"]).ToString();
                }
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = PageDetail.InsertRow(Convert.ToInt32(Request["Id"]), Convert.ToInt32(Request["PageId"]),
            Function.GetIntegerValue(drpParentList.SelectedItem.Value), Convert.ToInt32(rdbDirection.SelectedItem.Value), 
            txtCssClass.Text, Convert.ToBoolean(Convert.ToInt32(rdbVisibility.SelectedItem.Value)),Function.GetIntegerValue(txtOrder.Text),
            Convert.ToBoolean(Convert.ToInt32(rdbShowInMainPanel.SelectedItem.Value)), Convert.ToInt32(Request["RoleId"]));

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