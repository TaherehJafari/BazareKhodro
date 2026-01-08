using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_CopySans : System.Web.UI.Page
{
    public static DataTable dtInfoEventDay = null;
    public static DataTable DateFormat = null;
    public static DataRow[] dtDateFormat = null;
    private static int pageindex = 0;
    private static int pageindex1 = 0;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile ="../"+ Session["Theme"].ToString();
    }
    public void  ChecKUser()
    {
        if (Session["Admin"] == null)
         Response.Redirect("~/Admin/Login.aspx");
          
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
       
        if (!IsPostBack)
        {
            if (Request.QueryString["EventId"] == null)
                Response.Redirect("EventManage.aspx");
            DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
            dtDateFormat = DateFormat.Select("Value1=True");
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
                EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
            }

            else
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
                EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
            }

            BindDrop();
            Bindgrid(true);
           

        }
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Event.GetCount(new object[] { "EventName", Function.GetNullString(txtTitle.Text), "Id", Request.QueryString["EventId"] });

        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize);
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Event.SelectAll(Start, End, new object[] { "EventName", Function.GetNullString(txtTitle.Text), "Id", Request.QueryString["EventId"] });
        grdEvent.DataSource = dt;
        grdEvent.DataBind();
        if(dt.Rows.Count>0)
        Panel1.GroupingText = "کپی اطلاعات سانس های " + dt.Rows[0]["EventName"].ToString();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

       // UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected string GetConcertTime(string date, string time)
    {
        string context = "";
        string sDate = "";
        string t = (time.Substring(0, 2) == "00") ? "24:" + time.Substring(3, 2) : time;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            context = Function.ConvertToShamsi(DateTime.Parse(date)) + "   ساعت: " + t;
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
            context = string.Format("{0}/{1}/{2}", year, iMonth, dayOfWeek) + "   ساعت: " + t; ;
        }
            //context = DateTime.Parse(date).ToShortDateString() + "   ساعت: " + t;
        return context;




    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void custPager2_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEventDay.PageSize = e.CurrentPageSize;
        grdEventDay.PageIndex = e.CurrentPageNumber;
        pageindex1 = e.CurrentPageNumber;
        BindgridEventDay(Int32.Parse(hfEventId.Value));
       
       
    }
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
     
        if (e.CommandName == "Copy")
        {
            string[] info=e.CommandArgument.ToString().Split('~');
            hfEventId.Value = info[0];
            BindgridEventDay(Int32.Parse(hfEventId.Value));
            pnlShowEventDay.Visible = true;
            pnlStep1.Visible = false;
            btnEventList.Visible = true;
            pnlShowEventDay.GroupingText = "لیست  سانس های "+info[1];
        
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdEventDay_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "CopyPress")
        {
            
            pnlShowCopy.Visible = true;
           // pnlShowCopy.Style.Add("display", "block");
            string expression = "EventDayId = "+e.CommandArgument.ToString();
              string sortOrder = "EventDayId ASC";
            DataRow[] foundRows;
            foundRows = dtInfoEventDay.Select(expression,sortOrder);
            tbEventDayName.Text = foundRows[0]["EventDayName"].ToString();
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                StartDate.Text = Function.ConvertToShamsi(DateTime.Parse(foundRows[0]["EventDayDate"].ToString()));
                EndDate.Text = Function.ConvertToShamsi(DateTime.Parse(foundRows[0]["EndEventDayDate"].ToString()));
            }
            else
            {
                StartDate.Text = foundRows[0]["EventDayDate"].ToString();
                EndDate.Text = foundRows[0]["EndEventDayDate"].ToString();

            }
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-Us");
            DateTime dtime = DateTime.Parse(foundRows[0]["EventDayStartTime"].ToString());
            MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
            if (dtime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            TimeSelectorStart.SetTime(dtime.Hour, dtime.Minute, am_pm);
            DateTime detime = DateTime.Parse(foundRows[0]["EventDayEndTime"].ToString());
            if (detime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            TimeSelectorEnd.SetTime(detime.Hour, detime.Minute, am_pm);
            chIsEnable.Checked =bool.Parse(foundRows[0]["ActiveStatus"].ToString())? true : false;
            chIsActiveForAdmin.Checked = foundRows[0]["IsManagmentActive"].ToString() == "فعال" ? true : false;
            chShowDiscount.Checked = bool.Parse(foundRows[0]["ShowDiscount"].ToString());
            chDisplay.Checked= bool.Parse(foundRows[0]["Display"].ToString());
            chReducedAmountWithDiscount.Checked = bool.Parse(foundRows[0]["ReducedAmountWithDiscount"].ToString());
            tbDescription.Text = foundRows[0]["EventDayDes"].ToString();
            hfedId.Value = e.CommandArgument.ToString();
            drpCategory.SelectedValue= foundRows[0]["EventDayParentId"].ToString();
            //UpdatePanel.Update();
            Thread.CurrentThread.CurrentCulture = new CultureInfo("fa-IR");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("fa-IR");
        }
    }
    protected void grdEventDay_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEventDay.PageIndex = e.NewPageIndex;
        BindgridEventDay(Int32.Parse(hfEventId.Value));
    }
    public void BindgridEventDay(int eId,bool Paging = true)
    {
        int totalPages = EventDay.GetCountForCopySans(new object[] { "EventDayName", Function.GetNullString(txtTitle.Text), "EventId",eId });

        int Start = ((grdEventDay.PageIndex == 0 ? 1 : grdEventDay.PageIndex) * grdEventDay.PageSize) - grdEventDay.PageSize;
        int End = ((grdEventDay.PageIndex == 0 ? 1 : grdEventDay.PageIndex) * grdEventDay.PageSize);
        int Pages = totalPages % grdEventDay.PageSize == 0 ? totalPages / grdEventDay.PageSize : totalPages / grdEventDay.PageSize + 1;
        custPager2.TotalPages = Pages;
        DataSet dsinfo = EventDay.SelectAllForCopySans(Start, End, new object[] { "EventDayName", Function.GetNullString(txtTitle.Text), "EventId", eId,  });
        System.Data.DataView view = new System.Data.DataView(dsinfo.Tables[0]);
        System.Data.DataTable selected = view.ToTable(true, "EventDayId", "EventDayName", "EventDayDate", "EventDayStartTime", "EndEventDayDate", "EventDayEndTime", "HallName");
        dtInfoEventDay = dsinfo.Tables[0];
        grdEventDay.DataSource = selected;
        grdEventDay.DataBind();
        if (Paging)
        {
            
            Pager p = (Pager)Pg.FindControl("custPager2"); p.BindPaging2(Pages, pageindex1);
        }
       //UpdatePanel.Update();


    }
    protected void btnInsert_Click(object sender, EventArgs e)
    {
        string EnterTime = "", EndTimestr = "";

        if (DateTime.Compare((DateTime)Function.ConvertToMiladi(StartDate.Text), (DateTime)Function.ConvertToMiladi(EndDate.Text)) > 0)
        {
            MessageBox.Message = "تاریخ وارد شده برای شروع و پایان سانس قابل قبول نمی باشد.  ";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;


        }
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            int dtCmpr = Convert.ToInt32(DateTime.Compare(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())), Convert.ToDateTime(Function.ConvertToMiladi(EndDate.Text.ToString()))));

            if (dtCmpr == 0)
            {
                string aa = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString()))).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string[] EnterTimeArr = starttime.ToString().Split(':');

                string[] EndTime = endtime.ToString().Split(':');



                if (((Int32.Parse(EnterTimeArr[0]) < Int32.Parse(CurrentTimeArr[0])) && (DateTime.Now == Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())))) || ((Int32.Parse(EnterTimeArr[0]) == Int32.Parse(CurrentTimeArr[0])) && (Int32.Parse(EnterTimeArr[1]) < Int32.Parse(CurrentTimeArr[1])) && (DateTime.Now == Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())))))
                {
                    MessageBox.Message = "زمان وارد شده برای اجرای سانس فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                if ((Int32.Parse(EnterTimeArr[0]) > Int32.Parse(EndTime[0])) && (DateTime.Compare(DateTime.Parse(StartDate.Text), DateTime.Parse(EndDate.Text)) == 0))
                {
                    MessageBox.Message = "بازه زمانی تعریف شده برای سانس فوق صحیح نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }
            else if (dtCmpr == -1)//تاریخ شروع  و پایان یکی نیست
            {
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string aa = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString()))).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }


                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                EnterTime = starttime.ToString();
                string[] EnterTimeArr = EnterTime.Split(':');
                EndTimestr = endtime.ToString();
                string[] EndTime = EndTimestr.Split(':');
                if (Int32.Parse(CurrentTimeArr[0]) >= Int32.Parse(EnterTimeArr[0]))
                {
                    MessageBox.Message = "زمان تعریف شده برای شروع سانس قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }
        }
        else
        {
            int dtCmpr = Convert.ToInt32(DateTime.Compare(Convert.ToDateTime(StartDate.Text.ToString()), Convert.ToDateTime(EndDate.Text.ToString())));

            if (dtCmpr == 0)
            {
                string aa = Convert.ToDateTime(DateTime.Now.Date).Subtract(Convert.ToDateTime(StartDate.Text.ToString())).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string[] EnterTimeArr = starttime.ToString().Split(':');

                string[] EndTime = endtime.ToString().Split(':');



                if (((Int32.Parse(EnterTimeArr[0]) < Int32.Parse(CurrentTimeArr[0])) && (DateTime.Now.Date == Convert.ToDateTime(StartDate.Text.ToString()))) || ((Int32.Parse(EnterTimeArr[0]) == Int32.Parse(CurrentTimeArr[0])) && (Int32.Parse(EnterTimeArr[1]) < Int32.Parse(CurrentTimeArr[1])) && (DateTime.Now.Date == Convert.ToDateTime(StartDate.Text.ToString()))))
                {
                    MessageBox.Message = "زمان وارد شده برای اجرای سانس فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                if ((Int32.Parse(EnterTimeArr[0]) > Int32.Parse(EndTime[0])) && (DateTime.Compare(DateTime.Parse(StartDate.Text), DateTime.Parse(EndDate.Text)) == 0))
                {
                    MessageBox.Message = "بازه زمانی تعریف شده برای سانس فوق صحیح نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }
            else if (dtCmpr == -1)//تاریخ شروع  و پایان یکی نیست
            {
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string aa = Convert.ToDateTime(DateTime.Now.Date).Subtract(Convert.ToDateTime(StartDate.Text.ToString())).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }


                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                EnterTime = starttime.ToString();
                string[] EnterTimeArr = EnterTime.Split(':');
                EndTimestr = endtime.ToString();
                string[] EndTime = EndTimestr.Split(':');
                if (Int32.Parse(CurrentTimeArr[0]) >= Int32.Parse(EnterTimeArr[0]))
                {
                    MessageBox.Message = "زمان تعریف شده برای شروع سانس قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }



        }
       
               

        string timestart = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timestart24 = DateTime.Parse(timestart);
        timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);

        string timeEnd = TimeSelectorEnd.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timeEnd24 = DateTime.Parse(timeEnd);
        timeEnd = timeEnd24.ToString("HH:mm", CultureInfo.CurrentCulture);

        DataTable Dt_EventInfo = EventDay.SelectRow(Convert.ToInt32(hfedId.Value));
        int hallId = Int32.Parse(Function.GetIntegerValue(Dt_EventInfo.Rows[0]["HallId"]).ToString());
      

        string ExprireTime = null;


        if (CheckboxExpire.Checked)
        {
            ExprireTime = TimeSelectorExpire.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime ExprireTime24 = DateTime.Parse(ExprireTime);
            ExprireTime = ExprireTime24.ToString("HH:mm", CultureInfo.CurrentCulture);
        }
        DataRow Dr_Save = null;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
             Dr_Save = EventDay.CopySansSave(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, (DateTime)Function.ConvertToMiladi(StartDate.Text), (DateTime)Function.ConvertToMiladi(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked,chShowDiscount.Checked,chReducedAmountWithDiscount.Checked, Int32.Parse(hfedId.Value),chDisplay.Checked, ExprireTime, Function.GetIntegerValue(drpCategory.SelectedValue));
        else
            Dr_Save = EventDay.CopySansSave(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, Convert.ToDateTime(StartDate.Text), Convert.ToDateTime(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked, chShowDiscount.Checked, chReducedAmountWithDiscount.Checked, Int32.Parse(hfedId.Value), chDisplay.Checked, ExprireTime, Function.GetIntegerValue(drpCategory.SelectedValue));

        if (Dr_Save != null)
        {
           pnlShowCopy.Visible = false;
           // pnlShowCopy.Style.Add("display", "none");
            MessageBox.Message = "عملیات کپی اطلاعات سانس با موفقیت انجام شد";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
            MessageBox.Visible = true;

        }
        else
        {
            pnlShowCopy.Visible = true;
            //pnlShowCopy.Style.Add("display", "inline");

            MessageBox.Message = "خطا در عملیات کپی سانس";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
        
        }
        
    }
    protected void btnEventList_Click(object sender, EventArgs e)
    {
        pnlShowEventDay.Visible = false;
        pnlStep1.Visible = true;
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("EventDayManage.aspx?EventId=" + Request.QueryString["EventId"]);
       
    }

    public void BindDrop()

    {

        DataTable dt = Portal.EventDayParent.SelectAll((int?)null, (int?)null, new object[] { "EventId", Request.QueryString["EventId"] });
        if (dt.Rows.Count > 0)
        {
            drpCategory.DataSource = dt;
            drpCategory.DataValueField = "Id";
            drpCategory.DataTextField = "Title";
            drpCategory.DataBind();
           
        }
        drpCategory.Items.Insert(0, new ListItem("انتخاب کنید", ""));

    }
    protected void chCheckboxExpire_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckboxExpire.Checked)
            tblExpire.Visible = true;
        else
            tblExpire.Visible = false;

    }
}