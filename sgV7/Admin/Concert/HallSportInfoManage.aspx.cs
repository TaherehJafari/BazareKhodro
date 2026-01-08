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

public partial class Admin_Concert_HallSportInfoManage : System.Web.UI.Page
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
        if (Request.QueryString["HallId"] == null)
            Response.Redirect("HallManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 135))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 135);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["HallId"] == null)
                btnBack.Visible = false;
            Panel1.GroupingText = "مدیریت اطلاعات " + Request.QueryString["Name"];
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenAddHallSportInfo('AddInfoForHallSport.aspx', '" + Request.QueryString["HallId"] + "','" + Request.QueryString["Id"] + "','" + Request.QueryString["HallType"] + "','" + Request.QueryString["Name"] + "')";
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
        totalPages = Hall.HallSportInfoGetCount(Int32.Parse(Request.QueryString["HallId"]));
        

        int Start = ((grdHallSport.PageIndex == 0 ? 1 : grdHallSport.PageIndex) * grdHallSport.PageSize) - grdHallSport.PageSize;
        int End = grdHallSport.PageSize;
        int Pages = totalPages % grdHallSport.PageSize == 0 ? totalPages / grdHallSport.PageSize : totalPages / grdHallSport.PageSize + 1;
        custPager.TotalPages = Pages;
        grdHallSport.DataSource = Hall.HallSport_SelectAll(Start, End, Int32.Parse(Request.QueryString["HallId"]));
        grdHallSport.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
        
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallSport.PageSize = e.CurrentPageSize;
        grdHallSport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    #region Opretion


    protected void grdHallSport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "EditRow")
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddHallSportInfo('{0}','{1}','{2}','{3}','{4}' )", "AddInfoForHallSport.aspx", Request.QueryString["HallId"].ToString(), e.CommandArgument.ToString(), Request.QueryString["HallType"].ToString(), Request.QueryString["Name"].ToString()), true);


        }
        else if (e.CommandName == "ReserveMethod")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            string CountRecord = info[1];
            string[] date = info[2].Split('-');
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddSansReserveMethod('{0}','{1}','{2}','{3}','{4}','{5}','{6}' )", "AddHallSansReserveMethod.aspx", Request.QueryString["HallId"].ToString(), info[0],info[1], Request.QueryString["Name"].ToString(),date[0],date[1]), true);

        }


        else if (e.CommandName == "DeleteRow")
        {
           
                DataRow Dr_Delete = Hall.HallSportDeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();

                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";



               ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            //}
            //else
            //{
            //    Message = "امکان حذف ،برنامه فوق به دلیل فروش بلیت از آن وجود ندارد";
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

            //}


        }

    }
    #endregion

    protected void grdHallSport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallSport.PageIndex = e.NewPageIndex;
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
    









}