using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ReagentCreditDetail : System.Web.UI.Page
{
    /// <summary>
    ///  این صفحه برای جزئیات اعتبارهایی  ک  برای  هر  معرف در خرید فروشگاه  ثبت شده نوشته شده  
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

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
        sm.RegisterAsyncPostBackControl(btnRefreshCredit);
        
     //sm.RegisterAsyncPostBackControl(btnRefreshCredit);
        
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 50))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 50);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(46))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            Bindgrid(false);
            BindgridCredit(false);
        }

        DataTable DT = Reagent.SelectAll(null, null, new object[] {"Id", Function.GetNullString(Request.QueryString["Id"]) });

        if (DT.Rows.Count > 0)
        {
            lblAllCredit.Text = DT.Rows[0]["Credit"].ToString();
            lblAllPayment.Text = DT.Rows[0]["SumPayment"].ToString();
            LblNoPaymnt.Text = DT.Rows[0]["Remain"].ToString();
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
        grdCredit.PageSize = e.CurrentPageSize;
        grdCredit.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Reagent.GetCountDetail(new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "ReagentId", Function.GetNullString(Request.QueryString["Id"]), "StartDate", Function.GetNullString(txtStartDate.Text), "EndDate", Function.GetNullString(txtEndDate.Text) });

        int Start = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize) - grdCredit.PageSize;
        int End = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize);
        int Pages = totalPages % grdCredit.PageSize == 0 ? totalPages / grdCredit.PageSize : totalPages / grdCredit.PageSize + 1;
        custPager.TotalPages = Pages;
        grdCredit.DataSource = Reagent.SelectAllDetail(Start + 1, End, new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "ReagentId", Function.GetNullString(Request.QueryString["Id"]), "StartDate", Function.GetNullString(txtStartDate.Text), "EndDate", Function.GetNullString(txtEndDate.Text) });
        grdCredit.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtName.Text = "";
        txtLastName.Text = "";
        txtStartDate.Text = "";
        txtEndDate.Text = "";
        Bindgrid();
    }
    protected void grdCredit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCredit.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdCredit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Active")
        {
            Reagent.CreditDetailUpdateActive(Convert.ToInt32(e.CommandArgument), true);
            Bindgrid();
        }
        else if (e.CommandName == "Deactive")
        {
            Reagent.CreditDetailUpdateActive(Convert.ToInt32(e.CommandArgument), false);
            Bindgrid();
        }
        else if (e.CommandName == "Order")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ProductOrderInfo.aspx"), true);
        }      
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void custPagerCredit_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdCreditDetail.PageSize = e.CurrentPageSize;
        grdCreditDetail.PageIndex = e.CurrentPageNumber;
        BindgridCredit(false);
    }

    public void BindgridCredit(bool Paging = true)
    {
        int totalPages = ReagentPayment.GetCount(new object[] { "ReagentId", Function.GetNullString(Request.QueryString["Id"]), "StartDate", Function.GetNullString(txtStartDateCredit.Text), "EndDate", Function.GetNullString(txtEndDateCredit.Text) });

        int Start = ((grdCreditDetail.PageIndex == 0 ? 1 : grdCreditDetail.PageIndex) * grdCreditDetail.PageSize) - grdCreditDetail.PageSize;
        int End = ((grdCreditDetail.PageIndex == 0 ? 1 : grdCreditDetail.PageIndex) * grdCreditDetail.PageSize);
        int Pages = totalPages % grdCreditDetail.PageSize == 0 ? totalPages / grdCreditDetail.PageSize : totalPages / grdCreditDetail.PageSize + 1;
        custPagerCredit.TotalPages = Pages;
        grdCreditDetail.DataSource = ReagentPayment.SelectAll(Start + 1, End, new object[] { "ReagentId", Function.GetNullString(Request.QueryString["Id"]), "StartDate", Function.GetNullString(txtStartDateCredit.Text), "EndDate", Function.GetNullString(txtEndDateCredit.Text) });
        grdCreditDetail.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgCredit.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanelCredit.Update();
    }

    protected void btnRefreshCredit_Click(object sender, ImageClickEventArgs e)
    {
        txtStartDateCredit.Text = "";
        txtEndDateCredit.Text = "";
        BindgridCredit();
        UpdatePanelCredit.Update();
    }
    protected void grdCreditDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCreditDetail.PageIndex = e.NewPageIndex;
        BindgridCredit();
    }


    #region Opretion
    protected void grdCreditDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditCredit")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}','{1}')", e.CommandArgument, Function.GetNullString(Request.QueryString["Id"])), true);
        }
    }
    #endregion

    protected void btnSubmitCredit_Click(object sender, EventArgs e)
    {
        BindgridCredit();
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}','{1}')", "", Function.GetNullString(Request.QueryString["Id"])), true);

    }
}