using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using Tejarat;


[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class BuyTicketHallold : System.Web.Services.WebService
{


    public class resualtSave
    {
        public string Message { get; set; }
        public string Url { get; set; }
        public string Param { get; set; }
        public int? BankType { get; set; }

    }
    public class resultInstallPayment
    {
        public Int16 InstallPaymentCount { get; set; }
        public string InstallmentPaymentPrice { get; set; }
        public string OnlinePaymentPrice { get; set; }
        public bool Allow { get; set; }


    }


    public class resualtDiscount
    {
        public string ErrorMessage { get; set; }
        public int? Price { get; set; }


    }



    #region OnlinePayment
    public void OnlinePayment(DataRow dr, resualtSave resualt, int PaymentType)
    {

        try
        {




            if (dr != null)
            {
                string domain = "HallReserveReceipt.aspx";

                string callbackPage = "";
                int IdOrderPayment = Convert.ToInt32(dr["OrderPayment"]);

                callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + dr["OrderPayment"].ToString();


                if (Convert.ToInt16(dr["PaymentType"]) == 1)
                {




                    long PriceRial = 0;
                    long PriceToman = 0;


                    if (Convert.ToInt32(dr["PriceType"]) == 1)//واحد پولی سایت به ریال
                    {
                        PriceRial = Convert.ToInt64(dr["Price"]);
                        PriceToman = Convert.ToInt64(PriceRial.ToString().Substring(0, PriceRial.ToString().Length - 1));

                    }

                    if (Convert.ToInt32(dr["PriceType"]) == 2)//واحد پولی سایت به تومان
                    {
                        PriceToman = Convert.ToInt64(dr["Price"]);
                        PriceRial = Convert.ToInt64(PriceToman.ToString() + "0");

                    }


                    switch (Convert.ToInt32(dr["BankId"].ToString()))
                    {
                        #region Mellat
                        case 1:

                            try
                            {
                                string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                                string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                                BankMelat.PaymentGatewayImplService service1 = new BankMelat.PaymentGatewayImplService();
                                string result = "";
                                try
                                {

                                    result = service1.bpPayRequest(Int64.Parse(dr["Terminal"].ToString()),
                                       dr["PinCode"].ToString(),
                                    dr["Password"].ToString(),
                                       IdOrderPayment,
                                       PriceRial,
                                       date,
                                       time,
                                       "Data",
                                       callbackPage,
                                       0);
                                }
                                catch (Exception ex)
                                {
                                    throw (new Exception(" خطا در اتصال کد "));

                                }






                                String[] resultArray = result.Split(',');

                                if (resultArray[0] == "0")
                                {
                                    resualt.BankType = 2;
                                    resualt.Param = resultArray[1].ToString();


                                }
                                else
                                {

                                    throw (new Exception(" خطا در اتصال کد  خطا " + resultArray[0]));

                                }

                            }
                            catch (Exception err)
                            {


                                throw (new Exception("ملت خطا در برقراری ارتباط با بانک" + err.Message));

                            }

                            break;

                        #endregion Mellat


                        #region bank Parsian
                        case 2://بانک پارسیان
                            ///گرفتن اطلاعات بانک پارسیان
                           #region InsertFish
                            BankParisan.SaleService bParsian = new BankParisan.SaleService();
                            BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                            requestData.Amount = Convert.ToInt32(PriceRial);
                            requestData.LoginAccount = dr["PinCode"].ToString();
                            requestData.OrderId = IdOrderPayment;
                            requestData.CallBackUrl = callbackPage;
                            BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                            if (service.Status == 0 && service.Token > 0)
                            {
                                resualt.BankType = 1;
                                resualt.Url = "https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString();

                            }
                            else
                                throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));


                            //com.pec24.www.EShopService service = new com.pec24.www.EShopService();
                            //
                            //long authority = 0;
                            //byte status = 0;
                            //service.PinPaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(PriceRial), IdOrderPayment, callbackPage, ref authority, ref status);
                            //if (status == 0)
                            //    resualt.Url = "https://pec.shaparak.ir/pecpaymentgateway/" + "?au=" + authority.ToString();
                            //resualt.BankType = 1;
                            /////ثبت فیش جهت شارژ پنل
                            #endregion InsertFish
                            break;

                        #endregion bank Parsian

                        #region Tejarat
                        case 3:

                            try
                            {
                                string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                                string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                                Tejarat.Service1 service1 = new Tejarat.Service1();
                                string result = "";






                                tokenResponse tokenResp = service1.MakeToken(PriceRial.ToString(), dr["PinCode"].ToString(), IdOrderPayment.ToString(), IdOrderPayment.ToString(), null, callbackPage, "خرید بلیت");
                                if (tokenResp.result == true)
                                {
                                    resualt.BankType = 3;
                                    resualt.Url = "https://ikc.shaparak.ir/tpayment/payment/Index";
                                    resualt.Param = tokenResp.token + "," + dr["PinCode"].ToString() + "," + IdOrderPayment.ToString();

                                }
                                else
                                {

                                    throw (new Exception(" خطا در اتصال کد  خطا " + resualt.Message));

                                }





                            }
                            catch (Exception err)
                            {


                                throw (new Exception("تجارت خطا در برقراری ارتباط با بانک" + err.Message));

                            }

                            break;

                        #endregion Tejarat



                        #region ZarinPal
                        case 9:

                            try
                            {
                                System.Net.ServicePointManager.Expect100Continue = false;

                                Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                string Authority;

                                int Status = zp.PaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman), "", "", callbackPage, out Authority);

                                if (Status == 100)
                                {
                                    resualt.BankType = 4;
                                    resualt.Url = "https://www.zarinpal.com/pg/StartPay/" + Authority;
                                }
                                else
                                {
                                    throw (new Exception(" خطا در اتصال کد خطا " + Status));

                                }

                            }

                            catch (Exception err)
                            {

                                throw (new Exception(" خطا در اتصال کد خطا " + err.Message));

                            }

                            break;
                        #endregion ZarinPal




                        #region JahanPay
                        case 10:
                            Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                            string statusjaha = servicejahan.requestpayment(dr["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");
                            resualt.BankType = 5;
                            if (Convert.ToInt64(statusjaha) >= 0)
                                resualt.Url = "http://www.jahanpay.com/pay_invoice/" + statusjaha;
                            else
                            {

                                throw (new Exception(" خطا در اتصال کد خطا " + statusjaha.ToString()));



                            }



                            break;
                        #endregion JahanPay


                        //تست نشده است

                        #region IranZamin
                        case 11:

                            string pgwPage = "https://sep.shaparak.ir/Payment.aspx";


                            try
                            {
                                // Session["ResNum"] = fish.ToString();
                                pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dr["PinCode"].ToString()
                                            + "&RedirectURL=" + callbackPage;

                                resualt.Url = pgwPage;
                                resualt.BankType = 6;
                            }
                            catch (Exception err)
                            {
                                throw (new Exception("خطا در برقراری ارتباط با بانک"));

                            }


                            break;
                            #endregion IranZamin




                    }
                }
                else
                {
                    if (Convert.ToInt16(dr["PaymentType"]) == 2 || Convert.ToInt16(dr["PaymentType"]) == 3)
                    {
                        resualt.BankType = 0;
                        resualt.Url = callbackPage;

                    }
                }


            }
        }
        catch (Exception ex)
        {
            throw (new Exception(ex.Message));

        }

    }
    #endregion OnlinePayment


    #region showHallSans
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Id">کلید  shgk</param>
    /// <returns></returns> 
    [WebMethod(EnableSession = true)]
    public InfoHallSansDate TS00001(int Id, int Step, bool Admin)
    {
        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;

        DataSet dts = null;
        if (Admin == true)
            dts = HallSansDate.GeClientListHallSansDateAdmin(Id, Convert.ToInt32(HttpContext.Current.Session["Admin"]), Step);
        else
            dts = HallSansDate.GeClientListHallSansDate(Id, Step);

        InfoHallSansDate infoch = new InfoHallSansDate();

        bool ReserveBelit = false;
        bool BuyBelit = false;

        bool ContainsInUserAccess = false;
        bool ChairBuyAdmin = false;

        if (dts.Tables.Count > 0)
        {
            DataTable HalllSansList = dts.Tables[1];//لیست سانس ها

            DataTable dtDayInHallSans = dts.Tables[2]; //لیست روزها

            DataTable dtMethods = dts.Tables[3];
            DataTable dtDiscount = dts.Tables[4];
            DataTable dtUserAccess = dts.Tables[5];
            string Nationcode = "";

            if (HttpContext.Current.Session["UserId"] != null)
            {
                string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
                Nationcode = info[1];
                if (info[1].Length > 0 && dtUserAccess.Rows.Count > 0)
                    ContainsInUserAccess = dtUserAccess.AsEnumerable().Any(row => info[1] == row.Field<String>("NationCode"));
            }



            if (HalllSansList.Rows.Count > 0 && dtDayInHallSans.Rows.Count > 0)
            {

                List<Sans> lradif = new List<Sans>();


                for (int i = 0; i < HalllSansList.Rows.Count; i++)
                {
                    Sans rf = new Sans();
                    rf.Name = HalllSansList.Rows[i]["SansTime"].ToString();
                    rf.Caption = HalllSansList.Rows[i]["SansCaption"].ToString();
                    rf.HallsansId = Int32.Parse(HalllSansList.Rows[i]["HallSansId"].ToString());
                    if (dtDiscount.Rows.Count > 0)
                    {

                        if (dtDiscount.Rows.Count == 1 && dtDiscount.Rows[0]["DiscountLevel"].ToString() == "1")
                        {
                            rf.Discount = Int32.Parse(dtDiscount.Rows[0]["AmountType"].ToString());
                            rf.DiscountLevel = 1;
                        }
                        else if (dtDiscount.Rows[0]["DiscountLevel"].ToString() == "2")
                        {
                            string expression;
                            expression = "DiscountLevel=2";
                            DataRow[] foundRows;
                            foundRows = dtDiscount.Select(expression);
                            rf.Discount = 0;
                            rf.DiscountLevel = 0;
                            for (int m = 0; m < foundRows.Length; m++)
                            {
                                if (foundRows[m][2].ToString() == HalllSansList.Rows[i]["HallSansId"].ToString())//تخفیف روی سانس
                                {
                                    rf.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                                    rf.DiscountLevel = 2;
                                }


                            }
                        }
                        //else if (dtDiscount.Rows[0]["DiscountLevel"].ToString() == "4")
                        //{
                        //    string expression;
                        //    expression = "DiscountLevel=4";
                        //    DataRow[] foundRows;
                        //    foundRows = dtDiscount.Select(expression);
                        //    rf.Discount = 0;
                        //    rf.DiscountLevel = 0;
                        //    for (int m = 0; m < foundRows.Length; m++)
                        //    {
                        //        if ((foundRows[m][2].ToString() == "") || ((foundRows[m][2].ToString() != "") && (foundRows[m][2].ToString() == HalllSansList.Rows[i]["HallSansId"].ToString())))//تخفیف روی سانس
                        //        {
                        //            rf.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                        //            rf.DiscountLevel = 4;
                        //        }


                        //    }


                        //}
                    }

                    rf.HallSansDate = new List<HallSansDate>();
                    DataRow[] dr = null;
                    dr = dtDayInHallSans.Select("HallSansId=" + HalllSansList.Rows[i]["HallSansId"].ToString());
                    for (int j = 0; j < dr.Length; j++)
                    {
                        HallSansDate ch = new HallSansDate();
                        ch.Discount = 0;
                        ch.DiscountLevel = -1;
                        ///////////////////////////////////////////////////
                        ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                        ch.ClassName = "HallSansDefault";
                        ch.SansTime = dr[j].ItemArray[2].ToString();
                        ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                        ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                        ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                        ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                        ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                        /////////////////////////////////////////////////////////////////

                        string[] sansTime = dr[j].ItemArray[2].ToString().Split('-');
                        string sanstime1 = sansTime[0];
                        string currentTime = DateTime.Now.ToString("HH:mm");
                        DateTime dt = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                        DateTime dtcurrent = DateTime.Now.Date;
                        int t1 = Int32.Parse(sanstime1.Replace(":", ""));//ژمان شروع
                        int t2 = Int32.Parse(currentTime.Replace(":", ""));//زمان جاری
                        var comp = t1 == t2 ? 0 : (t1 < t2 ? -1 : 1);//-1 زمان شروع>زمان جاری



                        if (Convert.ToBoolean(dr[j].ItemArray[5].ToString()) == false)
                        {
                            ch.ClassName = "HallSansDeactive";
                            ch.Caption = "غیرفعال";
                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            ch.IsActive = false;
                        }


                        if (Function.GetNotNullBooleanValue(dr[j].ItemArray[6].ToString()) == true)
                        {
                            if (dr[j].ItemArray[11].ToString().Length != 0 && Function.GetNotNullBooleanValue(dr[j].ItemArray[11].ToString()) == false && (Admin == true))
                            {
                                ch.ClassName = "TemporaryHallSansBuy"; // //اگر سانس رزرو شده
                                PersianDateTime d = new PersianDateTime((DateTime)dr[j].ItemArray[9]);
                                ch.Caption = "رزرو موقت اقساطی  تا " + d.Month + "/" + d.Day;
                                ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                ch.IsActive = false;
                            }
                            else
                            {
                                ch.ClassName = "HallSansBuy"; // //اگر سانس رزرو شده
                                PersianDateTime d = new PersianDateTime((DateTime)dr[j].ItemArray[9]);
                                ch.Caption = "رزرو شده تا " + d.Month + "/" + d.Day;
                                ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                ch.IsActive = false;
                            }
                        }
                        else
                        if (Function.GetNotNullBooleanValue(dr[j].ItemArray[7].ToString()) == true && ch.ClassName != "HallSansExpire")
                        {


                            ch.ClassName = "HallSansReserve"; // //اگر صندلی رزرو شده
                            ch.Caption = "در حال رزرو";
                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            ch.IsActive = false;

                        }
                        else if ((comp == -1) && (dt.Date == dtcurrent.Date))
                        {
                            ch.ClassName = "HallSansExpire";
                            ch.Caption = "گذشته";
                            ch.Discount = 0;
                            ch.DiscountLevel = -1;
                            ch.IsActive = false;
                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());

                        }
                        else if (dtUserAccess.Rows.Count > 0 && Convert.ToBoolean(dr[j].ItemArray[5].ToString()))  //new Convert.ToBoolean(dr[j].ItemArray[5].ToString()
                        {
                            foreach (DataRow drAccess in dtUserAccess.Rows)
                            {

                                if ((DateTime.Parse(dr[j].ItemArray[1].ToString()) >= DateTime.Parse(drAccess["StartDate"].ToString()) && dt <= DateTime.Parse(drAccess["ExpireDate"].ToString())))
                                {
                                    if (drAccess["NationCode"].ToString() != Nationcode)
                                    {

                                        if ((drAccess["HallsansId"] == DBNull.Value) && (drAccess["DayId"] == DBNull.Value) && (drAccess["Date"] == DBNull.Value))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                        else if ((drAccess["HallsansId"] == DBNull.Value) && (drAccess["DayId"] != DBNull.Value && (drAccess["DayId"].ToString() == dr[j].ItemArray[3].ToString())) && (drAccess["Date"] == DBNull.Value))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                        else if ((drAccess["HallsansId"] == DBNull.Value) && (drAccess["DayId"] != DBNull.Value && (drAccess["DayId"].ToString() == dr[j].ItemArray[3].ToString())) && (drAccess["Date"] != DBNull.Value && (Function.ConvertToShamsi((DateTime)drAccess["Date"]) == Function.ConvertToShamsi((DateTime)dr[j].ItemArray[1]))))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                        else if (((drAccess["HallsansId"] != DBNull.Value) && (drAccess["HallSansId"].ToString() == dr[j].ItemArray[8].ToString())) && (drAccess["DayId"] == DBNull.Value) && (drAccess["Date"] == DBNull.Value))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                        else if (((drAccess["HallsansId"] != DBNull.Value) && (drAccess["HallSansId"].ToString() == dr[j].ItemArray[8].ToString())) && (drAccess["DayId"] != DBNull.Value && (drAccess["DayId"].ToString() == dr[j].ItemArray[3].ToString())) && (drAccess["Date"] == DBNull.Value))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                        else if (((drAccess["HallsansId"] != DBNull.Value) && (drAccess["HallSansId"].ToString() == dr[j].ItemArray[8].ToString())) && (drAccess["DayId"] != DBNull.Value && (drAccess["DayId"].ToString() == dr[j].ItemArray[3].ToString())) && (drAccess["Date"] != DBNull.Value && Function.ConvertToShamsi((DateTime)drAccess["Date"]) == Function.ConvertToShamsi((DateTime)dr[j].ItemArray[1])))
                                        {
                                            ch.ClassName = "HallSansExpire";
                                            ch.Caption = "غیر قابل رزرو";
                                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                            ch.IsActive = false;
                                            break;
                                        }
                                    }
                                    else
                                    {

                                        ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                                        ch.ClassName = "HallSansDefault";
                                        ch.SansTime = dr[j].ItemArray[2].ToString();
                                        ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                                        ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                                        ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                                        ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                                        ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                    }
                                    //}
                                }
                            }



                            //foreach (DataRow AccessUser in dtUserAccess.Rows) //  کل سالن غیر قایل رزرو
                            //{
                            //    if ((!ContainsInUserAccess) && (DateTime.Parse(dr[j].ItemArray[1].ToString()) >= DateTime.Parse(AccessUser["StartDate"].ToString()) && dt <= DateTime.Parse(AccessUser["ExpireDate"].ToString())))

                            //    {
                            //        if ((AccessUser["HallSportInfoId"] == DBNull.Value) || ((AccessUser["HallSportInfoId"].ToString() == dts.Tables[0].Rows[0]["HallSportId"].ToString()) && (AccessUser["HallSansId"] == DBNull.Value)))//کل سالن غیر قایل رزرو
                            //        {
                            //            ch.ClassName = "HallSansExpire";
                            //            ch.Caption = "غیر قابل رزرو";
                            //            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());

                            //            break;
                            //        }
                            //        //TO Do
                            //        else if( ((AccessUser["HallSansId"] == DBNull.Value) &&(AccessUser["DayId"] == DBNull.Value))|| ((AccessUser["HallSansId"] == DBNull.Value) && (AccessUser["DayId"].ToString() == dr[j].ItemArray[3].ToString())) || ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"] == DBNull.Value)))//کل سانس غیر قایل رزرو
                            //        {
                            //            ch.ClassName = "HallSansExpire";
                            //            ch.Caption = "غیر قابل رزرو";
                            //            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //            break;
                            //        }
                            //        else if ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (AccessUser["Date"].ToString() == ""))//یه روز خاص غیر قایل رزرو
                            //        {
                            //            ch.ClassName = "HallSansExpire";
                            //            ch.Caption = "غیر قابل رزرو";
                            //            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //            break;
                            //        }
                            //        else if ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (Function.ConvertToShamsi((DateTime)AccessUser["Date"]) == Function.ConvertToShamsi((DateTime)dr[j].ItemArray[1]))) //تاریخ خاص غیر قابل رزرو
                            //        {
                            //            ch.ClassName = "HallSansExpire";
                            //            ch.Caption = "غیر قابل رزرو";
                            //            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //            break;
                            //        }
                            //        else if ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"] == DBNull.Value) && (AccessUser["Date"] == DBNull.Value))
                            //        {
                            //            ch.ClassName = "HallSansExpire";
                            //            ch.Caption = "غیر قابل رزرو";
                            //            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //            break;
                            //        }

                            //        //else
                            //        //{

                            //        //    ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                            //        //    ch.ClassName = "HallSansDefault";
                            //        //    ch.SansTime = dr[j].ItemArray[2].ToString();
                            //        //    ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                            //        //    ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                            //        //    ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                            //        //    ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                            //        //    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //        //}
                            //    }
                            //    //else
                            //    //{

                            //    //    ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                            //    //    ch.ClassName = "HallSansDefault";
                            //    //    ch.SansTime = dr[j].ItemArray[2].ToString();
                            //    //    ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                            //    //    ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                            //    //    ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                            //    //    ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                            //    //    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            //    //}

                            //}

                        }
                        //else
                        //{

                        //    ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                        //    ch.ClassName = "HallSansDefault";
                        //    ch.SansTime = dr[j].ItemArray[2].ToString();
                        //    ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                        //    ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                        //    ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                        //    ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                        //    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                        //}
                        if (dtDiscount.Rows.Count > 0)
                        {

                            for (int m = 0; m < dtDiscount.Rows.Count; m++)///////////////////
                            {
                                if ((string.IsNullOrEmpty(dtDiscount.Rows[m]["StartDate"].ToString()) || (!string.IsNullOrEmpty(dtDiscount.Rows[m]["StartDate"].ToString()) && dt >= DateTime.Parse(dtDiscount.Rows[m]["StartDate"].ToString()))) && (string.IsNullOrEmpty(dtDiscount.Rows[m]["ExpireDate"].ToString()) || (!string.IsNullOrEmpty(dtDiscount.Rows[m]["ExpireDate"].ToString()) && dt <= DateTime.Parse(dtDiscount.Rows[m]["ExpireDate"].ToString()))))
                                {
                                    if ((string.IsNullOrEmpty(dtDiscount.Rows[m]["disStartDate"].ToString()) || (!string.IsNullOrEmpty(dtDiscount.Rows[m]["disStartDate"].ToString()) && dt >= DateTime.Parse(dtDiscount.Rows[m]["disStartDate"].ToString()))) && (string.IsNullOrEmpty(dtDiscount.Rows[m]["disExpireDate"].ToString()) || (!string.IsNullOrEmpty(dtDiscount.Rows[m]["disExpireDate"].ToString()) && dt <= DateTime.Parse(dtDiscount.Rows[m]["disExpireDate"].ToString()))))
                                    {


                                        if (dtDiscount.Rows[m]["DiscountLevel"].ToString() == "3") //تخفیف روی یک روز خاص از سانس
                                        {
                                            if ((dtDiscount.Rows[m]["HallsansId"].ToString() == dr[j].ItemArray[8].ToString()) && dtDiscount.Rows[m]["DayId"].ToString() == dr[j].ItemArray[3].ToString() && ((string.IsNullOrEmpty(dtDiscount.Rows[m]["datediscount"].ToString()) || dtDiscount.Rows[m]["datediscount"].ToString() == dr[j].ItemArray[1].ToString())))//تخفیف روی یک تاریخ خاص از سانس      
                                            {
                                                if ((ch.IsActive) && (ch.ClassName == "HallSansDefault"))
                                                {
                                                    ch.Caption = "<del>" + double.Parse(dr[j].ItemArray[4].ToString()).ToString("N0") + "</del><span style='direction:rtl;float: right;background-color: red;border-radius: 6px;font-size: 11px;'>" + dtDiscount.Rows[m]["AmountType"].ToString() + "% تخفیف" + "</span>" + (double.Parse(dr[j].ItemArray[4].ToString()) - ((double.Parse(dtDiscount.Rows[m]["AmountType"].ToString()) / 100) * double.Parse(dr[j].ItemArray[4].ToString()))).ToString("N0");
                                                    ch.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                                                    ch.DayId = Int32.Parse(dtDiscount.Rows[m]["DayId"].ToString());
                                                    ch.DiscountLevel = 3;
                                                    break;
                                                }

                                            }
                                            else
                                            {
                                                ch.Discount = 0;
                                                ch.DiscountLevel = -1;

                                            }

                                        }
                                        else if (dtDiscount.Rows[m]["DiscountLevel"].ToString() == "4")

                                        {
                                            if ((string.IsNullOrEmpty(dtDiscount.Rows[m]["HallsansId"].ToString()) || dtDiscount.Rows[m]["HallsansId"].ToString() == dr[j].ItemArray[8].ToString()) && (dtDiscount.Rows[m]["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (string.IsNullOrEmpty(dtDiscount.Rows[m]["datediscount"].ToString()) || (dtDiscount.Rows[m]["datediscount"].ToString() == dr[j].ItemArray[1].ToString())))//تخفیف روی یک تاریخ خاص از سانس      
                                            {
                                                if ((ch.IsActive) && (ch.ClassName == "HallSansDefault"))
                                                {
                                                    ch.Caption = "<del>" + double.Parse(dr[j].ItemArray[4].ToString()).ToString("N0") + "</del><span style='direction:rtl;float: right;background-color: red;border-radius: 6px;font-size: 11px;'> " + dtDiscount.Rows[m]["AmountType"].ToString() + "% تخفیف" + "</span>" + (double.Parse(dr[j].ItemArray[4].ToString()) - ((double.Parse(dtDiscount.Rows[m]["AmountType"].ToString()) / 100) * double.Parse(dr[j].ItemArray[4].ToString()))).ToString("N0"); ch.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                                                    ch.DayId = Int32.Parse(dtDiscount.Rows[m]["DayId"].ToString());
                                                    ch.DiscountLevel = 4;
                                                }
                                                break;
                                            }

                                            else
                                            {
                                                ch.Discount = 0;
                                                ch.DiscountLevel = -1;
                                            }
                                        }

                                    }
                                    //else if ((string.IsNullOrEmpty(dtDiscount.Rows[m]["HallsansId"].ToString())) && (dtDiscount.Rows[m]["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (string.IsNullOrEmpty(dtDiscount.Rows[m]["datediscount"].ToString()) || (dtDiscount.Rows[m]["datediscount"].ToString() == dr[j].ItemArray[1].ToString())) && (dtDiscount.Rows[m]["DiscountLevel"].ToString() == "4"))
                                    //{

                                    //    if (ch.ClassName != "HallSansExpire" && ch.ClassName!= "HallSansDeactive" && ch.ClassName!= "HallSansReserve")
                                    //        ch.Caption = "<del>" + double.Parse(dr[j].ItemArray[4].ToString()).ToString("N0") + "</del><span style='direction:rtl;float: right;background-color: red;border-radius: 6px;font-size: 11px;'> " + dtDiscount.Rows[m]["AmountType"].ToString() + "% تخفیف" + "</span>" + (double.Parse(dr[j].ItemArray[4].ToString()) - ((double.Parse(dtDiscount.Rows[m]["AmountType"].ToString()) / 100) * double.Parse(dr[j].ItemArray[4].ToString()))).ToString("N0");
                                    //    ch.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                                    //    ch.DayId = Int32.Parse(dtDiscount.Rows[m]["DayId"].ToString());
                                    //    ch.DiscountLevel = 4;
                                    //}
                                }
                            }

                        }
                        //else
                        //{


                        //    //ch.HallSansId = Convert.ToInt32(distinctValues.Rows[i]["HallSansId"].ToString());
                        //    //ch.HallSansDateId = Convert.ToInt32(dr[j].ItemArray[0].ToString());

                        //    if ((comp == -1) && (dt.Date == dtcurrent.Date))
                        //    {
                        //        ch.ClassName = "HallSansExpire";
                        //        ch.Caption = "گذشته";

                        //    }

                        //    else
                        //    {
                        //        if (dtUserAccess.Rows.Count > 0)
                        //        {
                        //            foreach (DataRow AccessUser in dtUserAccess.Rows) //  کل سالن غیر قایل رزرو
                        //            {
                        //                if ((!ContainsInUserAccess) && (DateTime.Parse(dr[j].ItemArray[1].ToString()) >= DateTime.Parse(AccessUser["StartDate"].ToString()) && dt <= DateTime.Parse(AccessUser["ExpireDate"].ToString())))

                        //                {
                        //                    if ((AccessUser["HallSportInfoId"] == DBNull.Value) || ((AccessUser["HallSportInfoId"].ToString() == dts.Tables[0].Rows[0]["HallSportId"].ToString()) && (AccessUser["HallSansId"] == DBNull.Value)))//کل سالن غیر قایل رزرو
                        //                    {
                        //                        ch.ClassName = "HallSansExpire";
                        //                        ch.Caption = "غیر قابل رزرو";
                        //                        break;
                        //                    }
                        //                    else if ((AccessUser["HallSansId"] == DBNull.Value) || ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"] == DBNull.Value)))//کل سانس غیر قایل رزرو
                        //                    {
                        //                        ch.ClassName = "HallSansExpire";
                        //                        ch.Caption = "غیر قابل رزرو";
                        //                        break;
                        //                    }
                        //                    else if ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (AccessUser["Date"].ToString() == ""))//یه روز خاص غیر قایل رزرو
                        //                    {
                        //                        ch.ClassName = "HallSansExpire";
                        //                        ch.Caption = "غیر قابل رزرو";
                        //                        break;
                        //                    }
                        //                    else if ((AccessUser["HallSansId"].ToString() == dr[j].ItemArray[8].ToString()) && (AccessUser["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (Function.ConvertToShamsi((DateTime)AccessUser["Date"]) == Function.ConvertToShamsi((DateTime)dr[j].ItemArray[1]))) //تاریخ خاص غیر قابل رزرو
                        //                    {
                        //                        ch.ClassName = "HallSansExpire";
                        //                        ch.Caption = "غیر قابل رزرو";
                        //                        break;
                        //                    }
                        //                    else
                        //                    {

                        //                        ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                        //                        ch.ClassName = "HallSansDefault";
                        //                    }
                        //                }
                        //                else
                        //                {

                        //                    ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                        //                    ch.ClassName = "HallSansDefault";
                        //                }

                        //            }
                        //        }

                        //        else
                        //        {

                        //            ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                        //            ch.ClassName = "HallSansDefault";
                        //        }



                        //    }


                        //for (int m = 0; m < dtDiscount.Rows.Count; m++)///////////////////
                        //{
                        //    if ((dtDiscount.Rows[m]["DiscountLevel"].ToString() == "3") && (dtDiscount.Rows[m]["HallsansId"].ToString() == dr[j].ItemArray[8].ToString()))//تخفیف روی یک روز خاص از سانس
                        //    {

                        //        if ((dtDiscount.Rows[m]["DayId"].ToString() == dr[j].ItemArray[3].ToString()))
                        //        {
                        //            ch.Caption = "<del>" + double.Parse(dr[j].ItemArray[4].ToString()).ToString("N0") + "</del><span style='direction:rtl;float: right;background-color: red;border-radius: 6px;font-size: 11px;'>" + dtDiscount.Rows[m]["AmountType"].ToString() + "% تخفیف" + "</span>" + (double.Parse(dr[j].ItemArray[4].ToString()) - ((double.Parse(dtDiscount.Rows[m]["AmountType"].ToString()) / 100) * double.Parse(dr[j].ItemArray[4].ToString()))).ToString("N0");
                        //            ch.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                        //            ch.DayId = Int32.Parse(dtDiscount.Rows[m]["DayId"].ToString());
                        //            ch.DiscountLevel = 3;
                        //        }
                        //        else
                        //        {
                        //            ch.Discount = 0;
                        //            ch.DiscountLevel = -1;

                        //        }

                        //    }

                        //    else if ((dtDiscount.Rows[m]["DiscountLevel"].ToString() == "4") && (dtDiscount.Rows[m]["HallsansId"].ToString() == distinctValues.Rows[i]["HallSansId"].ToString()) && (dtDiscount.Rows[m]["DayId"].ToString() == dr[j].ItemArray[3].ToString()) && (dtDiscount.Rows[m]["datediscount"].ToString() == dr[j].ItemArray[1].ToString()))//تخفیف روی یک تاریخ خاص از سانس
                        //    {
                        //        ch.Caption = "<del>" + double.Parse(dr[j].ItemArray[4].ToString()).ToString("N0") + "</del><span style='direction:rtl;float: right;background-color: red;border-radius: 6px;font-size: 11px;'> " + dtDiscount.Rows[m]["AmountType"].ToString() + "% تخفیف" + "</span>" + (double.Parse(dr[j].ItemArray[4].ToString()) - ((double.Parse(dtDiscount.Rows[m]["AmountType"].ToString()) / 100) * double.Parse(dr[j].ItemArray[4].ToString()))).ToString("N0");
                        //        ch.Discount = Int32.Parse(dtDiscount.Rows[m]["AmountType"].ToString());
                        //        ch.DayId = Int32.Parse(dtDiscount.Rows[m]["DayId"].ToString());
                        //        ch.DiscountLevel = 4;
                        //    }
                        //    else if (rf.Discount == 0)
                        //    {
                        //        rf.Discount = 0;
                        //        rf.DiscountLevel = -1;
                        //    }


                        //}


                        //}
                        //ch.SansTime = dr[j].ItemArray[2].ToString();
                        //ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                        //ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                        //ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                        //ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                        //ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());

                        rf.HallSansDate.Add(ch);





                    }


                    lradif.Add(rf);




                }


                infoch.ShowDateInfo = new List<Sans>();
                infoch.ShowDateInfo = lradif;
                DataTable dthallinfo = dts.Tables[0];
                infoch.HallName = dthallinfo.Rows[0]["Name"].ToString();
                infoch.HallSportId = Int32.Parse(dthallinfo.Rows[0]["HallSportId"].ToString());
                DataTable dtMethod = dts.Tables[3];

                if (GetInfo(dtMethod, "Type", 63) != 0) //بررسی وجود داشتن رزرو یه صورت جلسه ای
                {
                    infoch.HasSessionReserve = true;

                }
                else
                {
                    infoch.HasSessionReserve = false;


                }
                if (GetInfo(dtMethod, "Type", 64) == 0)//بررسی وجود داشتن رزرو یه صورت دوره ای
                {
                    infoch.HasPeriodicReserve = false;
                }
                else
                {
                    infoch.HasPeriodicReserve = true;
                    List<PeriodicReserveMethod> lstp = new List<PeriodicReserveMethod>();
                    string expression;
                    expression = "Type=64";
                    DataRow[] foundRows;
                    foundRows = dtMethod.Select(expression);
                    for (int i = 0; i < foundRows.Length; i++)
                    {
                        PeriodicReserveMethod rf = new PeriodicReserveMethod();
                        rf.Caption = foundRows[i]["Caption"].ToString();
                        rf.Id = foundRows[i]["Id"].ToString();
                        rf.DateExpirePeriodic = Function.ConvertToShamsi((DateTime)foundRows[i]["ExpireDate"]);
                        lstp.Add(rf);
                    }
                    infoch.PeriodicMethod = lstp;
                }
                if (GetInfo(dtMethod, "Type", 65) == 0)//بررسی وجود داشتن رزرو یه صورت بازه ای
                {
                    infoch.HallRangeReserve = false;
                }
                else
                    infoch.HallRangeReserve = true;
                string mindate = dts.Tables[2].Rows[0]["Date"].ToString();
                int maxrow = dts.Tables[2].Rows.Count - 1;
                string maxdate = dts.Tables[2].Rows[maxrow]["Date"].ToString();
                PersianDateTime minpd = new PersianDateTime(DateTime.Parse(mindate));
                string mindateCaption = minpd.MonthName;
                PersianDateTime maxpd = new PersianDateTime(DateTime.Parse(maxdate));
                string maxdateCaption = maxpd.MonthName;
                if (mindateCaption != maxdateCaption)
                    infoch.DateInfo = mindateCaption + " - " + maxdateCaption + " " + maxpd.Year;
                else
                    infoch.DateInfo = maxdateCaption + " " + maxpd.Year;
                DataView view = new DataView(dtDayInHallSans);
                view.Sort = "price asc";
                view.RowFilter = "IsActive=0 and (IsReservation=0 or IsReservation is null) and (IsBuy=0 or IsBuy is null) ";
                //DataTable distincchairPrice = view.ToTable(true, "ChairTypeId", "ChairTypePrice", "ChairTypeName", "ColorNumber", "IsForSell");

                //List<ListPrice> lp = new List<ListPrice>();

                //if (ChairBuyAdmin == true)
                //{
                //    ListPrice result = new ListPrice();
                //    result.Price = "صندلی های خریداری شده توسط مدیریت";
                //    result.ClassName = "chairBuyAdmin";
                //    lp.Add(result);
                //}


                //foreach (DataRow item in distincchairPrice.Rows)
                //{



                //    ListPrice result = new ListPrice();

                //    if (lp != null)
                //        result = lp.Find(x => x.ClassName == item["ColorNumber"].ToString());


                //    if (result != null)
                //    {
                //        if (Convert.ToBoolean(item["IsForSell"].ToString()))
                //            if (Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false)
                //                result.Price = result.Price + " _ " + item["ChairTypeName"].ToString();
                //            else

                //                result.Price = result.Price + " _ " + Encrypt.SplitMoney(item["ChairTypePrice"].ToString());


                //    }
                //    else
                //    {
                //        result = new ListPrice();
                //        result.ClassName = item["ColorNumber"].ToString();
                //        result.ChairTypeName = item["ChairTypeName"].ToString();

                //        if (Convert.ToBoolean(item["IsForSell"].ToString()))
                //        {
                //            if (Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false)

                //                result.Price = item["ChairTypeName"].ToString();
                //            else
                //                result.Price = Encrypt.SplitMoney(item["ChairTypePrice"].ToString());

                //        }
                //        else
                //        {
                //            if (Admin == true)
                //                result.Price = "غیر قابل دسترس";
                //            else
                //                result.Price = "غیر قابل خرید";

                //        }


                //        lp.Add(result);

                //    }

                //}


                //if (ReserveBelit == true)
                //{
                //    ListPrice result = new ListPrice();
                //    result.ClassName = "chairSelectReserve";
                //    result.ChairTypeName = "";
                //    result.Price = " صندلی انتخابی شما توسط شخص دیگری رزرو شده است و وضعیت ان که شامل خرید توسط شخص یا ازاد شدن می باشد تا 10 دقیقه دیگر مشخص می شود ";

                //    lp.Add(result);

                //}



                //if (BuyBelit == true)
                //{
                //    ListPrice result = new ListPrice();
                //    result.ClassName = "chairSelectBuy";
                //    result.ChairTypeName = "";
                //    result.Price = "صندلی خریداری شما توسط شخص دیگر خریداری شده است";

                //    lp.Add(result);

                //}
                //infoch.Price = new List<ListPrice>();
                //infoch.Price = lp;


                //infoch.BlockImageName = dtBlock.Rows[0]["BlockImage"].ToString();

                // }
            }
        }
        return infoch;
    }


    [WebMethod(EnableSession = true)]
    public InfoHallSansDateForAdmin GetHallSportForAdmin(int Id, int Step, string intputStartDate = "", string intputEnddate = "")
    {


        DataSet dts = null;
        InfoHallSansDateForAdmin infoch = new InfoHallSansDateForAdmin();
        infoch.IsOk = false;
        dts = HallSansDate.GeListHallSansDateForAdmin(Id, Step, new object[] { "iStartDate", intputStartDate != "" ? Function.ConvertToMiladi(intputStartDate) : null, "iEndDate", intputEnddate != "" ? Function.ConvertToMiladi(intputEnddate) : null });
        if (dts.Tables[0] != null && dts.Tables[0].Rows.Count > 0)
        {

            infoch.IsOk = true;
            infoch.StartDate = Function.ConvertToShamsi(DateTime.Parse(dts.Tables[0].Rows[0]["StartDate"].ToString()));
            infoch.EndDate = Function.ConvertToShamsi(DateTime.Parse(dts.Tables[0].Rows[0]["EndDate"].ToString()));

            if (dts.Tables.Count > 0)
            {
                if (intputStartDate != "" && intputEnddate != "") //تاریخ شروع و پایان وارد شده باید در بازه ی سانس قرار داشته باشند
                {
                    DateTime s = DateTime.Parse(dts.Tables[0].Rows[0]["StartDate"].ToString());
                    DateTime e = DateTime.Parse(dts.Tables[0].Rows[0]["EndDate"].ToString());
                    DateTime miladiintputStartDate = (DateTime)Function.ConvertToMiladi(intputStartDate);
                    DateTime miladiintputEnddate = (DateTime)Function.ConvertToMiladi(intputEnddate);
                    if (!((miladiintputStartDate >= s && miladiintputStartDate <= e) && (miladiintputEnddate >= miladiintputStartDate && (miladiintputEnddate >= s && miladiintputEnddate <= e))))
                    {
                        infoch.IsOk = false;
                        return infoch;
                    }


                }



                DataTable HalllSansList = dts.Tables[1];//لیست سانس ها

                DataTable dtDayInHallSans = dts.Tables[2]; //لیست روزها


                if (HalllSansList.Rows.Count > 0 && dtDayInHallSans.Rows.Count > 0)
                {

                    List<Sans> lradif = new List<Sans>();


                    for (int i = 0; i < HalllSansList.Rows.Count; i++)
                    {
                        Sans rf = new Sans();
                        rf.Name = HalllSansList.Rows[i]["SansTime"].ToString();
                        rf.Caption = "";// HalllSansList.Rows[i]["SansCaption"].ToString();
                        rf.HallsansId = Int32.Parse(HalllSansList.Rows[i]["HallSansId"].ToString());
                        rf.HallSansDate = new List<HallSansDate>();
                        DataRow[] dr = null;
                        dr = dtDayInHallSans.Select("HallSansId=" + HalllSansList.Rows[i]["HallSansId"].ToString());
                        for (int j = 0; j < dr.Length; j++)
                        {
                            HallSansDate ch = new HallSansDate();
                            ch.Discount = 0;
                            ch.DiscountLevel = -1;
                            ///////////////////////////////////////////////////
                            ch.Caption = Convert.ToInt64(dr[j].ItemArray[4]).ToString("N0");
                            ch.ClassName = "HallSansDefault";
                            ch.SansTime = dr[j].ItemArray[2].ToString();
                            ch.IsActive = Convert.ToBoolean(dr[j].ItemArray[5].ToString());
                            ch.Date = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                            ch.ShamsiDate = Function.ConvertToShamsi(Convert.ToDateTime(dr[j].ItemArray[1].ToString()));
                            ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[4].ToString());
                            ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                            /////////////////////////////////////////////////////////////////

                            string[] sansTime = dr[j].ItemArray[2].ToString().Split('-');
                            string sanstime1 = sansTime[0];
                            string currentTime = DateTime.Now.ToString("HH:mm");
                            DateTime dt = Convert.ToDateTime(dr[j].ItemArray[1].ToString());
                            DateTime dtcurrent = DateTime.Now.Date;
                            int t1 = Int32.Parse(sanstime1.Replace(":", ""));//ژمان شروع
                            int t2 = Int32.Parse(currentTime.Replace(":", ""));//زمان جاری
                            var comp = t1 == t2 ? 0 : (t1 < t2 ? -1 : 1);//-1 زمان شروع>زمان جاری



                            if (Convert.ToBoolean(dr[j].ItemArray[5].ToString()) == false)
                            {
                                ch.ClassName = "HallSansDeactive";
                                ch.Caption = "";
                                ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                ch.IsActive = false;
                            }

                            else

                            if (Function.GetNotNullBooleanValue(dr[j].ItemArray[6].ToString()) == true)
                            {
                                if (dr[j].ItemArray[18].ToString().Length != 0 && Function.GetNotNullBooleanValue(dr[j].ItemArray[18].ToString()) == false)
                                {
                                    ch.ClassName = "TemporaryHallSansBuy"; // //اگر سانس رزرو شده
                                    PersianDateTime EndDate = new PersianDateTime((DateTime)dr[j].ItemArray[17]);
                                    PersianDateTime StartDate = new PersianDateTime((DateTime)dr[j].ItemArray[16]);
                                    ch.Caption = @"<div style='display: inline-block' class='col-md-12'><div>" + dr[j].ItemArray[11].ToString() + "</div><div> " + dr[j].ItemArray[12].ToString() + "</div><div>" + StartDate.Year + "/" + StartDate.Month + "/" + StartDate.Day + "</div><div>" + EndDate.Year + "/" + EndDate.Month + "/" + EndDate.Day + "</div> <div>" + dr[j].ItemArray[13].ToString() + "</div></div>";//"رزرو شده تا " + d.Month + "/" + d.Day;
                                    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                    ch.IsActive = false;
                                }
                                else
                                {

                                    ch.ClassName = "HallSansBuy"; // //اگر سانس رزرو شده
                                    PersianDateTime EndDate = new PersianDateTime((DateTime)dr[j].ItemArray[17]);
                                    PersianDateTime StartDate = new PersianDateTime((DateTime)dr[j].ItemArray[16]);
                                    ch.Caption = @"<div style='display: inline-block' class='col-md-12'><div>" + dr[j].ItemArray[11].ToString() + "</div><div> " + dr[j].ItemArray[12].ToString() + "</div><div>" + StartDate.Year + "/" + StartDate.Month + "/" + StartDate.Day + "</div><div>" + EndDate.Year + "/" + EndDate.Month + "/" + EndDate.Day + "</div> <div>" + dr[j].ItemArray[13].ToString() + "</div></div>";//"رزرو شده تا " + d.Month + "/" + d.Day;
                                    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                    ch.IsActive = false;
                                }

                            }
                            else
                            if (Function.GetNotNullBooleanValue(dr[j].ItemArray[7].ToString()) == true && ch.ClassName != "HallSansExpire")
                            {


                                ch.ClassName = "HallSansReserve"; // //اگر صندلی رزرو شده
                                ch.Caption = "در حال رزرو";
                                ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());
                                ch.IsActive = false;

                            }
                            //else if ((comp == -1) && (dt.Date == dtcurrent.Date))
                            //{
                            //    ch.ClassName = "HallSansExpire";
                            //    ch.Caption = "گذشته";
                            //    ch.Discount = 0;
                            //    ch.DiscountLevel = -1;
                            //    ch.IsActive = false;
                            //    ch.DayId = Convert.ToInt32(dr[j].ItemArray[3].ToString());

                            //}

                            rf.HallSansDate.Add(ch);

                        }

                        lradif.Add(rf);

                    }

                    infoch.ShowDateInfo = new List<Sans>();
                    infoch.ShowDateInfo = lradif;
                    DataTable dthallinfo = dts.Tables[0];
                    infoch.HallName = dthallinfo.Rows[0]["Name"].ToString();
                    infoch.HallSportId = Int32.Parse(dthallinfo.Rows[0]["HallSportId"].ToString());
                    //DataTable dtMethod = dts.Tables[3];



                    string mindate = dts.Tables[2].Rows[0]["Date"].ToString();
                    int maxrow = dts.Tables[2].Rows.Count - 1;
                    string maxdate = dts.Tables[2].Rows[maxrow]["Date"].ToString();
                    PersianDateTime minpd = new PersianDateTime(DateTime.Parse(mindate));
                    string mindateCaption = minpd.MonthName;
                    PersianDateTime maxpd = new PersianDateTime(DateTime.Parse(maxdate));
                    string maxdateCaption = maxpd.MonthName;
                    if (mindateCaption != maxdateCaption)
                        infoch.DateInfo = mindateCaption + " - " + maxdateCaption + " " + maxpd.Year;
                    else
                        infoch.DateInfo = maxdateCaption + " " + maxpd.Year;
                    DataView view = new DataView(dtDayInHallSans);
                    view.Sort = "price asc";
                    view.RowFilter = "IsActive=0 and (IsReservation=0 or IsReservation is null) and (IsBuy=0 or IsBuy is null) ";

                }
            }
            return infoch;
        }
        else
            return infoch;
    }




    private Int32 GetInfo(DataTable dtMethod, string SelectFiled, Int16 valueName)
    {

        var query =
              from r in dtMethod.AsEnumerable()
              where r.Field<byte>("Type") == (valueName)
              select r.Field<byte>(SelectFiled);

        var Result = 0;
        int.TryParse(query.FirstOrDefault().ToString(), out Result);
        return Int32.Parse(Result.ToString());

    }
    private Int32 GetValue(DataTable dtMethod, string ValueFiled, Int16 valueName)
    {

        var query =
              from r in dtMethod.AsEnumerable()
              where r.Field<byte>("Type") == (valueName)
              select r.Field<int>(ValueFiled);

        var Result = 0;
        int.TryParse(query.FirstOrDefault().ToString(), out Result);
        return Int32.Parse(Result.ToString());

    }

    [WebMethod(EnableSession = true)]
    public string GetLawInfo(int HallId)
    {
        string result = "";
        if (HttpContext.Current.Session["Admin"] == null)
        {
            result = Portal.HallSansDate.GetLawInfo(HallId);

        }
        return result;


    }

    [WebMethod(EnableSession = true)]
    public HallSansDateInfoByRange TS00003(string StartDate, string EndDate, string DayList, int HallId, int HallSansId)

    {
        HallSansDateInfoByRange result = new HallSansDateInfoByRange();
        List<HallSansDate> HallSansDateList = new List<HallSansDate>();
        int? UserId = null;
        if (HttpContext.Current.Session["Admin"] != null)
            UserId = Int32.Parse(HttpContext.Current.Session["Admin"].ToString());
        else if (HttpContext.Current.Session["UserId"] != null)
        {
            string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
            UserId = Int32.Parse(info[0]);

        }


        string Msg = "";
        DateTime sdate = (DateTime)Function.ConvertToMiladi(StartDate);
        DateTime edate = (DateTime)Function.ConvertToMiladi(EndDate);
        DataSet ds = Portal.HallSansDate.GetClientListHallSansDateForRange(sdate, edate, DayList, HallId, HallSansId, UserId, ref Msg);
        result.Msg = Msg;
        if (Msg.Length == 0)
        {
            DataTable dt = ds.Tables[0];
            if (dt != null)
            {

                foreach (DataRow dtrow in dt.Rows)
                {
                    HallSansDate hsd = new HallSansDate();
                    hsd.HallSansDateId = int.Parse(dtrow["HallSansDateId"].ToString());
                    hsd.ShamsiDate = Function.ConvertToShamsi((DateTime)dtrow["Date"]);
                    hsd.SansTime = dtrow["SansTime"].ToString();
                    hsd.Price = Int64.Parse(dtrow["Price"].ToString()).ToString("N0");
                    hsd.IsActive = bool.Parse(dtrow["IsActive"].ToString());
                    hsd.DayId = int.Parse(dtrow["DayId"].ToString());
                    hsd.IsBuy = (dtrow["IsBuy"].ToString().Length > 0 && dtrow["IsBuy"] != null) ? bool.Parse(dtrow["IsBuy"].ToString()) : false;
                    hsd.IsReservation = (dtrow["IsBuy"].ToString().Length > 0 && dtrow["IsReservation"] != null) ? bool.Parse(dtrow["IsReservation"].ToString()) : false;
                    HallSansDateList.Add(hsd);
                }
            }
            result.HallSansDate = HallSansDateList;
            result.Price = Int64.Parse(ds.Tables[1].Rows[0]["TotalPrice"].ToString()).ToString("N0");
            result.PriceType = ds.Tables[1].Rows[0]["PriceType"].ToString();
            result.HallSansDateList = ds.Tables[1].Rows[0]["HallSansDateList"].ToString();
        }
        return result;



    }



    #endregion

    [WebMethod(EnableSession = true)]
    public HallSansDateInfoByPeriodic TS00004(string StartDate, string Id, int HallId, int HallSansId)

    {
        HallSansDateInfoByPeriodic result = new HallSansDateInfoByPeriodic();
        int? UserId = null;
        if (HttpContext.Current.Session["Admin"] != null)
            UserId = Int32.Parse(HttpContext.Current.Session["Admin"].ToString());
        else if (HttpContext.Current.Session["UserId"] != null)
        {
            string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
            //  UserId = Int32.Parse(HttpContext.Current.Session["UserId"].ToString());
            UserId = Int32.Parse(info[0]);
        }
        string Msg = null;
        DateTime sdate = (DateTime)Function.ConvertToMiladi(StartDate);
        //DateTime edate = (DateTime)Function.ConvertToMiladi(EndDate);
        DataTable dt = Portal.HallSansDate.GetClientListHallSansDateForPeriodic(sdate, Id, HallId, HallSansId, UserId, ref Msg);

        result.Msg = Msg;
        if ((Msg.Length == 0) && (Int32.Parse(dt.Rows[0]["CountDay"].ToString()) != 0))
        {
            result.Count = dt.Rows[0]["CountDay"].ToString();
            result.Price = Int64.Parse(dt.Rows[0]["TotalPrice"].ToString()).ToString("N0");
            result.HallSansDateList = dt.Rows[0]["HallSansDateList"].ToString();

        }
        else
        {
            result.Count = "0";
            result.Price = "0";
            result.HallSansDateList = "";

        }

        return result;



    }

    //protected  bool IsBewteenTwoDates(this DateTime dt, DateTime start, DateTime end)
    //{
    //    return dt >= start && dt <= end;
    //}

    protected string GetIPAddress()
    {
        System.Web.HttpContext context = System.Web.HttpContext.Current;
        string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipAddress))
        {
            string[] addresses = ipAddress.Split(',');
            if (addresses.Length != 0)
            {
                return addresses[0];
            }
        }

        return context.Request.ServerVariables["REMOTE_ADDR"];
    }





    #region save


    #region Check Code Takhfif
    [WebMethod(EnableSession = true)]
    public resualtDiscount TS00055(int HallId, int HallSansId, string Code, bool Admin, List<string> HallSansDates, string StartDate, int CountSession)
    {

        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;



        string Msg = null;
        string HallSansDateList = "";
        HallSansDateList = "<r>";
        if (HallSansDates.Count > 0)
        {
            string[] lstHallSansDate = HallSansDates[0].Split(',');


            foreach (var item in lstHallSansDate)
            {
                HallSansDateList += "<it><id>" + item + "</id></it>";
            }
        }
        HallSansDateList += "</r>";
        //int? UserId = null;
        //if (HttpContext.Current.Session["Admin"] != null)
        //    UserId = Function.GetIntegerValue(Session["Admin"].ToString());
        //else if(HttpContext.Current.Session["UserId"] != null)
        //    UserId = Function.GetIntegerValue(Session["UserId"].ToString());

        DataTable dt = new DataTable();
        int? UserId = null;
        string NationCode = "";
        if (Session["UserId"] != null)
        {
            string[] info = Session["UserId"].ToString().Split('~');
            UserId = Int32.Parse(info[0]);
            NationCode = info[1];
        }
        dt = Portal.Hall.CkeckDiscount(HallSansDateList, Code, HallId, HallSansId, Function.ConvertToMiladi(StartDate), CountSession, ref Msg, Function.GetIntegerValue(Session["Admin"]), UserId, new object[] { "NationCode", NationCode });


        resualtDiscount res = new resualtDiscount();
        res.ErrorMessage = Msg;
        if (dt.Rows.Count > 0)
            if (dt.Rows[0]["PriceWithDescount"].ToString() != "")
                res.Price = Convert.ToInt32(dt.Rows[0]["PriceWithDescount"].ToString());

        return res;


    }

    #endregion Check Code Takhfif




    [WebMethod(EnableSession = true)]

    // public resualtSave TS00002(IEnumerable<ReserveMethodItem> BasketItem, string Name, string LastName, string Mobile, string NationalCode, string Email, byte BuyStatusForMe, Int16? PaymentType, string Captcha, int? PaymentId, Int16 PrintType, bool Admin, string DiscountCode, string InstallPaymentInfo, string CreditPaymentDescription, bool InstallPaymentInfoRowCompelete)
    public resualtSave TS00002(int ReserveMethod, string StartDate, int CountSession, int HallSansId, int HallId, int HallSportId, int DayId, string Name, string LastName, string Mobile, string NationalCode, string Email, byte BuyStatusForMe, Int16? PaymentType, string Captcha, int? PaymentId, Int16 PrintType, String EndDate, int PeriodicId, string PeriodicStartDate, List<int> HallSnasSelected, bool Admin, string DiscountCode, string InstallPaymentInfo, string CreditPaymentDescription, bool InstallPaymentInfoRowCompelete)
    {

        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;
        resualtSave resualt = new resualtSave();
        try
        {
            if (string.IsNullOrEmpty(NationalCode) || string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(Mobile) || string.IsNullOrEmpty(Mobile))
            {
                throw (new Exception("پر کردن اطلاعات ستاره دار الزامی می باشد"));
            }


            if (!System.Text.RegularExpressions.Regex.IsMatch(Mobile, @"09[0-9]{9}") || Mobile.Length != 11)
                throw (new Exception("فرمت موبایل صحیح نمی باشد"));

            if (Captcha.ToLower() != Session["captcha"].ToString().ToLower())
                throw (new Exception("تصویر امنیتی  را صحیح وارد کنید"));

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(InstallPaymentInfo);
            XmlNodeList elemList = doc.GetElementsByTagName("CheckDate");

            for (int i = 0; i < elemList.Count; i++)
            {
                // Console.WriteLine(elemList[i].InnerXml);
                if (elemList[i].InnerXml.ToString().Length == 10)
                {
                    string checkDate = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(Function.ConvertToMiladi(elemList[i].InnerXml.ToString()))).Days.ToString();
                    if (Int32.Parse(checkDate) > 0 && !InstallPaymentInfoRowCompelete)
                    {
                        throw (new Exception("تاریخ چک معتبر نمی باشد."));
                    }
                }
            }
            if (InstallPaymentInfo == "<root></root>")
                InstallPaymentInfo = null;
            string SansDate = "<r>";
            foreach (var item in HallSnasSelected)
            {
                SansDate += "<it><id>" + item + "</id></it>";
            }
            SansDate += "</r>";

            string Ip = GetIPAddress();

            string Message = null;
            DataRow dt = null;
            if (Admin == true)
            {
                dt = HallSansDate.InsertHallSansDateAdmin(ReserveMethod, (DateTime)Function.ConvertToMiladi(StartDate), CountSession, HallSansId, HallId, HallSportId, DayId, PeriodicId, Ip, "", Name, LastName, Mobile, NationalCode, Email, BuyStatusForMe, Function.GetIntegerValue(HttpContext.Current.Session["Admin"]), PaymentId, Convert.ToInt16(PaymentType), SansDate, Function.ConvertToMiladi(EndDate), DiscountCode, InstallPaymentInfo, CreditPaymentDescription, ref Message);

            }
            else
            {
                PaymentType = 1;
                int? UserId = null;
                if (HttpContext.Current.Session["UserId"] != null)
                {

                    string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
                    UserId = Int32.Parse(info[0]);
                }
                //Function.GetIntegerValue(HttpContext.Current.Session["UserId"])
                dt = HallSansDate.InsertHallSansDateold(ReserveMethod, (DateTime)Function.ConvertToMiladi(StartDate), CountSession, HallSansId, HallId, HallSportId, DayId, PeriodicId, Ip, "", Name, LastName, Mobile, NationalCode, Email, BuyStatusForMe, UserId, PaymentId, SansDate, Function.ConvertToMiladi(EndDate), DiscountCode, InstallPaymentInfo, ref Message);
            }
            if (!string.IsNullOrEmpty(Message))
                throw (new Exception(Message));

            if (dt != null)
                OnlinePayment(dt, resualt, (Int16)PaymentType);

            if (Message != "")
                throw (new Exception(Message));


        }
        catch (Exception ex)
        {

            resualt.Message = ex.Message;

        }

    
        return resualt;

    }




    [WebMethod(EnableSession = true)]
    public resultInstallPayment TSCheckInstallPayment(string Nationcode, int HallId, int HallSansId, int HallSportId, int HallSansDay, string HallSansDateparam, string Price)
    {
        double dPrice = double.Parse(Price.Replace(",", ""));
        resultInstallPayment result = new resultInstallPayment();
        DataRow dt = HallSansDate.GeClientListInstallpayment(Nationcode, HallId, HallSansId, HallSportId, HallSansDay, (DateTime)Function.ConvertToMiladi(HallSansDateparam));
        if (dt["Allow"].ToString() == "1")
        {
            float InstallmentPaymentPercent = float.Parse(dt["InstallmentPaymentPercent"].ToString());
            var onlinePrice = dPrice - (Math.Ceiling((dPrice * InstallmentPaymentPercent) / 100));
            var IntallmentPaymentPrice = dPrice - onlinePrice;
            result.OnlinePaymentPrice = onlinePrice.ToString("N0");
            result.InstallmentPaymentPrice = IntallmentPaymentPrice.ToString("N0");
            result.InstallPaymentCount = Int16.Parse(dt["InstallPaymentCount"].ToString());
            result.Allow = dt["Allow"].ToString() == "1" ? true : false;

        }
        return result;



    }


    //public class SessionReserveMethod
    //{
    //    public int MinSession { get; set; }
    //    public int MaxSession { get; set; }

    //}
    public class PeriodicReserveMethod
    {

        public string Caption { get; set; }
        public string Id { get; set; }
        public string DateExpirePeriodic { get; set; }

    }

    public class ReserveMethodItem
    {

        public int ReserveMethod { get; set; }
        public string StartDate { get; set; }
        public int CountSession { get; set; }
        public int HallSansId { get; set; }
        public int HallId { get; set; }
        public int HallSportId { get; set; }

        public int DayId { get; set; }
        public int Periodic { get; set; }
        public string EndDate { get; set; }
        public string HallSansDate { get; set; }

    }

    public class Sans
    {
        public string Name { get; set; }//عنوان سانس //sansTime in HallSans
        public string Caption { get; set; } //عنوان نمایش سانس
        public int HallsansId { get; set; }
        public int Discount { get; set; }
        public int DiscountLevel { get; set; }
        public List<HallSansDate> HallSansDate { get; set; }

    }
    public class HallSansDateInfoByRange
    {
        public string Msg { get; set; }
        public string Price { get; set; }
        public string PriceType { get; set; }
        public List<HallSansDate> HallSansDate { get; set; }
        public string HallSansDateList { get; set; }

    }
    public class HallSansDateInfoByPeriodic
    {
        public string Msg { get; set; }
        public string Price { get; set; }
        public string Count { get; set; }
        public string HallSansDateList { get; set; }

    }

    public class InfoHallSansDate
    {

        public string HallName { get; set; }
        public string DateInfo { get; set; }
        public int HallSportId { get; set; }
        public bool HasSessionReserve { get; set; }
        public bool HasPeriodicReserve { get; set; }
        public bool HallRangeReserve { get; set; }
        public int DiscountLevel { get; set; }
        public int DiscountValue { get; set; }
        public List<Sans> ShowDateInfo { get; set; }
        public List<PeriodicReserveMethod> PeriodicMethod { get; set; }

    }

    public class InfoHallSansDateForAdmin
    {

        public bool IsOk { get; set; }
        public string HallName { get; set; }
        public string DateInfo { get; set; }
        public int HallSportId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<Sans> ShowDateInfo { get; set; }


    }


    #endregion




    #region Check Code Takhfif
    [WebMethod(EnableSession = true)]
    public resualtDiscount TS0005(int EventId, int EventDayId, int BlockId
        , string Code
        , bool Admin
    , List<int> Chair, int? PriceId, int? Count, bool BuyType
        )
    {

        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;

        if (BuyType == true)
            if (PriceId == null || Count == null)
                throw (new Exception("پر کردن اطلاعات ستاره دار الزامی می باشد"));

        string Msg = null;

        string chairSeat = "";
        if (BuyType == false)
        {
            chairSeat = "<r>";
            foreach (var item in Chair)
            {
                chairSeat += "<it><id>" + item + "</id></it>";
            }
            chairSeat += "</r>";

        }
        DataTable dt = new DataTable();

        dt = Portal.Event.CkeckDiscount(Count, BuyType, PriceId, chairSeat, Code, EventId, EventDayId, BlockId, ref Msg, Function.GetIntegerValue(Session["Admin"]));

        resualtDiscount res = new resualtDiscount();
        res.ErrorMessage = Msg;
        if (dt.Rows.Count > 0)
            if (dt.Rows[0]["PriceWithDescount"].ToString() != "")
                res.Price = Convert.ToInt32(dt.Rows[0]["PriceWithDescount"].ToString());

        return res;


    }

    #endregion Check Code Takhfif


    [WebMethod(EnableSession = true)]
    public LoginUserInfo GetLoginUserInfo()
    {
        if (HttpContext.Current.Session["UserId"] != null)
        {
            string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
            //string UserId = HttpContext.Current.Session["UserId"].ToString();
            string UserId = info[0];
            DataTable dt = Portal.CustomerDetail.SelectRowByUserId(Int32.Parse(UserId));
            LoginUserInfo res = new LoginUserInfo();
            res.Name = dt.Rows[0]["Name"].ToString();
            res.LastName = dt.Rows[0]["LastName"].ToString();
            res.Mobile = dt.Rows[0]["Mobile"].ToString();
            res.NationalCode = dt.Rows[0]["NationalCode"].ToString();
            res.Email = dt.Rows[0]["Email"].ToString();
            return res;
        }
        else
            return null;

    }

    public class LoginUserInfo
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string NationalCode { get; set; }
        public string Email { get; set; }
    }

    //[WebMethod(EnableSession = true)]
    //public  void UpdateCaptchaText()
    //{
    //    var GuID = Guid.NewGuid().ToString().Substring(0, 6);

    //    while (GuID == Guid.Empty.ToString())
    //        GuID = Guid.NewGuid().ToString().Substring(0, 6);

    //    HttpContext.Current.Session["captcha"] = GuID;

    //}

}
