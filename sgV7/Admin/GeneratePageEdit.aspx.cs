using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_GeneratePageEdit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if(Request["Id"] != null && Request["Id"].ToString() != string.Empty)
            {
                DataTable dtGP = GeneratePages.SelectAll(null, null, new object[] { "Id", Request["Id"].ToString() });
                if(dtGP != null && dtGP.Rows.Count > 0)
                {
                    lblPageLink.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + dtGP.Rows[0]["GeneratedUrl"].ToString();
                    txtPageTitle.Text = dtGP.Rows[0]["PageTitle"].ToString();
                    txtHTML1.Html = dtGP.Rows[0]["Html1"].ToString();
                    txtHTML2.Html = dtGP.Rows[0]["Html2"].ToString();
                    txtDHTML1.Html = dtGP.Rows[0]["DynamicHtml1"].ToString();
                    txtDHTML2.Html = dtGP.Rows[0]["DynamicHtml2"].ToString();
                    txtKeyword.Text = dtGP.Rows[0]["Keywords"].ToString();
                    txtPageDesc.Text = dtGP.Rows[0]["PageDesc"].ToString();
                    txtPageKeyword.Text = dtGP.Rows[0]["PageKeywords"].ToString();
                    txtDyPageDesc.Text = dtGP.Rows[0]["DynamicDesc"].ToString();
                    txtDyPageKeyword.Text = dtGP.Rows[0]["DynamicKeywords"].ToString();
                    chkShowCity.Checked = Convert.ToBoolean(dtGP.Rows[0]["ShowCity"].ToString());
                }
            }
        }
        BindTree();
    }
    private void BindTree()
    {
        treeList.DataSource = SenfCategory.GetForPageGenerating(null, null, new object[] { "CSpGenerateId", Request["Id"] });
        treeList.DataBind();
        if (Request["Id"] != null && Request["Id"].ToString() != string.Empty)
            if (!IsPostBack)
            {
                SelectCheck(treeList.Nodes);
            }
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
    protected void btnOk_Click(object sender, EventArgs e)
    {
        StringBuilder senfIds = new StringBuilder();
        SelectNode(treeList.Nodes, senfIds);
        if (senfIds.ToString() != string.Empty)
            senfIds = senfIds.Remove(senfIds.Length - 1, 1);
        DataRow drRet = GeneratePages.InsertRow(lblPageLink.Text, txtHTML1.Html, txtHTML2.Html, txtPageTitle.Text, txtDHTML1.Html, txtDHTML2.Html,
            txtKeyword.Text, txtPageDesc.Text, senfIds.ToString(), txtPageKeyword.Text, txtDyPageKeyword.Text, txtDyPageDesc.Text, 
            new object[] { "Id", Request["Id"], "ShowCity", chkShowCity.Checked });
        if (drRet != null)
        {
            if (Convert.ToBoolean(drRet["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}