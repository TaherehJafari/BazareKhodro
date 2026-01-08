using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Configuration;
using System.Globalization;

public partial class Module_ReserveBelit_V2 : System.Web.UI.UserControl
{

    bool? ShowSingleBlock = false;
    private static DataTable DateFormat; 
    private static DataRow[] dtDateFormat;
    private int? EventIDForPayment=null;
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (Page.MasterPageFile.Contains("Temp192Master"))
            {

                divNationCode.Visible = false;
                hfShowCodeMeli.Value = "0";
            }

            if (Session["Admin"] != null && Request.QueryString["Admin"] == null)
            {
                Response.Redirect("~/Concert/" + EventId.ToString() + "?Admin=1", false);
            }

            if (Request.QueryString["Admin"] != null)
            {
                if (Session["Admin"] == null)
                {


                    Response.Redirect("~/Admin/Login.aspx", false);
                }
                else
                {
                    btnAdmin.Visible = true;


                    btnAdmin.PostBackUrl = "/Admin/Concert/EventManage.aspx";
                    hfAdmin.Value = true.ToString();
                }
            }
            else
            {
                hfAdmin.Value = false.ToString();
                divPrintWay.Visible = false;
            }
            DataTable MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
            DataRow[] dtMobileFormat = MobileFormat.Select("Value1=True");
            if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
            {
                hfInternationalNumber.Value = "0";
                plcCountryCode.Visible = false;
            }
            else
            {
                hfInternationalNumber.Value = "0";
                plcCountryCode.Visible = false;
                //hfInternationalNumber.Value = "1";
                //plcCountryCode.Visible = true;
                //Module_CountryPhoneNumberPrefix CountryPhoneNumberPrefix = (Module_CountryPhoneNumberPrefix)Page.LoadControl("~/Module/CountryPhoneNumberPrefix.ascx");
                //TextBox txt = TxtMobile;
                //CountryPhoneNumberPrefix.txtCountryPhoneName = txt; ;
                //CountryPhoneNumberPrefix.DataBind();
                //plcCountryCode.Controls.Add(CountryPhoneNumberPrefix);
            }

            int Id = EventId;

