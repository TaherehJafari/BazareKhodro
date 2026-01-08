 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Threading;
using System.Data;
using DevExpress.Web.ASPxTreeList;
using System.Web.UI.HtmlControls;

using System.Configuration;
using Portal;

public partial class Admin_Concert_UserCategoryManage : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("~/Admin/Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 137))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 137);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);

                }
            }

        }
        Bindgrid();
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
    public  void Bindgrid()
    {
        DataTable dt = UserGroups.SelectAll(null, null, new object[] { "Title", Function.GetNullString(txtTitle.Text), "UserInGroup", Function.GetNullString(txtMobile.Text) });
        treeList.DataSource = dt;
        treeList.DataBind();
        UpdatePanel.Update();

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
        UpdatePanel.Update();
    }
    protected void grdCustomer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        
        Bindgrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    public string Message = "";
    public void Delete(int Id)
    {

        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
 

       

        //if (!tr.HasChildren)
        //{    
            DataRow dr = Portal.UserGroups.DeleteRow(Id);
      

            Message = dr[1].ToString();
            if (dr != null)
            {
                
             ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            
            }
        //}
        //else
        //     ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "این دسته دارای زیر دسته می باشد  ابتدا باید زیر دسته ها حذف  شود"), true);
    }

    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {

                int Id = Convert.ToInt32(hfId.Value);
                Delete(Id);
                Bindgrid();
               
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);


        }

        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        }
    }

    protected void treeList_HtmlRowPrepared(object sender, TreeListHtmlRowEventArgs e)
    {



        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0)
        {

            ImageButton img = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListProduct"] as TreeListDataColumn, "btnAddProduct");
            img.Visible = false;

        }

      

    }
}
