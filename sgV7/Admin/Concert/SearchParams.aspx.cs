using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web.ASPxTreeList;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Concert_SearchParams : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("../Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;


        //DataTable Dt_Category = Category.SelectField();
        //drpCategory.DataSource = Dt_Category;
        //drpCategory.TextField = "Title";
        //drpCategory.ValueField = "Id";
        //drpCategory.DataBind();
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 45))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 45);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                    btnDown.Visible = Check(11);
                    btnUp.Visible = Check(10);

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
    protected void treeList_HtmlRowPrepared(object sender, TreeListHtmlRowEventArgs e)
    {
        //e.Row.

        //if (e.Level == 1)
        //{
        //    //e.Row.Cells[e.Row.Cells.Count - 4].Text = "";
        //    //e.Row.Cells[e.Row.Cells.Count - 5].Text = "";
        //    //e.Row.Cells[e.Row.Cells.Count - 6].Text = "";
        //    //e.Row.Cells[e.Row.Cells.Count - 7].Text = "";


        //}

        if (e.Level == 2)
        {
            e.Row.Cells[e.Row.Cells.Count - 8].Style.Add("color", "red");


        }
   
    }

    public void Bindgrid()
    {
        int? category = null;
        //if (drpCategory.SelectedItem != null)
        //    category =Convert.ToInt32( drpCategory.SelectedItem.Value);
        treeList.DataSource = SearchParams.SelectAll(Function.GetNullString(txtTitle.Text));
        treeList.DataBind();
        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
        UpdatePanel.Update();
    }


    

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}')", e.CommandArgument), true);
    
    }

    protected void btnChangeNumber_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                Portal.SearchParams.UpdateNumber(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName));
                Bindgrid();
            }
        }
        catch
        {
        }
    }

    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {

                int Id = Convert.ToInt32(hfId.Value);
                SearchParams.DeleteRow(Id);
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