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

public partial class Admin_Concert_UserGroupAcessManage : System.Web.UI.Page
{
    private static int pageindex = 0;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 152))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 152);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["HallId"] == null)
                btnBack.Visible = false;
            Panel1.GroupingText = "مدیریت دسترسی برای " + Request.QueryString["Name"];
            /////////////////////////////////////
            btnAdd.OnClientClick = "OpenAddUserAccess('AddHallSportAccess.aspx', '" + Request.QueryString["HallId"] + "',0,'" + Request.QueryString["Name"].ToString() + "')";
            Bindgrid();
            BindDrpHallSportInfo();
           
        }



    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
       
        Bindgrid();
    }
    //protected void imgbtnReservecount_Click(object sender, ImageClickEventArgs e)
    //{
       
    //  txtReserveCount.Text = "333";
    //    //UpdatePanel.Update();
    //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);
    //}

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
        totalPages = UserGroups.UserGroupAccessGetCount(new object[] { "HallId", Int32.Parse(Request.QueryString["HallId"]) });


        int Start = ((grdUserAccess.PageIndex == 0 ? 1 : grdUserAccess.PageIndex) * grdUserAccess.PageSize) - grdUserAccess.PageSize;
        int End = grdUserAccess.PageSize;
        int Pages = totalPages % grdUserAccess.PageSize == 0 ? totalPages / grdUserAccess.PageSize : totalPages / grdUserAccess.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = UserGroups.UserGroupAccess_SelectAll(Start, End, Int32.Parse(Request.QueryString["HallId"]), null);
        grdUserAccess.DataSource = dt;
        grdUserAccess.DataBind();
        //txtReserveCount.Text =dt.Rows[0];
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
        string Message = "حذف با موفقیت انجام شد";
        if (e.CommandName == "UserGroupAccess")
        {
            //Type 1 for hall and type 0 for event
            Response.Redirect("AddUserGroupAccess.aspx?HallAccessId=" + e.CommandArgument.ToString() + "&HallId=" + Request.QueryString["HallId"] + "&Type=1" + "&Name=" + Request.QueryString["Name"]);
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddNationAccess('{0}','{1}')", "AddUserGroupAccess.aspx", e.CommandArgument.ToString()), true);


        }
        else if (e.CommandName == "InstallmentPayment")
        {
            Response.Redirect("InstallmentPaymentManage.aspx?HallAccessId=" + e.CommandArgument.ToString() + "&HallId=" + Request.QueryString["HallId"] + "&Name=" + Request.QueryString["Name"]);



        }
        else if (e.CommandName == "EditRow")
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddUserAccess('{0}','{1}','{2}','{3}' )", "AddHallSportAccess.aspx", Request.QueryString["HallId"].ToString(), e.CommandArgument.ToString(), Request.QueryString["Name"].ToString()), true);


        }

        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = UserGroups.UserGroupAccedd_DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();

                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }
        else if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdUserAccess.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdUserAccess.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    DataRow Dr_Delete = UserGroups.UserGroupAccedd_DeleteRow(Convert.ToInt32(grdUserAccess.DataKeys[i].Values[0]));

                    if (Dr_Delete != null)
                    {
                        Message = Dr_Delete[1].ToString();

                    }
                    else
                        Message = "خطا : حذف انجام نشد";
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", Message), true);
            Bindgrid();
        }
        else if (e.CommandName == "ReserveCount")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            hfGroupAccessId.Value = info[0];
            txtReserveCount.Text = info[1];
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);

        }
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        DataRow dtresult = UserGroups.UpdateReserveCountById(new object[] { "Id", Request.QueryString["HallId"].ToString(), "HallSportId",drpHallSportInfo.Value, "ReserveCount", txtReserveCount.Text });
        Bindgrid();
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("ShowMessage('{0}')", " عملیات با موفقیت انجام شد"), true);
        
    }
    private void BindDrpHallSportInfo()
    {
        if (Request.QueryString["HallId"] != null) ///////////////////////////////////////////////////////
        {
            DataTable dt = Hall.GetHallSportsInfoForHall(Int32.Parse(Request.QueryString["HallId"]));
            drpHallSportInfo.TextField = "DateRange";
            drpHallSportInfo.ValueField = "HallSportId";
            drpHallSportInfo.DataSource = dt;
            drpHallSportInfo.DataBind();
            drpHallSportInfo.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
            drpHallSportInfo.Items[0].Selected = true;


        }

    }
}