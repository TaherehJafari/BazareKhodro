using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_Credit : System.Web.UI.Page
{
    //-------------------------------لیست اعتبارت افراد--------------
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 40))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 40);
                    ViewState.Add("Permission", dtpermisson);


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
        int totalPages = Credit.GetCount(new object[] { "FishNumber", txtfishNumber.Text==""?null:txtfishNumber.Text});

        int Start = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize) - grdCredit.PageSize;
        int End = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize);
        int Pages = totalPages % grdCredit.PageSize == 0 ? totalPages / grdCredit.PageSize : totalPages / grdCredit.PageSize + 1;
        custPager.TotalPages = Pages;
        grdCredit.DataSource = Credit.SelectAll(Start + 1, End, new object[] { "FishNumber", txtfishNumber.Text == "" ? null : txtfishNumber.Text });
        grdCredit.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {

        txtfishNumber.Text = "";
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
       
        if (e.CommandName == "PaymentOrder")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}')", e.CommandArgument), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    
}