using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.Configuration;

public partial class Admin_DiscountAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        Bindgrid();
        if (!IsPostBack)
        {
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            if (Request.QueryString["Id"] != "")
            {
                BindData();
                SelectCheck(treeList.Nodes);
            }
            BindDrop();
        }
    }

    public void BindDrop()
    {
        DataTable dtType = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DiscountType" });
        drpDiscountType.DataSource = dtType;
        drpDiscountType.DataTextField = "Name";
        drpDiscountType.DataValueField = "Value";
        drpDiscountType.DataBind();
    }

    public void BindData()
    {
        DataTable Dt_DiscountCode = DiscountCode.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_DiscountCode.Rows.Count > 0)
        {
            txtCod.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["Code"]);

            drpDiscountType.SelectedValue = Function.GetNullString(Dt_DiscountCode.Rows[0]["Type"]);
            txtvalue.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["Value"]);//میزان تخفیف

            chbForOneCustomer.Checked = Convert.ToBoolean(Dt_DiscountCode.Rows[0]["OnceEachCustomer"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_DiscountCode.Rows[0]["IsShow"]);

            if (!string.IsNullOrEmpty(Dt_DiscountCode.Rows[0]["Prerequisite"].ToString()))
            {
                chPrerequisite.Checked = Convert.ToBoolean(Dt_DiscountCode.Rows[0]["Prerequisite"].ToString());
            }
            //RbPrerequisite.SelectedValue = Function.GetNullString(Dt_DiscountCode.Rows[0]["Prerequisite"]);
            txtPrerequisitePrice.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["PrerequisitePrice"]);

            if (Dt_DiscountCode.Rows[0]["EndDate"].ToString() != string.Empty)
                txtEndDate.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["EndDate"]);
            if (Dt_DiscountCode.Rows[0]["StartDate"].ToString() != string.Empty)
                txtStartDate.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["StartDate"]);

            txtDescription.Html = Function.GetNullString(Dt_DiscountCode.Rows[0]["Description"]);
            txtMaxCount.Text = Function.GetNullString(Dt_DiscountCode.Rows[0]["MaxCount"]);
        }
    }

    public void Bindgrid()
    {
        Int32? publicId = null;
        if (Request.QueryString["Id"] != "")
            publicId = Convert.ToInt32(Request.QueryString["Id"]);
        treeList.DataSource = DiscountCode.SelectCategoryParam(publicId);
        treeList.DataBind();
    }

    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;

            if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
            {
                item.Selected = true;
            }

            if (item.HasChildren)
            {
                SelectCheck(item.ChildNodes);
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        StringBuilder CategoriesId = new StringBuilder("<root>");
        SelectNode(treeList.Nodes, CategoriesId);
        CategoriesId.Append("</root>");

        if (!chPrerequisite.Checked)
        {
            //RbPrerequisite.SelectedValue = null;
            txtPrerequisitePrice.Text = "";
        }
        DataRow Dr_Save = DiscountCode.InsertRow(txtCod.Text, drpDiscountType.SelectedValue, txtvalue.Text, CategoriesId.ToString(), chPrerequisite.Checked, Function.GetNullString(txtPrerequisitePrice.Text.Replace(",","")),
            txtStartDate.Text, txtEndDate.Text, Function.GetIntegerValue(txtMaxCount.Text), chbForOneCustomer.Checked, ChbIsShow.Checked, txtDescription.Html, Convert.ToInt32(Session["Admin"]), DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
            {
                if (!string.IsNullOrEmpty(Dr_Save[1].ToString()))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);

                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ثبت رکورد با مشکل مواجه شده است"), true);

            }
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ثبت رکورد با مشکل مواجه شده است"), true);
    }

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {
                if (item.Selected)
                {
                    category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");
                }
                category = SelectNode(item.ChildNodes, category);

            }
            else
                if (item.Selected)
                {
                    category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");
                }
        }
        return category;
    }

}