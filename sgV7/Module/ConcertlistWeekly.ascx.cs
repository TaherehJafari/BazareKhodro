using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ConcertlistWeekly : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        StringBuilder html = new StringBuilder();
        DateTime mToday = DateTime.Now.Date;
        int dayOfWeek, iMonth, year;
        dayOfWeek = iMonth = year = 0;
        string Month = "";

        //MonthiMonthyear
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            var persianDate = new PersianDateTime(mToday);
            dayOfWeek = persianDate.Day;
            Month = persianDate.MonthName;
            iMonth = persianDate.Month;
            year = persianDate.Year;
        }
        else
        {
            dayOfWeek = mToday.Day;
            Month = mToday.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = mToday.Month;
            year = mToday.Year;
        }
        
       
        html.Append(@"<ul class='nav nav-tabs listWeeky'>
                                         <div class='owl_1 owl-carousel owl-theme owl-rtl owl-loaded owl-drag'>
                                             <div class='owl-stage-outer'>
                                                  <div class='owl-stage' style='transform: translate3d(0px, 0px, 0px); transition: all 0s ease 0s; width: 2570px;'>");

        for (int i = 0; i < 14; i++)
        {



            html.Append(@" <div class='owl-item active' style='width: 181.571px; margin-left: 2px;'><div class='item'>");
            if (i == 0)
                html.Append("<li class='active' >");
            else
                html.Append("<li>");
            html.Append(@"<a   data-toggle='tab' href='#menu_" + year + "_" + iMonth + "_" + dayOfWeek + @"'>
                <div class='w-40'>
                    <span class='date'>" + dayOfWeek + @"</span>
                </div>
                <div class='w-60'>
                    <span class='month'>" + Month + @"</span>
                    <span class='year'>" + year + @"</span>
                </div>
            </a></li>
          </div></div>");
            mToday = mToday.AddDays(1);
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                var persianDate = new PersianDateTime(mToday);
                dayOfWeek = persianDate.Day;
                Month = persianDate.MonthName;
                iMonth = persianDate.Month;
                year = persianDate.Year;
            }
            else
            {
                dayOfWeek = mToday.Day;
                Month = mToday.ToString("MMM", CultureInfo.InvariantCulture);
                iMonth = mToday.Month;
                year = mToday.Year;
            }

        }
        html.Append(@" </div>

    </div>
       </div>
</ul>");

        mToday = DateTime.Now.Date;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            var persianDate = new PersianDateTime(mToday);
            dayOfWeek = persianDate.Day;
            Month = persianDate.MonthName;
            iMonth = persianDate.Month;
            year = persianDate.Year;
        }
        else
        {
          
            dayOfWeek = mToday.Day;
            Month = mToday.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = mToday.Month;
            year = mToday.Year;
        }
        

        html.Append(@"<div class='tab-content'>");
        PlcEvent.Controls.Add(new Literal { Text = html.ToString() });
        html.Clear();
        for (int i = 0; i < 14; i++)
        {
            if (i == 0)

                html.Append(@"<div id='menu_" + year + "_" + iMonth + "_" + dayOfWeek + @"' class='tab-pane fade in active'>");
            else

                html.Append(@"<div id='menu_" + year + "_" + iMonth + "_" + dayOfWeek + @"' class='tab-pane fade'>");


            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                html.Append(@"<h3 style='direction: rtl; '> " + dayOfWeek + "  " + Month  + @" </h3>");
            else
                html.Append(@"<h3 style='direction: ltr; '> " + dayOfWeek + "  " +  Month + @" </h3>");
            PlcEvent.Controls.Add(new Literal { Text = html.ToString() });
          
            string str = string.Format("{0}/{1}/{2}", iMonth, dayOfWeek, year);
            
           
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                
                str = string.Format("{0}/{1}/{2}", mToday.ToString("yyyy", CultureInfo.InvariantCulture), mToday.ToString("MM", CultureInfo.InvariantCulture), mToday.ToString("dd", CultureInfo.InvariantCulture));
                Module_Concert_Event concert_Event = (Module_Concert_Event)Page.LoadControl("~/Module/Concert_Event.ascx");
                concert_Event.CategoryId = null;
                concert_Event.CategoryName = "";
                concert_Event.BoxId = null;
                concert_Event.ShowCategoryName = false;
                concert_Event.ShowCommingSoon = false;
                concert_Event.SpeceficDate = str;
                concert_Event.DataBind();
                PlcEvent.Controls.Add(concert_Event);

            }
            else
            {

                // str = string.Format("{0}/{1}/{2}", year, iMonth, dayOfWeek);
                str = string.Format("{0}/{1}/{2}", year.ToString(), (iMonth.ToString().Length >= 2) ? iMonth.ToString() : "0" + iMonth.ToString(), dayOfWeek.ToString().Length >= 2 ? dayOfWeek.ToString() : "0" + dayOfWeek.ToString());
                //DateTime dateSelect0 = (DateTime)Function.ConvertToMiladi(str);
                //string dateformat = Function.ConvertToShamsi(dateSelect0); //2020/08/12 این فرمت جواب میده
                Module_Concert_Event concert_Event = (Module_Concert_Event)Page.LoadControl("~/Module/Concert_Event.ascx");
                concert_Event.CategoryId = null;
                concert_Event.CategoryName = "";
                concert_Event.BoxId = null;
                concert_Event.ShowCategoryName = false;
                concert_Event.ShowCommingSoon = false;//برای این که با ماژول اصلی تداخل نداشته باشد این ماژول خاصیت  به زودی را ندارد


                concert_Event.SpeceficDate = str;
                concert_Event.DataBind();
                PlcEvent.Controls.Add(concert_Event);

            }

            html.Clear();

            html.Append("</div>");
            PlcEvent.Controls.Add(new Literal { Text = html.ToString() });
            mToday = mToday.AddDays(1);
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                var persianDate = new PersianDateTime(mToday);
                dayOfWeek = persianDate.Day;
                Month = persianDate.MonthName;
                iMonth = persianDate.Month;
                year = persianDate.Year;
            }
            else
            {
                dayOfWeek = mToday.Day;
                Month = mToday.ToString("MMM", CultureInfo.InvariantCulture);
                iMonth = mToday.Month;
                year = mToday.Year;
            }
           
            html.Clear();
        }


        html.Append("</div>");
        PlcEvent.Controls.Add(new Literal { Text = html.ToString() });
    }
}