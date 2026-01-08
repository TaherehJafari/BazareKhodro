using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfInfoFetchAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlType.DataSource = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumSenfType));
            ddlType.DataValueField = "Id";
            ddlType.DataTextField = "Desc";
            ddlType.DataBind();
            ddlType.Items.Insert(0, new ListItem("انتخاب نمایید", "-1"));

            ddlProducer.DataSource = senfProducer.SelectAll(null, null);
            ddlProducer.DataTextField = "Title";
            ddlProducer.DataValueField = "Id";
            ddlProducer.DataBind();
            ddlProducer.Items.Insert(0, new ListItem("انتخاب تامین کننده", "-1"));

            if (Request["Id"] != null && Request["Id"].ToString() != "0")
            {
                DataTable dtEdit = SenfResourceInfo.SelectAll(null, null, new object[] { "Id", Request["Id"] });
                if (dtEdit != null && dtEdit.Rows.Count > 0)
                {
                    txtTitle.Text = dtEdit.Rows[0]["Title"].ToString();
                    chkActive.Checked = Convert.ToBoolean(dtEdit.Rows[0]["FetchActive"].ToString());
                    chkUpdatePrice.Checked = Convert.ToBoolean(dtEdit.Rows[0]["PriceUpdateActive"].ToString());
                    ddlType.SelectedValue = dtEdit.Rows[0]["Type"].ToString();
                    ddlType_SelectedIndexChanged(null, null);
                    if (dtEdit.Rows[0]["ProducerId"] != null && dtEdit.Rows[0]["ProducerId"].ToString() != string.Empty)
                        ddlProducer.SelectedValue = dtEdit.Rows[0]["ProducerId"].ToString();
                }
            }
        }
    }
    protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlType.SelectedItem.Value == ((Int16)EnumHelper.EnumSenfType.Shop).ToString())
            pnlProducer.Visible = true;
        else
        {
            pnlProducer.Visible = false;
            ddlProducer.SelectedIndex = -1;
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow drSave = SenfResourceInfo.Save(txtTitle.Text, Convert.ToInt16(ddlType.SelectedItem.Value), chkActive.Checked, chkUpdatePrice.Checked, new object[] {"Id", Request["Id"],
            "ProducerId", ddlProducer.SelectedItem.Value=="-1"? null:ddlProducer.SelectedItem.Value });
        if (drSave != null)
        {
            if (Convert.ToBoolean(drSave["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}