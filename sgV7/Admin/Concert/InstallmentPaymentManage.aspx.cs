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

public partial class Admin_Concert_InstallmentPaymentManage : System.Web.UI.Page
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
        if (Request.QueryString["HallAccessId"] == null)
            Response.Redirect("UserGroupAcessManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 155))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 155);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            btnBack.PostBackUrl = "UserGroupAcessManage.aspx?HallId=" + Request.QueryString["HallId"] + "&Name=" + Request.QueryString["Name"];
            Panel1.GroupingText = " مدیریت پرداخت به صورت اقساطی  برای " + Request.QueryString["Name"];
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenHallPayment(" + Request.QueryString["HallAccessId"]+",0"  + ",'" + Request.QueryString["Name"].ToString() + "')";
           
           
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
        totalPages = InstallmentPayment.InstallmentPaymentGetCount(Int32.Parse(Request.QueryString["HallAccessId"]));


        int Start = ((grdInstallmentPayment.PageIndex == 0 ? 1 : grdInstallmentPayment.PageIndex) * grdInstallmentPayment.PageSize) - grdInstallmentPayment.PageSize;
        int End = grdInstallmentPayment.PageSize;
        int Pages = totalPages % grdInstallmentPayment.PageSize == 0 ? totalPages / grdInstallmentPayment.PageSize : totalPages / grdInstallmentPayment.PageSize + 1;
        custPager.TotalPages = Pages;
        grdInstallmentPayment.DataSource = InstallmentPayment.InstallmentPayment_SelectAll(Start, End, Int32.Parse(Request.QueryString["HallAccessId"]),null);
        grdInstallmentPayment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdInstallmentPayment.PageSize = e.CurrentPageSize;
        grdInstallmentPayment.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    

    protected void grdInstallmentPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInstallmentPayment.PageIndex = e.NewPageIndex;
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
    
   

    protected void grdInstallmentPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "UserGroupAccess")
        {
            Response.Redirect("AddUserGroupAccess.aspx?HallAccessId=" + e.CommandArgument.ToString()+ "&HallId="+Request.QueryString["HallId"] +"&Name="+Request.QueryString["Name"]);
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddNationAccess('{0}','{1}')", "AddUserGroupAccess.aspx", e.CommandArgument.ToString()), true);


        }
      
       
        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = InstallmentPayment.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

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