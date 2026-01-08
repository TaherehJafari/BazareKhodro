using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PublicMethod
/// </summary>
public static class PublicMethod
{


    public static DateTime? ConvertToMiladi(string date)
    {
        if (date == "")
            return null;
        PersianCalendar _Per = new PersianCalendar();
        string[] sp_date = date.Split('/');
        //string[] sp_time = time.Split(':');
        DateTime DtSched = new DateTime();
        try
        {
             DtSched = _Per.ToDateTime(Convert.ToInt32(sp_date[0]), Convert.ToInt32(sp_date[1])
                , Convert.ToInt32(sp_date[2]), 0, 0, 0, 0);
        }
        catch(Exception ex)
        {
            if(sp_date[1]=="12")
                DtSched = _Per.ToDateTime(Convert.ToInt32(sp_date[0]), Convert.ToInt32(sp_date[1]), 29, 0, 0, 0, 0);
        }
        if (date.Equals(null) == true)
            return null;
        else
            return DtSched;
    }

    public static string getDate()
    {
        DateTime dt = DateTime.Now;
        PersianCalendar pcal = new PersianCalendar();

        string strShamsiDate;
        strShamsiDate = pcal.GetYear(dt).ToString();
        strShamsiDate += "/" + pcal.GetMonth(dt).ToString();
        strShamsiDate += "/" + pcal.GetDayOfMonth(dt).ToString();
        return strShamsiDate;
    }


}