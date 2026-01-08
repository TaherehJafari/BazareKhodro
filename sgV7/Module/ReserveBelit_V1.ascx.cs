using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


public partial class Module_ReserveBelit_V1 : System.Web.UI.UserControl
{

    bool? ShowSingleBlock = false;
    private int? EventIDForPayment = null;

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Confirm();", true);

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
                    divbuNotEnter.Visible = true;
                    btnAdmin.PostBackUrl = "/Admin/Concert/EventManage.aspx";
                    hfAdmin.Value = true.ToString();
                    if (EventDayId != null)//با انتخاب سانس به این صفحه آمده
                    {

                        if (Hall.CheckForHallIsLessChair(new object[] { "EventDayId", EventDayId }))//اگر سالن بدون صندلی باشد
                        {
                            divPrintWay.Visible = true;
                        }
                        else
                            divPrintWay.Visible = false;

                    }
                    divDecscriptionforCreditpayment.Visible = true;
                }
            }
            else
            {
                hfAdmin.Value = false.ToString();
                divPrintWay.Visible = false;
                divDecscriptionforCreditpayment.Visible = false;
            }
            if (Session["UserId"] != null)
            {
                hfUserId.Value = Session["UserId"].ToString();
                LoadUserInfo();

            }

            int Id = EventId;

            ImageBanerConcert.FkId = Id;
            ImageBanerConcert.DataBind();

            if (!IsPostBack)
            {
                //if (ConfigurationManager.AppSettings["master"].ToString() == "Temp233Master")
                //{

                //    plcKartDiscount.Visible = true;
                //    PlcDiscount.Visible = false;
                //}
                //if (chuseKart.Checked)
                //{
                //    plcKartDiscount.Visible = true;
                //    PlcDiscount.Visible = false;
                //}
                //else
                //{
                //    plcKartDiscount.Visible = false;
                //    PlcDiscount.Visible = true;
                //}
                //2025
                //HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                //MyCookie.Expires = DateTime.Now.AddHours(1);
                //Response.Cookies.Add(MyCookie);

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

                    if (dtEvent.Rows.Count > 0)
                    {
                        hfculture.Value = System.Globalization.CultureInfo.CurrentCulture.Name;
                        hrfEvent.NavigateUrl = "/Concert/" + Id;
                        hfShowPrice.Value = dtEvent.Rows[0]["ShowPrice"].ToString();
                        hfSingleOrGroupInfo.Value = dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString();
                        ShowSingleBlock = Function.GetBooleanValue(dtEvent.Rows[0]["ShowSingleBlock"].ToString());
                        hfHasTax.Value = Function.GetBooleanValue(dtEvent.Rows[0]["HasTaxation"].ToString()).ToString();
                        hfHasDicountByCountTicket.Value = Function.GetBooleanValue(dtEvent.Rows[0]["HasDicountByCountTicket"].ToString()).ToString();
                        hfTax.Value = float.Parse(dtEvent.Rows[0]["Tax"].ToString()).ToString();
                        hfIpForPos.Value = dtEvent.Rows[0]["IpForPos"].ToString();
                        Page.Title = dtEvent.Rows[0]["EventName"].ToString();
                        Page.MetaKeywords = dtEvent.Rows[0]["EventName"].ToString();
                        if (bool.Parse(dtEvent.Rows[0]["HasCustomePayment"].ToString()))
                            EventIDForPayment = EventId;
                        else
                            EventIDForPayment = null;
                        Page.MetaDescription = dtEvent.Rows[0]["EventName"].ToString();

                        if (bool.Parse(dtEvent.Rows[0]["GetChildrenCount"].ToString()))
                            divCountChild.Visible = true;
                        else
                            divCountChild.Visible = false;
                        if (dtEvent.Rows[0]["HowToDisplay"].ToString() == "5")//برنامه برای پخش آنلاین فیلم است
                        {
                            Salon.Visible = false;
                            //for (int i = 1; i < drpTicketCount.Items.Count; i++)
                            //{
                            //    drpTicketCount.Items.RemoveAt(i);
                            //}
                            // drpTicketCount.Enabled = false;
                            //drpTicketCount.Style("")
                        }
                        else
                            Salon.Visible = true;

                        if (Request.QueryString["Admin"] != null)
                        {
                            //درصورتی 
                            if (dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false")
                                divPrintWay.Visible = true;
                            else
                                divPrintWay.Visible = false;

                            if (Convert.ToBoolean(dtEvent.Rows[0]["CheckManager"].ToString()))
                            {


                                rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", null, new object[] { "ActiveForManage", true });
                                rdPeymentType.DataValueField = "Value";
                                rdPeymentType.DataTextField = "Name";
                                rdPeymentType.DataBind();
                                rdPeymentType.SelectedValue = "2";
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
                        }//سمت کاربر
                        else
                        {
                            if (Session["UserId"] != null)
                            {
                                lblWalletAccount.Text = "موجودی کیف پول شما :" + WalletOp.GetBalance(Int32.Parse(Session["UserId"].ToString().Split('~')[0])).ToString("N0") + " ریال";
                            }
                            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                            if (bool.Parse(dtEvent.Rows[0]["IsUseOtherPayment"].ToString()))//همه روش پرداختی 
                            {
                                if (!bool.Parse(dtEvent.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال نیست
                                    foreach (DataRow dr in dt.Rows)
                                    {
                                        if (dr["Value"].ToString() == "5") //پرداخت به صورت ثبت سفارش
                                            dr.Delete();
                                    }

                                if (bool.Parse(dtEvent.Rows[0]["HasCustomePayment"].ToString()))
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

                            dt.AcceptChanges();
                            rdPeymentType.DataSource = dt;
                            rdPeymentType.DataValueField = "Value";
                            rdPeymentType.DataTextField = "Name";
                            rdPeymentType.DataBind();

                            if (rdPeymentType.Items.FindByValue("5") != null)
                            {
                                rdPeymentType.Items.FindByValue("5").Selected = true;
                            }
                            else if (rdPeymentType.Items.Count == 1 && rdPeymentType.Items.FindByValue("1") != null)
                            {
                                rdPeymentType.Items.FindByValue("1").Selected = true;

                                PlcPayment.Style.Add("display", "none");
                            }
                            else
                            {
                                PlcPayment.Style.Add("display", "block");
                                rdPeymentType.Items[0].Selected = true;
                            }
                            var k = (from r in dt.Rows.OfType<DataRow>() where r["Value"].ToString() == "4" select r).FirstOrDefault();
                            if (k != null)
                            {
                                if (dt.Rows.Count == 1)
                                {
                                    divReserveTime.Visible = false;
                                    divReserveByFish.Visible = true;
                                    PlcPayment.Style.Add("display", "block");
                                }
                                else
                                {
                                    divReserveTime.Visible = true;
                                    divReserveByFish.Visible = true;
                                    PlcPayment.Style.Add("display", "block");

                                }

                            }
                            else
                            {
                                if (rdPeymentType.SelectedValue == "5")// ثبت سفارش
                                {

                                    PlcPayment.Style.Add("display", "block");
                                    divReserveByFish.Visible = true;
                                    divReserveTime.Visible = false;
                                }
                                else
                                {
                                    divReserveTime.Visible = false;
                                    if (rdPeymentType.Items.Count > 0)
                                        PlcPayment.Style.Add("display", "block");
                                    else
                                        PlcPayment.Style.Add("display", "none");
                                    divReserveByFish.Visible = false;
                                }
                            }





                            // DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                            // rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                            // rdPeymentType.DataValueField = "Value";
                            // rdPeymentType.DataTextField = "Name";
                            // rdPeymentType.DataBind();
                            // rdPeymentType.SelectedValue = "1";
                            // //PlcPayment.Visible = true;
                            //// PlcPayment.Visible = false;
                            //PlcPayment.Style.Add("display", "none");

                        }


                        if (rdPeymentType.SelectedValue == "1")
                            divBank.Style.Add("display", "block");
                        else
                            divBank.Style.Add("display", "none");



                        LblEventName.Text = dtEvent.Rows[0]["EventName"].ToString();
                        HfHallId.Value = dtEvent.Rows[0]["HallId"].ToString();
                        hrfEvent.Text = dtEvent.Rows[0]["EventName"].ToString();

                        HfPrice.Value = dtEvent.Rows[0]["Price"].ToString();
                        hfCount.Value = dtEvent.Rows[0]["CountValue"].ToString();
                        lblDescription.Text = dtEvent.Rows[0]["EventDes"].ToString();
                        #region ForHomayeSaadatDelijan
                        if (Int32.Parse(HfHallId.Value) != 2110)
                            divCountTicket.Attributes.Add("style", "display:block");
                        else
                            divCountTicket.Attributes.Add("style", "display:none");
                        #endregion

                    }
                    else
                        Response.Redirect("~\\");

                    PlcError.Visible = false;
                    PlcData.Visible = true;
                    if (dtSans.Rows.Count > 0)
                    {


                        DataTable dtPrice = ds.Tables[3];
                        if (dtEvent.Rows[0]["HowToDisplay"].ToString() != "5")//برنامه برای پخش آنلاین فیلم است

                        {
                            RpPrice.DataSource = dtPrice;
                            RpPrice.DataBind();
                        }
                        else
                        {
                            RpPrice.DataSource = null;
                            RpPrice.DataBind();
                        }
                        #region CreateSubmitFormItem
                        var dtinfo = ds.Tables[4];
                        LiteralGroupingInfo.Text = "";

                        foreach (DataRow row in dtinfo.Rows)
                        {
                            var UserType = (EnumHelper.EnumReservationField)(Convert.ToInt16(row["FieldId"].ToString()));
                            if (UserType.ToString().ToLower() != "sex")
                            {
                                LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                   <span class='block'></span>";

                                if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                    LiteralGroupingInfo.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";

                                LiteralGroupingInfo.Text += @"<span id='lbl" + UserType.ToString() + "'>" + row["UserShownText"].ToString() + @"</span>";


                                if (UserType.ToString() == "TypeOfCar")
                                {
                                    DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumTypeOfCar));
                                    var sb = new StringBuilder();

                                    sb.Append("<select id='ddl" + UserType.ToString() + @"' class='form-control'>");

                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        sb.Append("<span class='FB-Rq' style='color: Red'>*</span>");
                                    sb.Append("<option value=''>لطفاً انتخاب کنید</option>");
                                    foreach (DataRow dr in dtFields.Rows)
                                    {
                                        string value = dr["Id"].ToString();
                                        string text = dr["Desc"].ToString();

                                        sb.AppendFormat("<option value='{0}'>{1}</option>", value, text);
                                    }

                                    sb.Append("</select>");

                                    LiteralGroupingInfo.Text += sb.ToString();

                                }
                                else if (UserType.ToString() == "CompanyOfCar")
                                {
                                    DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.CompanyOfCar));
                                    var sb = new StringBuilder();

                                    sb.Append("<select id='ddl" + UserType.ToString() + @"' class='form-control'>");

                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        sb.Append("<span class='FB-Rq' style='color: Red'>*</span>");
                                    sb.Append("<option value=''>لطفاً انتخاب کنید</option>");
                                    foreach (DataRow dr in dtFields.Rows)
                                    {
                                        string value = dr["Id"].ToString();
                                        string text = dr["Desc"].ToString();

                                        sb.AppendFormat("<option value='{0}'>{1}</option>", value, text);
                                    }

                                    sb.Append("</select>");

                                    LiteralGroupingInfo.Text += sb.ToString();

                                }
                                else if (UserType.ToString() == "ModelOfCar")
                                {
                                    int currentYear = Int32.Parse(Helper.GetFarsiDate(DateTime.Now.ToString(), false, false, false, false, true));

                                    LiteralGroupingInfo.Text += @"<select id='ddl" + UserType.ToString() + "' name='ddl" + UserType.ToString() + @"' class='form-control'>";

                                    // اضافه کردن گزینه پیش‌فرض
                                    LiteralGroupingInfo.Text += "<option value=''>انتخاب کنید</option>";

                                    // اضافه کردن سال‌ها از 20 سال قبل تا امسال
                                    for (int year = currentYear - 20; year <= currentYear; year++)
                                    {
                                        LiteralGroupingInfo.Text += "<option value='" + year + "'>" + year + "</option>";
                                    }

                                    LiteralGroupingInfo.Text += @"</select>";
                                }
                                else if (UserType.ToString() == "TypeOfSokht")
                                {
                                    DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.TypeOfSokht));
                                    var sb = new StringBuilder();

                                    sb.Append("<select id='ddl" + UserType.ToString() + @"' class='form-control'>");

                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        sb.Append("<span class='FB-Rq' style='color: Red'>*</span>");
                                    sb.Append("<option value=''>لطفاً انتخاب کنید</option>");
                                    foreach (DataRow dr in dtFields.Rows)
                                    {
                                        string value = dr["Id"].ToString();
                                        string text = dr["Desc"].ToString();

                                        sb.AppendFormat("<option value='{0}'>{1}</option>", value, text);
                                    }

                                    sb.Append("</select>");

                                    LiteralGroupingInfo.Text += sb.ToString();
                                }
                                else if (UserType.ToString() == "ImageOfCarKart")
                                {

                                    LiteralGroupingInfo.Text += @"<input type='file' id='file" + UserType.ToString() + @"' name='file" + UserType.ToString() + @"' class='form-control' accept='image/*' />";
                                    LiteralGroupingInfo.Text += @"<span  id='span" + UserType.ToString() + @"' class='form-control'>"+ row["Description"].ToString() + "</span>";
                                }
                                else if (UserType.ToString() == "NumberOfCar")
                                {


                                    LiteralGroupingInfo.Text += @"

<div class='plate-container' style='display: flex; align-items: center; gap: 5px; direction: rtl; '>
     <div>
        <span>ایران</span>
           <input type='text' maxlength='2' id='txtNumberOfCar' placeholder='11' class='plate-part' style='width: 30px; text-align: center;' id='txt" + UserType.ToString() + @"' />
    </div>
     <input type='text' maxlength='3' id='txtNumberOfCar_part2' placeholder='123' class='plate-part' style='width: 50px; text-align: center;' />

  
    <select class='plate-part' id='ddlNumberOfCar_letter' style='width: 50px; text-align: center;'>
        <option value='الف'>الف</option>
        <option value='ب'>ب</option>
         <option value='پ'>پ</option>
         <option value='ت'>ت</option>
         <option value='ث'>ث</option>
         <option value='ج'>ج</option>
         <option value='چ'>چ</option>
         <option value='ح'>ح</option>
         <option value='خ'>خ</option>
        <option value='د'>د</option>
         <option value='ذ'>ذ</option>
         <option value='ر'>ر</option>
         <option value='ز'>ز</option>
         <option value='ژ'>ژ</option>
        <option value='س'>س</option>
         <option value='ش'>ش</option>
        <option value='ص'>ص</option>
        <option value='ض'>ض</option>
        <option value='ط'>ط</option>
        <option value='ظ'>ظ</option>
        <option value='ع'>ع</option>
        <option value='غ'>غ</option>
        <option value='ف'>ف</option>
        <option value='ق'>ق</option>
         <option value='ک'>ک</option>
         <option value='گ'>گ</option>
        <option value='ل'>ل</option>
        <option value='م'>م</option>
        <option value='ن'>ن</option>
        <option value='و'>و</option>
        <option value='ه'>ه</option>
        <option value='ی'>ی</option>
    </select>

   <input type='text'  maxlength='2' id='txtNumberOfCar_part4'  placeholder='99'  class='plate-part' style='width: 40px; text-align: center;'  />





</div>";


                                }
                                else

                                {
                                    LiteralGroupingInfo.Text += @"<input id='txt" + UserType.ToString() + "' class='form-control' type='text' value=''/>";
                                }

                                LiteralGroupingInfo.Text += @"</div>";




                            }
                            else
                            {
                                LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                           <span class='block'></span>";
                                if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                    LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";

                                LiteralGroupingInfo.Text += @" <span id = 'lblSex'> " + row["UserShownText"].ToString() + @" </span>
                                            <div>
                                            <div>
                                            <input type = 'radio' id = 'male'   name = 'gender' value = '0' >
                                            <label for='male'>مرد</label>                                        
                                            </div>
                                            <div>
                                            <input type = 'radio' id = 'female'    name = 'gender' value = '1' >
                                            <label for= 'female' > زن </label>
                                             </div></div>
                                             </div>";


                            }

                           

                        }

                        #endregion


                        if (IdEvent == null)
                        {
                            if (HfHallId.Value != "")
                            {
                                DataTable dtHall = ds.Tables[5];

                                BindHall(dtHall, Int32.Parse(dtEvent.Rows[0]["HowToDisplay"].ToString()));
                            }
                            Eventday.Style.Add("display", "inline");
                            Eventday.CssClass = "col-md-7 col-sm-7 col-xs-12";
                            lblDescription.Visible = true;
                            hylinkback.NavigateUrl = "~/Default.aspx";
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

                            Eventday.Style.Add("display", "none");
                            Eventday.CssClass = "";
                            lblDescription.Visible = false;
                            Int16 howtoDisplay = Int16.Parse(dtEvent.Rows[0]["HowToDisplay"].ToString());
                            switch (howtoDisplay)
                            {
                                case 1:
                                    if ((!bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString())) || ((Session["UserId"] != null)))//حالتی که خرید یرای عموم است نه فقط)
                                        hylinkback.NavigateUrl = "/Concert/" + Id;
                                    else
                                        hylinkback.NavigateUrl = "~/default.aspx";
                                    hfHowToDisplay.Value = "1";
                                    break;
                                case 2:
                                case 3:
                                case 4:
                                case 5:
                                case 6:
                                    if (Request.Cookies["RefererBackSansListCookie"] != null)
                                    {
                                        string cookievalue = Request.Cookies["RefererBackSansListCookie"].Value.ToString();
                                        hylinkback.NavigateUrl = "~/Event/" + Id + "/" + cookievalue;
                                    }
                                    else
                                        hylinkback.NavigateUrl = "~/Event/" + Id;
                                    hfHowToDisplay.Value = howtoDisplay.ToString();
                                    break;


                            }

                            ShowHallMap(Convert.ToInt32(EventDayId), dtEvent, Int32.Parse(dtEvent.Rows[0]["HowToDisplay"].ToString()));

                            hfOneChairRestrictions.Value = dtSans.Rows[0]["OneChairRestrictions"].ToString();
                            if (!bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
                            {
                                if (howtoDisplay != 5)
                                    PlcBlock.Visible = true;
                                plcLogin.Visible = false;
                                divSelectUser.Visible = false;


                            }
                            else if (bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//فقط کاربر لاگین کرده
                            {
                                if (Session["UserId"] != null)
                                {
                                    if (howtoDisplay != 5)
                                        PlcBlock.Visible = true;
                                    plcLogin.Visible = false;
                                    if (hfSingleOrGroupInfo.Value.ToLower() == "false" && howtoDisplay != 5)
                                        divSelectUser.Visible = true;
                                    else
                                        divSelectUser.Visible = false;

                                }
                                else if (Session["Admin"] != null)
                                {
                                    plcLogin.Visible = false;
                                    if (howtoDisplay != 5)
                                        PlcBlock.Visible = true;
                                    divSelectUser.Visible = false;
                                }
                                else
                                {
                                    plcLogin.Visible = true;
                                    PlcBlock.Visible = false;
                                    divSelectUser.Visible = false;
                                }
                            }

                            LblEventDayName.Text = dtSans.Rows[0]["EventDayName"].ToString();
                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                            perDate.separatorChar = '/';
                            perDate.displyFormat = "dn;dd;MM;YY";
                            string sDate = perDate.getPersianDate(Convert.ToDateTime(Convert.ToDateTime(dtSans.Rows[0]["EventDayDate"])));
                            sDate = sDate.Replace("فرودرین", "فروردین");
                            LblEventDayName.Text = LblEventDayName.Text + " " + sDate + " ساعت: " + dtSans.Rows[0]["EventDayStartTime"].ToString();
                            hrfEventday.Text = LblEventDayName.Text;
                            hrfEventday.NavigateUrl = "/Concert/" + Id + "/" + IdEvent;


                            Page.MetaKeywords += "," + LblEventDayName.Text;

                            Page.MetaDescription += " تاریخ " + LblEventDayName.Text;


                        }


                        //captcha
                        var GuID = Guid.NewGuid().ToString().Substring(0, 6);



                        HttpContext.Current.Session["captcha"] = GuID;

                        //Img_Captcha.ImageUrl = "~/GenerateCaptcha.ashx";
                        Img_Captcha.Src = "~/GenerateCaptcha.ashx";
                        //captcha

                        //list Bank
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
    public static HttpResponse GetHttpResponse()
    {
        return HttpContext.Current.Response;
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

    public void BindHall(DataTable dtHall, int HowToDisplay)
    {

        if (dtHall.Rows.Count > 0)
        {
            if (HowToDisplay == 5)
                Salon.Visible = false;
            else
                Salon.Visible = true;
            hfHallIsLessChair.Value = dtHall.Rows[0]["HallIsLessChair"].ToString();
            Page.MetaKeywords = Page.MetaKeywords + "," + dtHall.Rows[0]["Name"].ToString();

            Page.MetaDescription = Page.MetaDescription + " در " + dtHall.Rows[0]["Name"].ToString();
            lblHallName.Text = dtHall.Rows[0]["Name"].ToString();
            HfHallId.Value = dtHall.Rows[0]["HallId"].ToString();

            if (!string.IsNullOrEmpty(dtHall.Rows[0]["HallMap"].ToString()))
            {
                if (HowToDisplay != 5)
                    Framegoogle.Visible = true;

                ltGoogle.Text = dtHall.Rows[0]["HallMap"].ToString();
            }
            if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
            {
                lblPriceTicket.Text = "قیمت بلیت" + "(" + HfPrice.Value + ")";
                divSelectLessChair.Visible = true;
                if (drpTicketCount.Items.Count == 0)
                {
                    if (HowToDisplay == 5)
                        drpTicketCount.Items.Add(new ListItem("1", "1"));
                    else
                        for (int i = 1; i <= Convert.ToInt32(hfCount.Value); i++)
                        {
                            drpTicketCount.Items.Add(new ListItem(i.ToString(), i.ToString()));

                        }
                }



            }
        }
    }
    public void BindPayment()
    {

        #region Bindbank

        string TypeProject = ConfigurationManager.AppSettings["Type"].ToString();
        DataTable dtbank = Payment.SelectBank(1, new object[] { "TypeProject", TypeProject, "EventId", EventIDForPayment });
        if (dtbank.Rows.Count > 0)
        {
            for (int i = 0; i < dtbank.Rows.Count; i++)
            {
                rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "/Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }



        //DataTable dtbank = Payment.SelectBank(1);
        //if (dtbank.Rows.Count > 0)
        //{
        //    for (int i = 0; i < dtbank.Rows.Count; i++)
        //    {
        //        rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "/Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

        //    }

        //    rdPayment.Items[0].Selected = true;

        //}
        #endregion

    }


    protected void ShowHallMap(int edId, DataTable dtEvent, int HowToDisplay)
    {

        DataSet dt = EventDayBlock.SelectRowBlock(edId, Function.GetIntegerValue(Session["Admin"]));

        DataTable dtImageMap = dt.Tables[0];

        BindHall(dtImageMap, HowToDisplay);
        DataTable dtBlock = dt.Tables[1];

        DataTable dtPrice = dt.Tables[2];
        DataTable dtShowRemainderTicket = dt.Tables[3];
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
                                lblDiscountPrice.Text = ":" + Encrypt.SplitMoney((Convert.ToInt32(hfChairTypePrice.Value) - ((Convert.ToDouble(dtb.Rows[0]["AmountType"].ToString()) / 100) * Convert.ToInt32(hfChairTypePrice.Value))).ToString()) + "<div style='color: white;background-color:#fb3449;border-radius: 5pc;text-align: center;font-size: 14px;padding: 0 5px;display: inline-block;'>" + dtb.Rows[0]["AmountType"].ToString() + " %تخفیف<div>";

                                LblPrice.Text = "<del style='color:red'>" + Encrypt.SplitMoney(hfChairTypePrice.Value) + "</del>";

                            }


                            string value = "";
                            for (int i = 0; i < dr.Length; i++)
                            {
                                DataRow[] drblock = dtBlock.Select("BlockId=" + dtb.Rows[i]["BlockId"]);
                                if (drblock.Length > 0)
                                    value += drblock[0].ItemArray[0] + " " + drblock[0].ItemArray[1] + (bool.Parse(dtShowRemainderTicket.Rows[0][0].ToString()) ? "(" + dtb.Rows[i]["Count"] + ")" : "");////////////////////////////////////
                                if (i != dr.Length - 1)
                                    value += ", ";
                            }


                            var lbldes = (Label)item.FindControl("LblDescription");


                            lbldes.Text = "<td>" + value + "</td>";
                        }
                        else
                        {
                            item.Visible = false;
                        }


                    }




                }
                if (RpPrice.Items.Count > 0)
                {
                    Control HeaderTemplate = RpPrice.Controls[0].Controls[0];
                    var LblEventDayId = (Label)HeaderTemplate.FindControl("LblEventDayId");
                    LblEventDayId.Text = "<th>جایگاه</th>";
                    LblEventDayId.Visible = true;
                }

            }
            if (Type == 2 && Convert.ToBoolean(hfShowPrice.Value) == true)
            {
                RpPrice.Visible = false;

                string BlockPric = "";
                DataView view = new DataView(dtBlock);
                DataTable distinctValues = view.ToTable(true, "BlockId", "BlockName", "Position", "Enable");


                foreach (DataRow item in distinctValues.Rows)
                {

                    DataRow[] dr = dtPrice.Select("BlockId=" + item["BlockID"].ToString());

                    if (dr != null && dr.Length > 0)
                    {

                        int Max = dr.Max(r => (int)r[3]);
                        int Min = dr.Min(r => (int)r[3]);

                        //defalut   
                        //BlockPric = BlockPric + "<div class='main-jaygah col-md-12 col-sm-12 col-xs-12 noPad' ><div class='title-jaygah col-md-4 col-sm-4 col-xs-4'>" + "جایگاه " + item["Position"].ToString() + " " + item["BlockName"].ToString() + "</div><div class='content-jaygah col-md-8 col-sm-8 col-xs-8'>" + ((Max == Min) ? "قیمت بلیت " + Encrypt.SplitMoney(Max.ToString()) : " قیمت بلیت از " + Encrypt.SplitMoney(Min.ToString()) + " تا " + Encrypt.SplitMoney(Max.ToString())) + " " + HfPrice.Value + "</div></div>";
                        //for HomayeDelijan and sazmanMayadin
                        BlockPric = BlockPric + "<div class='main-jaygah col-md-12 col-sm-12 col-xs-12 noPad' ><div class='title-jaygah col-md-4 col-sm-4 col-xs-4'>" + item["BlockName"].ToString() + "</div><div class='content-jaygah col-md-8 col-sm-8 col-xs-8' style='color:" + (bool.Parse(dr[0]["Reservable"].ToString()) ? "#05c805" : "red") + "'>" + dr[0]["StatusReserve"].ToString() + "</div></div>";

                    }
                }
                ltBlockPrice.Text = BlockPric;
                if (RpPrice.Items.Count > 0)
                {
                    Control HeaderTemplate = RpPrice.Controls[0].Controls[0];
                    var LblEventDayId = (Label)HeaderTemplate.FindControl("LblEventDayId");
                    LblEventDayId.Text = "<th>جایگاه</th>";
                    LblEventDayId.Visible = true;
                }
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
                    PlcPayment.Style.Add("display", "none");
                }


            DataView view = new DataView(dtBlock);
            DataTable distinctValues = view.ToTable(true, "BlockId", "BlockName", "Position", "Enable");

            //tak block

            if ((distinctValues.Rows.Count == 1) && (ShowSingleBlock == true))
            {
                //اگر روی این جایگاه حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد
                if (Function.GetNotNullBooleanValue(distinctValues.Rows[0]["Enable"]))
                {
                    hfSingleblock.Value = true.ToString();

                    if ((!(bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))) || (Session["Admin"] != null))//برای عموم

                    {

                        if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                        {

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChairLess", "                     GetRecordsLessChair(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);
                        }
                        else
                        {
                            //if(Function.GetNotNullBooleanValue(distinctValues.Rows[0]["BlockAccssStatus"])&& !Function.GetNotNullBooleanValue(distinctValues.Rows[0]["NationAccess"]))//اگر روی این جایگاه حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد
                            //   ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "alert('جایگاه فعال نیست')", true);
                            // else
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

                                //  if (Function.GetNotNullBooleanValue(distinctValues.Rows[0]["BlockAccssStatus"]) && !Function.GetNotNullBooleanValue(distinctValues.Rows[0]["NationAccess"]))//اگر روی این جایگاه حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد
                                ///  ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "alert('جایگاه فعال نیست')", true);
                                // else
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetRecords(" + distinctValues.Rows[0]["BlockId"] + ',' + edId + ",'0','" + distinctValues.Rows[0]["BlockName"] + "(" + distinctValues.Rows[0]["Position"] + ")" + "')", true);


                            }
                        }


                    }


                }
                // else
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "alert('جایگاه فعال نیست')", true);
            }
            else
            {

                if (!string.IsNullOrEmpty(dtImageMap.Rows[0]["HallImageMap"].ToString()))
                {
                    imgHallMapImage.Visible = true;

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(dtImageMap.Rows[0]["HallImageMap"].ToString());

                    XmlNodeList itemNodesimg = doc.SelectNodes("//root/item/Img");
                    string img = itemNodesimg[0].FirstChild.Value;
                    imgHallMapImage.ImageUrl = "~/Upload/Concert/HallMap/" + img;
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
                        //literalArea.Text += "<area  class=\"point CheckloginUser\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                        if (dr.Length > 0)
                        {

                            string Nameblock = dr[0].ItemArray[0].ToString() + "(" + dr[0].ItemArray[1].ToString() + ")";
                            if (Convert.ToBoolean(dr[0].ItemArray[2].ToString()))
                            {
                                var drprice = dtPrice.Select("edbId=" + dr[0].ItemArray[3]).OrderBy(d => d[3]);

                                string Price = "";
                                foreach (DataRow item in drprice)
                                {
                                    Price += "صندلی " + item[1].ToString() + (Function.GetBooleanValue(hfShowPrice.Value) == true ? Encrypt.SplitMoney(item[3].ToString()) : "") + HfPrice.Value + "( تعداد موجود :" + item[0].ToString() + ")" + "\r\n";
                                    if (item[0].ToString() == "0")
                                    {
                                        literalArea.Text += "<area  class=\"no-point CheckloginUser\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                                    }
                                    else
                                        literalArea.Text += "<area  class=\"point CheckloginUser\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                                }

                                if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                                    literalArea.Text += "  onclick=\" GetRecordsLessChair(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this)\" title=\"" + Nameblock + "\r\n" + Price + "\" ";

                                else
                                {
                                    //if (Function.GetNotNullBooleanValue(dr[0].ItemArray[6]) && !Function.GetNotNullBooleanValue(dr[0].ItemArray[7]))//اگر روی این جایگاه حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد

                                    // literalArea.Text += "onclick=\"alert('جایگاه فعال نیست')\" title=\"" + " جایگاه فعال نیست" + "\" ";
                                    //else
                                    literalArea.Text += " <area  class=\"point CheckloginUser\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"   data-toggle=\"modal\" data-target=\"#myModal\" onclick=\" GetRecords(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this)\" title=\"" + Nameblock + "\r\n" + Price + "\" ";

                                }
                            }
                            else
                                literalArea.Text += "<area  class=\"no-point CheckloginUser\"  title=\"" + " جایگاه فعال نیست" + "\"  shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                            //"onclick=\"alert('جایگاه موجود نیست')\" title=\"" + " موجود نیست" + "\" ";
                            //Server.HtmlDecode("onclick=\"alert('جایگاه موجود نیست')\"  title=\"" + Nameblock + "\r\n" + " موجود نیست" + "\" ");
                        }
                        else
                            literalArea.Text += "onclick=\"alert('جایگاه موجود نیست')\" title=\"" + " موجود نیست" + "\" ";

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
                            Price += "صندلی " + itemp[1].ToString() + Encrypt.SplitMoney(itemp[3].ToString()) + HfPrice.Value + "( تعداد موجود :" + itemp[0].ToString() + ")" + "\r\n";
                            if (itemp[0].ToString() == "0")
                            {
                                literalArea.Text.Replace("point", "no-point");
                            }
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
                if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    bt.Enabled = false;
                    if (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString() == "")
                        bt.Text = "سانس مورد نظر فعال نمی باشد";
                    else
                        bt.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                }
                else if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (!string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    bt.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        bt.Text = msg;
                    else
                        bt.Text = "پایان بلیت فروشی";
                }
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsSoldOut"]) == true)
                {
                    bt.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        bt.Text = msg;
                    else
                        bt.Text = "بلیت ها ی این سانس فروخته شد";
                }
                msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                if (msg.Length > 1)
                    bt.Text = msg;
                else
                    bt.Text = "خرید اینترنتی بلیت";
                // else if (Function.GetNotNullBooleanValue(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventAccssStatus"]) )//اگر روی این جایگاه حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد
                ///// else if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventAccssStatus"]) == true)//اگر روی این سانس حق دسترسی تعریف شده باشد بسته می  شود مگر برای کاربری که عضو گروه کاربری باشد
                // {
                //     bt.Enabled = false;
                //     bt.Text = "سانس مورد نظر فعال نمی باشد";
                // }
            }


            //پنج‌شنبه 27 مهر 
            lbl.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayName"].ToString();
            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
            perDate.separatorChar = '/';
            perDate.displyFormat = "dn;dd;MM;YY";
            //lbl.Text = lbl.Text + " " + perDate.getPersianDate(Convert.ToDateTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"].ToString())) + " ساعت: " + (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayStartTime"].ToString());

            string sDate = perDate.getPersianDate(Convert.ToDateTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"].ToString()));
            sDate = sDate.Replace("فرودرین", "فروردین");
            lbl.Text = lbl.Text + " " + sDate + " ساعت: " + (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayStartTime"].ToString());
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

            //PlcBannerImage.Visible = false;
            //lblDescription.Visible = false;

            //Eventday.Style.Add("display", "none");
            //Eventday.CssClass="";

            //PlcBlock.Visible = true;
            //Page.Title = hrfEvent.Text;

            //Label lbl = (Label)e.Item.FindControl("lblDesc");

            //LblEventDayName.Text = lbl.Text;
            //hrfEventday.Text = lbl.Text;
            //hrfEventday.NavigateUrl = "/Concert/" + EventId.ToString() + "/" + e.CommandArgument;
            //if (Hall.CheckForHallIsLessChair(new object[] { "EventDayId", e.CommandArgument.ToString() }) && Session["Admin"] != null)//اگر سالن بدون صندلی باشد
            //{
            //    divPrintWay.Visible = true;
            //}
            //else
            //    divPrintWay.Visible = false;

            //ShowHallMap(Convert.ToInt32(e.CommandArgument));


        }
    }

    void LoadUserInfo()
    {
        int userId = Int32.Parse(Session["UserId"].ToString().Split('~')[0]);
        var user = Portal.CustomerDetail.SelectRowByUserId(userId);

        lblName.Text = user.Rows[0]["Name"].ToString() + " " + user.Rows[0]["LastName"].ToString();
        lblMobile.Text = user.Rows[0]["Mobile"].ToString();
        lblcodeMeli.Text = user.Rows[0]["NationalCode"].ToString();
    }
    public int EventId { get; set; }
    public int? EventDayId { get; set; }

    public string EventDaydate { get; set; }


    protected void btnDelete_Click(object sender, EventArgs e)
    {

        if (Function.GetBooleanValue(hfSingleblock.Value) == true)
        {
            Eventday.Style.Add("display", "inline");
            Eventday.CssClass = "col-md-7 col-sm-7 col-xs-12 noPad";
            lblDescription.Visible = true;

        }
        if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
        {
            string url = "";
            if (hfHowToDisplay.Value.ToString() == "1")
                url = "/Concert/" + EventId;
            else
                url = "/Event/" + EventId;
            Response.Redirect(url);
        }


    }

    protected void chuseKart_CheckedChanged(object sender, EventArgs e)
    {
        //if (chuseKart.Checked)
        //    plcKartDiscount.Visible = false;
        //else
        //    plcKartDiscount.Visible = true;
    }
}