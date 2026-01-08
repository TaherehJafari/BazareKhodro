using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

public partial class Admin_Concert_TicketReserveList : System.Web.UI.Page
{
    public static DataTable DateFormat = null;
    public static DataRow[] dtDateFormat = null;
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }

    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 146))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 146);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            #region Bind Payment

            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "FishPaymentStatus", true);
            drpStatus.DataSource = drpStatusPayment.DataSource = dt;
            drpStatus.DataTextField = drpStatusPayment.DataTextField = "Name";
            drpStatus.DataValueField = drpStatusPayment.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatusPayment.DataBind();
            drpStatus.Items.Insert(0, new ListItem("لیست تمام وضعیت ها", "0"));
            drpStatus.SelectedValue = "0";
            #endregion Bind Payment
           
            DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
            dtDateFormat = DateFormat.Select("Value1=True");
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                DateOrder.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
            else

                DateOrder.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
            Bindgrid(false);
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdProductOrder.PageSize = e.CurrentPageSize;
        grdProductOrder.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    //public static string ConvertToMiladi(string date)
    //{
    //    if (date != "")
    //    {
    //        PersianCalendar _Per = new PersianCalendar();
    //        string[] sp_date = date.Split('/');
    //        //string[] sp_time = time.Split(':');
    //        DateTime DtSched = _Per.ToDateTime(Convert.ToInt32(sp_date[0]), Convert.ToInt32(sp_date[1])
    //            , Convert.ToInt32(sp_date[2]), 0, 0, 0, 0);
    //        if (date.Equals(null) == true)
    //            return null;
    //        else
    //            return DtSched.Date.ToShortDateString();
    //    }
    //    else
    //        return null;
    //}

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
             totalPages = Event.TicketReserveByFishGetCount(PublicMethod.ConvertToMiladi(DateOrder.Text), Function.GetNullString(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), (drpStatus.SelectedValue == "0") ? null : Function.GetInteger16Value(drpStatus.SelectedValue));
        else
            totalPages = Event.TicketReserveByFishGetCount(DateOrder.Text.Length>0?Convert.ToDateTime(DateOrder.Text):(DateTime?)null, Function.GetNullString(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), (drpStatus.SelectedValue == "0") ? null : Function.GetInteger16Value(drpStatus.SelectedValue));
      
        

        int Start = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize) - grdProductOrder.PageSize;
        int End = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize);
        int Pages = totalPages % grdProductOrder.PageSize == 0 ? totalPages / grdProductOrder.PageSize : totalPages / grdProductOrder.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = null;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            dt =Event.OrderPaymentByFish_SelectAll(Start, End, PublicMethod.ConvertToMiladi(DateOrder.Text), Function.GetIntegerValue(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), (drpStatus.SelectedValue == "0") ? null : Function.GetInteger16Value(drpStatus.SelectedValue));
        else
            dt = Event.OrderPaymentByFish_SelectAll(Start, End, DateOrder.Text.Length > 0 ? Convert.ToDateTime(DateOrder.Text) : (DateTime?)null, Function.GetIntegerValue(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), (drpStatus.SelectedValue == "0") ? null : Function.GetInteger16Value(drpStatus.SelectedValue));

        grdProductOrder.DataSource = dt;
        grdProductOrder.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        // DateOrder.Text = "";
        drpStatus.SelectedValue = "0";
        txtTrackingCode.Text=txtUserName.Text = "";
        Bindgrid();
    }
    protected void grdProductOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProductOrder.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Order")
        {
            GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
            HiddenField hfFactorId = row.FindControl("hfFactorId") as HiddenField;
            HiddenField hfOrder = row.FindControl("hfOrder") as HiddenField;
            hfTicketId.Value = hfFactorId.Value;
            hfOrderPayment.Value = hfOrder.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "openModal();", true);
        }







    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdProductOrder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            HiddenField hfOrder = (e.Row.FindControl("hfOrder") as HiddenField);
            ImageButton imgbtnPayment = (ImageButton)e.Row.FindControl("imgbtnPayment");
            int  PaymentType =Int32.Parse( DataBinder.Eval(e.Row.DataItem, "PaymentType").ToString());
            Int16 ConfirmStatusForFishPayment =Int16.Parse(DataBinder.Eval(e.Row.DataItem, "ConfirmStatusForFishPayment").ToString());
            string SendDate = DataBinder.Eval(e.Row.DataItem, "SendDate").ToString();
            //if (ConfirmStatusForFishPayment == 3)
            //{
            //    if(PaymentType==4)
            //        imgbtnPayment.Enabled = false;
            //    else
            //        imgbtnPayment.Enabled = true;
            //}
               
           
               
            DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintSetting", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);
            Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            RpPrint.DataSource = dt;
            RpPrint.DataBind();
           
        }
    }
    protected void btnSubmitPayment_Click(object sender, EventArgs e)
    {
        DataTable dtresult = Portal.ConcertTicket.UpdateForFishPayment(Int32.Parse(hfTicketId.Value),Int32.Parse(hfOrderPayment.Value),Int16.Parse(drpStatusPayment.SelectedValue));
        if (dtresult.Rows.Count > 0 && Int16.Parse(drpStatusPayment.SelectedValue)==2) // تائید شده
        {
            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
            perDate.separatorChar = '/';
            perDate.displyFormat = "dn;dd;MM;YY";
            SendSms(dtresult.Rows[0]["TicketId"].ToString(), "", dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString());
           
           
        }
        Bindgrid();

    }
    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string NameConcert, string DateEvent, string Count, string Name, string IdentificationCode)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(49, false);

            if (dtDescription.Rows.Count > 0)
            {

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }


                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", TrackingCode).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode);


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            string UserId = ((Session["UserId"] != null) ? Session["UserId"].ToString() : "0");
                            string SmsId = result.ToString().Split('\r')[0];
                            _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + SmsId + "</SmsId><S>0</S></item></root>");
                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    protected string GetConcertTime(string date)
    {
        string context = "";
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            context = Function.ConvertToShamsi(DateTime.Parse(date)) ;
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
            context = string.Format("{0}/{1}/{2}", year, ((iMonth >= 10) ? iMonth.ToString() : "0" + iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek)) ;


        }
        return context;

    }
}