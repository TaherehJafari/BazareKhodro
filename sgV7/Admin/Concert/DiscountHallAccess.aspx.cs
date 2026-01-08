using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_DiscountHallAccess : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dtUsergroupInfo = null;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
      
            Response.Redirect("~/Admin/Login.aspx");
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);

        if (Request.QueryString["DiscountId"] == null)
            Response.Redirect("DiscountManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 149))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 149);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
         
            Panel1.GroupingText = "مدیریت سطوح دسترسی برای تخفیف "+Request.QueryString["DiscountName"].ToString() ;
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenAddDiscountHallAccess('AddDiscountAccessLevel.aspx', '" + Request.QueryString["DiscountId"]+ "','" + Request.QueryString["HallType"] + "','"+ Request.QueryString["DiscountName"].ToString() + "')";
            btnBack.PostBackUrl = "DiscountManage.aspx";
            Bindgrid();
            BindDrpHall();
        }
       
    

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        drpCategoryHall.Value = "";
        drpHallSport.Value = "";
        drpHallSans.Value = "";
        drpHallSport.DataSource = null;
        drpHallSport.DataBind();
        drpHallSans.DataSource = null;
        drpHallSans.DataBind();
        DrpDays.SelectedItem.Value ="0";
        pnlSearch.Style.Add("display", "none");
        Bindgrid();
    }

    public bool CheckDate(string Date)
    {
        bool result = true;
        DateTime EndDate = DateTime.Parse(Date);
        if (EndDate.Date < DateTime.Now.Date)
            result = false;

        return result;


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


    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Portal.Discount.GetCountHallAccess(new object[] {"DiscountId",Request.QueryString["DiscountId"],"HallId", Function.GetNullString(drpCategoryHall.Value == null ? null : Int32.Parse(drpCategoryHall.Value.ToString()) == -1 ? null : drpCategoryHall.Value), "HallSportInfoId", Function.GetNullString(drpHallSport.Value == null ? null : Int32.Parse(drpHallSport.Value.ToString()) == -1 ? null : drpHallSport.Value), "HallsansId", Function.GetNullString(drpHallSans.Value == null ? null : Int32.Parse(drpHallSans.Value.ToString()) == -1 ? null : drpHallSans.Value) });
        int Start = ((gvDiscountAccess.PageIndex == 0 ? 1 : gvDiscountAccess.PageIndex) * gvDiscountAccess.PageSize) - gvDiscountAccess.PageSize;
        int End = gvDiscountAccess.PageSize;
        int Pages = totalPages % gvDiscountAccess.PageSize == 0 ? totalPages / gvDiscountAccess.PageSize : totalPages / gvDiscountAccess.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dtDiscountHallAccess = Portal.Discount.SelectAllHallAccess(Start, End, new object[] {"DiscountId", Request.QueryString["DiscountId"],"HallId", Function.GetNullString(drpCategoryHall.Value == null ? null : Int32.Parse(drpCategoryHall.Value.ToString()) == -1 ? null : drpCategoryHall.Value), "HallSportInfoId", Function.GetNullString(drpHallSport.Value == null ? null : Int32.Parse(drpHallSport.Value.ToString()) == -1 ? null : drpHallSport.Value), "HallsansId", Function.GetNullString(drpHallSans.Value == null ? null : Int32.Parse(drpHallSans.Value.ToString()) == -1 ? null : drpHallSans.Value) });
        gvDiscountAccess.DataSource = dtDiscountHallAccess;
        gvDiscountAccess.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel1.Update();

    }
    
    
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        gvDiscountAccess.PageSize = e.CurrentPageSize;
        gvDiscountAccess.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
  

    protected void gvDiscountAccess_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvDiscountAccess.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    

    protected void gvDiscountAccess_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";

       if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = Hall.DiscountHall_DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();

                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }

    }
   
    protected void drpCategoryHall_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategoryHall.Value != null)
            BindDrpHallSport(Int32.Parse(drpCategoryHall.Value.ToString()));
        UpdatePanel1.Update();
        pnlSearch.Style.Add("display", "visible");
    }
    private void BindDrpHallSport(Int32 HallId)
    {
        DataTable Dt_sansSport = Hall.GetHallSports(HallId);
        drpHallSport.DataSource = Dt_sansSport;
        drpHallSport.TextField = "HallSportTitle";
        drpHallSport.ValueField = "HallSportId";
        drpHallSport.DataBind();
        drpHallSport.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    }
    protected void drpHallSport_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSport.Value != null)
            BindDrpHallSans(Int32.Parse(drpHallSport.Value.ToString()));
       
    }
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),Int32.Parse(Request.QueryString["HallType"]));
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }


    private void BindDrpHallSans(Int32 HallSportId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallSportId", HallSportId });
        drpHallSans.DataSource = Dt_sans;
        drpHallSans.TextField = "SansName";
        drpHallSans.ValueField = "HallSansId";
        drpHallSans.DataBind();
        drpHallSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpHallSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        pnlSearch.Style.Add("display", "visible");
           Bindgrid();
    }
}