using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;

public partial class Module_Concert_Event_ByCat : System.Web.UI.UserControl
{//لیست کنسرت هابدون سانس و دسته بندی براساس نوع برنامه
    protected void Page_Load(object sender, EventArgs e)
    {
       // System.Globalization.CultureInfo ci;

       // ci = new System.Globalization.CultureInfo("en-US");



       // System.Threading.Thread.CurrentThread.CurrentCulture = ci;
        //System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
       // ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
       // ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
       // ci.DateTimeFormat.DateSeparator = "/";

        BindListEventCat(CategoryId);
        //System.Globalization.CultureInfo fa;

        //fa = new System.Globalization.CultureInfo("fa-IR");



       // System.Threading.Thread.CurrentThread.CurrentCulture = fa;
        //System.Threading.Thread.CurrentThread.CurrentUICulture = fa;
       // ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        //ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        //ci.DateTimeFormat.DateSeparator = "/";
     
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
        // if( @Date>@SellEndDate or (@SellEndDate=@Date and @SelEndTime<@Time ) )
        bool result = false;
        DateTime dt11AM = new DateTime(date.Year, date.Month, date.Day, Int32.Parse(time.Substring(0, 2)), Int32.Parse(time.Substring(3, 2)), 0);
        string currentTime = DateTime.Now.ToString("HH:mm");
        if ((DateTime.Now.Date > date.Date) || ((date.Date == DateTime.Now.Date) && (dt11AM < DateTime.Now)))
            result = true;

        return result;

    }
   
    protected void BindListEventCat(int ? EventCat=null)
    {
        DataTable dt = null;

        dt = Portal.EventCategory.SelectAllClient(EventCat);
        RpEventsCat.DataSource = dt;
        RpEventsCat.DataBind();
    
    }

   

    protected void OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater RpEvents = e.Item.FindControl("RpEvents") as Repeater;
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string CatId = (e.Item.FindControl("hfCatId") as HiddenField).Value;
           
