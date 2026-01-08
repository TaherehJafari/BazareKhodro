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

public partial class Admin_Concert_AddUserGroupAccess : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dtUsergroupInfo = null;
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
        if ((Request.QueryString["HallAccessId"] == null) && (Request.QueryString["Type"] == "1"))
            Response.Redirect("UserGroupAcessManage.aspx");
        else if ((Request.QueryString["EventAccessId"] == null) && (Request.QueryString["Type"] == "0"))
            Response.Redirect("EventAccessManage.aspx");

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 154))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 154);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }

            Panel1.GroupingText = "مدیریت دسترسی کد های ملی برای  " + (Request.QueryString["Name"] != null ? Request.QueryString["Name"].ToString() : Request.QueryString["EventName"].ToString());
            /////////////////////////////////////
            if (Request.QueryString["HallAccessId"] != null)
            {
                btnAdd.OnClientClick = "OpenAddNationAccess('AddNationAccess.aspx', '" + Request.QueryString["HallAccessId"] + "','1'" + ")"; //1 for hall
                btnBack.PostBackUrl = "UserGroupAcessManage.aspx?HallId=" + Request.QueryString["HallId"] + "&Name=" + Request.QueryString["Name"];
            }
            else
            {
                btnAdd.OnClientClick = "OpenAddNationAccess('AddNationAccess.aspx', '" + Request.QueryString["EventAccessId"] + "','0'" + ")"; //0 for event
                btnBack.PostBackUrl = "EventAccessManage.aspx?EventId=" + Request.QueryString["EventId"] + "&ForLessChair=" + Request.QueryString["ForLessChair"] + "&EventName=" + Request.QueryString["EventName"];
            }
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
        if (Request.QueryString["HallAccessId"] != null)
            totalPages = UserGroups.UserGroupAccessLevelGetCount(Int32.Parse(Request.QueryString["HallAccessId"]));
        else
            totalPages = UserGroups.EventAccessUserGroupGetCount(Int32.Parse(Request.QueryString["EventAccessId"]));

        int Start = ((gvUserGroup.PageIndex == 0 ? 1 : gvUserGroup.PageIndex) * gvUserGroup.PageSize) - gvUserGroup.PageSize;
        int End = gvUserGroup.PageSize;
        int Pages = totalPages % gvUserGroup.PageSize == 0 ? totalPages / gvUserGroup.PageSize : totalPages / gvUserGroup.PageSize + 1;
        custPager.TotalPages = Pages;
        if (Request.QueryString["HallAccessId"] != null)
            dtUsergroupInfo = UserGroups.UserGroupAccessLevel_SelectAll(Start, End, Int32.Parse(Request.QueryString["HallAccessId"]), null);
        else
            dtUsergroupInfo = UserGroups.EventAccessUserGroup_SelectAll(Start, End, Int32.Parse(Request.QueryString["EventAccessId"]), null);

        if (dtUsergroupInfo != null)
        {
            DataView view = new DataView(dtUsergroupInfo);
            DataTable distinctValues = view.ToTable(true, "Title", "UserGroupId");
            gvUserGroup.DataSource = distinctValues;
        }
        else
            gvUserGroup.DataSource = null;
        gvUserGroup.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

       UpdatePanel.Update();///////////////////////////////////////////////////

    }
    private void BindNationCode(string UserGroupId, GridView gvNationCode)
    {
        gvNationCode.ToolTip = UserGroupId;

        var NationCodeList = from customer in dtUsergroupInfo.AsEnumerable()
                             where customer.Field<int>("UserGroupId") == Int32.Parse(UserGroupId)
                             select new
                             {
                                 NationCode = customer.Field<string>("NationCode"),
                                 Id = customer.Field<int>("Id"),
                                 UserGroupId = customer.Field<int>("UserGroupId"),
                                 ReserveCount = customer.Field<int>("ReserveCount"),
                                 MaxReserveCount = customer.Field<int>("MaxReserveCount"),
                             };




        gvNationCode.ToolTip = UserGroupId;
        gvNationCode.DataSource = NationCodeList.ToList();
        gvNationCode.DataBind();

    }

    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string UserGroupId = gvUserGroup.DataKeys[e.Row.RowIndex].Value.ToString();
            GridView gvNationCode = e.Row.FindControl("gvNationCode") as GridView;
            BindNationCode(UserGroupId, gvNationCode);
        }
    }

    
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        gvUserGroup.PageSize = e.CurrentPageSize;
        gvUserGroup.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }


    protected void gvUserGroup_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvUserGroup.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void gvNationCode_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {


        GridView gvNationCode = (GridView)sender;
        gvNationCode.PageIndex = e.NewPageIndex;
        BindNationCode(gvNationCode.ToolTip, gvNationCode);
       UpdatePanel.Update();/////////////////////////////////////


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



    protected void gvUserGroup_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";

        if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = null;
            if (Request.QueryString["HallAccessId"] != null)
                Dr_Delete = UserGroups.UserGroupAcceddLevel_DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()), new object[] { "UserGroupId", Request.QueryString["HallAccessId"].ToString() });
            else
                Dr_Delete = UserGroups.EventAcceddUserGroup_DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();

                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }
        else if (e.CommandName == "SetReserveCount")
        {
            int maxCount = Int32.Parse(dtUsergroupInfo.Rows[0]["MaxReserveCount"].ToString());
            bool error = false;
            bool IsUnlimited = true;
            StringBuilder Xml = new StringBuilder("<root>");
            for (int i = 0; i <= gvUserGroup.Rows.Count - 1; i++)
            {
                GridViewRow row = gvUserGroup.Rows[i];
                GridView grdNationCode = (GridView)row.FindControl("gvNationCode");
                for (int j = 0; j <= grdNationCode.Rows.Count - 1; j++)
                {
                    GridViewRow rowinner = grdNationCode.Rows[j];
                    TextBox txtReserveCount = (TextBox)rowinner.FindControl("txtReserveCount");
                    string CountItem = txtReserveCount.Text.Substring(txtReserveCount.Text.LastIndexOf(",") + 1);
                    if (Int32.Parse(CountItem) > 0)
                        IsUnlimited = false;
                    if (Int32.Parse(CountItem) > maxCount && maxCount!=0)
                    {
                        error = true;
                        
                    }
                    Xml.Append("<item><Id>" + grdNationCode.DataKeys[j].Values[0] + "</Id><ReserveCount>" + CountItem + "</ReserveCount><IsUnLimited>"+IsUnlimited+"</IsUnLimited></item>");
                }

            }
            Xml.Append("</root>");
            if (!error)
            {
                DataRow Dr_Save = UserGroups.UpdateReserveCount(new object[] { "XmlInfo", Xml.ToString(), "HallId",Int32.Parse(Request.QueryString["HallId"]) });
                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات  با موفقیت انجام شد."), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  دوباره تلاش کنید"), true);
            }
            else
            {
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  حداکثر تعداد مجاز " + maxCount.ToString() + "می باشد ."), true);
            }

        }
    }
    protected void gvNationCode_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";

        if (e.CommandName == "DeleteAllRow")
        {
            int allow = 1;
            DataRow Dr_Delete = null;
            GridView grdNationCode = (GridView)sender;
            for (int i = 0; i < grdNationCode.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdNationCode.Rows[i].FindControl("chbDelete");
                Label lblId = (Label)grdNationCode.Rows[i].FindControl("lblId");

                if (ch.Checked)
                {
                    string ddd = grdNationCode.DataKeys[i].Values[0].ToString();
                    Dr_Delete = UserGroups.UserGroupAcceddLevel_DeleteRow(Convert.ToInt32(lblId.Text), new object[] { "UserGroupId", Request.QueryString["HallAccessId"].ToString() });

                    if (Dr_Delete != null)
                    {
                        Message = Dr_Delete[1].ToString();


                    }
                    else
                        Message = "خطا : حذف انجام نشد";

                }



            }
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

        }
      

    }
}