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

public partial class Admin_Concert_DiscountUserGroupEventManage : System.Web.UI.Page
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
        if (Request.QueryString["EventAccessId"] == null)
            Response.Redirect("UserGroupAcessManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 151))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 151);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            btnBack.PostBackUrl = "DiscountAccessForUserGroup.aspx?DiscountId=" + Request.QueryString["DiscountId"] + "&HallId=" + Request.QueryString["HallId"] + "&HallType=" + Request.QueryString["HallType"] + "&DiscountName=" + Request.QueryString["Name"];
            Panel1.GroupingText = " مدیریت اختصاص کد تخفیف به گروه های کاربری برای  " + Request.QueryString["Name"];
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenEventPayment(" + Request.QueryString["EventAccessId"] +",0," + Request.QueryString["DiscountId"] + ",'" + Request.QueryString["Name"].ToString() + "')";
           
           
            Bindgrid();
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


    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Portal.Discount.DiscountUserGroupGetCount(Int32.Parse(Request.QueryString["EventAccessId"]), Int32.Parse(Request.QueryString["DiscountId"]));


        int Start = ((grdUserGroup.PageIndex == 0 ? 1 : grdUserGroup.PageIndex) * grdUserGroup.PageSize) - grdUserGroup.PageSize;
        int End = grdUserGroup.PageSize;
        int Pages = totalPages % grdUserGroup.PageSize == 0 ? totalPages / grdUserGroup.PageSize : totalPages / grdUserGroup.PageSize + 1;
        custPager.TotalPages = Pages;
        grdUserGroup.DataSource = Portal.Discount.DiscountUserGroup_SelectAll(Start, End, Int32.Parse(Request.QueryString["EventAccessId"]),null, Int32.Parse(Request.QueryString["DiscountId"]));
        grdUserGroup.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdUserGroup.PageSize = e.CurrentPageSize;
        grdUserGroup.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    

    protected void grdUserGroup_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUserGroup.PageIndex = e.NewPageIndex;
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
    
   

    protected void grdUserGroup_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "UserGroupAccess")
        {
            Response.Redirect("AddUserGroupAccess.aspx?HallAccessId=" + e.CommandArgument.ToString() + "&HallId=" + Request.QueryString["HallId"] + "&Name=" + Request.QueryString["Name"]);
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddNationAccess('{0}','{1}')", "AddUserGroupAccess.aspx", e.CommandArgument.ToString()), true);


        }
        else if (e.CommandName == "EditRow") //HallAccessId,Id,DiscountId,UserGroupId,ForAll, Name
        {
            string[] info = e.CommandArgument.ToString().Split(';');
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenEditHallPayment('{0}','{1}','{2}','{3}','{4}','{5}')", info[0],info[1],Request.QueryString["DiscountId"],info[2], (bool)Function.GetBooleanValue(info[3])?"1":"0",info[4]), true);
            //OpenEditHallPayment('"+Eval("HallAccessId").ToString()+"', '"+Eval("Id").ToString()+"', '"+Eval("UserGroupId").ToString()+"', '"+(bool.Parse(Eval("ForAll").ToString())?"1":"0")+"', '"+Eval("Title").ToString()+"')" 
        }

        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = Portal.Discount.DiscountHallAccessDeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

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
}