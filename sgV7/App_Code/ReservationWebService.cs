using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services;

/// <summary>
/// Summary description for ReservationWebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class ReservationWebService : System.Web.Services.WebService
{

    public ReservationWebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld()
    {
        return "Hello World";
    }

    public class ReservationInfo
    {
        public int ContractSubgroup { get; set; }
        public string Subject { get; set; }
        public int PersonType { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public string Mobile { get; set; }
        public int SourceOfIncome { get; set; }//منیع درآمد
        public int HallSportInfoId { get; set; } //کد دووره

        public string StartDate { get; set; } //تاریخ شورع دوره
        public string EndDate { get; set; } //تاریخ پایان دوره
        public int HallSansId { get; set; } //کد سانس

        public int Tariff { get; set; } //تعرفه

        public decimal UnitPrice { get; set; } //مبلغ واحد
        public decimal Count { get; set; } //تعداد
        public decimal DiscountPrice { get; set; } //مبلغ تخفیف
        public string TrackingCode { get; set; }
        public string TransactionDate { get; set; }
        public decimal TransactionPrice { get; set; } //مبلغ تراکنش

        public string ReservationSystemId { get; set; } //ای دی سیستم رزرواسیون

        public string ReservationDate { get; set; } //تاریخ سیستم رزرواسیون
        public string PaymentType { get; set; } //شیوه پرداخت
        public string ReservationDays { get; set; } //روزهای رزرو شده
                                                    // public string R { get; set; } //شیوه پرداخت

    }
    public class ReservationInstallmentPaymentInfo
    {
        public int FactorId { get; set; } //شماره فاکتور
        public string ReservationDate { get; set; } //تاریخ و ساعت رزرو سانس
        public decimal OnlinePrice { get; set; } //قیمت پرداخت آنلاین
        public string TrackingCode { get; set; } //کد رهگیری بانک
        public decimal Count { get; set; } //تعداد
        public string Name { get; set; } //نام خریدار
        public string LastName { get; set; }//نام خانوادگی
        public string NationalCode { get; set; }//کد ملی
        public string Mobile { get; set; }//موبایل
        public string ReservationDays { get; set; } //روزهای رزرو شده
        public string HallName { get; set; }//عنوان سالن
        public string CheckInfo { get; set; }//اطلاعات چک های دریافتی


    }



    [WebMethod]
    public List<ReservationInfo> GetReservationInfo(string FromDate = "", string ToDate = "", bool IsSend = false)
    {
        List<ReservationInfo> details = new List<ReservationInfo>();
        DataTable dt = Hall.ReservationSystemGetInfo(FromDate, ToDate, IsSend);
        try
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ReservationInfo reservationinfo = new ReservationInfo();
                reservationinfo.ContractSubgroup = Int32.Parse(dtrow["TicketId"].ToString());
                reservationinfo.Subject = dtrow["Subject"].ToString();
                reservationinfo.PersonType = Int32.Parse(dtrow["PersonType"].ToString());
                reservationinfo.Name = dtrow["CustomerName"].ToString();
                reservationinfo.LastName = dtrow["CustomerLastName"].ToString();
                reservationinfo.NationalCode = dtrow["NationalCode"].ToString();
                reservationinfo.State = dtrow["Ostan"].ToString();
                reservationinfo.City = dtrow["City"].ToString();
                reservationinfo.Address = dtrow["Adress"].ToString();
                reservationinfo.PostalCode = dtrow["PostalCode"].ToString();
                reservationinfo.Mobile = dtrow["Mobile"].ToString();
                reservationinfo.SourceOfIncome = Int32.Parse(dtrow["HallId"].ToString());
                reservationinfo.HallSportInfoId = Int32.Parse(dtrow["HallSportInfoId"].ToString());
                reservationinfo.StartDate = dtrow["StartDate"].ToString();
                reservationinfo.EndDate = dtrow["EndDate"].ToString();
                //reservationinfo.HallSansId = Int32.Parse(dtrow["HallSansId"].ToString());
                reservationinfo.Tariff = Int32.Parse(dtrow["ChairTypeId"].ToString());
                //reservationinfo.UnitPrice = decimal.Parse(dtrow["UnitAmout"].ToString());
                reservationinfo.Count = decimal.Parse(dtrow["ChairCount"].ToString());
                reservationinfo.UnitPrice = decimal.Parse(dtrow["TotalAmount"].ToString());
                reservationinfo.DiscountPrice = decimal.Parse(dtrow["DiscountAmount"].ToString());
                reservationinfo.TrackingCode = dtrow["TrackingBank"].ToString();
                reservationinfo.TransactionDate = dtrow["TransactionDate"].ToString();
                reservationinfo.TransactionPrice = decimal.Parse(dtrow["TransactionAmount"].ToString());
                reservationinfo.ReservationSystemId = dtrow["TicketId"].ToString();
                reservationinfo.ReservationDate = dtrow["RegistrationDate"].ToString();
                reservationinfo.PaymentType = dtrow["PaymentType"].ToString();
                reservationinfo.ReservationDays = dtrow["ReserveDays"].ToString();
                details.Add(reservationinfo);

            }
        }

        catch (Exception ex)
        {
            string ddddd = "";
            //Salon.Visible = false;
        }

        return details;
    }

    [WebMethod]
    public List<ReservationInstallmentPaymentInfo> GetReservationInstallmentPaymentInfo(string FromDate = "", string ToDate = "",int TicketId = 0, bool IsSend = false)
    {
        List<ReservationInstallmentPaymentInfo> details = new List<ReservationInstallmentPaymentInfo>();
        DataTable dt = Hall.ReservationSystemGetInfoInstallmentPayment(FromDate, ToDate,TicketId, IsSend);
        try
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ReservationInstallmentPaymentInfo reservationinfo = new ReservationInstallmentPaymentInfo();
                reservationinfo.FactorId = Int32.Parse(dtrow["TicketId"].ToString());
                reservationinfo.Name = dtrow["Name"].ToString();
                reservationinfo.LastName = dtrow["LastName"].ToString();
                reservationinfo.NationalCode = dtrow["NationalCode"].ToString();
                reservationinfo.Mobile = dtrow["Mobile"].ToString();
                reservationinfo.OnlinePrice = decimal.Parse(dtrow["Price"].ToString());
                reservationinfo.Count = decimal.Parse(dtrow["CountTicket"].ToString());
                reservationinfo.TrackingCode = dtrow["TrackingBank"].ToString();
                reservationinfo.ReservationDate = dtrow["ReserveDateTime"].ToString();
                reservationinfo.CheckInfo = dtrow["CheckInfo"].ToString();
                reservationinfo.HallName = dtrow["HallName"].ToString();
                reservationinfo.ReservationDays = dtrow["ReserveDays"].ToString();
                details.Add(reservationinfo);

            }
        }

        catch (Exception ex)
        {
            //Salon.Visible = false;
        }

        return details;
    }

}
