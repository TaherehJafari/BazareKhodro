using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class test2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
                       		
        dt = Event.SelectAllClient(null, true, null, null, false, true, null, null, null);
       Response.Write(dt.Rows[0]["SansTime"]);

         Response.Write("///////////////////");
        Response.Write(GetEventDayTime(dt.Rows[0]["SansTime"].ToString()));

    }
    protected string GetEventDayTime(string date)
    {
        bool IsSumeryDate = false;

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
                Max = day.Select(v => int.Parse(v)).Max().ToString();
                Min = day.Select(v => int.Parse(v)).Min().ToString();
                if (Sm == EM)
                {
                    if (Min != Max)
                        dates = "از" + Min + " تا" + Max + Sm;
                    else
                        dates = Min + Sm;

                }
                else
                    dates = "از" + Min + Sm + " تا" + Max + EM;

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

}