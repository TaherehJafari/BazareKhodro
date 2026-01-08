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
using PCPOSMB;

public partial class Module_ReservePlace : System.Web.UI.UserControl
{
    public static bool NewYear = false;
    private static DataTable dtm = null;
    private PCPOS pcpos;
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            // lblSansserverDateTime.Value = DateTime.Today.ToString();
            if (Session["Admin"] != null && Request.QueryString["Admin"] == null)
            {
                Response.Redirect("~/ReservePlace/" + HallId.ToString() + "?Admin=1", false);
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

            }
            if (Session["UserId"] != null)
                hfUserId.Value = Session["UserId"].ToString();

            hfHallId.Value = HallId.ToString();

            ScriptManager.RegisterClientScriptInclude(this.Page, this.GetType(), "MyScript", "../Themes/Concert/script/PlaceSans.js?13");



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


                DataSet dsHallinfo = null;
                if (rdSelectYear.Items[0].Selected)
                    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]));
                else
                    dsHallinfo = Portal.Hall.Hall_GetHallSportInfo(HallId, ref Msg, Function.GetIntegerValue(Session["Admin"]), true);
                if (Msg == "")
                {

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
                    string step = "0";
                    if (dtHall.Rows[0]["CustomStep"] != null && dtHall.Rows[0]["CustomStep"].ToString().Length>0)
                        step = dtHall.Rows[0]["CustomStep"].ToString();

                    DataColumn[] keyColumns = new DataColumn[1];
                    keyColumns[0] = dtMethod.Columns["RowNumber"];
                    dtMethod.PrimaryKey = keyColumns;
                    if (GetInfoForMethod(dtMethod, "Type", 63) != 0) //رزرو به صورت جلسه ای 
                    {
                        hfMinSession.Value = GetInfo(dtMethod, "MinSession", 63).ToString();
                        hfMaxSession.Value = GetInfo(dtMethod, "MaxSession", 63).ToString();
                    }
                    hfCount.Value = dtHall.Rows[0]["PurchasableNumber"].ToString();
                    hfIpForPos.Value= dtHall.Rows[0]["IpForPos"].ToString();
                    Page.Title = dtHall.Rows[0]["Name"].ToString();
                    Page.MetaKeywords = dtHall.Rows[0]["Name"].ToString();
                    Page.MetaDescription = dtHall.Rows[0]["Name"].ToString();
                    if (bool.Parse(dtHall.Rows[0]["IsInstallmentPayment"].ToString()) && Session["UserId"] != null)
                        divInstallPayment.Visible = true;
                    else
                        divInstallPayment.Visible = false;
                    if (ddlCountTicket.Items.Count == 0)
                    {
                        for (int i = 1; i <= Convert.ToInt32(dtHall.Rows[0]["PurchasableNumber"].ToString()); i++)
                        {
                            ddlCountTicket.Items.Add(new ListItem(i.ToString(), i.ToString()));

                        }
                    }
                   if (bool.Parse(dtHall.Rows[0]["ShowDiscount"].ToString()))
                        PlcDiscount.Visible = true;
                    else
                        PlcDiscount.Visible = false;
                    hfReceiveCustomerInfoSeparately.Value = dtHall.Rows[0]["ReceiveCustomerInfoSeparately"].ToString();
                    hfIsActiveEncouragingMembership.Value = dtHall.Rows[0]["IsActiveEncouragingMembership"].ToString();
                    //hfTypeDiscount.Value = dtHall.Rows[0]["TypeDiscount"].ToString();
                    //hfAmountDiscount.Value = dtHall.Rows[0]["AmountDiscount"].ToString();

                    hfCountOfWeek.Value = "3";
                    if (Int32.Parse(hfCountOfWeek.Value) > Int32.Parse(dtHall.Rows[0]["WeekCount"].ToString()))
                        hfCountOfWeek.Value = dtHall.Rows[0]["WeekCount"].ToString();
                    hfHallType.Value = "3";
                    lblManager.Text = dtHall.Rows[0]["ManagerName"].ToString();
                    divManager.Visible = true;
                    lblTitlePage.Text = "  رزرو مکان های تفریحی به صورت آنلاین ";
                    lblSansCaption.Text = "زمان ";
                    lblPriceCaption.Text = "قیمت ";
                    //lblSans.Text = "ساعت سانس";
                    lblBasketTitle.Text = "سانس های انتخابی شما";
                    hfHallName.Value = dtHall.Rows[0]["Name"].ToString();
                    HtmlGenericControl div = FindControl("divSansInfo") as HtmlGenericControl;
                    div.InnerHtml = @"<span>برای رزرو سانس مورد نظر در تقویم کلیک کنید.</span>
                                           <br><i aria-hidden='true' style='color: blue; font-size: 19px;  margin-right: -22px; ' class='fas fa-info-circle'></i>
                                          <span>بعضی سانس ها قیمت متفاوتی از قیمت اصلی مجموعه دارند که بر روی آن ها نوشته شده است.</span>";

                    Framegoogle.Visible = true;
                    ltGoogle.Text = dtHall.Rows[0]["HallMap"].ToString();
                    if (dtHall.Rows[0]["Description"].ToString().Length > 0)
                    {
                        divDescription.Visible = true;
                        lblDescription.Text = dtHall.Rows[0]["Description"].ToString();
                    }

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


                    if (Request.QueryString["Admin"] != null)
                    {
                        if (Convert.ToBoolean(dtHall.Rows[0]["CheckManager"].ToString()))
                        {


                            rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", null, new object[] { "ActiveForManage", true });
                            rdPeymentType.DataValueField = "Value";
                            rdPeymentType.DataTextField = "Name";
                            rdPeymentType.DataBind();
                            rdPeymentType.SelectedValue = "2";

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


                        DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
                        if (bool.Parse(dtHall.Rows[0]["IsBuyWithOrder"].ToString()))//خرید به صورت ثبت سفارش فعال است و بقیه غیر فعال
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (dr["Value"].ToString() != "5") //پرداخت به صورت ثبت سفارش
                                    dr.Delete();
                            }
                        }
                        else
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (dr["Value"].ToString() == "5") //پرداخت به صورت ثبت سفارش
                                    dr.Delete();
                            }
                        }

                        dt.AcceptChanges();
                        rdPeymentType.DataSource = dt;
                        rdPeymentType.DataValueField = "Value";
                        rdPeymentType.DataTextField = "Name";
                        rdPeymentType.DataBind();
                        rdPeymentType.SelectedIndex = 0;
                        PlcPayment.Style.Add("Display", "none");



                    }


                    if (rdPeymentType.SelectedValue == "1")
                    {
                        divBank.Style.Add("display", "block");
                        
                    }
                   else
                    {
                        divBank.Style.Add("display", "none");
                       

                    }

                    PlcError.Visible = false;
                    PlcData.Visible = true;

                    if (!bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//حالتی که خرید یرای عموم است نه فقط کاربران عضو
                    {
                        plcHallsans.Visible = true;
                        plcLogin.Visible = false;
                        divSelectUser.Visible = false;
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',"+ step + ")", true);


                    }
                    else if (bool.Parse(dtHall.Rows[0]["ReserveByLogin"].ToString()))//فقط کاربر لاگین کرده
                    {
                        if (Session["UserId"] != null)
                        {
                            plcHallsans.Visible = true;
                            plcLogin.Visible = false;
                            // divSelectUser.Visible = true;
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',"+ step + ")", true);

                        }
                        else if (Session["Admin"] != null)
                        {
                            plcLogin.Visible = false;
                            plcHallsans.Visible = true;
                            divSelectUser.Visible = false;
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "OpenChair", "GetHallSansRecords('" + HallId.ToString() + "',"+ step + ")", true);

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


                    HttpContext.Current.Session["captcha"] = null;
                    if (HttpContext.Current.Session["captcha"] == null)
                        Img_Captcha.Src = "~/GenerateCaptcha.ashx";

                    BindPayment();


                }
                else
                    throw (new Exception(Msg));

            }


        }

        catch (Exception ex)
        {
            PlcError.Visible = true;
            LbLError.Text = ex.Message;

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

    }


    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string url = "/ReservePlace/" + HallId.ToString();
        Response.Redirect(url);
    }
}