using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConcertShoppingList : System.Web.UI.Page
{
    private static DataTable DateFormat=null;
    private static DataRow[] dtDateFormat = null;
    //------------------------صفحه لیست خریدهای هر شخص در سایت و وضعیت خرید شخص---------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           // Session.Add("UserId", "6386");
            if (Session["UserId"] != null)
            {
                HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                MyCookie.Expires = DateTime.Now.AddHours(1);
                Response.Cookies.Add(MyCookie);
                DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
                dtDateFormat = DateFormat.Select("Value1=True");
                if (rbSelectType.SelectedValue == "0")
                {
                    divConcert.Visible = true;
                    divHall.Visible = false;
                    Bindgrid();
                }
                else
                {
                    divConcert.Visible = false;
                    divHall.Visible = true;
                    BindgridHall();

                }
             

            }
            else
            {
                Response.Redirect("LoginRegister.aspx");
            }
        }
        
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            dtPayment.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
            StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
            EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
        }
        else
        {
            dtPayment.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
            StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
            EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
        }

    }
    protected void rbSelectType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbSelectType.Items[0].Selected)
        {

            Bindgrid(true);
            divConcert.Visible = true;
            divHall.Visible = false;
           
        }

        else
        {
           BindgridHall();
            divConcert.Visible = false;
            divHall.Visible = true;

        }

    }
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "FactorRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFactor('{0}')", e.CommandArgument), true);
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (rbSelectType.SelectedValue == "0")
        {
            Bindgrid();
            divConcert.Visible = true;
            divHall.Visible = false;
        }

        else
        {
            BindgridHall();
            divConcert.Visible = false;
            divHall.Visible = true;
        }
           
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdBuyTicket.PageSize = e.CurrentPageSize;
        grdBuyTicket.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void grdBuyTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBuyTicket.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdHallBuyTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallBuyTicket.PageIndex = e.NewPageIndex;
        BindgridHall();
    }

    public void Bindgrid(bool Paging = true)
    {
        DateTime? startdate = null;
        DateTime? enddate = null;
        string UserId = "";
        if (Session["UserId"] != null)
        {
            string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
            UserId = info[0];
        } 
        int totalPages = 0;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            if (StartDate.Text.Length > 0)
            {
                startdate = DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date;

            }
            if (EndDate.Text.Length > 0)
            {
                enddate = DateTime.Parse(Function.ConvertToMiladi(EndDate.Text).ToString()).Date;
            }
            totalPages = Event.ReportShoppingListCount(new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "BuyDatefrom", startdate, "BuyDateEnd", enddate, "UserId", Function.GetIntegerValue(UserId) });
        }
        else
        {

            string dateStart = StartDate.Text;
            string strStart = "";
            if (dateStart.Length > 0)
                strStart = dateStart.Substring(0, 4) + "/" + dateStart.Substring(8, 2) + "/" + dateStart.Substring(5, 2);
            string dateEnd = EndDate.Text;
            string strEnd = "";
            // Response.Write(StartDate.Text+"  "+ strStart);
            if (dateEnd.Length > 0)

                strEnd = dateEnd.Substring(0, 4) + "/" + dateEnd.Substring(8, 2) + "/" + dateEnd.Substring(5, 2);
            totalPages = Event.ReportShoppingListCount(new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "StartDate", dateStart, "EndDate", dateEnd, "UserId", Function.GetIntegerValue(UserId) });

        }

        int Start = ((grdBuyTicket.PageIndex == 0 ? 1 : grdBuyTicket.PageIndex) * grdBuyTicket.PageSize) - grdBuyTicket.PageSize;
        int End = ((grdBuyTicket.PageIndex == 0 ? 1 : grdBuyTicket.PageIndex) * grdBuyTicket.PageSize);
        int Pages = totalPages % grdBuyTicket.PageSize == 0 ? totalPages / grdBuyTicket.PageSize : totalPages / grdBuyTicket.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = null;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            dt = Portal.Event.GetShoppingListReport(Start, End, new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "BuyDatefrom", startdate, "BuyDateEnd", enddate, "UserId", Function.GetIntegerValue(UserId) });
        else
        {
            string dateStart = StartDate.Text;
            string strStart = "";
            if (dateStart.Length > 0)
                strStart = dateStart.Substring(0, 4) + "/" + dateStart.Substring(8, 2) + "/" + dateStart.Substring(5, 2);
            string dateEnd = EndDate.Text;
            string strEnd = "";

            if (dateEnd.Length > 0)

                strEnd = dateEnd.Substring(0, 4) + "/" + dateEnd.Substring(8, 2) + "/" + dateEnd.Substring(5, 2);
            dt = Portal.Event.GetShoppingListReport(Start, End, new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "StartDate", dateStart, "EndDate", dateEnd, "UserId", Function.GetIntegerValue(UserId) });
        }
        grdBuyTicket.DataSource = dt;
        grdBuyTicket.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
    }
    public void BindgridHall(bool Paging = true)
    {
        DateTime? startdate = null;
        DateTime? enddate = null;
        string UserId = "";
        if (Session["UserId"] != null)
        {
            string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
            UserId = info[0];
        }

        int totalPages = 0;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            if (StartDate.Text.Length > 0)
            {
                startdate = DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date;

            }
            if (EndDate.Text.Length > 0)
            {
                enddate = DateTime.Parse(Function.ConvertToMiladi(EndDate.Text).ToString()).Date;
            }
            totalPages = Hall.ReportShoppingListCount(new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "BuyDatefrom", startdate, "BuyDateEnd", enddate, "UserId", Function.GetIntegerValue(UserId) });
        }
        else
        {

            string dateStart = StartDate.Text;
            string strStart = "";
            if (dateStart.Length > 0)
                strStart = dateStart.Substring(0, 4) + "/" + dateStart.Substring(8, 2) + "/" + dateStart.Substring(5, 2);
            string dateEnd = EndDate.Text;
            string strEnd = "";
           
            if (dateEnd.Length > 0)

                strEnd = dateEnd.Substring(0, 4) + "/" + dateEnd.Substring(8, 2) + "/" + dateEnd.Substring(5, 2);
            totalPages = Hall.ReportShoppingListCount(new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "StartDate", dateStart, "EndDate", dateEnd, "UserId", Function.GetIntegerValue(UserId) });

        }



        int Start = ((grdHallBuyTicket.PageIndex == 0 ? 1 : grdHallBuyTicket.PageIndex) * grdHallBuyTicket.PageSize) - grdHallBuyTicket.PageSize;
        int End = ((grdHallBuyTicket.PageIndex == 0 ? 1 : grdHallBuyTicket.PageIndex) * grdHallBuyTicket.PageSize);
        int Pages = totalPages % grdHallBuyTicket.PageSize == 0 ? totalPages / grdHallBuyTicket.PageSize : totalPages / grdHallBuyTicket.PageSize + 1;
        custPagerHall.TotalPages = Pages;
        DataTable dt = null;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            dt = Portal.Hall.GetShoppingListReport(Start, End, new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "BuyDatefrom", startdate, "BuyDateEnd", enddate, "UserId", Function.GetIntegerValue(UserId) });
        else
        {
            string dateStart = StartDate.Text;
            string strStart = "";
            if (dateStart.Length > 0)
                strStart = dateStart.Substring(0, 4) + "/" + dateStart.Substring(8, 2) + "/" + dateStart.Substring(5, 2);
            string dateEnd = EndDate.Text;
            string strEnd = "";

            if (dateEnd.Length > 0)

                strEnd = dateEnd.Substring(0, 4) + "/" + dateEnd.Substring(8, 2) + "/" + dateEnd.Substring(5, 2);
            dt = Portal.Hall.GetShoppingListReport(Start, End, new object[] { "FactorId", Function.GetIntegerValue(txtTrackingCode.Text), "StartDate", dateStart, "EndDate", dateEnd, "UserId", Function.GetIntegerValue(UserId) });
        }
        grdHallBuyTicket.DataSource = dt;
        grdHallBuyTicket.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgHall.FindControl("custPagerHall");
            p.BindPaging(Pages);
        }
    }
    protected void grdBuyTicket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
           
            HiddenField hfIsBuy = (HiddenField)e.Row.Cells[0].FindControl("hfIsBuy");
            HiddenField hfPrice = (HiddenField)e.Row.Cells[0].FindControl("hfPrice");
            HiddenField hfFishNumber = (HiddenField)e.Row.Cells[0].FindControl("hfFishNumber");
            HiddenField hfPaymentByFishDate = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentByFishDate");
            HiddenField hfPaymentType = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentType");
            HiddenField hfOrderPaymentId = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentId");
            Label lblFish = (Label)e.Row.Cells[0].FindControl("lblFish");
            
            DataRowView rowView = (DataRowView)e.Row.DataItem;
            string myDataKey = rowView["OrderPaymentId"].ToString();
            LinkButton btnInsertFish= e.Row.FindControl("btnInsertFish") as LinkButton;
            if (!bool.Parse(hfIsBuy.Value) ) //رزرو
            {
                if (hfPaymentType.Value=="5") //خرید به صورت ثبت سفارش
                {
                    btnInsertFish.Visible = false;
                    lblFish.Text = "ثبت شده";
                }
                else
                {
                    if (hfPaymentByFishDate.Value.Length == 0) 
                    {
                        btnInsertFish.Visible = true;

                    }

                    else
                    {

                        btnInsertFish.Visible = false;
                        lblFish.Text = "ثبت شده";
                    }
                }
            }

            else
            {
                btnInsertFish.Visible = false;
                lblFish.Text = "ثبت شده";
                HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
                HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingcode") as HiddenField);
                lblPrice.Text = hfPrice.Value;
                int? AdminId = null;
                if (Session["Admin"] != null)
                    AdminId = Int32.Parse(Session["Admin"].ToString());
                DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);
                Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
                RpPrint.DataSource = dt;
                RpPrint.DataBind();
            }
          
            

        }

    }
    protected void grdHallBuyTicket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if  (e.Row.RowType == DataControlRowType.DataRow)
            {

            HiddenField hfIsBuy = (HiddenField)e.Row.Cells[0].FindControl("hfIsBuyHall");
            HiddenField hfPrice = (HiddenField)e.Row.Cells[0].FindControl("hfPriceHall");
            HiddenField hfFishNumber = (HiddenField)e.Row.Cells[0].FindControl("hfFishNumberHall");
            HiddenField hfPaymentByFishDate = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentByFishDateHall");
            HiddenField hfPaymentType = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentTypeHall");
            HiddenField hfOrderPaymentId = (HiddenField)e.Row.Cells[0].FindControl("hfPaymentIdHall");
            Label lblFish = (Label)e.Row.Cells[0].FindControl("lblFishHall");

            //DataRowView rowView = (DataRowView)e.Row.DataItem;
           // string myDataKey = rowView["OrderPaymentId"].ToString();
            LinkButton btnInsertFish = e.Row.FindControl("btnInsertFishHall") as LinkButton;
            if (!bool.Parse(hfIsBuy.Value)) //رزرو
            {
                if (hfPaymentType.Value == "5") //خرید به صورت ثبت سفارش
                {
                    btnInsertFish.Visible = false;
                    lblFish.Text = "ثبت شده";
                }
                else
                {
                    if (hfPaymentByFishDate.Value.Length == 0)
                    {
                        btnInsertFish.Visible = true;

                    }

                    else
                    {

                        btnInsertFish.Visible = false;
                        lblFish.Text = "ثبت شده";
                    }
                }
            }

            else
            {
                btnInsertFish.Visible = false;
                 // e.Row.Cells[9].Visible = false;
                grdHallBuyTicket.Columns[9].Visible = false;
                lblFish.Text = "ثبت شده";
                HiddenField hfFactorId = (e.Row.FindControl("hfFactorIdHall") as HiddenField);
                HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingcodeHall") as HiddenField);
                lblPrice.Text = hfPrice.Value;
                int? AdminId = null;
                if (Session["Admin"] != null)
                    AdminId = Int32.Parse(Session["Admin"].ToString());
                DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);
                Repeater RpPrint = (e.Row.FindControl("RpPrintHall") as Repeater);
                RpPrint.DataSource = dt;
                RpPrint.DataBind();
            }



      }

    }
    public string GetDate(DateTime date,string Shamsidate)
    {
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی

            return Shamsidate;
        else
        {

            int dayOfWeek, iMonth, year;
            dayOfWeek = iMonth = year = 0;
            string Month = "";
            dayOfWeek = date.Day;
            Month = date.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = date.Month;
            year = date.Year;
            string  context = string.Format("{0}/{1}/{2}", date.ToString("yyyy", CultureInfo.InvariantCulture), ((iMonth >= 10) ? iMonth.ToString() : "0" + iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek));

            return context;
        }


    }


    protected void grdBuyTicket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "InsertFish")
        {
            plcFish.Visible = true;
            HiddenField hfPrice = (((e.CommandSource as LinkButton).Parent.FindControl("hfPrice")) as HiddenField);
            lblPrice.Text = hfPrice.Value;
            hfOrderPaymentId.Value = e.CommandArgument.ToString();
        }
    }
    protected void grdHallBuyTicket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "InsertFish")
        {
            plcFish.Visible = true;
            HiddenField hfPrice = (((e.CommandSource as LinkButton).Parent.FindControl("hfPrice")) as HiddenField);
            lblPrice.Text = hfPrice.Value;
            hfOrderPaymentId.Value = e.CommandArgument.ToString();
        }
    }
    protected void btnInsert_Click(object sender, EventArgs e)
    {
        try
        {
            
            string Name = null;

            if (fileUploadImage.HasFile)
            {
                Name = DateTime.Now.Ticks.ToString();
                string directory = Server.MapPath(@"~\Upload\Image\");
                int Save = 0;
                Save = ImgeFixSize.SaveImage(ref Name, fileUploadImage, directory, 50, 50, null, false);
                if (Save != 0)
                    throw (new Exception(Save.ToString()));
            }

            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                Event.updateFishNumber(Int32.Parse(hfOrderPaymentId.Value), txtFishNumber.Text, (DateTime)PublicMethod.ConvertToMiladi(dtPayment.Text), Name, null);
            else
            {
                string date = dtPayment.Text;
               string str = date.Substring(0,4)+"/"+ date.Substring(8, 2)+"/"+ date.Substring(5, 2);
               
                Event.updateFishNumber(Int32.Parse(hfOrderPaymentId.Value), txtFishNumber.Text, null, Name, str);

            }

            plcFish.Visible = false;
            Bindgrid();
        }
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
            return;
        }
    }

    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("Dashbord.aspx");
    }
}