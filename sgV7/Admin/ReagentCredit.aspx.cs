using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ReagentCredit : System.Web.UI.Page
{
    /// <summary>
    ///  این صفحه برای اعتبارهایی ک برای معرف هر کاربر  در خرید فروشگاه  ثبت شده نوشته شده  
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
        sm.RegisterAsyncPostBackControl(btnRefresh);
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
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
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
        grdCredit.PageSize = e.CurrentPageSize;
        grdCredit.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Reagent.GetCount(new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Id", Function.GetNullString(Request.QueryString["Id"]) });

        int Start = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize) - grdCredit.PageSize;
        int End = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize);
        int Pages = totalPages % grdCredit.PageSize == 0 ? totalPages / grdCredit.PageSize : totalPages / grdCredit.PageSize + 1;
        custPager.TotalPages = Pages;
        grdCredit.DataSource = Reagent.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Id", Function.GetNullString(Request.QueryString["Id"]) });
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
        txtUserName.Text = "";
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
        if (e.CommandName == "Detail")
        {
            Response.Redirect("~/Admin/ReagentCreditDetail.aspx?Id=" + e.CommandArgument);
        }
        else if (e.CommandName == "Payment")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}','{1}')","0", e.CommandArgument), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}