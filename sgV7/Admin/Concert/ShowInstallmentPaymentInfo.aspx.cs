using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ShowInstallmentPaymentInfo : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        Bindgrid();
    }
    public void Bindgrid()
    {

        grdInfo.DataSource = InstallmentPayment.InstallmentPayment_CancelInfo(Int32.Parse(Request.QueryString["TicketId"]));
        grdInfo.DataBind();
       
    }
    protected string GetDate(string date)
    {
        
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        string sDate = "";
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            return Function.ConvertToShamsi(DateTime.Parse(date));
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
           return string.Format("{0}/{1}/{2}", year, ((iMonth >= 10) ? iMonth.ToString() : "0" + iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek));


        }
       

    }

}