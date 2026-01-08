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

public partial class Admin_Concert_DiscountAccessForUserGroupForEvent : System.Web.UI.Page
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
            Panel1.GroupingText = " مدیریت دسترسی گروه های کاربری برای تخفیف " + Request.QueryString["DiscountName"];
            BindDrpEvent();
            
           
          
        }
       
    

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        
        Bindgrid();
    }
    protected void drpCategoryEvent_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategoryEvent.Value != null)
            BindDrpSans(Int32.Parse(drpCategoryEvent.Value.ToString()));
        
    }
    private void BindDrpSans(Int32 EventId)
    {
        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }

    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null)
            BindDrpBlock(Int32.Parse(drpSans.Value.ToString()));
        
    }
    private void BindDrpBlock(Int32 EventDayId)
    {
        DataTable Dt_block = EventDayBlock.GetListBlockForEventDay(EventDayId);
        Dt_block.DefaultView.Sort = "BlockName";
        Dt_block = Dt_block.DefaultView.ToTable();
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpBlock.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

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
    private void BindDrpEvent()
    {
        DataTable Dt_Event = null;
        Dt_Event = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "GetEvent", "1" });
        drpCategoryEvent.DataSource = Dt_Event;
        drpCategoryEvent.TextField = "EventName";
        drpCategoryEvent.ValueField = "EventId";
        drpCategoryEvent.DataBind();
        drpCategoryEvent.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }
  
  
  
    public void Bindgrid(bool Paging = true)
    {
        if (drpCategoryEvent.Value != null)
        {
            int totalPages = 0;
            int EventId = 0;
            if (Request.QueryString["EventId"] != null)
                EventId = Int32.Parse(Request.QueryString["EventId"]);
            else
                EventId = Int32.Parse(drpCategoryEvent.Value.ToString());

            totalPages = UserGroups.EventUserGroupAccessGetCount(new object[] { "EventId", EventId,"EventDayId", Function.GetIntegerValue((drpSans.Value == null || drpSans.Value.ToString() == "-1") ? DBNull.Value : drpSans.Value),"BlockId", Function.GetIntegerValue((drpBlock.Value == null || drpBlock.Value.ToString() == "-1") ? DBNull.Value : drpBlock.Value), "DiscountId",Request.QueryString["DiscountId"], "NationCode",txtMobile.Text });


            int Start = ((grdUserAccess.PageIndex == 0 ? 1 : grdUserAccess.PageIndex) * grdUserAccess.PageSize) - grdUserAccess.PageSize;
            int End = grdUserAccess.PageSize;
            int Pages = totalPages % grdUserAccess.PageSize == 0 ? totalPages / grdUserAccess.PageSize : totalPages / grdUserAccess.PageSize + 1;
            custPager.TotalPages = Pages;
            
            DataTable dt= UserGroups.EventUserGroupAccess_SelectAll(Start, End, EventId, Int32.Parse(Request.QueryString["DiscountId"]), Function.GetIntegerValue((drpSans.Value == null || drpSans.Value.ToString() == "-1") ? DBNull.Value : drpSans.Value), Function.GetIntegerValue((drpBlock.Value == null || drpBlock.Value.ToString() == "-1") ? DBNull.Value : drpBlock.Value), txtMobile.Text);
            grdUserAccess.DataSource = dt;
                
            grdUserAccess.DataBind();
            if (Paging)
            {
                Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
            }

            UpdatePanel.Update();

        }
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
        if (e.CommandName == "SelectAllRow")
        {
            StringBuilder Xml = new StringBuilder("<root>");
            for (int i = 0; i < grdUserAccess.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdUserAccess.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Xml.Append("<item><DiscountId>" + Request.QueryString["DiscountId"] + "</DiscountId><EventAccessUserGroupId>" + grdUserAccess.DataKeys[i].Values[0].ToString() + "</EventAccessUserGroupId></item>");

                   
                }
            }
            Xml.Append("</root>");
            DataRow Dr_Save = UserGroups.InsertUserGroupEventAccess(new object[] { "XmlInfo", Xml.ToString() });
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "اعمال دسترسی با موفقیت انجام شد"), true);
           
        }
        else if (e.CommandName == "DeleteAllRow")
        {
            StringBuilder Xml = new StringBuilder("<root>");
            for (int i = 0; i < grdUserAccess.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdUserAccess.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Xml.Append("<item><DiscountId>" + Request.QueryString["DiscountId"] + "</DiscountId><EventAccessId>" + grdUserAccess.DataKeys[i].Values[0].ToString() + "</EventAccessId></item>");


                }
            }
            Xml.Append("</root>");
            DataRow Dr_delete = UserGroups.DeleteUserGroupEventAccess(new object[] { "XmlInfo", Xml.ToString() });
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "اعمال دسترسی با موفقیت انجام شد"), true);

        }
        



    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        
        Bindgrid();
    }
}