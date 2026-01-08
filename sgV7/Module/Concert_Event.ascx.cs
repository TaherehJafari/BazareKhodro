using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text.RegularExpressions;
using System.Data;
using System.Globalization;
using System.Web.UI.HtmlControls;

public partial class Module_Concert_Event : System.Web.UI.UserControl
{
    private int ItemIndexDiv = 0;
    DataTable dtCommingSoonSetting = null;
    DataTable DateFormat = null;
    DataRow[] dtDateFormat = null;
    //لیست کلیه برنامه ها بدون سانس ولی با لیست تاریخ های اجرا
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((CategoryName != null) && (CategoryName.Length > 0))
            ListTitle.Text = Resources.Resource.List+" " + CategoryName.ToString();
        else
        {
            if ((ShowCategoryName == null) || (bool)(ShowCategoryName))
                ListTitle.Text = Resources.Resource.EventList;
            else
                ListTitle.Text = "";
        }

        //ListTitle.Text = CategoryName;



        //System.Globalization.CultureInfo ci;

        //ci = new System.Globalization.CultureInfo("en-US");



        //System.Threading.Thread.CurrentThread.CurrentCulture = ci;
        //System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
        //ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        //ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        //ci.DateTimeFormat.DateSeparator = "/";

        DataTable dt = null;
        int? AdminId = null;
        if (Session["Admin"] != null)
            AdminId = Function.GetIntegerValue(Session["Admin"].ToString());

