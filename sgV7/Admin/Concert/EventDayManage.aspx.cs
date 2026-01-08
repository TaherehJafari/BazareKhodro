using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventDayManage : System.Web.UI.Page
{
    private static int pageindex = 0;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
       
            Response.Redirect("~/Admin/Login.aspx", true);
        
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
   
    protected void Page_Load(object sender, EventArgs e)
    {

        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
      

        btnAdd2.PostBackUrl = "~/Admin/Concert/EventDayAdd.aspx?EventId=" + Request.QueryString["EventId"] ;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 92))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 92);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd2.Visible = Check(3);
                    btncopy.Visible = Check(65);


                }
            }
           
            Bindgrid(true);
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
    //protected bool Check(int ButtonId)
    //{
    //    if (bool.Parse(Session["IsSysAdmin"].ToString()))
    //        return true;
    //    bool ret = false;
    //    DataTable dtpermisson = (DataTable)ViewState["Permission"];
    //    IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
    //    if (query.Any())
    //    {
    //        ret = true;
    //        DataRow Dr_Access = AccsessSellerChairType.CheckForAccess(Int32.Parse(Session["Admin"].ToString()));
    //        if (Dr_Access != null)
    //            ret = bool.Parse(Dr_Access[0].ToString());
    //    }
    //    return ret;
    //}
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEventDay.PageSize = e.CurrentPageSize;
        grdEventDay.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = EventDay.GetCount(new object[] { "EventDayName", Function.GetNullString(txtTitle.Text), "EventId", Function.GetIntegerValue(Request.QueryString["EventId"]), "SellerId", Function.GetIntegerValue(Session["Admin"].ToString()) });


        int Start = ((grdEventDay.PageIndex == 0 ? 1 : grdEventDay.PageIndex) * grdEventDay.PageSize) - grdEventDay.PageSize;
        int End =  grdEventDay.PageSize;
        int Pages = totalPages % grdEventDay.PageSize == 0 ? totalPages / grdEventDay.PageSize : totalPages / grdEventDay.PageSize + 1;
        custPager.TotalPages = Pages;
        DataSet dsInfo = EventDay.SelectAll(Start, End, new object[] { "EventDayName", Function.GetNullString(txtTitle.Text), "EventId", Function.GetIntegerValue(Request.QueryString["EventId"]), "SellerId", Function.GetIntegerValue(Session["Admin"].ToString()), "GetEventName", "1" });
        grdEventDay.DataSource = dsInfo.Tables[1];
        grdEventDay.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        Panel1.GroupingText = " مدیریت سانس های " +dsInfo.Tables[0].Rows[0][0].ToString();
        UpdatePanel.Update();
    }

    protected string GetConcertSans(string date, string time)
    {
        string context = "";
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        string t = (time.Substring(0, 2) == "00") ? "24:" + time.Substring(3, 2) : time;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            context = Function.ConvertToShamsi(DateTime.Parse(date)) + "   ساعت: " + time;
        }
        else
        {

            DateTime d1 = DateTime.Parse(date);
            int dayOfWeek, iMonth, year;
            dayOfWeek = iMonth = year = 0;
            string Month = "";
            dayOfWeek = d1.Day;
            Month = d1.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = d1.Month;
            year = d1.Year;
            context = string.Format("{0}/{1}/{2}", year, ((iMonth >= 10) ? iMonth.ToString() : "0" + iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek)) + "   ساعت: " + t; ;

        }
           // context = DateTime.Parse(date).ToShortDateString() + "   ساعت: " + t;
        return context;

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdEventDay_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "DeleteAllRow")
        {

            for (int i = 0; i < grdEventDay.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdEventDay.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    DataRow Dr_Delete = EventDay.DeleteRow(Int32.Parse(grdEventDay.DataKeys[i].Values[0].ToString()));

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
        else if (e.CommandName == "EditRow")
        {
            //int allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]) });
            //if (allow > 0)
            //{


            ViewState.Remove("EventDayBlock");
            Response.Redirect("EventDayAdd.aspx?edId=" + e.CommandArgument.ToString() + "&EventId=" + Request.QueryString["EventId"]);
            //}
            //else
            //{

            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان ویرایش برای برنامه فوق به دلیل شروع روند بلیت فروشی وجود ندارد "), true);
            //}
        }
        else if (e.CommandName == "AddChair")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            bool HallType = false;
            if (Hall.CheckForHallIsLessChair(new object[] { "EventDayId", info[0] }))//سالن بدون انتخاب صندلی
                HallType = true;
            if (HallType)
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddForAddChair('{0}','{1}','{2}','{3}','{4}')", info[0], Request.QueryString["EventId"], HallType ? "1" : "0", "BlockLessChair.aspx", info[1]), true);


        }
        else if (e.CommandName == "BlockManage")
        {

            Response.Redirect("BlockOfEventDay.aspx?Id=" + e.CommandArgument.ToString() + "&EventId=" + Request.QueryString["EventId"]);

        }

        else if (e.CommandName == "DeleteRow")
        {
            int allow = Event.CheckForDelEvent(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]), "EventDayId", Function.GetIntegerValue(e.CommandArgument) });
            if (allow > 0)
            {
                DataRow Dr_Delete = EventDay.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

                if (Dr_Delete != null)
                {
                    Message = Dr_Delete[1].ToString();
                    Bindgrid();
                }
                else
                    Message = "خطا : حذف انجام نشد";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            }
            else
            {
                Message = "امکان حذف ،برنامه فوق به دلیل فروش بلیت از آن وجود ندارد";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

            }

        }
        else if (e.CommandName == "ShowInList")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int edId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            EventDay.updateStatusBlock(edId, showInList);
            Bindgrid();
        }
        else if (e.CommandName == "ShowDisplay")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int edId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            EventDay.updateDiplayStatus(edId, showInList);
            Bindgrid();
        }


        else if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            EventDay.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }
        else if (e.CommandName == "alarm")
        {
            hfedId.Value = e.CommandArgument.ToString();
            DataTable dt = EventDay.SelectRow(Convert.ToInt32(hfedId.Value));
            txtAlarm.Text = dt.Rows[0]["AlarmMessage"].ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "openModal();", true);

        }
        else if (e.CommandName == "CancelRow")
        {
            hfedId.Value = e.CommandArgument.ToString();
            DataRow Dr_Cancel = EventDay.CancelTicketNotEnter(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Cancel != null)
            {
                Message = Dr_Cancel[1].ToString();
                Bindgrid();
            }
            else
                Message = "خطا : عملیات کنسل کردن انجام نشد";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }
        else if (e.CommandName == "ShowFreeChair")
        {

            Response.Redirect("EventReportFreeChair.aspx?edId=" + e.CommandArgument.ToString()+ "&EventId=" + Request.QueryString["EventId"]);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        EventDay.GetAlarmMessage(new object[] { "Id", Function.GetIntegerValue(hfedId.Value), "AlarmMessage", txtAlarm.Text});
        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "closeModal();", true);
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "#myModal", "$('body').removeClass('modal-open');$('.modal-backdrop').remove();$('#myModal').hide();", true);
    }
    protected void grdEventDay_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEventDay.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }
    protected string FindShowButtonText(object ShowInList)
    {
        string txt = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            txt = "فعال";
        }
        else
        {
            txt = "غیر فعال";
        }
        return txt;
    }
    protected void btncopy_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("CopySans.aspx?EventId=" + Request.QueryString["EventId"] );
    }
    protected void grdEventDay_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView rowView = (DataRowView)e.Row.DataItem;
            if (Hall.CheckForHallIsLessChair(new object[] { "EventDayId", rowView["EventDayId"] }))//سالن بدون انتخاب صندلی
            {
                //e.Row.Cells[9].Visible = false;
                ImageButton imgbtnBlock = (ImageButton)e.Row.FindControl("imgbtnBlock");
                imgbtnBlock.Visible = false;
            }
        }


    }

    protected void BtnAddParent_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("EventDayParent.aspx?EventId=" + Request.QueryString["EventId"]);

    }
}