            DataTable dt = null;
            int? AdminId = null;
            if (Session["Admin"] != null)
                AdminId = Function.GetIntegerValue(Session["Admin"].ToString());
             dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start, false, true, false, Convert.ToInt32(CatId), null,BoxId,((ShowCity != null) ? ShowCity : false), false, EventName, HallId,null,(SubCityId != null) ? SubCityId : null);
            if (dt.Rows.Count > 0)
            {

                RpEvents.DataSource = dt;
                RpEvents.DataBind();
            }
           
        }
       else if (e.Item.ItemType == ListItemType.Footer)
        {

            if (RpEvents != null && RpEvents.Items.Count < 1)
            {

                // Show the Error Label (if no data is present).
                Label lblErrorMsg = e.Item.FindControl("lblErrorMsg") as Label;
                if (lblErrorMsg != null)
                {
                    lblErrorMsg.Visible = true;
                }

            }

        }

    }
    protected void RpEventsCat_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl = GetRouteUrl("ListConcert", new { EventCatId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventCatID"] });

        }
    }

    protected void RpEvents_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                Label LblComingSoon = (Label)e.Item.FindControl("LblComingSoon");
                System.Web.UI.WebControls.Image Image = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
                Label LblActive = (Label)e.Item.FindControl("LblActive");

                DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                DateTime EndDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellEndDate"));

                string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                string EndTime = DataBinder.Eval(e.Item.DataItem, "SelEndTime").ToString();
                bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());
                bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

                int ComingSon = Helper.CheckTime(SartDate, StartTime);
                int FinishTime = Helper.CheckTime(EndDate, EndTime);


                if (ComingSon == 1)
                    LblComingSoon.Visible = true;
                else
                    if (IsSoldOut == true)
                        Image.Visible = true;
                    else
                        if (FinishTime == -1)
                        {
                            LblActive.Visible = true;
                            LblActive.Text = "فروش این برنامه به پایان رسیده است";

                        }
                        else
                            if (IsActive == false)
                            {
                                LblActive.Visible = true;
                                LblActive.Text = "برنامه غیر فعال می باشد";

                            }

                HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
                if ((ComingSon == 1 || IsActive == false || (FinishTime == -1) || (IsSoldOut == true)))
                {


                    hfLink.CssClass = "col-md-"+ColumCss.ToString()+" col-sm-4 col-xs-6 f-13 concertEvent disable-block";
                }
                else
                {

                    hfLink.CssClass = "col-md-" + ColumCss.ToString() + " col-sm-4 col-xs-6 f-13 concertEvent";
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


    protected string GetEventDayTime(string date)
    {
        if (!string.IsNullOrEmpty(date))
        {
            //در حال حاضر تاریخ به صورت شمسی از سمت سرور می آید و نیازی به استفاده از تایعGetFarsiDate نمی باشد   
            string result = "";
            string[] EventdayDate = date.Split(',');

            PersianDateTime[] pEventdayDate = EventdayDate.Select(x => PersianDateTime.Parse(x.ToString())).ToArray();

            string[] month;
            month = new string[EventdayDate.Length];
            string[] day;
            day = new string[EventdayDate.Length];
            int mCounter = 0;
            int dayCounter = 0;
            for (int i = 0; i < EventdayDate.Length; i++)
            {
                //string mounth = DateTime.Parse(EventdayDate[i]).ToString("MMM");
                string mounth = pEventdayDate[i].MonthName;
                if (i == 0)
               {
                    
                    //string dd = Helper.GetFarsiDate(EventdayDate[i], false, false, false, false);
                    month[mCounter] = mounth;

                    // day[dayCounter] = DateTime.Parse(EventdayDate[i]).ToString("dd");
                    day[dayCounter] = pEventdayDate[i].Day.ToString();

                    continue;
               }
                
                if (mounth != month[mCounter])
                {
                    mCounter++;
                    //month[mCounter] = DateTime.Parse(EventdayDate[i]).ToString("MMM");
                    month[mCounter] = pEventdayDate[i].MonthName;
                    dayCounter++;
                    // day[dayCounter] = DateTime.Parse(EventdayDate[i]).ToString("dd");
                    day[dayCounter] = pEventdayDate[i].Day.ToString();
                }
                else
                {
                    // day[dayCounter] = day[dayCounter] + "، " + DateTime.Parse(EventdayDate[i]).ToString("dd");
                    day[dayCounter] = day[dayCounter] + "، " + pEventdayDate[i].Day.ToString();
                }



            }
            string dates = "";
            for (int j = 0; j < month.Length; j++)
            {


                if ((day[j] != null) && (month[j] != null))
                {
                    string[] list = day[j].Split(',');

                    foreach (var item in list)
                    {
                        dates += item + "، ";
                    }
                    // result += dates + " " + month[j] + " و ";
                    result += dates.Substring(0, dates.Length - 2) + " " + month[j] + " و ";
                    dates = "";
                }

            }
            return result.Substring(0, result.Length - 2);






            //برای زمان هایی که تاریخ به صورت میلادی از سمت سرور می آید

            //string result = "";
            //string[] EventdayDate = date.Split(',');

            //string[] month;
            //month = new string[EventdayDate.Length];
            //string[] day;
            //day = new string[EventdayDate.Length];
            //int mCounter = 0;
            //int dayCounter = 0;
            //for (int i = 0; i < EventdayDate.Length; i++)
            //{
            //    if (i == 0)
            //    {
            //        string dd = Helper.GetFarsiDate(EventdayDate[i], false, false, false, false);
            //        month[mCounter] = Helper.GetFarsiDate(EventdayDate[i], false, false, true, false);

            //        day[dayCounter] = Helper.GetFarsiDate(EventdayDate[i], false, false, false, true);

            //        continue;
            //    }
            //    string ss = Helper.GetFarsiDate(EventdayDate[i], false, false, false, false);
            //    if (Helper.GetFarsiDate(EventdayDate[i], false, false, true, false) != month[mCounter])
            //    {
            //        mCounter++;
            //        month[mCounter] = Helper.GetFarsiDate(EventdayDate[i], false, false, true, false);
            //        dayCounter++;
            //        day[dayCounter] = Helper.GetFarsiDate(EventdayDate[i], false, false, false, true);
            //    }
            //    else
            //    {
            //        day[dayCounter] = day[dayCounter] + "، " + Helper.GetFarsiDate(EventdayDate[i], false, false, false, true);

            //    }



            //}
            //string dates = "";
            //for (int j = 0; j < month.Length; j++)
            //{


            //    if ((day[j]!=null) && (month[j] != null))
            //    {
            //        string[] list = day[j].Split(',');

            //        foreach (var item in list)
            //        {
            //            dates += item + "، ";
            //        }
            //       // result += dates + " " + month[j] + " و ";
            //        result += dates.Substring(0, dates.Length - 2) + " " + month[j] + " و ";
            //        dates = "";
            //    }

            //}
            //return result.Substring(0, result.Length - 2);
        }
        else
            return null;
    
    }

    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? CategoryId { get; set; }
    public string EventName { get; set; }
    public int? HallId { get; set; }

    public int? BoxId { get; set; }
    public bool? ShowMainPage { get; set; }
    public bool? IsCoomingSong { get; set; }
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
}