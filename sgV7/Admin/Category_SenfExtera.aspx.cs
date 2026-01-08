using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;

public partial class Admin_Category_SenfExtera : System.Web.UI.Page
{
    private int? Id
    {
        get
        {
            if (ViewState["Id"] != null && ViewState["Id"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["Id"].ToString());
            else
                return null;
        }
        set { ViewState["Id"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtData = CategorySenfExtera.SelectAll(null, null, new object[] { "CategoryId", Convert.ToInt32(Request["Id"]) });
            if(dtData!=null && dtData.Rows.Count>0)
            {
                txtMainDesc.Html = dtData.Rows[0]["Html1"].ToString();
                txtSecondDesc.Html = dtData.Rows[0]["Html2"].ToString();
                txtDynamicText.Html = dtData.Rows[0]["DynamicHtml1"].ToString(); 
                txtDynamicText2.Html = dtData.Rows[0]["DynamicHtml2"].ToString();
                txtKeyword.Text = dtData.Rows[0]["Keywords"].ToString();
                txtKeyword1.Text = dtData.Rows[0]["Keywords1"].ToString();
                txtDescription1.Text = dtData.Rows[0]["Description1"].ToString();
                chkShowCity.Checked = Convert.ToBoolean(dtData.Rows[0]["ShowCity"].ToString());
                Id = Convert.ToInt32(dtData.Rows[0]["Id"].ToString());
            }
        }
        BindTree();
    }
    private void BindTree()
    {
        treeList.DataSource = SenfCategory.SelectAll(null, null, new object[] { "CSExteraId", Id });
        treeList.DataBind();
        if (Id != null)
            if (!IsPostBack)
            {
                SelectCheck(treeList.Nodes);
            }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        StringBuilder senfIds = new StringBuilder();
        SelectNode(treeList.Nodes, senfIds);
        if (senfIds.ToString() != string.Empty)
            senfIds = senfIds.Remove(senfIds.Length - 1, 1);
        DataRow drSave = CategorySenfExtera.InsertRow(Convert.ToInt32(Request["Id"]), txtMainDesc.Html, txtSecondDesc.Html, txtDynamicText.Html, 
            txtDynamicText2.Html, txtKeyword.Text, senfIds.ToString(), new object[] { "Description1", txtDescription1.Text, "Keywords1", txtKeyword1.Text,
                "ShowCity", chkShowCity.Checked });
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
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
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
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder sIds)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                sIds = SelectNode(item.ChildNodes, sIds);
            }
            else
                if (item.Selected)
            {
                sIds.Append(item["Id"] + ",");
            }
        }
        return sIds;
    }
}