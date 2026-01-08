using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data.SqlClient;

public partial class Admin_Permissions : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Id"] == null)
            Response.Redirect("Roles.aspx");

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 56))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 56);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(27))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            DataTable Dt_Permission = Pages.SelectRowlevel();
            PopulateTreeView(Dt_Permission, String.Empty, null);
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
    private void PopulateTreeView(DataTable dtParent, string parentId, TreeNode treeNode)
    {
        foreach (DataRow row in dtParent.Rows)
        {
            TreeNode child = new TreeNode
            {
                Text = row[0].ToString(),
                Value = row[1].ToString(),
                ShowCheckBox = bool.Parse(row[2].ToString()) ? true : false
            };
            if (string.IsNullOrEmpty(parentId.ToString()))
            {
                child.Text = " دسترسی به صفحه " + child.Text;
                tvPermission.Nodes.Add(child);
                DataTable dtChildSelect = Role_Page.SelectRowCheck(Int32.Parse(Request.QueryString["Id"]), Int32.Parse(child.Value));
                if (dtChildSelect.Rows[0][0].ToString() == "1")
                    child.Checked = true;
                DataTable dtChild = Buttons.SelectRow(Int32.Parse(child.Value), null);
                PopulateTreeView(dtChild, child.Value, child);
            }
            else
            {
                treeNode.ChildNodes.Add(child);
                string pageId = child.Parent.Value;
                string buttonId = child.Value;
                int Page_ButtonId = Role_Permissions.GetButtonPgaeId(new object[] { "PageId", Function.GetIntegerValue(pageId), "ButtonId", Function.GetIntegerValue(buttonId) });
                DataTable dtChildSelect = Role_Permissions.CheckPermission(Int32.Parse(Request.QueryString["Id"]), Page_ButtonId);
                if (dtChildSelect.Rows[0][0].ToString() == "1")
                    child.Checked = true;
                // int Count = Permission.GetCount(GetButtonPgaeId);
                //if(Count>0)
                //{
                //    int permissionId = Permission.GetPermission(new object[] { "PageId", Function.GetIntegerValue(pageId), "ButtonId", Function.GetIntegerValue(buttonId) });
                //    DataTable role_permisson = Role_Permissions.SelectRow(Int32.Parse(Request.QueryString["Id"]),permissionId);
                //   if(role_permisson.Rows.Count>0) 
                //       child.Checked=true;
                //}
            }
        }
    }
    
    protected void btnInsPermission_Click(object sender, EventArgs e)
    {
        Role_Permissions.DeleteRow(Int32.Parse(Request.QueryString["Id"]));
        foreach (TreeNode checkedNode in tvPermission.CheckedNodes)
        {
            string pageId="";
            string buttonId = "";
            if (checkedNode.Parent != null) 
            {
                if (checkedNode.Parent.Checked)
                {
                    pageId = checkedNode.Parent.Value;
                    buttonId = checkedNode.Value;
                    int permissionId = Permission.GetPermission(new object[] { "PageId", Function.GetIntegerValue(pageId), "ButtonId", Function.GetIntegerValue(buttonId) });
                    Role_Permissions.InsertRow(Int32.Parse(Request.QueryString["Id"]), permissionId);
                }
            }
            else
            {
                pageId = checkedNode.Value;
                Role_Page.InsertRow(Int32.Parse(Request.QueryString["Id"]), Int64.Parse(pageId));
            }
        }
        PageDetail.UpdateFromRole(Int32.Parse(Request.QueryString["Id"]));
        
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }

    protected void tvPermission_TreeNodeCheckChanged(object sender, TreeNodeEventArgs e)
    {
        TreeNode node = new TreeNode();
        node.SelectAction = TreeNodeSelectAction.None;
    }
}