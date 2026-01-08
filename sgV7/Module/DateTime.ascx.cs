using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Module_DateTime : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
         PersianCalendar _PersianCalendar = new PersianCalendar();
         lblDate.Text = string.Format("{{0}/{1}/{2}}", _PersianCalendar.GetYear(DateTime.Now).ToString("0000"), _PersianCalendar.GetMonth(DateTime.Now).ToString("00"), _PersianCalendar.GetDayOfMonth(DateTime.Now).ToString("00"));
         lbltime.Text = string.Format("{{0}:{1}:{2}}", DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
    }
}