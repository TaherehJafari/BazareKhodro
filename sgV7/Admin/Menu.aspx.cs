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
using System.Text.RegularExpressions;
using Portal;

public partial class Admin_Menu : System.Web.UI.Page
{
    public void ChecKUser() 
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }

    public void bindPosition()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Position"});
        rdPosition.DataSource = dtPosition;
        rdPosition.DataTextField = "Name";
        rdPosition.DataValueField = "Value";
        rdPosition.DataBind();
        rdPosition.SelectedIndex = 0;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 83))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 83);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                    btnDown.Visible = Check(11);
                    btnUp.Visible = Check(10);
                }
            }
            bindPosition();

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
        treeList.DataSource = Portal.Menu.SelectAll(Function.GetInteger16Value(rdPosition.SelectedValue), Function.GetNullString(txtTitle.Text),Convert.ToInt32(Session["Admin"])); //, new object[] { "TypeProject", 4 }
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

    protected void btnChangeNumber_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                Portal.Menu.UpdateRow(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName), Convert.ToInt16(rdPosition.SelectedValue));
                Bindgrid();
            }        
        }
        catch
        { 
        }
    }

    public void Delete(int Id)
    { 
        
        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
        DataRow dr = Portal.Menu.DeleteRow(Id);

        if (dr != null)
        {


            if (dr["Msg"].ToString() == "" || dr["Msg"].ToString() == null)
            {
                if (Convert.ToInt32(tr["Type"]) == 1)
                    Portal.Keyword.DeleteRow(Id, (Int16)EnumHelper.EnumTableType.Menu);

                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Menu\Small\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Menu\Small\\" + tr["Image"]));
                }

                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Menu\Large\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Menu\Large\\" + tr["Image"]));
                }
              

            }
     
        }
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
