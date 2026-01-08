using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_ConfirmationForMembership : System.Web.UI.Page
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
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 37))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 37);
            //        ViewState.Add("Permission", dtpermisson);
            //        btnAdd.Visible = Check(3); ;
            //    }
            //}
            Bindgrid(false);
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

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdInfo.PageSize = e.CurrentPageSize;
        grdInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = ShopUser.GetCountForConfirmation(new object[] {});

        int Start = ((grdInfo.PageIndex == 0 ? 1 : grdInfo.PageIndex) * grdInfo.PageSize) - grdInfo.PageSize;
        int End = ((grdInfo.PageIndex == 0 ? 1 : grdInfo.PageIndex) * grdInfo.PageSize);
        int Pages = totalPages % grdInfo.PageSize == 0 ? totalPages / grdInfo.PageSize : totalPages / grdInfo.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdInfo.DataSource = ShopUser.SelectAllConfirmation(Start + 1, End, new object[] {});
        grdInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); 
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

   
    protected void grdInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
            string mobile = row.Cells[2].Text;
            string Nationcode = row.Cells[3].Text;
            string Name = row.Cells[1].Text;
          
            DataTable dt = ShopUser.InsertUserByConfirmAdmin(new object[] { "Mobile",mobile, "NationCode",Nationcode, "Name",Name });
           ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "تائید اطلاعات با موفقیت انجام شد"), true);
            Bindgrid();
        }

        else if (e.CommandName == "ShowInfo")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            string[] info = e.CommandArgument.ToString().Split('~');
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}','{1}','{2}')", e.CommandArgument, grdListInfo.DataKeys[row.RowIndex].Values[1], grdListInfo.DataKeys[row.RowIndex].Values[2]), true);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}','{1}','{2}')", info[1],info[2] , info[0]), true);

        }

    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}