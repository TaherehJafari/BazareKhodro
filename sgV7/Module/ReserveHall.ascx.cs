using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_ReserveHall : System.Web.UI.UserControl
{
    public static bool NewYear = false;
    private static DataTable dtm = null;
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            serverDateTime.Value = DateTime.Today.ToString();
            if (Session["Admin"] != null && Request.QueryString["Admin"] == null)
            {
                Response.Redirect("~/HallReserve/" + HallId.ToString() + "?Admin=1", false);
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
                    btnAdmin.PostBackUrl = "/Admin/Concert/HallManage.aspx";
                    hfAdmin.Value = true.ToString();
                }
            }
            else
            {
                hfAdmin.Value = false.ToString();
                //divPrintWay.Visible = false;
            }
            if (Session["UserId"] != null)
                hfUserId.Value = Session["UserId"].ToString();

            hfHallId.Value = HallId.ToString();

            ScriptManager.RegisterClientScriptInclude(this.Page, this.GetType(), "MyScript", "../Themes/Concert/script/HallSans.js?30");



            if (!IsPostBack)
            {


                HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                MyCookie.Expires = DateTime.Now.AddHours(1);
                Response.Cookies.Add(MyCookie);
                Module_Image Module_GallerySlid = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
                Module_GallerySlid.FkId = HallId;
                Module_GallerySlid.PublicId = 62;
                Module_GallerySlid.DataBind();
                plcGallery.Controls.Add(Module_GallerySlid);
                string Msg = null;

                //DataSet dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]));
                DataSet dsHallinfo = null;
                if (rdSelectYear.Items[0].Selected)
                    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]));
                else
                    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]), true);
                if (Msg == "")
                {
                    //if (dsHallinfo.Tables[0].Rows.Count > 1 || ((dsHallinfo.Tables[0].Rows.Count == 1 && bool.Parse(dsHallinfo.Tables[0].Rows[0]["ForNewYear"].ToString()) == true)))
                    if (dsHallinfo.Tables[0].Rows.Count > 1)
                    {
                        divForNewYear.Visible = true;

                    }
                    else
                    {
                        divForNewYear.Visible = false;


                    }
                    if (((dsHallinfo.Tables[0].Rows.Count == 1 && bool.Parse(dsHallinfo.Tables[0].Rows[0]["ForNewYear"].ToString()) == true)))
                    {
                        rdSelectYear.Items[1].Selected = true;
                    }

                    PlcData.Visible = true;
                    DataTable dtHall = dsHallinfo.Tables[0];
                    DataTable dtMethod = dsHallinfo.Tables[1];
                    DataTable dtDiscount = dsHallinfo.Tables[2];
                    dtm = dtMethod;
                    DataColumn[] keyColumns = new DataColumn[1];
                    keyColumns[0] = dtMethod.Columns["RowNumber"];
                    dtMethod.PrimaryKey = keyColumns;
                    if (GetInfoForMethod(dtMethod, "Type", 63) != 0) //رزرو به صورت جلسه ای 
                    {
                        hfMinSession.Value = GetInfo(dtMethod, "MinSession", 63).ToString();
                        hfMaxSession.Value = GetInfo(dtMethod, "MaxSession", 63).ToString();
                    }
                    if (dtHall.Rows.Count > 0)
                    {
                        Page.Title = dtHall.Rows[0]["Name"].ToString();
                        Page.MetaKeywords = dtHall.Rows[0]["Name"].ToString();
                        Page.MetaDescription = dtHall.Rows[0]["Name"].ToString();
                        if (bool.Parse(dtHall.Rows[0]["IsInstallmentPayment"].ToString()) && Session["UserId"] != null)
                            divInstallPayment.Visible = true;
                        else
                            divInstallPayment.Visible = false;

                        if (bool.Parse(dtHall.Rows[0]["ShowDiscount"].ToString()))
                            PlcDiscount.Visible = true;
                        else
                            PlcDiscount.Visible = false;

                        if (dtHall.Rows[0]["HallType"].ToString() == "4")//مشاوره
                        {
                            hfCountOfWeek.Value = "3";
                            if (Int32.Parse(hfCountOfWeek.Value) > Int32.Parse(dtHall.Rows[0]["WeekCount"].ToString()))
                                hfCountOfWeek.Value = dtHall.Rows[0]["WeekCount"].ToString();
                            hfHallType.Value = "4";
                            lblTitlePage.Text = "رزرو جلسات مشاوره به صورت آنلاین";
                            lblSansCaption.Text = "زمان هر جلسه";
                            lblPriceCaption.Text = "قیمت هر جلسه";
                            HtmlGenericControl div = FindControl("divSansInfo") as HtmlGenericControl;
                            div.InnerHtml = @"<span>برای رزرو جلسه مورد نظر در تقویم کلیک کنید.</span> 
                                           <br/> <i aria-hidden='true' style='color: blue; font-size: 19px;  margin-right: -22px; ' class='fas fa-info-circle'></i>
                                                 <span>" + " نشانی مرکز : " + dtHall.Rows[0]["Address"].ToString() + "<br/> تلفن مرکز :" + dtHall.Rows[0]["Tell"].ToString() + "</span>";
                            divManager.Visible = false;
                            lblSans.Text = "ساعت جلسه";
                            lblBasketTitle.Text = "جلسات انتخابی شما";
                            hfHallName.Value = dtHall.Rows[0]["Name"].ToString();

                            //if (Session["UserId"] != null)
                            // lblReserveCaption.Text = " اگر رزرو را برای شخص دیگری انجام می دهید،مشخصات ایشان را وارد نمایید. ";

                        }

                        else
                        {
                            hfCountOfWeek.Value = "2";
                            if (Int32.Parse(hfCountOfWeek.Value) > Int32.Parse(dtHall.Rows[0]["WeekCount"].ToString()) && bool.Parse(dsHallinfo.Tables[0].Rows[0]["ForNewYear"].ToString()) == false)
                                hfCountOfWeek.Value = dtHall.Rows[0]["WeekCount"].ToString();
                            hfHallType.Value = "1";
                            lblManager.Text = dtHall.Rows[0]["ManagerName"].ToString();
                            // if (Session["UserId"] != null)
                            // lblReserveCaption.Text = " اگر بلیت را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید. ";
                            divManager.Visible = true;
                            lblTitlePage.Text = "  رزرو مجموعه های ورزشی به صورت آنلاین ";
                            lblSansCaption.Text = "زمان هر سانس";
                            lblPriceCaption.Text = "قیمت هر سانس";//مبلغ پرداختی جهت رزرو
                            lblSans.Text = "ساعت سانس"; //زمان تقریبی هر ویزیت
                            lblBasketTitle.Text = "سانس های انتخابی شما";
                            hfHallName.Value = dtHall.Rows[0]["Name"].ToString();
                            HtmlGenericControl div = FindControl("divSansInfo") as HtmlGenericControl;
                            div.InnerHtml = @"<span>برای رزرو سانس مورد نظر در تقویم کلیک کنید.</span>
                                           <br><i aria-hidden='true' style='color: blue; font-size: 19px;  margin-right: -22px; ' class='fas fa-info-circle'></i>
                                          <span>بعضی سانس ها قیمت متفاوتی از قیمت اصلی مجموعه دارند که بر روی آن ها نوشته شده است.</span>";
                        }
                        Framegoogle.Visible = true;
                        ltGoogle.Text = dtHall.Rows[0]["HallMap"].ToString();
                        lblDescription.Text = dtHall.Rows[0]["Description"].ToString();
                        HfPriceType.Value = dtHall.Rows[0]["PriceType"].ToString();

                        hfHasInstallmentPayment.Value = dtHall.Rows[0]["IsInstallmentPayment"].ToString();
                        divDiscountlevel.Visible = false;
                        lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();

                        if (dtDiscount.Rows.Count > 0)//تخفیف دارد
                        {
                            string expression;
                            expression = "DiscountLevel=1";
                            DataRow[] foundRows;
                            foundRows = dtDiscount.Select(expression);
                            if (foundRows.Length > 0) // تخفیف روی سالن و یا روی بازه زمانی
                            {
                                hfSiteDiscount.Value = foundRows[0]["DiscountValue"].ToString();
                                hfDiscountType.Value = foundRows[0]["DiscountLevel"].ToString();
                                divDiscountlevel.Visible = true;
                                lblDiscountlevel.Text = foundRows[0]["DiscountValue"].ToString() + "% تخفیف ";
                                lblPriceDiscount.Text = "<del style = 'color:red' > " + Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "</del>";
                                lblPrice.Text = (Convert.ToInt64(dtHall.Rows[0]["Price"].ToString()) - ((Convert.ToDouble(foundRows[0]["DiscountValue"].ToString()) / 100) * Convert.ToInt64(dtHall.Rows[0]["Price"].ToString()))).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
                            }

                            else
                            {
                                divDiscountlevel.Visible = false;
                                lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
                            }
                        }
                        else
                        {
                            divDiscountlevel.Visible = false;
                            lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
                        }

                        lblHallName.Text = dtHall.Rows[0]["Name"].ToString();
                        lblSansTime.Text = dtHall.Rows[0]["Time"].ToString() + " دقیقه ";

                        if (GetInfo(dtMethod, "MinSession", 63) == 0)//بررسی وجود داشتن رزرو یه صورت جلسه ای
                            divMaxSession.Visible = divMinSession.Visible = false;
                        else
                        {
                            lblMinsession.Text = GetInfo(dtMethod, "MinSession", 63).ToString();
                            lblMaxSession.Text = GetInfo(dtMethod, "MaxSession", 63).ToString();
                        }


                        if (Request.QueryString["Admin"] != null)
                        {
                            if (Convert.ToBoolean(dtHall.Rows[0]["CheckManager"].ToString()))
                            {


                                rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", null, new object[] { "ActiveForManage", true });
                                rdPeymentType.DataValueField = "Value";
                                rdPeymentType.DataTextField = "Name";
                                rdPeymentType.DataBind();
                                rdPeymentType.SelectedValue = "2";
                                // PlcDiscount.Visible = true;
                            }
                            else
                            {

                                rdPeymentType.DataSource = Portal.BuyAccessForSeller.SelectAll(Convert.ToInt32(Session["Admin"]), null, HallId);
                                rdPeymentType.DataValueField = "Value";
                                rdPeymentType.DataTextField = "Name";
                                rdPeymentType.DataBind();
                                rdPeymentType.SelectedIndex = 0;



                            }
                        }
                        else
                        {
                            // divPrintWay.Visible = false;
                            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                            rdPeymentType.DataSource = dt;
                            rdPeymentType.DataValueField = "Value";
                            rdPeymentType.DataTextField = "Name";
                            rdPeymentType.DataBind();
                            rdPeymentType.SelectedValue = "1";
                            PlcPayment.Style.Add("Display", "none");
                            //  PlcPayment.Visible = true;
                            // PlcPayment.Visible = false;


                        }


                        if (rdPeymentType.SelectedValue == "1")
                            divBank.Style.Add("display", "block");
                        else
                            divBank.Style.Add("display", "none");

                        PlcError.Visible = false;
                        PlcData.Visible = true;

                        if (!bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
                        {
                            plcHallsans.Visible = true;
                            plcLogin.Visible = false;
                            divSelectUser.Visible = false;
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);


                        }
                        else if (bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//فقط کاربر لاگین کرده
                        {
                            if (Session["UserId"] != null)
                            {

                                plcHallsans.Visible = true;
                                plcLogin.Visible = false;
                                // divSelectUser.Visible = true;
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);

                            }
                            else if (Session["Admin"] != null)
                            {
                                plcLogin.Visible = false;
                                plcHallsans.Visible = true;
                                divSelectUser.Visible = false;
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);

                            }
                            else
                            {
                                if (Session["Under18"] != null)
                                {    //لاگین کرده ولی شرایط سنی را ندارد
                                    if (Session["Under18"].ToString() == "1") //سن را وارد کرده و کمتر از 18 سال است
                                    {
                                        plcUnder18.Visible = true;
                                        lblUnder18Alert.Text = "رزرو از سامانه ،فقط برای افراد بالای 18 سال امکان پذیر است.";

                                    }
                                    else if (Session["Under18"].ToString() == "0")//فیلد سن را در سامانه شهروندی پر نکرده است
                                    {
                                        plcUnder18.Visible = true;
                                        lblUnder18Alert.Text = "کاربر گرامی :برای انجام عملیات رزرو ،ابتدااطلاعات شناسنامه ای خود را در سامانه شهروندی تکمیل کنید";

                                    }
                                }
                                else
                                {
                                    plcLogin.Visible = true;
                                    plcUnder18.Visible = false;
                                    plcHallsans.Visible = false;
                                    divSelectUser.Visible = false;
                                }
                            }
                        }

                        //captcha
                        // var GuID = Guid.NewGuid().ToString().Substring(0, 6);

                        // HttpContext.Current.Session["captcha"] = GuID;
                        HttpContext.Current.Session["captcha"] = null;
                        if (HttpContext.Current.Session["captcha"] == null)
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
            //Salon.Visible = false;
        }

    }

    private Int32 GetInfo(DataTable dtMethod, string SelectFiled, Int16 valueName)
    {

        var query =
              from r in dtMethod.AsEnumerable()
              where r.Field<byte>("Type") == (valueName)
              select r.Field<int>(SelectFiled);

        var Result = 0;
        int.TryParse(query.FirstOrDefault().ToString(), out Result);
        return Int32.Parse(Result.ToString());

    }
    private Int32 GetInfoForMethod(DataTable dtMethod, string SelectFiled, Int16 valueName)
    {

        var query =
              from r in dtMethod.AsEnumerable()
              where r.Field<byte>("Type") == (valueName)
              select r.Field<byte>(SelectFiled);

        var Result = 0;
        int.TryParse(query.FirstOrDefault().ToString(), out Result);
        return Int32.Parse(Result.ToString());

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


    public void BindPayment()
    {

        #region Bindbank

        DataTable dtbank = Payment.SelectBank(1);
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





    [WebMethod]
    public string GetPeriodicDate(string sId)
    {
        string expression;
        expression = "Id=" + sId;
        DataTable foundDt = dtm.Select(expression).CopyToDataTable();
        return foundDt.Rows[0]["ExpireDate"].ToString();
    }

    public int HallId { get; set; }



    protected void SubmitBasket_Click(object sender, EventArgs e)
    {

    }

    protected void rdSelectYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["NewYear"] = "1";

        //if (rdSelectYear.Items[0].Selected)
        //{

        //    divAfterWeek.Visible = true;
        //}
        //else
        //{
        //    divForNewYear.Visible = true;
        //    divAfterWeek.Visible = false;
        //}

        //DataSet dsHallinfo = null;
        //string Msg = "";
        //if (rdSelectYear.Items[0].Selected)
        //    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]));
        //else
        //    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]), true);
        //if (Msg == "")
        //{
        //    if (dsHallinfo.Tables[0].Rows.Count > 1)
        //    {
        //        divForNewYear.Visible = true;
        //        divAfterWeek.Visible = false;
        //    }
        //    else
        //    {
        //        divForNewYear.Visible = false;
        //        divAfterWeek.Visible = true;
        //        rdSelectYear.Items[0].Selected = true;
        //    }
        //    PlcData.Visible = true;
        //    DataTable dtHall = dsHallinfo.Tables[0];
        //    DataTable dtMethod = dsHallinfo.Tables[1];
        //    DataTable dtDiscount = dsHallinfo.Tables[2];
        //    dtm = dtMethod;
        //    DataColumn[] keyColumns = new DataColumn[1];
        //    keyColumns[0] = dtMethod.Columns["RowNumber"];
        //    dtMethod.PrimaryKey = keyColumns;
        //    if (GetInfoForMethod(dtMethod, "Type", 63) != 0) //رزرو به صورت جلسه ای 
        //    {
        //        hfMinSession.Value = GetInfo(dtMethod, "MinSession", 63).ToString();
        //        hfMaxSession.Value = GetInfo(dtMethod, "MaxSession", 63).ToString();
        //    }
        //    if (dtHall.Rows.Count > 1)//فعال بودن رزرو در سال جدید
        //    {



        //    }

        //    Page.Title = dtHall.Rows[0]["Name"].ToString();
        //    Page.MetaKeywords = dtHall.Rows[0]["Name"].ToString();
        //    Page.MetaDescription = dtHall.Rows[0]["Name"].ToString();
        //    if (bool.Parse(dtHall.Rows[0]["IsInstallmentPayment"].ToString()) && Session["UserId"] != null)
        //        divInstallPayment.Visible = true;
        //    else
        //        divInstallPayment.Visible = false;

        //    if (dtHall.Rows[0]["HallType"].ToString() == "4")//مشاوره
        //    {
        //        hfCountOfWeek.Value = "3";
        //        hfHallType.Value = "4";
        //        lblTitlePage.Text = "رزرو جلسات مشاوره به صورت آنلاین";
        //        lblSansCaption.Text = "زمان هر جلسه";
        //        lblPriceCaption.Text = "قیمت هر جلسه";
        //        HtmlGenericControl div = FindControl("divSansInfo") as HtmlGenericControl;
        //        div.InnerHtml = @"<span>برای رزرو جلسه مورد نظر در تقویم کلیک کنید.</span> 
        //                                   <br/> <i aria-hidden='true' style='color: blue; font-size: 19px;  margin-right: -22px; ' class='fas fa-info-circle'></i>
        //                                         <span>" + " نشانی مرکز : " + dtHall.Rows[0]["Address"].ToString() + "<br/> تلفن مرکز :" + dtHall.Rows[0]["Tell"].ToString() + "</span>";
        //        divManager.Visible = false;
        //        lblSans.Text = "ساعت جلسه";
        //        lblBasketTitle.Text = "جلسات انتخابی شما";
        //        hfHallName.Value = dtHall.Rows[0]["Name"].ToString();

        //        //if (Session["UserId"] != null)
        //        // lblReserveCaption.Text = " اگر رزرو را برای شخص دیگری انجام می دهید،مشخصات ایشان را وارد نمایید. ";

        //    }

        //    else
        //    {
        //        hfCountOfWeek.Value = "2";
        //        hfHallType.Value = "1";
        //        lblManager.Text = dtHall.Rows[0]["ManagerName"].ToString();
        //        // if (Session["UserId"] != null)
        //        // lblReserveCaption.Text = " اگر بلیت را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید. ";
        //        divManager.Visible = true;
        //        lblTitlePage.Text = "  رزرو مجموعه های ورزشی به صورت آنلاین ";
        //        lblSansCaption.Text = "زمان هر سانس";
        //        lblPriceCaption.Text = "قیمت هر سانس";
        //        lblSans.Text = "ساعت سانس";
        //        lblBasketTitle.Text = "سانس های انتخابی شما";
        //        hfHallName.Value = dtHall.Rows[0]["Name"].ToString();
        //        HtmlGenericControl div = FindControl("divSansInfo") as HtmlGenericControl;
        //        div.InnerHtml = @"<span>برای رزرو سانس مورد نظر در تقویم کلیک کنید.</span>
        //                                   <br><i aria-hidden='true' style='color: blue; font-size: 19px;  margin-right: -22px; ' class='fas fa-info-circle'></i>
        //                                  <span>بعضی سانس ها قیمت متفاوتی از قیمت اصلی مجموعه دارند که بر روی آن ها نوشته شده است.</span>";
        //    }
        //    Framegoogle.Visible = true;
        //    ltGoogle.Text = dtHall.Rows[0]["HallMap"].ToString();
        //    lblDescription.Text = dtHall.Rows[0]["Description"].ToString();
        //    HfPriceType.Value = dtHall.Rows[0]["PriceType"].ToString();

        //    hfHasInstallmentPayment.Value = dtHall.Rows[0]["IsInstallmentPayment"].ToString();
        //    divDiscountlevel.Visible = false;
        //lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();

        //    if (dtDiscount.Rows.Count > 0)//تخفیف دارد
        //    {
        //        string expression;
        //        expression = "DiscountLevel=1";
        //        DataRow[] foundRows;
        //        foundRows = dtDiscount.Select(expression);
        //        if (foundRows.Length > 0) // تخفیف روی سالن و یا روی بازه زمانی
        //        {
        //            hfSiteDiscount.Value = foundRows[0]["DiscountValue"].ToString();
        //            hfDiscountType.Value = foundRows[0]["DiscountLevel"].ToString();
        //            divDiscountlevel.Visible = true;
        //            lblDiscountlevel.Text = foundRows[0]["DiscountValue"].ToString() + "% تخفیف ";
        //            lblPriceDiscount.Text = "<del style = 'color:red' > " + Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "</del>";
        //            lblPrice.Text = (Convert.ToInt64(dtHall.Rows[0]["Price"].ToString()) - ((Convert.ToDouble(foundRows[0]["DiscountValue"].ToString()) / 100) * Convert.ToInt64(dtHall.Rows[0]["Price"].ToString()))).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
        //        }

        //        else
        //        {
        //            divDiscountlevel.Visible = false;
        //            lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
        //        }
        //    }
        //    else
        //    {
        //        divDiscountlevel.Visible = false;
        //        lblPrice.Text = Int64.Parse(dtHall.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtHall.Rows[0]["PriceType"].ToString();
        //    }

        //    lblHallName.Text = dtHall.Rows[0]["Name"].ToString();
        //    lblSansTime.Text = dtHall.Rows[0]["Time"].ToString() + " دقیقه ";

        //    if (GetInfo(dtMethod, "MinSession", 63) == 0)//بررسی وجود داشتن رزرو یه صورت جلسه ای
        //        divMaxSession.Visible = divMinSession.Visible = false;
        //    else
        //    {
        //        lblMinsession.Text = GetInfo(dtMethod, "MinSession", 63).ToString();
        //        lblMaxSession.Text = GetInfo(dtMethod, "MaxSession", 63).ToString();
        //    }


        //    if (Request.QueryString["Admin"] != null)
        //    {
        //        if (Convert.ToBoolean(dtHall.Rows[0]["CheckManager"].ToString()))
        //        {


        //            rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", null, new object[] { "ActiveForManage", true });
        //            rdPeymentType.DataValueField = "Value";
        //            rdPeymentType.DataTextField = "Name";
        //            rdPeymentType.DataBind();
        //            rdPeymentType.SelectedValue = "2";
        //            // PlcDiscount.Visible = true;
        //        }
        //        else
        //        {

        //            rdPeymentType.DataSource = Portal.BuyAccessForSeller.SelectAll(Convert.ToInt32(Session["Admin"]), null, HallId);
        //            rdPeymentType.DataValueField = "Value";
        //            rdPeymentType.DataTextField = "Name";
        //            rdPeymentType.DataBind();
        //            rdPeymentType.SelectedIndex = 0;



        //        }
        //    }
        //    else
        //    {
        //        // divPrintWay.Visible = false;
        //        DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
        //        rdPeymentType.DataSource = dt;
        //        rdPeymentType.DataValueField = "Value";
        //        rdPeymentType.DataTextField = "Name";
        //        rdPeymentType.DataBind();
        //        rdPeymentType.SelectedValue = "1";
        //        PlcPayment.Style.Add("Display", "none");
        //        //  PlcPayment.Visible = true;
        //        // PlcPayment.Visible = false;


        //    }


        //    if (rdPeymentType.SelectedValue == "1")
        //        divBank.Style.Add("display", "block");
        //    else
        //        divBank.Style.Add("display", "none");

        //    PlcError.Visible = false;
        //    PlcData.Visible = true;

        //    if (!bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
        //    {
        //        plcHallsans.Visible = true;
        //        plcLogin.Visible = false;
        //        divSelectUser.Visible = false;
        //        if (rdSelectYear.Items[0].Selected)
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);
        //        else
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0,1)", true);

        //    }
        //    else if (bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//فقط کاربر لاگین کرده
        //    {
        //        if (Session["UserId"] != null)
        //        {
        //            plcHallsans.Visible = true;
        //            plcLogin.Visible = false;
        //            // divSelectUser.Visible = true;
        //            if (rdSelectYear.Items[0].Selected)
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);
        //            else
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0,1)", true);

        //        }
        //        else if (Session["Admin"] != null)
        //        {
        //            plcLogin.Visible = false;
        //            plcHallsans.Visible = true;
        //            divSelectUser.Visible = false;
        //            if (rdSelectYear.Items[0].Selected)
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0)", true);
        //            else
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',0,1)", true);
        //        }
        //        else
        //        {
        //            plcLogin.Visible = true;
        //            plcHallsans.Visible = false;
        //            divSelectUser.Visible = false;
        //        }
        //    }

        //    //captcha
        //    var GuID = Guid.NewGuid().ToString().Substring(0, 6);

        //    HttpContext.Current.Session["captcha"] = GuID;
        //    Img_Captcha.Src = "~/GenerateCaptcha.ashx";
        //    //captcha

        //    //list Bank
        //    BindPayment();

        //    //  }

        //}
        //else
        //    throw (new Exception(Msg));



    }

}