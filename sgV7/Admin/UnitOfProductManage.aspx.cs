using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_UnitOfProductManage : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {

            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 113))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 113);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            Bindgrid();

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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdUnitofProduct.PageSize = e.CurrentPageSize;
        grdUnitofProduct.PageIndex = e.CurrentPageNumber;
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        
        int totalPages = Portal.UnitOfProduct.GetCount(new object[] { "Title", Function.GetNullString(txtCaption.Text) });

        int Start = ((grdUnitofProduct.PageIndex == 0 ? 1 : grdUnitofProduct.PageIndex) * grdUnitofProduct.PageSize) - grdUnitofProduct.PageSize;
        int End = ((grdUnitofProduct.PageIndex == 0 ? 1 : grdUnitofProduct.PageIndex) * grdUnitofProduct.PageSize);
        int Pages = totalPages % grdUnitofProduct.PageSize == 0 ? totalPages / grdUnitofProduct.PageSize : totalPages / grdUnitofProduct.PageSize + 1;
        custPager.TotalPages = Pages;
        grdUnitofProduct.DataSource = Portal.UnitOfProduct.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtCaption.Text)});
        grdUnitofProduct.DataBind();

        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtCaption.Text = "";
        Bindgrid();
    }
    protected void grdUnitofProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUnitofProduct.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


   
    protected void grdUnitofProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdUnitofProduct.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdUnitofProduct.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Portal.UnitOfProduct.DeleteRow(Convert.ToInt32(grdUnitofProduct.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenImage('{0}','{1}')", e.CommandArgument, "AddUnitOfProduct.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;


            DataRow Dr_Delete = Portal.UnitOfProduct.DeleteRow(Convert.ToInt32(grdUnitofProduct.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                   Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
}