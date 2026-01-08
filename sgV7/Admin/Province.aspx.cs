using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System.Data;
using System.Collections.Generic;


public partial class Admin_ProvinceAdd : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", false);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
        {
            if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 39))
                Response.Redirect("NoAccess.aspx");
            else
            {
                DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 39);
                ViewState.Add("Permission", dtpermisson);
                btnAdd.Visible = Check(3);
                imgBtnDelete.Visible = Check(1);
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

    public void Bindgrid()
    {

        treeList.DataSource = Province.SelectAll(null, null, new object[] { });
        treeList.DataBind();
        UpdatePanel.Update();
       
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
    

        Bindgrid(); 
    }
    protected void grdCustomer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

  //      grdCustomer.PageIndex = e.NewPageIndex;
        Bindgrid();
    }





    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }




    public void Delete(int Id)
    {

        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
      Portal.Province.DeleteRow(Id);


        if (tr.HasChildren)
        {

            for (int i = 0; i < tr.ChildNodes.Count; i++)
            {
                Delete(Convert.ToInt32(tr.ChildNodes[i].Key));
            }
        }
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
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);

            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);


        }

        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        }
    }





}