        dtCommingSoonSetting = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "CommingSoonSetting" });
        dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start ,false, true, null, CategoryId, null, BoxId,((ShowCity!=null)?ShowCity:false), false, EventName, HallId, SpeceficDate, (SubCityId != null) ? SubCityId : null);
        //  if (dt != null && dt.Rows.Count > 0)
        //{
        DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        dtDateFormat = DateFormat.Select("Value1=True");
        RpEvents.DataSource = dt;
        RpEvents.DataBind();
     
        //}

        //System.Globalization.CultureInfo fa;

        //fa = new System.Globalization.CultureInfo("fa-IR");



        //System.Threading.Thread.CurrentThread.CurrentCulture = fa;
        //System.Threading.Thread.CurrentThread.CurrentUICulture = fa;
        //ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        //ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        //ci.DateTimeFormat.DateSeparator = "/";

    }
    //protected string GetEventDayTime2(string date)

    //{
    //    string result = "";
    //    if (!string.IsNullOrEmpty(date) && date.Length > 0)
    //    {

    //        string[] aa = date.Split(',');
    //        DateTime[] EventdayDate = aa.Select(x => DateTime.Parse(x.ToString())).ToArray();
    //        DateTime min = EventdayDate.Min();
    //        DateTime Max = EventdayDate.Max();
    //        if (min == Max)
    //            result = Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.ToString("MMM");
    //        else
    //            result = " از " + Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.ToString("MMM") + " تا " + Convert.ToInt16(Max.ToString("dd")).ToString() + " " + Max.ToString("MMM");

    //    }
    //    return result;
    //}


    protected string GetEventDayTime2(string date)

    {
        string result = "";
        if (!string.IsNullOrEmpty(date.Trim()) && date.Length > 0)
        {

            string[] aa = date.Trim().Split(',');
           
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {

                PersianDateTime[] EventdayDate = aa.Select(x => PersianDateTime.Parse(x.ToString())).ToArray();

                PersianDateTime min = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] < min)
                        min = EventdayDate[i];

                PersianDateTime Max = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] > Max)
                        Max = EventdayDate[i];



                if (min == Max)

                    result = Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.MonthName;
                else
                    result = Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.MonthName + " تا " + Convert.ToInt16(Max.ToString("dd")).ToString() + " " + Max.MonthName;
            }
            else
            {
                DateTime[] EventdayDate = aa.Select(x => (DateTime)Function.ConvertToMiladi(x.ToString())).ToArray();

                DateTime min = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] < min)
                        min = EventdayDate[i];

                DateTime Max = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] > Max)
                        Max = EventdayDate[i];



                if (min == Max)

                    result = min.ToString("dd", CultureInfo.InvariantCulture) + " " + min.ToString("MMM", CultureInfo.InvariantCulture);
                else
                    result = min.ToString("dd", CultureInfo.InvariantCulture) + " " + min.ToString("MMM", CultureInfo.InvariantCulture) + " "+Resources.Resource.To +" " + Max.ToString("dd", CultureInfo.InvariantCulture) + " " + Max.ToString("MMM", CultureInfo.InvariantCulture);




            }
        }
        return result;
    }



    protected string GetEventDayTimeold(string date)
    {

        if (!string.IsNullOrEmpty(date))
        {
            string result = "";
            string[] EventdayDate = date.Split(',');

            List<string> month = new List<string>();
            List<string> day = new List<string>();
            int c = 0;
            for (int i = 0; i < EventdayDate.Length; i++)
            {
                if (i == 0)
                {

                    month.Add(Helper.GetFarsiDate(EventdayDate[i], false, false, true, false));

                    day.Add(Helper.GetFarsiDate(EventdayDate[i], false, false, false, true));
                    c = i;
                    continue;
                }
                else
                {

                    if (Helper.GetFarsiDate(EventdayDate[i], false, false, true, false) != month[c] || IsSumeryDate == true)
                    {

                        month.Add(Helper.GetFarsiDate(EventdayDate[i], false, false, true, false));
                        c = c + 1;
                        day.Add(Helper.GetFarsiDate(EventdayDate[i], false, false, false, true));
                    }
                    else
                    {
                        day[c] = (day[c] + "، " + Helper.GetFarsiDate(EventdayDate[i], false, false, false, true));

                    }

                }

            }
            string dates = "";
            if (IsSumeryDate == true)
            {


                string Sm = month[0];
                string EM = month[month.Count() - 1];

                string Max = "";
                string Min = "";


                day = day.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();//حذف رشته های خالی و تکراری
                Max = day.Select(v => int.Parse(v)).Max().ToString();
                Min = day.Select(v => int.Parse(v)).Min().ToString();
                if (Sm == EM)
                {
                    if (Min != Max)
                        dates = " "+Resources.Resource.From+" " + Min + " " + Resources.Resource.To + " " + Max + Sm;
                    else
                        dates = Min + Sm;

                }
                else
                    dates = " " + Resources.Resource.From + " " + Min + Sm+ " " + Resources.Resource.To + " " + Max + EM;

                return dates;
            }
            else
            {


                for (int j = 0; j < month.Count(); j++)
                {
                    if ((day[j] != null) && (month[j] != null))
                    {

                        string[] list = day[j].Split('،');
                        //var descendingOrder = list.OrderByDescending(i => i);

                        //foreach (var item in list)
                        //{
                        //    dates += item + "، ";
                        //}

                        dates += day[j].ToString();

                        result += dates + " " + month[j] + " و ";
                        dates = "";
                    }
                }
            }
            return result.Substring(0, result.Length - 2);


        }
        else
            return null;

    }
    public bool CheckForComingSoon(DateTime date, string time)//به زودی
    {
        bool result = false;
        DateTime dt11AM = new DateTime(date.Year, date.Month, date.Day, Int32.Parse(time.Substring(0, 2)), Int32.Parse(time.Substring(3, 2)), 0);
        string currentTime = DateTime.Now.ToString("HH:mm");
        if ((date.Date > DateTime.Now.Date) || ((date.Date == DateTime.Now.Date) && (DateTime.Now < dt11AM)))
            result = true;

        return result;

    }
    public bool CheckForFinishReseveTime(DateTime date, string time)//زمان فروش بلیت کنسرت به پایان رسیده است
    {

        bool result = false;
        DateTime dt11AM = new DateTime(date.Year, date.Month, date.Day, Int32.Parse(time.Substring(0, 2)), Int32.Parse(time.Substring(3, 2)), 0);
        string currentTime = DateTime.Now.ToString("HH:mm");
        int val = DateTime.Compare(DateTime.Now, dt11AM);

        if ((DateTime.Now.Date > date.Date) || ((date.Date == DateTime.Now.Date) && (dt11AM < DateTime.Now)))
            result = true;

        return result;

    }
    protected void RpEvents_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {



            if (ShowCommingSoon)
            {
                if (dtCommingSoonSetting!=null && dtCommingSoonSetting.Rows.Count>0 && dtCommingSoonSetting.Rows[0]["Value"].ToString() == "2") //نمایش زمان سنج
                {

                    PlaceHolder plcCounter = (PlaceHolder)e.Item.FindControl("plcCounter");
                    Module_CountdownTimer Counter = (Module_CountdownTimer)Page.LoadControl("~/Module/CountdownTimer.ascx");
                    if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                    {
                        
                        //Counter.StartDate = DataBinder.Eval(e.Item.DataItem, "SellStartDate").ToString().Split(' ')[0] + " " + DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString() + ":00";
                        Counter.StartDate = string.Format("{0}-{1}-{2}", ((DateTime)DataBinder.Eval(e.Item.DataItem, "SellStartDate")).ToString("yyyy", CultureInfo.InvariantCulture), ((DateTime)DataBinder.Eval(e.Item.DataItem, "SellStartDate")).ToString("MM", CultureInfo.InvariantCulture), ((DateTime)DataBinder.Eval(e.Item.DataItem, "SellStartDate")).ToString("dd", CultureInfo.InvariantCulture)) + " " + DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString() + ":00"; ;
                        Counter.IdPrefix = Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventId").ToString());
                        DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                        string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                        int ComingSon = Helper.CheckTime(SartDate, StartTime);
                        if (ComingSon == 1)
                            ItemIndexDiv++;
                        //int result = DateTime.Compare(DateTime.Now, Counter.StartDate);
                        if (ItemIndexDiv == 1)

                            Counter.CheckAddscript = true;
                        else
                            Counter.CheckAddscript = false;
                        Counter.DataBind();
                        plcCounter.Controls.Add(Counter);
                    }
                    else
                    {
                        int dayOfWeek, iMonth, year;
                        dayOfWeek = iMonth = year = 0;
                        string Month;
                        DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                        dayOfWeek = SartDate.Day;
                        Month = SartDate.ToString("MMM", CultureInfo.InvariantCulture);
                        iMonth = SartDate.Month;
                        year = SartDate.Year;
                        string str = string.Format("{0}/{1}/{2}", year.ToString(), (iMonth.ToString().Length >= 2) ? iMonth.ToString() : "0" + iMonth.ToString(), dayOfWeek.ToString().Length >= 2 ? dayOfWeek.ToString() : "0" + dayOfWeek.ToString());

                        Counter.StartDate =str + " " + DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString() + ":00";

                        Counter.IdPrefix = Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventId").ToString());
                        DateTime SartDate2 = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                        string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                        int ComingSon = Helper.CheckTime(SartDate2, StartTime);
                        if (ComingSon == 1)
                            ItemIndexDiv++;
                        //int result = DateTime.Compare(DateTime.Now, Counter.StartDate);
                        if (ItemIndexDiv == 1)

                            Counter.CheckAddscript = true;
                        else
                            Counter.CheckAddscript = false;
                        Counter.DataBind();
                        plcCounter.Controls.Add(Counter);

                    }
                    
                }
            }




        }
        else
            if (e.Item.ItemType == ListItemType.Footer)
        {

            if (RpEvents != null && RpEvents.Items.Count < 1)
            {

                // Show the Error Label (if no data is present).
                Label lblErrorMsg = e.Item.FindControl("lblErrorMsg") as Label;
                if (lblErrorMsg != null)
                {
                    lblErrorMsg.Visible = true;
                    lblErrorMsg.Text = Resources.Resource.Norecords;
                }

            }

        }


    }


    public int? Top { get; set; }
    public int? Start { get; set; }
    public bool? ShowMainPage { get; set; }
    public bool? IsCoomingSong { get; set; }
    public bool? IsSumeryDate { get; set; }
    public int? BoxId { get; set; }
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool? ShowCategoryName { get; set; }

    public string EventName { get; set; }
    public int? HallId { get; set; }
    public string SpeceficDate { get; set; }
    public bool ShowCommingSoon { get; set; }
    public int? SubCityId { get; set; }
    public bool? ShowCity { get; set; }


    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }


    protected void RpEvents_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                Label LblComingSoon = (Label)e.Item.FindControl("LblComingSoon");
                // HtmlGenericControl divCommingSoon = e.Item.FindControl("divCommingSoon") as HtmlGenericControl;

                PlaceHolder plcCounter = (PlaceHolder)e.Item.FindControl("plcCounter");
                HiddenField hfmessage = (HiddenField)e.Item.FindControl("hfmessage");
                System.Web.UI.WebControls.Image Image = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
                Label LblActive = (Label)e.Item.FindControl("LblActive");

                DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                DateTime EndDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellEndDate"));

                string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                string EndTime = DataBinder.Eval(e.Item.DataItem, "SelEndTime").ToString();

                bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());
                bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

                int ComingSon = Helper.CheckTime(SartDate, StartTime);
                //int FinishTime = Helper.CheckTime(EndDate, StartTime);
                int FinishTime = Helper.CheckTime(EndDate, EndTime);

                string AlarmMessage = DataBinder.Eval(e.Item.DataItem, "AlarmMessage").ToString();

                if (ComingSon == 1)
                {
                    if (dtCommingSoonSetting.Rows[0]["Value"].ToString() == "1") //نمایش به صورت متن
                    {
                        LblComingSoon.Visible = true;
                        plcCounter.Visible = false;
                    }

                    else
                    {
                        plcCounter.Visible = true;
                        LblComingSoon.Visible = false;

                    }
                       


                }

                // divCommingSoon.Visible = true;
                else
                    if (IsSoldOut == true)
                    Image.Visible = true;
                else
                        if (FinishTime == -1)
                {
                    LblActive.Visible = true;
                    if (AlarmMessage.Length == 0)
                        LblActive.Text = Resources.Resource.SalseFinish;
                    else
                        LblActive.Text = AlarmMessage;

                }
                else
                 if (IsActive == false)
                {
                    LblActive.Visible = true;
                    if (AlarmMessage.Length == 0)
                        LblActive.Text = Resources.Resource.EventNotActive;
                    else
                        LblActive.Text = AlarmMessage;


                }

                HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
                if ((ComingSon == 1 || IsActive == false || (FinishTime == -1) || (IsSoldOut == true)))
                {


                    hfLink.CssClass = "col-md-"+ColumCss.ToString()+" col-sm-12 col-xs-12 f-13 concertEvent disable-block";
                }
                else
                {




                    hfLink.CssClass = "col-md-" + ColumCss.ToString() + " col-sm-12 col-xs-12 f-13 concertEvent";

                    Int16 howtoDisplay = Int16.Parse(DataBinder.Eval(e.Item.DataItem, "HowToDisplay").ToString());
                    switch (howtoDisplay)
                    {
                        case 1:
                            hfLink.NavigateUrl = "~/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                            break;
                        default:
                            hfLink.NavigateUrl = "~/Event/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                            break;
                    }


                }

            }
        }
    }



}