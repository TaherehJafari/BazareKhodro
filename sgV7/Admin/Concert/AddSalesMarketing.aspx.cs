using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web;
using System.Globalization;

public partial class Admin_Concert_AddSalesMarketing : System.Web.UI.Page
{
 
   private static DataTable dtinfo = null;
   private static DataTable dttypeDiscount = null;
   private static DataTable dtsans = null;


    public void ChecKUser()
    {

        if (Session["Admin"] == null)
            Response.Redirect("../Login.aspx", true);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
        System.Threading.Thread.CurrentThread.CurrentCulture = ci;
        System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
        ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        ci.DateTimeFormat.DateSeparator = "/";

        ChecKUser();

        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 103))
            //        Response.Redirect("../NoAccess.aspx");
            //    else
            //    {



            //    }
            //}
            dttypeDiscount= TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeDiscount" });
            if ((Request.QueryString["Id"] != null) && (Request.QueryString["Id"].ToString()!="0"))
            {
               
                BindData();

            }
            else
                dtinfo = null;
            
        }
        BindDrpEvent();
       


    
  
   
    }
    private void BindDrpEvent()
    {
        DataTable Dt_Event = null;
        Dt_Event = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "GetEvent", "1" });
        drpEvent.DataSource = Dt_Event;
        drpEvent.TextField = "EventName";
        drpEvent.ValueField = "EventId";
        drpEvent.DataBind();
        drpEvent.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        
    }
   
    private void BindDrpSans(Int32? EventId = null)
    {
        DataTable Dt_sans = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "GetSans", "1" });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        //drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }
  
   
    private void BindDrpBlock(Int32? EventId = null, Int32? SansId = null)
    {
        DataTable Dt_block = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "EventDayId", Function.GetIntegerValue(SansId), "GetBlock", "1" });
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpBlock.Items.Insert(1, new ListEditItem("همه جایگاه ها", -1));

    }
  
    protected void drpEvent_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpEvent.Value != null)
        {
            if (Int32.Parse(drpEvent.Value.ToString()) != -1)
            {
                divsans.Visible = true;
                drpSans.Value = null;
                BindDrpSans(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));
               




              }
            else
            {
                divsans.Visible = false;
               
            
            }
            
           
            
           
        }

    }

  

  

    protected void drpBlock_SelectedIndexChanged(object sender, EventArgs e)
    {
       

    }
    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null)
        {
            if ((Int32.Parse(drpSans.Value.ToString()) != -1))
            {
                //divBlock.Visible = true;
                dtsans = EventDay.SelectRow(Int32.Parse(drpSans.Value.ToString()));
                //StartDate.Text = Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dtsans.Rows[0]["SellStartDate"])));
                //EndDate.Text = Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dtsans.Rows[0]["SellEndDate"])));
                if ((DateTime.Parse(Function.GetNullString(dtsans.Rows[0]["SellEndDate"])) < DateTime.Now.Date) ||(((DateTime.Parse(Function.GetNullString(dtsans.Rows[0]["SellEndDate"]))==DateTime.Now.Date) && (DateTime.Parse(dtsans.Rows[0]["SelEndTime"].ToString())<DateTime.Now)) ))
                {
                    MessageBox.Message = " تعریف زمان اجرا، برای سانس های تاریخ گذشته امکان پذیر نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;

                }
                BindDrpBlock(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), Function.GetIntegerValue(Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value));
                divDeatil.Visible = true;
                string[] stime = dtsans.Rows[0][19].ToString().Split(':');
                string[] etime = dtsans.Rows[0][21].ToString().Split(':');
                lblTimeDes.Text = "(" + "تاریخ و زمان  باید از  :" + Function.ConvertToShamsi((DateTime)dtsans.Rows[0][18]) + " - " + ((stime[0] == "00" ? "24" : stime[0]) + ":" + stime[1])+ " تا " +Function.ConvertToShamsi( (DateTime)dtsans.Rows[0][20]) + " - " +(( etime[0]=="00"?"24": etime[0])+":"+etime[1]) + " باشد "+")";
                hfStartDate.Value = dtsans.Rows[0]["SellStartDate"].ToString();
                hfEndDate.Value = dtsans.Rows[0]["SellEndDate"].ToString();
            }
            else
            {
                divBlock.Visible = false;

            }
           
            

        }

    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string message = "";

        if ((drpEvent.Value == null) || (Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString())) == -1))
            message += "<br/>کاربر گرامی ،برنامه مورد نظر را انتخاب کنید .";

        if (drpSans.Value == null)
            message += "<br/>کاربر گرامی ،سانس مورد نظر را انتخاب کنید .";
        if (message.Length > 0)
        {
            MessageBox.Message = message;
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }
        DataRow Dr_Save = null;

        string timestart = "";
        timestart = TimeSelectorStart.Date.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
        DateTime timestart24 = DateTime.Parse(timestart);
        timestart = timestart24.ToString("HH:mm:ss,fff", CultureInfo.CurrentCulture);

        DateTime dtstart = (DateTime)Function.ConvertToMiladi(dpStartDate.Text);
        string sdateString = String.Format("{0:yyyy-MM-dd}", dtstart);
        string iString = sdateString + " " + timestart;
        DateTime myDate = DateTime.ParseExact(iString, "yyyy-MM-dd HH:mm:ss,fff", CultureInfo.CurrentCulture);
        string StartDate = myDate.ToString("yyyy-MM-dd HH:mm:ss,fff", CultureInfo.CurrentCulture);

        string timeend = "";
        timeend = TimeSelectorEnd.Date.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
        DateTime timeend24 = DateTime.Parse(timeend);
        timeend = timeend24.ToString("HH:mm:ss,fff", CultureInfo.CurrentCulture);

        DateTime dtend = (DateTime)Function.ConvertToMiladi(dpEndDate.Text);
        string edateString = String.Format("{0:yyyy-MM-dd}", dtend);
        string ieString = edateString + " " + timeend;
        DateTime myDateend = DateTime.ParseExact(ieString, "yyyy-MM-dd HH:mm:ss,fff", CultureInfo.CurrentCulture);
        string EndDate = myDateend.ToString("yyyy-MM-dd HH:mm:ss,fff", CultureInfo.CurrentCulture);


        DateTime dtStartEventDay = DateTime.Parse(dtsans.Rows[0]["SellStartTime"].ToString()); //زمان شروع بلیت فروشی
        DateTime dtEndEventDay = DateTime.Parse(dtsans.Rows[0]["SelEndTime"].ToString());//زمان پایان بلیت فروشی
        DateTime S_StartDate = DateTime.Parse(dtsans.Rows[0]["SellStartDate"].ToString()); //تاریخ شروع بلیت فروشی
        DateTime S_EndDate = DateTime.Parse(dtsans.Rows[0]["SellEndDate"].ToString()); //تاریخ پایان بلیت فروشی
        if (!((myDateend > myDate) && (( (dtstart > S_StartDate && dtstart<S_EndDate) || ((dtstart==S_StartDate) && timestart24.Ticks>= dtStartEventDay.Ticks) || (dtstart==S_EndDate && timeend24.Ticks<= dtEndEventDay.Ticks)) && ((dtend>=dtstart && dtend< S_EndDate)||(dtend== S_EndDate && timeend24.Ticks<= dtEndEventDay.Ticks)))))
            
        {
            MessageBox.Message = "زمان وارد شده برای اجرا، قابل قبول نمی باشد";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;
            
        }

        //if (!((timestart24.Ticks >= dtStartEventDay.Ticks) && (timestart24.Ticks <= dtEndEventDay.Ticks) && (timeend24.Ticks >= dtStartEventDay.Ticks) && (timeend24.Ticks <= dtEndEventDay.Ticks)))
        //{

        //}



        Dr_Save = SalesMarketing.InsertRow(Int32.Parse(drpEvent.Value.ToString()), Function.GetIntegerValue(drpSans.Value == null ? null : Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), null,myDate,myDateend,Int32.Parse(txtCount.Text),chActive.Checked, new object[] { "Id", Function.GetIntegerValue((Request.QueryString["Id"].ToString() == "0" )? null : Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save[1].ToString()), true);
            else

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
    }
  
   
   

    public void BindData()
    {
      
        DataTable dtinfo = SalesMarketing.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        dtsans = dtinfo;
        divDeatil.Visible = true;
        string[] stime = dtinfo.Rows[0]["SellStartTime"].ToString().Split(':');
        string[] etime = dtinfo.Rows[0]["SelEndTime"].ToString().Split(':');
        lblTimeDes.Text = "(" + "تاریخ و زمان  باید از  :" + GetConcertTime((DateTime)dtinfo.Rows[0]["StartTime"], 1) + " - " + ((stime[0] == "00" ? "24" : stime[0]) + ":" + stime[1]) + " تا " + GetConcertTime((DateTime)dtinfo.Rows[0]["EndTime"], 1) + " - " + ((etime[0] == "00" ? "24" : etime[0]) + ":" + etime[1]) + " باشد " + ")";
       // lblTimeDes.Text = "(" + "زمان اجرا باید مابین ساعت :" + dtinfo.Rows[0]["EventDayStartTime"].ToString() + " تا " + dtinfo.Rows[0]["EventDayEndTime"].ToString() + " باشد " + ")";
        if (dtinfo.Rows.Count > 0)
        {

              
                divEvent.Visible = true;
                BindDrpEvent();
                if (Function.GetNullString(dtinfo.Rows[0]["EventId"]).Length == 0)
                    drpEvent.Items[1].Selected = true;
                else
                    drpEvent.Value = Function.GetNullString(dtinfo.Rows[0]["EventId"]);
                BindDrpSans(drpEvent.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));
                if (Function.GetNullString(dtinfo.Rows[0]["EventDayId"]).Length == 0)
                    drpSans.Items[1].Selected = true;
                else
                    drpSans.Value = Function.GetNullString(dtinfo.Rows[0]["EventDayId"]);

                BindDrpBlock(drpEvent.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), drpSans.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value));

                if (dtinfo.Rows[0]["BlockId"].ToString().Length == 0)
                    drpBlock.Items[1].Selected = true;
                else
                    drpBlock.Value = Function.GetNullString(dtinfo.Rows[0]["BlockId"]);
                divsans.Visible = true;

               // divBlock.Visible = true;
                txtCount.Text = dtinfo.Rows[0]["Count"].ToString();
                dpStartDate.Text = GetConcertTime((DateTime)dtinfo.Rows[0]["StartTime"],1);
                dpEndDate.Text = GetConcertTime((DateTime)dtinfo.Rows[0]["EndTime"], 1);
                MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
                DateTime dt = (DateTime)dtinfo.Rows[0]["StartTime"];
                if ((dt.ToString("tt") == "AM") || (dt.ToString("tt") == "ق.ظ"))
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                }
                else
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                }
                TimeSelectorStart.SetTime(dt.Hour, dt.Minute, am_pm);

                DateTime dtime2 = (DateTime)(dtinfo.Rows[0]["EndTime"]);
                MKB.TimePicker.TimeSelector.AmPmSpec am_pm2;
                if ((dtime2.ToString("tt") == "AM") || (dtime2.ToString("tt") == "ق.ظ"))
                {
                    am_pm2 = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                }
                else
                {
                    am_pm2 = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                }
                TimeSelectorEnd.SetTime(dtime2.Hour, dtime2.Minute, am_pm2);


        }
    }
    protected string GetConcertTime(DateTime date,int Type)
    {
        string context = "";
        if (Type == 1)//date
        {
            string d = date.ToString("yyyy-MM-dd");
            context = Function.ConvertToShamsi(DateTime.Parse(d));
           
        }
        else if (Type == 2)//time
        {
            string t = date.ToString("HH:mm:ss");

            //string ti = (t.Substring(0, 2) == "00") ? "24:" + t.Substring(3, 2) : t;
             context =  t;

            
        }
        return context;
    }





}