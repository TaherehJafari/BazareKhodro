using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_BimeOrder : System.Web.UI.Page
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
            try
            {
                DataTable Dt_BimeType = BimeType.SelectActive();
                drpBimeType.DataSource = Dt_BimeType;
                drpBimeType.DataTextField = "Title";
                drpBimeType.DataValueField = "Id";
                drpBimeType.DataBind();
            }
            catch { }
            try
            {

                DataTable Dt_Province = Province.SelectAll(null, null, new object[] { "ParentId", 0 });
                DrpProvince.DataSource = Dt_Province;
                DrpProvince.DataTextField = "Name";
                DrpProvince.DataValueField = "Id";
                DrpProvince.DataBind();
                DrpProvince.Items.Insert(0, new ListItem("اتنخاب کنید", ""));
            }

            catch { }
            try
            {
                DataTable Dt_Province = BimePriority.SelectActive();
                chbPriorityIds.DataSource = Dt_Province;
                chbPriorityIds.DataTextField = "Title";
                chbPriorityIds.DataValueField = "Id";
                chbPriorityIds.DataBind();
            }

            catch { }
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }

    public void BindData()
    {
        DataTable Dt_BimeOrder = BimeOrder.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BimeOrder.Rows.Count > 0)
        {
            drpBimeType.SelectedValue = Function.GetNullString(Dt_BimeOrder.Rows[0]["Type"]);
            txtName.Text = Function.GetNullString(Dt_BimeOrder.Rows[0]["Name"]);

            DrpProvince.SelectedValue = Function.GetNullString(Dt_BimeOrder.Rows[0]["Province"]);
            DrpProvince_SelectedIndexChanged(null, null);
            drpCity.SelectedValue = Function.GetNullString(Dt_BimeOrder.Rows[0]["City"]);

            txtTell.Text = Function.GetNullString(Dt_BimeOrder.Rows[0]["Tell"]);
            txtMobile.Text = Function.GetNullString(Dt_BimeOrder.Rows[0]["Mobile"]);
            txtEmail.Text = Function.GetNullString(Dt_BimeOrder.Rows[0]["Email"]);
         
            if (!string.IsNullOrEmpty(Dt_BimeOrder.Rows[0]["PriorityIds"].ToString()))
            {
                foreach (ListItem item in chbPriorityIds.Items)
                {
                    if (Dt_BimeOrder.Rows[0]["PriorityIds"].ToString().Contains(item.Value))
                    {
                        item.Selected = true;
                    }
                }
            }
            ChbAdminAccess.Checked = Function.GetNotNullBooleanValue(Dt_BimeOrder.Rows[0]["AdminAccess"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string selectedPriority = "";
        foreach (ListItem item in chbPriorityIds.Items)
        {
            if (item.Selected)
            {
                selectedPriority += "," + item.Value;
            }
        }

        DataRow Dr_Save = BimeOrder.InsertRow(Function.GetInteger16Value(drpBimeType.SelectedValue), txtName.Text,  Function.GetIntegerValue(drpCity.SelectedValue), txtTell.Text, txtMobile.Text, txtEmail.Text, selectedPriority, ChbAdminAccess.Checked, DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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

    protected void DrpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DrpProvince.SelectedValue != "")
            {
                dvCity.Visible = true;
                DataTable Dt_Province = Province.SelectAll(null, null, new object[] { "ParentId", DrpProvince.SelectedValue });
                drpCity.DataSource = Dt_Province;
                drpCity.DataTextField = "Name";
                drpCity.DataValueField = "Id";
                drpCity.DataBind();
            }
            else
                dvCity.Visible = false;
        }
        catch { }
    }
}