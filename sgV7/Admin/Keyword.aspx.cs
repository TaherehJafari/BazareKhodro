using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Keyword : System.Web.UI.Page
{
    public static DataTable dtInfo;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", false);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 93))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 93);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                    btnUp.Visible = Check(10);
                    btnDown.Visible = Check(11);
                }
            }

            if (Request.UrlReferrer.ToString().Contains("Products.aspx"))
                btnback.PostBackUrl = "~/Admin/Products.aspx?cId=" + Request["Categories"] + "&cIndex=" + Request["cIndex"] + "&PIndex=" + Request["pIndex"] +
                    "&dIndex=" + Request["dIndex"];
            else if (Request["Categories"] != null)
                btnback.PostBackUrl = "~/Admin/category.aspx";
            else if (Request["HallImage"] != null)
                btnback.PostBackUrl = "~/Admin/Concert/HallManage.aspx?PageIndex=" + Request["PageIndex"];
            else if (Request["EventId"] != null)
                btnback.PostBackUrl = "~/Admin/Concert/EventManage.aspx";
            else if (Request["menu"] != null)
                btnback.PostBackUrl = "~/Admin/menu.aspx";
            else if (Request["Advertisment"] != null)
                btnback.PostBackUrl = "~/Admin/Advertisment.aspx";

        }
        Bindgrid();
        if (Request.QueryString["Id"] != null)
        {

            treeList.Columns[treeList.Columns.Count - 3].Visible = false;
            lblTitle.Visible = true;
            rdlist.Visible = true;

            DataTable dt = Portal.Keyword.SelectAllTitle(Convert.ToInt16(Request.QueryString["Type"]), Convert.ToInt16(Request.QueryString["Id"]));
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt16(Request.QueryString["Type"]) == 1)
                    pnlmain.GroupingText = " کلمات کلیدی مرتبط با " + dt.Rows[0]["Title"].ToString();
                else
                    pnlmain.GroupingText = " کلمات کلیدی " + dt.Rows[0]["Title"].ToString();
            }
            btn.Visible = true;
            treeList.SettingsSelection.Enabled = true;
          //  SelectCheck(treeList.Nodes);
        }
        else
        {
            lblTitle.Visible = false;
            rdlist.Visible = false;
            treeList.SettingsSelection.Enabled = false;
            btn.Visible = false;
        }
    }



    public void Bindgrid()
    {
        bool? IsExsist = null;

        if (rdlist.SelectedValue == "1")
            IsExsist = true;

        if (rdlist.SelectedValue == "2")
            IsExsist = false;

        if(rdlist.SelectedValue=="2")
            IsExsist=false;

        //DataTable dt= Portal.Keyword.SelectAll(Function.GetNullString(txtTitle.Text), Convert.ToInt32(Session["Admin"]), Function.GetInteger16Value(Request.QueryString["Type"]), Function.GetIntegerValue((Request.QueryString["Id"])), IsExsist);
        dtInfo = Portal.Keyword.SelectAll(Function.GetNullString(txtTitle.Text), Convert.ToInt32(Session["Admin"]), Function.GetInteger16Value(Request.QueryString["Type"]), Function.GetIntegerValue((Request.QueryString["Id"])), IsExsist);
        treeList.DataSource = dtInfo;
        treeList.DataBind();
        int? Id = null;
        if (Request.QueryString["Id"] != "")
            Id = Convert.ToInt32(Request.QueryString["Id"]);
        if (Id != null)
            SelectCheck(treeList.Nodes);
        // UpdatePanel.Update();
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
    protected void btn_Click(object sender, EventArgs e)
    {
       
        StringBuilder st = new StringBuilder();
        st.Append("<r>");
        SelectNode(treeList.Nodes, st);
        st.Append("</r>");
        Portal.Keyword.InsertRow(Convert.ToInt16(Request.QueryString["Type"]), Convert.ToInt16(Request.QueryString["Id"]), st.ToString());
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "ثبت با موفقیت انجام شد"), true);
    }
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                category = SelectNode(item.ChildNodes, category);
            }
            else
            
                if (item.Selected)
                {
                    category.Append("<i><Key>" + item["Id"] + "</Key></i>");
                }
               
            

        }
        return category;
    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            ////  CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;
            if (!IsPostBack)
            {
                
                if ((item.GetValue("Check") != null) &&  Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
                {
                    item.Selected = true;
                }
            }
            else
            if (item.Selected)
            {
                item.Selected = true;
            }

            if (item.HasChildren)
            {

                SelectCheck(item.ChildNodes);

            }

        }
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
                Portal.Keyword.UpdateRow(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName));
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
        DataRow dr = Portal.Keyword.DeleteRow(Id);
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




    protected void rdPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();

    }


    
}
