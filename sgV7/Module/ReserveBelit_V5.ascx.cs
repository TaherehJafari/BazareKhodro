using Portal;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_ReserveBelit_V5 : System.Web.UI.UserControl
{

    bool? ShowSingleBlock = false;
    private int? EventIDForPayment = null;
    public static DataSet dsEvent = null;
    public static DataTable dtEventCategory = null;
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {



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
                hfUserId.Value = Session["UserId"].ToString();

            int Id = EventId;

            //  ImageBanerConcert.FkId = Id;
            //  ImageBanerConcert.DataBind();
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
                dsEvent= Portal.Event.SelectAll(Id, IdEvent, ref Msg, Function.GetIntegerValue(Session["Admin"]));
                if (Msg == "")
                {

                    hfEvent.Value = EventId.ToString();
                    DataTable dtEvent = dsEvent.Tables[0];
                    DataTable dtSans = dsEvent.Tables[1];



                    if (dtEvent.Rows.Count > 0)
                    {
                        hfculture.Value = System.Globalization.CultureInfo.CurrentCulture.Name;
                        hrfEvent.NavigateUrl = "/Concert/" + Id;
                        hfShowPrice.Value = dtEvent.Rows[0]["ShowPrice"].ToString();
                        hfSingleOrGroupInfo.Value = dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString();
                        hfHasDicountByCountTicket.Value = Function.GetBooleanValue(dtEvent.Rows[0]["HasDicountByCountTicket"].ToString()).ToString();
                        ShowSingleBlock = Function.GetBooleanValue(dtEvent.Rows[0]["ShowSingleBlock"].ToString());
                        hfHasTax.Value = Function.GetBooleanValue(dtEvent.Rows[0]["HasTaxation"].ToString()).ToString();
                        hfTax.Value = float.Parse(dtEvent.Rows[0]["Tax"].ToString()).ToString();
                        Page.Title = dtEvent.Rows[0]["EventName"].ToString();
                        Page.MetaKeywords = dtEvent.Rows[0]["EventName"].ToString();
                        if (bool.Parse(dtEvent.Rows[0]["HasCustomePayment"].ToString()))
                            EventIDForPayment = EventId;
                        else
                            EventIDForPayment = null;
                        Page.MetaDescription = dtEvent.Rows[0]["EventName"].ToString();

                        if (dtEvent.Rows[0]["HowToDisplay"].ToString() == "5")//برنامه برای پخش آنلاین فیلم است
                        {
                            Salon.Visible = false;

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

                            //rdPeymentType.SelectedValue = "1";
                            //PlcPayment.Style.Add("display", "none");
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
                                    //divReserveTime.Visible = false;
                                    //divReserveByFish.Visible = true;
                                    PlcPayment.Style.Add("display", "block");
                                }
                                else
                                {
                                   // divReserveTime.Visible = true;
                                    //divReserveByFish.Visible = true;
                                    PlcPayment.Style.Add("display", "block");

                                }

                            }
                            else
                            {
                                if (rdPeymentType.SelectedValue == "5")// ثبت سفارش
                                {

                                    PlcPayment.Style.Add("display", "block");
                                    //divReserveByFish.Visible = true;
                                   // divReserveTime.Visible = false;
                                }
                                //else
                                //{
                                //    divReserveTime.Visible = true;//true for other reserve method
                                //    PlcPayment.Style.Add("display", "none");
                                //   // divReserveByFish.Visible = false;
                                //}
                            }


                        }


                        if (rdPeymentType.SelectedValue == "1")
                            divBank.Style.Add("display", "block");
                        else
                            divBank.Style.Add("display", "none");

                        

                        LblEventName.Text = dtEvent.Rows[0]["EventName"].ToString();
                        //lblEventNameBasket.Text = dtEvent.Rows[0]["EventName"].ToString();
                        HfHallId.Value = dtEvent.Rows[0]["HallId"].ToString();
                        hrfEvent.Text = dtEvent.Rows[0]["EventName"].ToString();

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


                        DataTable dtPrice = dsEvent.Tables[3];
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
                        var dtinfo = dsEvent.Tables[4]; //ReservationSetting.SelectAll(null, null, null);
                        LiteralGroupingInfo.Text = "";

                        foreach (DataRow row in dtinfo.Rows)
                        {
                            var UserType = (EnumHelper.EnumReservationField)(Convert.ToInt16(row["FieldId"].ToString()));

                            switch (UserType)
                            {
                                case EnumHelper.EnumReservationField.Name:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))
                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblName0'> نام </span>
                                    //    <input id='txtName0' class='form-control' type='text' value=''/>
                                    //    </div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblName'> نام </span>
                                        <input id='txtName' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.LastName:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblLastName0'> نام خانوادگی </span>
                                    //<input id='txtLastName0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblLastName'> نام خانوادگی </span>
                                        <input id='txtLastName' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.Mobile:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblMobile0'> تلفن همراه </span>
                                    //<input id='txtMobile0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblMobile'> تلفن همراه </span>
                                        <input id='txtMobile' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.NationalCode:
                                    LiteralGroupingInfo.Text += @"<div id='divShowNationCode' class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblNationalCode0'> کد ملی </span>
                                    //<input id='txtNationalCode0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblNationalCode'> کد ملی </span>
                                        <input id='txtNationalCode' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.Email:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblEmail0'> ایمیل </span>
                                    //<input id='txtEmail0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblEmail'> ایمیل </span>
                                        <input id='txtEmail' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;

                                case EnumHelper.EnumReservationField.EnglishName:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblEnglishName0'> نام به انگلیسی </span>
                                    //<input id='txtEnglishName0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblEnglishName'> نام به انگلیسی </span>
                                        <input id='txtEnglishName' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.EnglishFamily:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblEnglishFamily0'> نام خانوادگی به انگلیسی </span>
                                    //<input id='txtEnglishFamily0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblEnglishFamily'> نام خانوادگی به انگلیسی </span>
                                        <input id='txtEnglishFamily' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.CompanyName:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblCompanyName0'> نام شرکت </span>
                                    //<input id='txtCompanyName0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblCompanyName'> نام شرکت </span>
                                        <input id='txtCompanyName' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.EnglishCompanyName:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblEnglishCompanyName'> نام شرکت به انگلیسی </span>
                                    //<input id='txtEnglishCompanyName0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblEnglishCompanyName'> نام شرکت به انگلیسی </span>
                                        <input id='txtEnglishCompanyName' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.CompanyPhone:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblCompanyPhone0'> تلفن شرکت </span>
                                    //<input id='txtCompanyPhone0' class='form-control'  type='text' onKeyup='onlyNumber(this.id);' value =''/>
                                    //     </div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblCompanyPhone'> تلفن شرکت </span>
                                        <input id='txtCompanyPhone' class='form-control'  type='text' onKeyup='onlyNumber(this.id);' value =''/>
                                             </div>";
                                    break;
                                case EnumHelper.EnumReservationField.PositionInTheCompany:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @"<span id = 'lblPositionInTheCompany0'> سمت در شرکت </span>
                                    //<input id='txtPositionInTheCompany0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @"<span id = 'lblPositionInTheCompany'> سمت در شرکت </span>
                                        <input id='txtPositionInTheCompany' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.CompanyAddress:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblCompanyAddress0'> آدرس شرکت </span>
                                    //<input id='txtCompanyAddress0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblCompanyAddress'> آدرس شرکت </span>
                                        <input id='txtCompanyAddress' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;
                                case EnumHelper.EnumReservationField.Sex:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblSex'> جنسبت </span>
                                    //<div>
                                    //<div>
                                    //<input type = 'radio' id = 'male'   name = 'gender0' value = '0' >
                                    //<label for='male'>مرد</label>                                        
                                    //</div>
                                    //<div>
                                    //<input type = 'radio' id = 'female'    name = 'gender0' value = '1' >
                                    //<label for= 'female' > زن </label>
                                    // </div></div>
                                    // </div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblSex'> جنسبت </span>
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
                                    break;
                                case EnumHelper.EnumReservationField.Password:
                                    LiteralGroupingInfo.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                                        LiteralGroupingInfo.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                                    //if (bool.Parse(dtEvent.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()) && bool.Parse(dtEvent.Rows[0]["HallIsLessChair"].ToString()))

                                    //    LiteralGroupingInfo.Text += @" <span id = 'lblPassword0'> Password </span>
                                    //<input id='txtPassword0' class='form-control' type='text' value=''/>
                                    //</div>";
                                    //else
                                    LiteralGroupingInfo.Text += @" <span id = 'lblPassword'> Password </span>
                                        <input id='txtPassword' class='form-control' type='text' value=''/>
                                        </div>";
                                    break;


                            }

                        }

                        #endregion
                        if (IdEvent == null)
                        {
                            if (HfHallId.Value != "")
                            {
                                DataTable dtHall = dsEvent.Tables[5];

                                BindHall(dtHall, Int32.Parse(dtEvent.Rows[0]["HowToDisplay"].ToString()));
                            }
                            Eventday.Style.Add("display", "inline");
                            Eventday.CssClass = "col-md-11 col-sm-12 col-xs-12";
                            lblDescription.Visible = true;
                           
                            //DataTable dt = new DataTable();
                            dtEventCategory = Portal.EventDayParent.SelectAllEvent(IdEvent, EventId);
                            if (dtEventCategory.Rows.Count == 0)
                            {

                                RpEventDay.DataSource = dtSans;
                                RpEventDay.DataBind();

                            }
                            else
                            {
                                RpCategory.DataSource = dtEventCategory;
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
                                    //if ((!bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString())) || ((Session["UserId"] != null)))//حالتی که خرید یرای عموم است نه فقط)
                                    //    hylinkback.NavigateUrl = "/Concert/" + Id;
                                    //else
                                    //    hylinkback.NavigateUrl = "~/default.aspx";
                                    hfHowToDisplay.Value = "1";
                                    break;
                                case 2:
                                case 3:
                                case 4:
                                case 5:
                                case 6:
                                    
                                    hfHowToDisplay.Value = howtoDisplay.ToString();
                                    break;


                            }

                            ShowHallMap(Convert.ToInt32(EventDayId), dtEvent, Int32.Parse(dtEvent.Rows[0]["HowToDisplay"].ToString()));
                            
                            hfOneChairRestrictions.Value = dtSans.Rows[0]["OneChairRestrictions"].ToString();
                            if (!bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
                            {
                                if (howtoDisplay != 5)
                                    pnlBlock.Visible = true;
                                plcLogin.Visible = false;
                                divSelectUser.Visible = false;


                            }
                            else if (bool.Parse(dtEvent.Rows[0]["BuyForMembers"].ToString()))//فقط کاربر لاگین کرده
                            {
                                if (Session["UserId"] != null)
                                {
                                    if (howtoDisplay != 5)
                                        pnlBlock.Visible = true;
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
                                        pnlBlock.Visible = true;
                                     divSelectUser.Visible = false;
                                }
                                else
                                {
                                    plcLogin.Visible = true;
                                    pnlBlock.Visible = false;
                                     divSelectUser.Visible = false;
                                }
                            }

                            LblEventDayName.Text = dtSans.Rows[0]["EventDayName"].ToString();
                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                            perDate.separatorChar = '/';
                            perDate.displyFormat = "dn;dd;MM;YY";
                            string sDate = perDate.getPersianDate(Convert.ToDateTime(Convert.ToDateTime(dtSans.Rows[0]["EventDayDate"])));
                            sDate = sDate.Replace("فرودرین", "فروردین");
                            LblEventDayName.Text = sDate;
                            //lblEventDayTime.Text = " ساعت: " + dtSans.Rows[0]["EventDayStartTime"].ToString();
                            //LbLHallInfo.Text = dtSans.Rows[0]["ProvinceName"].ToString() + " , " + dtSans.Rows[0]["Name"].ToString();


                            Page.MetaKeywords += "," + LblEventDayName.Text;

                            Page.MetaDescription += " تاریخ " + LblEventDayName.Text;


                        }
                        //captcha
                        var GuID = Guid.NewGuid().ToString().Substring(0, 6);

                        //if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                        //{
                        //    lblSansStepCaption.Text = "انتخاب تعداد بلیت";
                        //}
                        //else
                        //    lblSansStepCaption.Text = "انتخاب صندلی";

                        HttpContext.Current.Session["captcha"] = GuID;
                                               
                        Img_Captcha.Src = "~/GenerateCaptcha.ashx";
                        //captcha

                        //list Bank
                        BindPayment();

                    }







                }
                else
                    throw (new Exception(Msg));


            }

        }
        catch (Exception ex)
        {
            PlcError.Visible = true;
            LbLError.Text = ex.Message;
            Eventday.Visible = false;
            steps.Visible = false;
            // Salon.Visible = false;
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
                rdPayment.Items.Add(new ListItem(dtbank.Rows[i]["Text"].ToString(), dtbank.Rows[i]["Id"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }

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

                    if (dr != null)
                    {
                        int Max = dr.Max(r => (int)r[3]);
                        int Min = dr.Min(r => (int)r[3]);

                        BlockPric = BlockPric + "<div class='main-jaygah col-md-12 col-sm-12 col-xs-12 noPad' ><div class='title-jaygah col-md-4 col-sm-4 col-xs-4'>" + "جایگاه " + item["Position"].ToString() + " " + item["BlockName"].ToString() + "</div><div class='content-jaygah col-md-8 col-sm-8 col-xs-8'>" + ((Max == Min) ? "قیمت بلیت " + Encrypt.SplitMoney(Max.ToString()) : " قیمت بلیت از " + Encrypt.SplitMoney(Min.ToString()) + " تا " + Encrypt.SplitMoney(Max.ToString())) + " " + HfPrice.Value + "</div></div>";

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
                    //PlcPayment.Visible = false;
                    PlcPayment.Style.Add("display", "none");
                }


            DataView view = new DataView(dtBlock);
            //  DataTable distinctValues = view.ToTable(true, "BlockId","BlockName","Position", "Enable", "BlockAccssStatus", "NationAccess");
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
                        literalArea.Text += "<area  class=\"point CheckloginUser\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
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
                                }

                                if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                                    literalArea.Text += "  onclick=\" GetRecordsLessChair(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this)\" title=\"" + Nameblock + "\r\n" + Price + "\" ";

                                else
                                {
                                    literalArea.Text += " data-toggle=\"modal\" data-target=\"#myModal\" onclick=\" GetRecords(" + BlockIdNode.FirstChild.Value + ',' + edId + ",this)\" title=\"" + Nameblock + "\r\n" + Price + "\" ";

                                }
                            }
                            else
                                literalArea.Text += Server.HtmlDecode("onclick=\"alert('جایگاه موجود نیست')\"  title=\"" + Nameblock + "\r\n" + " موجود نیست" + "\" ");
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

                        
                        string Nameblock = item["BlockName"] + "(" + item["Position"] + ")";
                      
                        DataRow[] drprice = dtPrice.Select("BlockId=" + item["BlockId"]);

                        string Price = "";
                        foreach (DataRow itemp in drprice)
                        {
                            Price += "صندلی " + itemp[1].ToString() + Encrypt.SplitMoney(itemp[3].ToString()) + HfPrice.Value + "( تعداد موجود :" + itemp[0].ToString() + ")" + "\r\n";
                        }
                        if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
                            im = " <img   onclick=\"GetRecordsLessChair(" + item["BlockId"] + "," + edId + ",this)\"   title=\"" + Nameblock + "\r\n" + Price + "\" alt=\"" + Nameblock + "\r\n" + Price + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";

                        else
                            im = " <img  data-toggle=\"modal\" data-target=\"#myModal\" onclick=\"GetRecords(" + item["BlockId"] + "," + edId + ",this)\"   title=\"" + Nameblock + "\r\n" + Price + "\" alt=\"" + Nameblock + "\r\n" + Price + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";
                        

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

            LinkButton hfLink = (LinkButton)e.Item.FindControl("hfLink");
           // HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
          
            Label lbl = (Label)e.Item.FindControl("lblEventdayDate");
            Label lbl_date = (Label)e.Item.FindControl("lblEventdayDate_date");
            Label lblEventdayTime = (Label)e.Item.FindControl("lblEventdaTime");
            Label lblSansStatus = (Label)e.Item.FindControl("lblSansStatus");
            lblSansStatus.Text = "درحال فروش";
            lblSansStatus.Attributes.Add("class", "sale-text");
            hfLink.CssClass = "sold-out-button sale-button";
            var div2 = new HtmlGenericControl("div");
            div2.InnerHtml = "رزرو سانس";
            if (Session["Admin"] == null)
            {
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsSoldOut"]) == true)
                {
                    lblSansStatus.Text = "اتمام بلیت";
                    lblSansStatus.Attributes.Add("class", "sold-out-text");

                    hfLink.CssClass = "sold-out-button  disable-block";
                    hfLink.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        div2.InnerHtml =  msg;
                    else
                        div2.InnerHtml = "غیر قابل رزرو";
                }
                else if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    lblSansStatus.Text = "اتمام بلیت";
                    lblSansStatus.Attributes.Add("class", "sold-out-text");
                    hfLink.CssClass = "sold-out-button disable-block";
                    hfLink.Enabled = false;
                    if (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString() == "")
                        div2.InnerHtml = "غیر قابل رزرو";
                    else
                        div2.InnerHtml = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                }
                else if ((Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false) && (!string.IsNullOrEmpty(((System.Data.DataRowView)(e.Item.DataItem)).Row["ExpireTime"].ToString())))
                {
                    lblSansStatus.Text = "اتمام بلیت";
                    lblSansStatus.Attributes.Add("class", "sold-out-text");
                    hfLink.CssClass = "sold-out-button disable-block";
                    hfLink.Enabled = false;
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        div2.InnerHtml = msg;
                    else
                        div2.InnerHtml = "غیر قابل رزرو";
                }

                else
                {
                    msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                    if (msg.Length > 1)
                        div2.InnerHtml = msg;
                    else
                        div2.InnerHtml = "رزرو سانس";
                }


            }
            var span = new HtmlGenericControl("span");
            span.InnerHtml = "";
            hfLink.Controls.Add(span);
            var span2 = new HtmlGenericControl("span");
            span2.InnerHtml = "";
            hfLink.Controls.Add(span2);

            var span3 = new HtmlGenericControl("span");
            span3.InnerHtml = "";
            hfLink.Controls.Add(span3);

            var span4 = new HtmlGenericControl("span");
            span4.InnerHtml = "";
            hfLink.Controls.Add(span4);

            hfLink.Controls.Add(div2);

            
            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
            perDate.separatorChar = '/';
            perDate.displyFormat = "dn;dd;MM;YY";
            perDate.DayName.Replace(" ", "");
            string sDate = perDate.getPersianDate(Convert.ToDateTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"].ToString()));
            sDate = sDate.Replace("فرودرین", "فروردین");
           
            lbl.Text = lbl.Text + " " + (sDate.Split(' ')[1]=="چهار" ?sDate.Split(' ')[1]+"شنبه": sDate.Split(' ')[1]);
            lbl_date.Text = perDate.Day + " " + perDate.MonthName;
            lblEventdayTime.Text = (((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayStartTime"].ToString());
            if (HfHallId.Value == "")
                lbl.Text = lbl.Text + "(" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Name"].ToString() + ")";

        }
    }

    protected void RpEventDay_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Ebuy")
        {
            Label lblSansStatus = (Label)e.Item.FindControl("lblSansStatus");
            //HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
            if (Session["Admin"] != null && Request.QueryString["Admin"] == null)
            {
                // hfLink.NavigateUrl = "~/Concert/" + EventId.ToString() + "/" + e.CommandArgument + "?Admin=1";
                Response.Redirect("~/Concert/" + EventId.ToString() + "/" + e.CommandArgument + "?Admin=1", false);
            }
            else
            {
               // if (!Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsSoldOut"]) == true || (!Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsActive"]) == false))
                    Response.Redirect("/Concert/" + EventId.ToString() + "/" + e.CommandArgument);
            }
                //hfLink.NavigateUrl = "/Concert/" + EventId.ToString() + "/" + e.CommandArgument;





        }
    }


    public int EventId { get; set; }
    public int? EventDayId { get; set; }



    protected void btnDelete_Click(object sender, EventArgs e)
    {

        if (Function.GetBooleanValue(hfSingleblock.Value) == true)
        {
            Eventday.Style.Add("display", "inline");
            Eventday.CssClass = "col-md-10 col-sm-10 col-xs-12 noPad";
            pnlBlock.Style.Add("display", "none");
            lblDescription.Visible = true;
            DataTable dtSans = dsEvent.Tables[1];
            if (dtEventCategory==null || dtEventCategory.Rows.Count == 0)
            {

                RpEventDay.DataSource = dtSans;
                RpEventDay.DataBind();

            }
            else
            {
                RpCategory.DataSource = dtEventCategory;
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
        //if (Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
        //{
            string url = "";
            if (hfHowToDisplay.Value.ToString() == "1")
                url = "/Concert/" + EventId;
            else
                url = "/Event/" + EventId;
            Response.Redirect(url);
        //}


    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (Function.GetBooleanValue(hfSingleblock.Value) == true)
        {
            Eventday.Style.Add("display", "inline");
            Eventday.CssClass = "col-md-10 col-sm-10 col-xs-12 noPad";
            pnlBlock.Style.Add("display", "none");
            lblDescription.Visible = true;
            DataTable dtSans = dsEvent.Tables[1];
            if (dtEventCategory == null || dtEventCategory.Rows.Count == 0)
            {

                RpEventDay.DataSource = dtSans;
                RpEventDay.DataBind();

            }
            else
            {
                RpCategory.DataSource = dtEventCategory;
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
        if (!Function.GetNotNullBooleanValue(hfHallIsLessChair.Value))
        {
            string url = "";
            if (hfHowToDisplay.Value.ToString() == "1")
                url = "/Concert/" + EventId;
            else
                url = "/Event/" + EventId;
            Response.Redirect(url);
        }
    }
}