            ImageBanerConcert.FkId = Id;
            ImageBanerConcert.DataBind();
            if (Session["UserId"] != null)
                hfUserId.Value = Session["UserId"].ToString();
            if (!IsPostBack)
            {
                HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                MyCookie.Expires = DateTime.Now.AddHours(1);
                Response.Cookies.Add(MyCookie);

                int? IdEvent = EventDayId;
                if (Session["Admin"] != null && Request.QueryString["Admin"] == null && IdEvent != null)
                {
                    Response.Redirect("~/Concert/" + EventId.ToString() + "/" + IdEvent + "?Admin=1", false);
                }

                string Msg = null;
                DataSet ds = Portal.Event.SelectAll(Id, IdEvent, ref Msg, Function.GetIntegerValue(Session["Admin"]));
                if (Msg == "")
                {



                    hfEvent.Value = EventId.ToString();
                    DataTable dtEvent = ds.Tables[0];
                    DataTable dtSans = ds.Tables[1];
                    DataTable dtCategory = ds.Tables[2];
                    lblCategory.Text = dtCategory.Rows[0]["Title"].ToString();
                    hfculture.Value = System.Globalization.CultureInfo.CurrentCulture.Name;
                    if (IdEvent == null)
                    {
                        if (dtSans.Rows.Count > 0)
                            if (dtSans.Rows.Count == 1)
                                Response.Redirect(GetRouteUrl("Concert", new { Event = EventId.ToString(), Evd = dtSans.Rows[0]["EventDayId"] }));
                    }



                    if (dtEvent.Rows.Count > 0)
                    {
                        ShowSingleBlock = Function.GetBooleanValue(dtEvent.Rows[0]["ShowSingleBlock"].ToString());

                        hrfEvent.NavigateUrl = "/Concert/" + Id;
                        hfShowPrice.Value = dtEvent.Rows[0]["ShowPrice"].ToString();
                        hfSingleOrGroupInfo.Value = dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString();
                        hfHasTax.Value = Function.GetBooleanValue(dtEvent.Rows[0]["HasTaxation"].ToString()).ToString();
                        hfTax.Value = float.Parse(dtEvent.Rows[0]["Tax"].ToString()).ToString();
                        Page.Title = dtEvent.Rows[0]["EventName"].ToString();
                        Page.MetaKeywords = dtEvent.Rows[0]["EventName"].ToString();
                        lblMaxCountTicket.Text = string.Format(Resources.Resource.MaxCountTicketDes, dtEvent.Rows[0]["MaxCountTicket"].ToString());
                        Page.MetaDescription = dtEvent.Rows[0]["EventName"].ToString();

                        lblEventName.Text = dtEvent.Rows[0]["EventName"].ToString();
                        if (bool.Parse(dtEvent.Rows[0]["HasCustomePayment"].ToString()))
                            EventIDForPayment = EventId;
                        else
                            EventIDForPayment = null;

                        if (Request.QueryString["Admin"] != null)
                        {
                            if (Convert.ToBoolean(dtEvent.Rows[0]["CheckManager"].ToString()))
                            {

                                DataTable dt= Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", null,new object[] { "ActiveForManage", true });
                                //if (bool.Parse(dtEvent.Rows[0]["IsUseOtherPayment"].ToString() )) //همه روش پرداختی 
                                //{
                                    //if (!bool.Parse(dtEvent.Rows[0]["IsBuyWithOrder"].ToString() ))//خرید به صورت ثبت سفارش فعال نیست
                                    //    foreach (DataRow dr in dt.Rows)
                                    //    {
                                    //        if (dr["Value"].ToString() == "5") //پرداخت به صورت ثبت سفارش
                                    //            dr.Delete();
                                    //    }

                                //}
                                //else
                                //{
                                //    if (bool.Parse(dtEvent.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال است و بقیه غیر فعال
                                //        foreach (DataRow dr in dt.Rows)
                                //        {
                                //            if (dr["Value"].ToString()!= "5") //پرداخت به صورت ثبت سفارش
                                //                dr.Delete();
                                //        }

                                //}
                                                               
                                rdPeymentType.DataSource = dt;
                                rdPeymentType.DataValueField = "Value";
                                rdPeymentType.DataTextField = "Name";
                                rdPeymentType.DataBind();
                               // rdPeymentType.SelectedValue = "2";  
                                 rdPeymentType.SelectedValue = "1";
                                PlcDiscount.Visible = true;
                            }
                            else
                            {

                                rdPeymentType.DataSource = Portal.BuyAccessForSeller.SelectAll(Convert.ToInt32(Session["Admin"]), Id, null);
                                rdPeymentType.DataValueField = "Value";
                                rdPeymentType.DataTextField = "Name";
                                rdPeymentType.DataBind();
                                rdPeymentType.SelectedIndex = 0;



                            }
                        }
                        else// سمت کاربر
                        {
                            
                            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                            if (bool.Parse(dtEvent.Rows[0]["IsUseOtherPayment"].ToString()))//همه روش پرداختی 
                            {
                                if (!bool.Parse(dtEvent.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال نیست
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        if (dr["Value"].ToString() == "5") //پرداخت به صورت ثبت سفارش
                                            dr.Delete();
                                    }

                                if(bool.Parse(dtEvent.Rows[0]["HasCustomePayment"].ToString()))
                                {
                                    dt = Event.SelectCustomePayment(EventId);

                                }

                            }
                            else
                            {
                                if (bool.Parse(dtEvent.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال است و بقیه غیر فعال
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        if (dr["Value"].ToString() != "5") //پرداخت به صورت ثبت سفارش
                                            dr.Delete();
                                    }
                               

                            }

                            //if(!bool.Parse( dtEvent.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال نیست
                            //       foreach (DataRow dr in dt.Rows)
                            //       {
                            //           if (dr["Value"].ToString() == "5") //پرداخت به صورت ثبت سفارش
                            //               dr.Delete();
                            //       }
                            dt.AcceptChanges();
                            rdPeymentType.DataSource = dt;
                            rdPeymentType.DataValueField = "Value";
                            rdPeymentType.DataTextField = "Name";
                            rdPeymentType.DataBind();
                            //rdPeymentType.Items[0].Selected = true;
                            if (dt.Rows.Count == 1 && dt.Rows[0]["Value"].ToString() == "4")
                                rdPeymentType.SelectedValue = "4";
                            else if (dt.Rows.Count == 1 && dt.Rows[0]["Value"].ToString() == "5")
                                rdPeymentType.SelectedValue = "5";
                            else
                                rdPeymentType.SelectedValue = "1";
                            var k = (from r in dt.Rows.OfType<DataRow>() where r["Value"].ToString() == "4" select r).FirstOrDefault();
                            if (k != null) 
                            {
                                if (dt.Rows.Count == 1)
                                {
                                    divReserveTime.Visible = false;
                                    divReserveByFish.Visible = true;
                                    //PlcPayment.Visible = true;
                                    PlcPayment.Style.Add("display", "block");
                                }
                                else
                                {
                                    divReserveTime.Visible = true;
                                    divReserveByFish.Visible = true;
                                    //PlcPayment.Visible = true;
                                    PlcPayment.Style.Add("display", "block");

                                }
                                    
                            }
                            else
                            {
                                if (rdPeymentType.SelectedValue == "5")// ثبت سفارش
                                {
                                    //PlcPayment.Visible = true;
                                    PlcPayment.Style.Add("display", "block");
                                    divReserveByFish.Visible = true;
                                    divReserveTime.Visible = false;
                                }
                                else
                                {
                                   divReserveTime.Visible = true;
                                    //  PlcPayment.Visible = false;
                                    PlcPayment.Style.Add("display", "none");
                                    divReserveByFish.Visible = false;
                                }
                            }
                                //{
                                //    PlcPayment.Visible = true;
                                //    DataTable dtpayment = Payment.SelectBank(Convert.ToInt32(rdPeymentType.SelectedValue),4);
                                //    if (dtpayment != null)
                                //    {
                                //        drpPayment.DataSource = dtpayment;
                                //        drpPayment.DataValueField = "Id";
                                //        drpPayment.DataTextField = "Text";
                                //        drpPayment.DataBind();

                                //    }

                                //}
                                //else
                                //    PlcPayment.Visible = false;



                            }


                        if (rdPeymentType.SelectedValue == "1")
                            divBank.Style.Add("display", "block");
                        else
                            divBank.Style.Add("display", "none");



                        lblEventName.Text = dtEvent.Rows[0]["EventName"].ToString();
                        HfHallId.Value = dtEvent.Rows[0]["HallId"].ToString();
                        hrfEvent.Text = dtEvent.Rows[0]["EventName"].ToString();
                        ImageConcert.ImageUrl = dtEvent.Rows[0]["Image"].ToString() != "" ? "~/Upload/Image/Small/" + dtEvent.Rows[0]["Image"].ToString() : "~/Themes/Admintheme/Image/concert-default.jpg";
                        HfPrice.Value = dtEvent.Rows[0]["Price"].ToString();
                        hfCount.Value = dtEvent.Rows[0]["CountValue"].ToString();


                        lblDescription.Text = dtEvent.Rows[0]["EventDes"].ToString();

                    }
                    else
                        Response.Redirect("~\\");




                    PlcError.Visible = false;
                    PlcData.Visible = true;
                    if (dtSans.Rows.Count > 0)
                    {
                        DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
                        dtDateFormat = DateFormat.Select("Value1=True");

                        DataTable dtPrice = ds.Tables[3];


                        RpPrice.DataSource = dtPrice;
                        RpPrice.DataBind();

                        if (!bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
                        {
                            PlcData.Visible = true;
                            plcLogin.Visible = false;
                            BasketTicket.Visible = true;
                            divBlock.Visible = true;



                        }
                        else if (bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//فقط کاربر لاگین کرده
                        {
                            if (Session["UserId"] != null)
                            {
                                PlcData.Visible = true;
                                plcLogin.Visible = false;
                                BasketTicket.Visible = true;
                                divBlock.Visible = true;
                                if (hfSingleOrGroupInfo.Value.ToLower() == "false")
                                    divSelectUser.Visible = true;
                                else
                                    divSelectUser.Visible = false;

                            }
                            else if (Session["Admin"] != null)
                            {
                                plcLogin.Visible = false;
                                PlcData.Visible = true;
                                BasketTicket.Visible = true;
                                divBlock.Visible = true;
                                divSelectUser.Visible = false;

                            }
                            else
                            {
                                plcLogin.Visible = true;
                                PlcData.Visible = false;
                                BasketTicket.Visible = false;
                                divBlock.Visible = false;
                                divSelectUser.Visible = false;

                            }
                        }




                        if (IdEvent == null)
                        {
                            plcTicket.Visible = false;
                            if (HfHallId.Value != "")
                            {
                                DataTable dtHall = ds.Tables[4];

                                BindHall(dtHall);
                            }
                            Eventday.Style.Add("display", "inline");
                            lblDescription.Visible = true;
                            DataTable dt = new DataTable();
                            dt = Portal.EventDayParent.SelectAllEvent(IdEvent, EventId);
                            if (dt.Rows.Count == 0)
                            {
                                DataRow row = dt.NewRow();
                                row["Title"] = "لیست برنامه ها";
                                dt.Rows.Add(row);
                                RpCategory.DataSource = dt;
                                RpCategory.DataBind();
                                Repeater RpEventDay = (Repeater)RpCategory.Items[0].FindControl("RpEventDay");
                                RpEventDay.DataSource = dtSans;
                                RpEventDay.DataBind();
                            }
                            else
                            {
                                RpCategory.DataSource = dt;
                                RpCategory.DataBind();

                                foreach (RepeaterItem itemEquipment in RpCategory.Items)
                                {
                                    Repeater RpEventDay = (Repeater)itemEquipment.FindControl("RpEventDay");
                                    HiddenField hiddenField = (HiddenField)itemEquipment.FindControl("hfValueValue");
                                    DataTable st = dtSans.Clone();
                                    DataRow[] dr = dtSans.Select("CategoryId=" + hiddenField.Value);

                                    RpEventDay.DataSource = GetDataTable(dr, st);
                                    RpEventDay.DataBind();
                                }

                            }
                        }
                        else

                        {
                            plcPrice.Visible = true;

                            Salon.Visible = true;
                            lblDescription.Visible = false;

                            ShowHallMap(Convert.ToInt32(EventDayId), dtEvent);
                            PlcBlock.Visible = true;
                            LblEventDayTitle.Text = dtSans.Rows[0]["EventDayName"].ToString();
                            hfOneChairRestrictions.Value = dtSans.Rows[0]["OneChairRestrictions"].ToString();

                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                            perDate.separatorChar = '/';
                            perDate.displyFormat = "dn;dd;MM;YY";
                            DateTime date = Convert.ToDateTime(dtSans.Rows[0]["EventDayDate"]);

                            string sDate = "";
                            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                            {
                                sDate = perDate.getPersianDate(date);
                                sDate = sDate.Replace("فرودرین", "فروردین");

                                LblEventDayTitle.Text = LblEventDayTitle.Text + " " + sDate +Resources.Resource.Time+ " : " + dtSans.Rows[0]["EventDayStartTime"].ToString();
                            }
                            else
                            {
                                sDate = date.ToString("dddd", CultureInfo.InvariantCulture) + " , " + date.ToString("dd", CultureInfo.InvariantCulture) + "  " + date.ToString("MMMM", CultureInfo.InvariantCulture);
                                LblEventDayTitle.Text = LblEventDayTitle.Text + " : " + date.ToString("dddd", CultureInfo.InvariantCulture) + " , " + date.ToString("dd", CultureInfo.InvariantCulture) + "  " + date.ToString("MMMM", CultureInfo.InvariantCulture) + Resources.Resource.Time + " : " + dtSans.Rows[0]["EventDayStartTime"].ToString();

                            }
                            lblTime.Text = dtSans.Rows[0]["EventDayStartTime"].ToString();
                            lblTime1.Text = lblTime.Text;


                           string dateTime = DateTime.ParseExact(lblTime.Text, "H:mm",
                           CultureInfo.InvariantCulture).AddHours(-1).ToString("HH:mm");
                           lblTimeEnter.Text = dateTime;
                            //    lblEventDayTitle1.Text= date.ToString("dd").ToString();

                            Page.MetaKeywords += "," + LblEventDayTitle.Text;
                            lblDate.Text = sDate;
                            //perDate.getPersianDate(date);
                            lbldate1.Text = lblDate.Text;
                            Page.MetaDescription += Resources.Resource.Date+ " " + LblEventDayTitle.Text;


                        }
                        //captcha
                        var GuID = Guid.NewGuid().ToString().Substring(0, 6);



                        HttpContext.Current.Session["captcha"] = GuID;

                        //Img_Captcha.ImageUrl = "~/GenerateCaptcha.ashx";
                        Img_Captcha.Src = "~/GenerateCaptcha.ashx";
                        //captcha

                        //list Bank
                        if (rdPeymentType.SelectedValue == "1")
                            BindPayment();
                    }







                }
                else
                    throw (new Exception(Msg));


            }

            //else
            //    Response.Redirect("~\\");

            //else
            //    Response.Redirect("~\\");
        }
        catch (Exception ex)
        {
            PlcError.Visible = true;
            LbLError.Text = ex.Message;
            Salon.Visible = false;
        }

    }


    private DataTable GetDataTable(DataRow[] Dr, DataTable Dt)
    {


        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }

    public void BindHall(DataTable dtHall)
    {

        if (dtHall.Rows.Count > 0)
        {

            hfHallIsLessChair.Value = dtHall.Rows[0]["HallIsLessChair"].ToString();

            if (Request.QueryString["Admin"] != null)
            {
                if (Session["Admin"] != null)
                {
                    if (EventDayId != null)//با انتخاب سانس به این صفحه آمده
                    {
                        if (Convert.ToBoolean(dtHall.Rows[0]["HallIsLessChair"].ToString()))//اگر سالن بدون صندلی باشد
                        {
                            divPrintWay.Visible = true;
                        }
                        else
                            divPrintWay.Visible = false;
                    }
                }
            }

            if (Convert.ToBoolean(dtHall.Rows[0]["HallIsLessChair"].ToString()))
                plcTicket.Visible = false;

            Page.MetaKeywords = Page.MetaKeywords + "," + dtHall.Rows[0]["Name"].ToString();

            Page.MetaDescription = Page.MetaDescription + " در " + dtHall.Rows[0]["Name"].ToString();
            lblHallName.Text = dtHall.Rows[0]["Name"].ToString();
            LblProvince.Text = dtHall.Rows[0]["ProvinceName"].ToString();
            lblAddress.Text = dtHall.Rows[0]["Address"].ToString();
            HfHallId.Value = dtHall.Rows[0]["HallId"].ToString();

            if (!string.IsNullOrEmpty(dtHall.Rows[0]["HallMap"].ToString()))
            {
                Framegoogle.Visible = true;
                ltGoogle.Text = dtHall.Rows[0]["HallMap"].ToString();
            }
            if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
            {
                lblPriceTicket.Text = Resources.Resource.Price + "(" + HfPrice.Value + ")";
                divSelectLessChair.Visible = true;
                if (drpTicketCount.Items.Count == 0)
                    for (int i = 1; i <= Convert.ToInt32(hfCount.Value); i++)
                    {
                        drpTicketCount.Items.Add(new ListItem(i.ToString(), i.ToString()));

                    }

            }
        }
    }
    public void BindPayment()
    {

        #region Bindbank
        string TypeProject = ConfigurationManager.AppSettings["Type"].ToString();
        DataTable dtbank = Payment.SelectBank(1, new object[] { "TypeProject", TypeProject, "EventId" , EventIDForPayment });
        if (dtbank.Rows.Count > 0)
        {
            for (int i = 0; i < dtbank.Rows.Count; i++)
            {
                rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "/Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }
        #endregion

    }


    protected void ShowHallMap(int edId, DataTable dtEvent)
    {
        DataSet dt = EventDayBlock.SelectRowBlock(edId, Function.GetIntegerValue(Session["Admin"]));

        DataTable dtImageMap = dt.Tables[0];

        BindHall(dtImageMap);
        DataTable dtBlock = dt.Tables[1];

        DataTable dtPrice = dt.Tables[2];
        if (dtPrice.Rows.Count > 0 && dtBlock.Rows.Count > 0)
        {

            int Type = 1;
            DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlit", true);

            if (dtsetting != null)
                if (dtsetting.Rows.Count > 0)
                    Type = Convert.ToInt32(dtsetting.Rows[0]["Value"].ToString());


            if (Type == 1)
            {
                ltBlockPrice.Visible = false;
                int j = 0;
                foreach (RepeaterItem item in RpPrice.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        var id = (HiddenField)item.FindControl("hfId");

                        DataRow[] dr = dtPrice.Select("ChairTypeId=" + id.Value);

                        if (dr.Count() != 0)
                        {
                            DataTable dtb = dtPrice.Clone();


                            dtb = GetDataTable(dr, dtb);

                            var LblPrice = (Label)item.FindControl("lblPrice");
                            if (dtb.Rows[0]["AmountType"].ToString() != "")
                            {
                                var lblDiscountPrice = (Label)item.FindControl("lblDiscountPrice");
                                var hfChairTypePrice = (HiddenField)item.FindControl("hfChairTypePrice");
                                lblDiscountPrice.Text = ":" + Encrypt.SplitMoney((Convert.ToInt32(hfChairTypePrice.Value) - ((Convert.ToDouble(dtb.Rows[0]["AmountType"].ToString()) / 100) * Convert.ToInt32(hfChairTypePrice.Value))).ToString()) + "<div style='color: white;background-color:#fb3449;border-radius: 5pc;text-align: center;font-size: 14px;'>" + dtb.Rows[0]["AmountType"].ToString() + " %تخفیف<div>";

                                LblPrice.Text = "<del style='color:red'>" + Encrypt.SplitMoney(hfChairTypePrice.Value) + "</del>";

                            }


                            string value = "";
                            //if (j == 0)
                            //    value = "Silver";
                            //else if (j == 1)
                            //    value = "Gold";
                            //else
                            //    value = "VIP";
                            //  j++;

                            //comment for Temp192
                            //for (int i = 0; i < dr.Length; i++)
                            //{
                            //    DataRow[] drblock = dtBlock.Select("BlockId=" + dtb.Rows[i]["BlockId"]);
                            //    if (drblock.Length > 0)
                            //        value += drblock[0].ItemArray[0] + " " + drblock[0].ItemArray[1];
                            //    //+ "(" + dtb.Rows[i]["Count"] + ")"
                            //    if (i != dr.Length - 1)
                            //        value += ", ";
                            //}


                            var lbldes = (Label)item.FindControl("LblDescription");


                            lbldes.Text = "<td>" + value + "</td>";
                        }
                        else
                        {
                            item.Visible = false;
                        }


                    }




                }
                Control HeaderTemplate = RpPrice.Controls[0].Controls[0];
                var LblEventDayId = (Label)HeaderTemplate.FindControl("LblEventDayId");
                LblEventDayId.Text = "<th>"+Resources.Resource.Place+"</th>";
              
                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp192Master")
                    LblEventDayId.Visible = false;
                else
                    LblEventDayId.Visible = true;
            }
            if (Type == 2 && Convert.ToBoolean(hfShowPrice.Value) == true)
            {
                RpPrice.Visible = false;

                string BlockPric = "";
                foreach (DataRow item in dtBlock.Rows)
                {

                    DataRow[] dr = dtPrice.Select("BlockId=" + item["BlockID"].ToString());

                    if (dr != null)
                    {
                        int Max = dr.Max(r => (int)r[3]);
                        int Min = dr.Min(r => (int)r[3]);

                        BlockPric = BlockPric + "<div class='main-jaygah col-md-12 col-sm-12 col-xs-12 noPad' ><div class='title-jaygah col-md-4 col-sm-4 col-xs-4'>" + Resources.Resource.Place +" : "+ item["Position"].ToString() + " " + item["BlockName"].ToString() + "</div><div class='content-jaygah col-md-8 col-sm-8 col-xs-8'>" + ((Max == Min) ? Resources.Resource.Price +" : "+ Encrypt.SplitMoney(Max.ToString()) : Resources.Resource.Priceof + Encrypt.SplitMoney(Min.ToString()) + Resources.Resource.UpTo + Encrypt.SplitMoney(Max.ToString())) + " " + HfPrice.Value + "</div></div>";

                    }
                }
                ltBlockPrice.Text = BlockPric;
                Control HeaderTemplate = RpPrice.Controls[0].Controls[0];
                var LblEventDayId = (Label)HeaderTemplate.FindControl("LblEventDayId");
                LblEventDayId.Text = "<th>"+Resources.Resource.Place+"</th>";
                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp192Master")
                    LblEventDayId.Visible = false;
                else
                    LblEventDayId.Visible = true;
            }






        }


        if (dtImageMap.Rows.Count > 0)
        {

            if (Session["Admin"] == null)
            {
                if (Function.GetNotNullBooleanValue(dtImageMap.Rows[0]["ShowDiscount"].ToString()))
                {
                    PlcDiscount.Visible = true;
                }
                else
                    PlcDiscount.Visible = false;
            }


            if (Session["Admin"] == null)
                if (Function.GetNotNullBooleanValue(dtImageMap.Rows[0]["ReducedAmountWithDiscount"].ToString()))
                {
                    divBank.Visible = false;
                    rdPeymentType.SelectedValue = "3";
                    //PlcPayment.Visible = false;
                    PlcPayment.Style.Add("display", "none");
                }


            DataView view = new DataView(dtBlock);
            DataTable distinctValues = view.ToTable(true, "BlockId", "BlockName", "Position", "Enable");

            //tak block

            if (distinctValues.Rows.Count == 1 && (ShowSingleBlock == true))
            {
                if (Function.GetNotNullBooleanValue(distinctValues.Rows[0]["Enable"]))
                {
                    hfSingleblock.Value = true.ToString();
                    if ((!(bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))) || (Session["Admin"] != null))//برای عموم

                    {

                        if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                        {

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChairLess", " GetRecordsLessChair(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);
                            
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetRecords(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);
                        }

                    }
                    else
                    {
                        if (Session["UserId"] != null)
                        {
                            if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                            {

                                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChairLess", "                     GetRecordsLessChair(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetRecords(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);
                               
                            }
                        }


                    }





                    
                }
            }
            else
            {
                //tak block
                if (!string.IsNullOrEmpty(dtImageMap.Rows[0]["HallImageMap"].ToString()))
                {
                    imgHallMapImage.Visible = true;

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(dtImageMap.Rows[0]["HallImageMap"].ToString());

                    DataTable dtsettingImg = Setting.SelectRow(58, ConfigurationManager.AppSettings["Master"].ToString(), "Image");

                    XmlNodeList itemNodesimg = doc.SelectNodes("//root/item/Img");
                    string img = itemNodesimg[0].FirstChild.Value;
                    imgHallMapImage.ImageUrl = "~/Upload/Concert/HallMap/" + img;
                    if (dtsettingImg.Rows.Count > 0)
                    {
                        imgHallMapImage.Height = int.Parse(dtsettingImg.Rows[0]["ImageLargeH"].ToString());
                        imgHallMapImage.Width = int.Parse(dtsettingImg.Rows[0]["ImageLargeW"].ToString());
                    }
                    literalArea.Text = "<map id=\"imagemap1\"  name=\"imagemap1\">";
                    XmlNodeList itemNodes = doc.SelectNodes("//root/item/Pr/d");
                    string Shap = "";

                    foreach (XmlNode itemNode in itemNodes)
                    {
                        XmlNode BlockIdNode = itemNode.SelectSingleNode("BlockId");
                        XmlNode ShapeNode = itemNode.SelectSingleNode("Shape");
                        XmlNode CoordNode = itemNode.SelectSingleNode("Coord");

                        DataRow[] dr = dtBlock.Select("BlockId=" + BlockIdNode.FirstChild.Value);



                        if (ShapeNode.FirstChild.Value == "0")
                            Shap = "poly";
                        else if (ShapeNode.FirstChild.Value == "1")
                            Shap = "rect";
                        else
                            Shap = "circle";
                        literalArea.Text += "<area  class=\"point\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                        if (dr.Length > 0)
                        {

                            string Nameblock = dr[0].ItemArray[0].ToString() + "(" + dr[0].ItemArray[1].ToString() + ")";
                            if (Convert.ToBoolean(dr[0].ItemArray[2].ToString()))
                            {
                                var drprice = dtPrice.Select("edbId=" + dr[0].ItemArray[3]).OrderBy(d => d[3]);

                                string Price = "";
                                foreach (DataRow item in drprice)
                                {
                                    Price += Resources.Resource.Chair + item[1].ToString() + (Function.GetBooleanValue(hfShowPrice.Value) == true ? Encrypt.SplitMoney(item[3].ToString()) : "") + HfPrice.Value + "( "+Resources.Resource.StockCount + " :" + item[0].ToString() + ")" + "\r\n";
                                }

                                if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                                    literalArea.Text += "  onclick=\" GetRecordsLessChair(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this)\" title=\"" + Nameblock + "\r\n" + Price + "\" ";

                                else

                                    literalArea.Text += " data-toggle=\"modal\" data-target=\"#myModal\" onclick=\" GetRecords(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this,'')\" title=\"" + Nameblock + "\r\n" + Price + "\" ";
                            }
                            else
                                literalArea.Text += Server.HtmlDecode("onclick=\"alert('"+Resources.Resource.NoPlaceAvailable + "')\"  title=\"" + Nameblock + "\r\n" + " "+Resources.Resource.NotAvailable + "\" ");
                        }
                        else
                            literalArea.Text += "onclick=\"alert('"+ Resources.Resource.NoPlaceAvailable + "')\" title=\"" + " "+Resources.Resource.NotAvailable + "\" ";
                        literalArea.Text += "/>";

                    }
                    literalArea.Text += "</map>";
                }
                else
                {
                    string im = "";
                    foreach (DataRow item in dtBlock.Rows)
                    {

                        //System.Web.UI.WebControls.Image img=new System.Web.UI.WebControls.Image();
                        //img.ImageUrl= "~/Upload/Concert/Block/"+item["BlockImage"];
                        string Nameblock = item["BlockName"] + "(" + item["Position"] + ")";
                        //if (Convert.ToBoolean(item["Enable"]))
                        //{
                        DataRow[] drprice = dtPrice.Select("BlockId=" + item["BlockId"]);

                        string Price = "";
                        foreach (DataRow itemp in drprice)
                        {
                            Price += Resources.Resource.Chair+" " + itemp[1].ToString() + Encrypt.SplitMoney(itemp[3].ToString()) + HfPrice.Value + "( "+ Resources.Resource.StockCount + " :" + itemp[0].ToString() + ")" + "\r\n";
                        }
                        if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                            im = " <img   onclick=\"GetRecordsLessChair(" + item["BlockId"] + "," + edId + ",this)\"   title=\"" + Nameblock + "\r\n" + Price + "\" alt=\"" + Nameblock + "\r\n" + Price + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";

                        else
                            im = " <img  data-toggle=\"modal\" data-target=\"#myModal\" onclick=\"GetRecords(" + item["BlockId"] + "," + edId + ",this)\"   title=\"" + Nameblock + "\r\n" + Price + "\" alt=\"" + Nameblock + "\r\n" + Price + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";
                        // literalArea.Text += " data-toggle=\"modal\" data-target=\"#myModal\" onclick=\" GetRecords(" + BlockIdNode.FirstChild.Value + ',' + BlockIdNode.Name + ")\" title=\"" + Nameblock + "\r\n" + Price + "\" ";
                        //}
                        //else
                        //    im = " <img title=\"" + Nameblock + "\" alt=\"" + Nameblock + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";

                        //  im = " <img alt=\"موجود نیست \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";

                        //img.ToolTip = " موجود نیست";
                        // literalArea.Text += Server.HtmlDecode("onclick=\"alert('جایگاه موجود نیست')\"  title=\"" + Nameblock + "\r\n" + " موجود نیست" + "\" ");


                        literalArea.Text += im;

                    }

                }
            }
        }
    }





    protected void RpEventDay_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        string msg = "";
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {

            Button bt = (Button)e.Item.FindControl("Btn");
            Label lbl = (Label)e.Item.FindControl("lblDesc");

            if (Session["Admin"] == null)
            {
                //if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false)
                //{
                //    bt.Enabled = false;
                //    bt.Text = "سانس مورد نظر فعال نمی باشد";
                //}
                if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    bt.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        bt.Text = msg;
                    else
                        bt.Text = Resources.Resource.TheSansIsNotActive;
                }
                else if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (!string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    bt.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        bt.Text = msg;
                    else
                        bt.Text = Resources.Resource.EndOfTicketSales;
                }

                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsSoldOut"]) == true)
                {
                    bt.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        bt.Text = msg;
                    else
                        bt.Text = Resources.Resource.TicketsSold;
                }

                msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                if (msg.Length > 1)
                    bt.Text = msg;
                else
                    bt.Text = "خرید اینترنتی بلیت";
            }


            //پنج‌شنبه 27 مهر 
            lbl.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayName"].ToString() + " , ";
            string sDate = "";
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                perDate.separatorChar = '/';
                perDate.displyFormat = "dn;dd;MM;YY";
                sDate = perDate.getPersianDate(Convert.ToDateTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"].ToString()));
                sDate = sDate.Replace("فرودرین", "فروردین");
            }
            else
                sDate = ((DateTime)((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"]).ToString("dddd", CultureInfo.InvariantCulture) + " , " + ((DateTime)((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"]).ToString("dd", CultureInfo.InvariantCulture) + "  " + ((DateTime)((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"]).ToString("MMM", CultureInfo.InvariantCulture);



            lbl.Text = lbl.Text + sDate + " ساعت: " + (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayStartTime"].ToString());

            if (HfHallId.Value == "")
                lbl.Text = lbl.Text + "(" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Name"].ToString() + ")";

        }
    }
    protected void RpEventDay_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Ebuy")
        {


            if (Session["Admin"] != null && Request.QueryString["Admin"] == null)
            {
                Response.Redirect("~/Concert/" + EventId.ToString() + "/" + e.CommandArgument + "?Admin=1", false);
            }
            else
                Response.Redirect("/Concert/" + EventId.ToString() + "/" + e.CommandArgument);

        }
    }


    public int EventId { get; set; }
    public int? EventDayId { get; set; }



    protected void btnDelete_Click(object sender, EventArgs e)
    {

        if (Function.GetBooleanValue(hfSingleblock.Value) == true)
        {
            Eventday.Style.Add("display", "inline");
            lblDescription.Visible = true;
        }

    }


    //protected void rdPeymentType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rdPeymentType.SelectedValue == "1")
    //    {
    //        divBank.Visible = true;
    //        BindPayment();
    //        divBank.Style.Add("display", "block");

    //    }
    //    else
    //        divBank.Style.Add("display", "none");

    //}
}