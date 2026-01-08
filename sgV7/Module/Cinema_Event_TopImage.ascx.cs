using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_Cinema_Event_TopImage : System.Web.UI.UserControl
{

    //با رنج قیمت
    DataTable dt = null;
    protected void Page_Load(object sender, EventArgs e)
    {
      
            dt = dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start, true, true, true, CategoryId,null,BoxId);
       
        
        if (dt.Rows.Count > 0)
        {

          //System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");



            //System.Threading.Thread.CurrentThread.CurrentCulture = ci;
           /// System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
           // ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            //ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
            //ci.DateTimeFormat.DateSeparator = "/";

            RpEvents.DataSource = dt;
            RpEvents.DataBind();

            //System.Globalization.CultureInfo fa;

            //fa = new System.Globalization.CultureInfo("fa-IR");



            //System.Threading.Thread.CurrentThread.CurrentCulture = fa;
            //System.Threading.Thread.CurrentThread.CurrentUICulture = fa;
            //ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            //ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
            //ci.DateTimeFormat.DateSeparator = "/";
        }


    }


    protected string GetEventDayTime(string date)
    {

        if (!string.IsNullOrEmpty(date))
        {

            string[] EventdayDate = date.Split(',');

            string Date = EventdayDate.Min();
            string Val = Helper.GetFarsiDate(Date, false, true, false, false);

            return " از " + Val;

        }
        else
            return null;

    }


    public string GetPrice(string Price)
    {
        if (!string.IsNullOrEmpty(Price))
        {


            var EventdayDate = Price.Split(',').Select(Int32.Parse).ToList();

            int max = EventdayDate.Max();
            int min = EventdayDate.Min();
            if (min == max)
                return Encrypt.SplitMoney(max.ToString());
            else

                return " از " + Encrypt.SplitMoney(min.ToString())
            + " تا " + Encrypt.SplitMoney(max.ToString());


            //if (min==max)
            //    return  NumberToWordsLib.HumanReadableInteger.NumberToTextWithNumber(Convert.ToInt32(max), NumberToWordsLib.Language.Persian);
            //else

            //    return " از " + NumberToWordsLib.HumanReadableInteger.NumberToTextWithNumber(Convert.ToInt32(min), NumberToWordsLib.Language.Persian)
            //+ " تا " + NumberToWordsLib.HumanReadableInteger.NumberToTextWithNumber(Convert.ToInt32(max), NumberToWordsLib.Language.Persian);

        }
        else

            return null;
    }




    public bool CheckForFinishReseveTime(object date, string time)//زمان فروش بلیت کنسرت به پایان رسیده است
    {

        bool result = false;
        DateTime dt11AM = DateTime.Now;
        if ((date != null) && (date.ToString().Length > 0))
        {
            dt11AM = new DateTime(DateTime.Parse(date.ToString()).Year, DateTime.Parse(date.ToString()).Month, DateTime.Parse(date.ToString()).Day, Int32.Parse(time.Substring(0, 2)), Int32.Parse(time.Substring(3, 2)), 0);
            string currentTime = DateTime.Now.ToString("HH:mm");
            if ((DateTime.Now.Date > DateTime.Parse(date.ToString()).Date) || ((DateTime.Parse(date.ToString()).Date == DateTime.Now.Date) && (dt11AM < DateTime.Now)))
                result = true;
        }
        return result;

    }
    public int? Top { get; set; }
    public int? Start { get; set; }

    public bool? ShowMainPage { get; set; }
    public bool? IsCoomingSong { get; set; }

    public int? BoxId { get; set; }

    public int? CategoryId { get; set; }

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
                System.Web.UI.WebControls.Image Image = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");

                System.Web.UI.WebControls.Image ComingSoon = (System.Web.UI.WebControls.Image)e.Item.FindControl("ComingSoon");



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
                    ComingSoon.Visible = true;
                else
                    if (IsSoldOut == true)
                        Image.Visible = true;
                    else
                        if (FinishTime == -1)
                        {
                            LblActive.Visible = true;
                            LblActive.Text = "زمان رزرو بلیت به پایان رسیده است";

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


                    hfLink.CssClass = "col-md-" + ColumCss.ToString() + " col-sm-3 col-xs-6 f-13 concertEvent disable-block";
                }
                else
                {

                    hfLink.CssClass = "col-md-" + ColumCss.ToString() + " col-sm-3 col-xs-6 f-13 concertEvent";
                    Int16 howtoDisplay = Int16.Parse(DataBinder.Eval(e.Item.DataItem, "HowToDisplay").ToString());
                    switch (howtoDisplay)
                    {
                        case 1:
                            hfLink.NavigateUrl = "~/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                            break;
                        case 2:
                            hfLink.NavigateUrl = "~/Event/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                            break;
                    }
                   
                }
            }
        }
    }
}