using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_DiscountAccessForUserGroup : System.Web.UI.Page
{
    private static int pageindex = 0;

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
        if (Request.QueryString["DiscountId"] == null)
            Response.Redirect("DiscountManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 150))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 150);
                    ViewState.Add("Permission", dtpermisson);
                   


                }
            }
            btnBack.PostBackUrl = "DiscountManage.aspx";
            Panel1.GroupingText = " مدیریت دسترسی گروه های کاربری برای  " + Request.QueryString["DiscountName"];
            BindDrpHall();
            if (Request.QueryString["HallId"] != null)
            {
                drpCategoryHall.Value = Request.QueryString["HallId"];
                Bindgrid();
            }
           
          
        }
       
    

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        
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
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),Int32.Parse(Request.QueryString["HallType"]));
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }


    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        int hallId = 0;
        if (Request.QueryString["HallId"] != null)
            hallId = Int32.Parse(Request.QueryString["HallId"]);
        else
            hallId = Int32.Parse(drpCategoryHall.Value.ToString());

        totalPages = UserGroups.UserGroupAccessGetCount(new object[] { "HallId", hallId });


        int Start = ((grdUserAccess.PageIndex == 0 ? 1 : grdUserAccess.PageIndex) * grdUserAccess.PageSize) - grdUserAccess.PageSize;
        int End = grdUserAccess.PageSize;
        int Pages = totalPages % grdUserAccess.PageSize == 0 ? totalPages / grdUserAccess.PageSize : totalPages / grdUserAccess.PageSize + 1;
        custPager.TotalPages = Pages;
        grdUserAccess.DataSource = UserGroups.UserGroupAccess_SelectAll(Start, End, hallId, null);
        grdUserAccess.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdUserAccess.PageSize = e.CurrentPageSize;
        grdUserAccess.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    

    protected void grdUserAccess_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUserAccess.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    [WebMethod]
    public static bool CheckHasType(int Id)
    {
        bool hasType = false;
        hasType = HallSansDate.checkForExistType(new object[] { "HallSportInfoId", Id });
        if (hasType)
            return true;
        else
            return false;



    }
    
   

    protected void grdUserAccess_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       
         if (e.CommandName == "DiscountAccess")
        {
          if(HallSansDate.CheckForDefineUserGroupDiscount(Int32.Parse(drpCategoryHall.Value.ToString()),Int32.Parse(Request.QueryString["DiscountId"])))
                Response.Redirect("DiscountUserGroupManage.aspx?HallAccessId=" + e.CommandArgument.ToString() + "&HallId=" +drpCategoryHall.Value + "&HallType=" + Request.QueryString["HallType"] + "&DiscountId=" + Request.QueryString["DiscountId"] + "&Name=" + Request.QueryString["DiscountName"]);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", " کاربر گرامی ،امکان اعمال تخفیف بر روی گروه های کاربری به دلیل تعریف شدن تخفیف عمومی در قسمت تخفیفات آزاد روی سالن وجود ندارد.برای اعمال تخفیف ،تخفیف عمومی تعریف شده را اصلاح نمایید."), true);
                

        }

        

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}