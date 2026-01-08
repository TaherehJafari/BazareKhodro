using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventAccessManage : System.Web.UI.Page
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
        if (Request.QueryString["EventId"] == null)
            Response.Redirect("EventManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 152))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 152);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["EventId"] == null)
                btnBack.Visible = false;
            Panel1.GroupingText = "مدیریت دسترسی برای " + Request.QueryString["EventName"];
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenEventAccessManage('" + "0" + "','" + Request.QueryString["EventId"]  + "','" + Request.QueryString["ForLessChair"].ToString() + "','" + Request.QueryString["EventName"].ToString()  + "')";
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
        totalPages = Event.EventAccessGetCount(new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) } );


        int Start = ((grdUserAccess.PageIndex == 0 ? 1 : grdUserAccess.PageIndex) * grdUserAccess.PageSize) - grdUserAccess.PageSize;
        int End = grdUserAccess.PageSize;
        int Pages = totalPages % grdUserAccess.PageSize == 0 ? totalPages / grdUserAccess.PageSize : totalPages / grdUserAccess.PageSize + 1;
        custPager.TotalPages = Pages;
        grdUserAccess.DataSource = Event.EventAccess_SelectAll(Start, End, Int32.Parse(Request.QueryString["EventId"]),null);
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
    #region Opretion


  
    #endregion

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
        string Message = "";


        if (e.CommandName == "ShowChair")
        {
            if (e.CommandArgument.ToString().Length > 0)
                lblContent.Text = e.CommandArgument.ToString();
            else
                lblContent.Text = "کل جایگاه";

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);


        }
        else if (e.CommandName == "UserGroupAccess")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            if (Request.Cookies["EventInfoCookie"] != null)
            {
                Response.Cookies["EventInfoCookie"].Expires = DateTime.Now.AddDays(-1);
            }
            HttpCookie MyCookie = new HttpCookie("EventInfoCookie", info[4] + " - " + info[5]);
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);
            //EventId=4008&EventName=بابک جهان بخش تست&ForLessChair=False
            Response.Redirect("AssignChairToUserGroupAccess.aspx?EventAccessId=" + info[0] + "&EventId=" + info[1] + "&EventDayId=" + info[2] + "&BlockId=" + info[3] + "&ForLessChair=" + Request.QueryString["ForLessChair"].ToString() + "&EventName=" + Request.QueryString["EventName"]);

        }
        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = UserGroups.EventAccedd_DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();

                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

        }
        else if (e.CommandName == "EditRow")
        {
            //btnAdd.OnClientClick = "OpenEventAccessManage('" + "0" + "','" + Request.QueryString["EventId"]  + "','" + Request.QueryString["ForLessChair"].ToString() + "','" + Request.QueryString["EventName"].ToString()  + "')";
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "OpenEventAccessManage(1,"+Request.QueryString["EventId"].ToString()+","+ Request.QueryString["ForLessChair"].ToString()+","+ Request.QueryString["EventName"].ToString() + ");", true);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenEventAccessManage('{0}','{1}','{2}','{3}')", e.CommandArgument.ToString(), Request.QueryString["EventId"].ToString(), Request.QueryString["ForLessChair"].ToString(), Request.QueryString["EventName"].ToString()), true);

        }


    }
    }