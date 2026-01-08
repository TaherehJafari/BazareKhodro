using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddEvent : System.Web.UI.Page
{
    public static DataTable DateFormat = null;
    public static DataRow[] dtDateFormat = null;
    public static DataTable dthall = null;
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Concert/EventManage.aspx");

        }
      
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))

            {
                
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 91))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 91);
                    ViewState.Add("Permission", dtpermisson);
                   


                }
            }
            DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
            dtDateFormat = DateFormat.Select("Value1=True");
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
                EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
            }

            else
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
                EndDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
            }
            string ProjectName = ConfigurationManager.AppSettings["ProjectName"].ToString();
            if (ProjectName.Length > 0 && ProjectName == "homayesaadatdelijan")
                divShowCountChildren.Visible = true;
            else
                divShowCountChildren.Visible = false;

            DataTable Price = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price","Active","False" });
            if (Price.Rows.Count > 0)
            {
                drpPrice.DataSource = Price;
                drpPrice.DataTextField = "Name";
                drpPrice.DataValueField = "Value";
                drpPrice.DataBind();
                drpPrice.Items.Insert(0, new ListItem("انتخاب کنید", "-1"));
                //DataRow[] dtPrice = Price.Select("Value1=True");
                //rdPrice.SelectedValue = dtPrice[0]["Value"].ToString();
            }
            txtEventDes.SettingsHtmlEditing.AllowFormElements = true;

            txtFooter.Text = @"* حتما میبایست مشخصات یكی ازهمراهان، با مشخصات روی بلیت، یكسان باشد. ستاد اجرایی، در صورت لزوم، با كنترل كارت شناسایی و شماره موبایل چاپ شده بر روی بلیت، از ورود افرادیكه بلیت را غیر از سایت http://localhost:4531 تهیه نمایند، جلوگیری می كند.

* بلیت فروخته شده به هیچ وجه پس گرفته و یا تعویض نمیشود.
* ورود به لابی از یك ساعت قبل، آغاز خواهد شد و بعد از شروع برنامه، از ورود شما جلوگیری خواهد شد و بلیت از درجه اعتبار ساقط خواهد بود.
* آوردن هر گونه تنقلات و نوشیدنی به داخل سالن ممنوع است.
* عكاسی و فیلمبرداری، ممنوع بوده و در صورت مشاهده، وسایل ضبط و محتوای آن كنترل و پاك میشود.
* رعایت حجاب و شئون اسلامی الزامیست(عدم استفاده از لباسهای كوتاه و چسبان، مانتوهای جلو باز و بدون دكمه)، در صورت عدم رعایت پوشش كامل، از ورود شما به مجموعه جلوگیری خواهد شد و در اینصورت برگزار كننده هیچگونه مسئولیتی در قبال عودت وجه، ندارد.
* در صورت كنسل شدن برنامه به هر دلیلی، حداكثر تا یك هفته كاری، مبالغ عودت داده می شود.
* از ورود اطفال زیر هشت سال، جدا ممانعت بعمل خواهد آمد.";




            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 91))
                    Response.Redirect("NoAccess.aspx");
            }
            else
            {
                DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 91);
                ViewState.Add("Permission", dtpermisson);
                if (!Check(3))
                    Response.Redirect("NoAccess.aspx");
                if (!Check(91, true))//برای صفحاتی که می خواهیم امکانات جدید برای مدیران  فعال نباشد
                    chBuyForMembers.Enabled = false;
            }
            //}
            BindDropDownCat();
            BindDropDownHall();
            BindDropHowToDisplay();
            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"] !=null)
            {
                BindData();
                ddNodes.Enabled = false;
                
            }

            divTax.Visible = Check(152);
        }

    }

    protected void txtEventDes_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }
    public void BindData()
    {
              
        DataTable dt = Event.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        tbEventTitle.Text = dt.Rows[0]["EventName"].ToString();
        txtEventDes.Html = dt.Rows[0]["EventDes"].ToString();
        txtFooter.Text = dt.Rows[0]["TicketFooter"].ToString();
        txtHeader.Text = dt.Rows[0]["TicketHeader"].ToString();
        txtlink.Text = dt.Rows[0]["MoreInfo"].ToString();
        txtMessage.Text = dt.Rows[0]["AlarmMessage"].ToString();
        txtIP.Text= dt.Rows[0]["IpForPos"].ToString();
        txtTerminal.Text = dt.Rows[0]["TerminalId"].ToString();
        //  txtFileTime.Text= dt.Rows[0]["AccessTime"].ToString();////////////////
        //int allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["Id"]) });
        //if (allow > 0)//هنوز زمان شروع بلیت فروشی نشده
        //{
        divStartDate.Visible = true;
            divEditStartDate.Visible = false;
            TimeSelectorStart.Visible = true;
            lblTimeStart.Visible = false;
        //}
        //else
        //{
        //    divStartDate.Visible = false;
        //    divEditStartDate.Visible = true;
        //    lblStartDate.Text = Function.ConvertToShamsi((DateTime)dt.Rows[0]["SellStartDate"]);
        //    TimeSelectorStart.Visible = false;
        //    lblTimeStart.Visible = true;
        //    lblTimeStart.Text = dt.Rows[0]["SellStartTime"].ToString().Substring(0, 2) == "00" ? "24:" + dt.Rows[0]["SellStartTime"].ToString().Substring(3, 2) : dt.Rows[0]["SellStartTime"].ToString();

        //}
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            StartDate.Text = Function.ConvertToShamsi((DateTime)dt.Rows[0]["SellStartDate"]);
            EndDate.Text = Function.ConvertToShamsi((DateTime)dt.Rows[0]["SellEndDate"]);
           
        }
        else
        {
            StartDate.Text = dt.Rows[0]["SellStartDate"].ToString();
            EndDate.Text = dt.Rows[0]["SellEndDate"].ToString();


        }
        ddNodes.Value = dt.Rows[0]["HallId"].ToString();
        ddNodes.Text = dt.Rows[0]["HallName"].ToString();
        drpHowToDisplay.SelectedValue = dt.Rows[0]["HowToDisplay"].ToString();
        if (dt.Rows[0]["ParentId"].ToString() == "0")
        {
            drpEventCat.SelectedValue = dt.Rows[0]["EventCatId"].ToString();
            drpSubCat.Visible = false;
        }
        else
        {
            drpEventCat.SelectedValue = dt.Rows[0]["ParentId"].ToString();
            BindDropDownSubCat();
            drpSubCat.SelectedValue = dt.Rows[0]["EventCatId"].ToString();
            drpSubCat.Visible = true;
        }
        drpPrice.SelectedValue = Function.GetIntegerValue(dt.Rows[0]["CustomCurrency"].ToString())==null?"-1": dt.Rows[0]["CustomCurrency"].ToString();
        chbShow.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowEvent"].ToString());
        ChbShowExpireEventDay.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowExpireEventDay"].ToString());
        chShowPrice.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowPrice"].ToString());
        chIsEnable.Checked = bool.Parse(dt.Rows[0]["IsActive"].ToString());
        chShowInMainPage.Checked = bool.Parse(dt.Rows[0]["ShowInMainPage"].ToString());
        chShowInfo.Checked =  Function.GetNotNullBooleanValue(dt.Rows[0]["ShowInfoSite"].ToString());
        ChbShowMapImage.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowMapImage"].ToString());
        ChShowModal.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["ShowModal"].ToString());
        ChbShowSingleBlock.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["ShowSingleBlock"].ToString());
        chBuyForMembers.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["BuyForMembers"].ToString());
        chShowpriceInHelp.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["ShowPriceInHelp"].ToString());
        chIsBuyWithOrder.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["IsBuyWithOrder"].ToString());
        ChOtherPayment.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["IsUseOtherPayment"].ToString());
        ChManager.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowManager"].ToString());
        chShowRemainderTicket.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ShowRemainderTicket"].ToString());
        chTax.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["HasTaxation"].ToString());
        chReceiveCustomerInfoSeparately.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["ReceiveCustomerInfoSeparately"].ToString());
        chGetChildrenCount.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["GetChildrenCount"].ToString());
        string ProjectName = ConfigurationManager.AppSettings["ProjectName"].ToString();
        if (ProjectName.Length > 0 && ProjectName == "homayesaadatdelijan")
            divShowCountChildren.Visible = true;
        else
            divShowCountChildren.Visible = false;
        DateTime dtime = DateTime.Parse(dt.Rows[0]["SellStartTime"].ToString());

        MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
        if ((dtime.ToString("tt") == "AM") || (dtime.ToString("tt") == "ق.ظ"))
            {
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            }
            else
            {
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            }
            TimeSelectorStart.SetTime(dtime.Hour, dtime.Minute, am_pm);

            DateTime dtime2 = DateTime.Parse(dt.Rows[0]["SelEndTime"].ToString());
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
        if (drpHowToDisplay.SelectedValue == "5")
        {
            divlink.Visible = false;
            divCustomMoney.Visible = false;
            divshowSans.Visible = false;
            divShowPrice.Visible = false;
            divshowTitlePrice.Visible = false;
            divShowRemaining.Visible = false;
            divShowFooter.Visible = false;
            divShowMap.Visible = false;
            divBlock.Visible = false;
            divOrderBy.Visible = false;
            divOtherPayment.Visible = false;
            divGetInfo.Visible = false;
            divTimeForFilm.Visible = true;

        }
        else
        {
            divlink.Visible = true;
            divCustomMoney.Visible = true;
            divshowSans.Visible = true;
            divShowPrice.Visible = true;
            divshowTitlePrice.Visible = true;
            divShowRemaining.Visible = true;
            divShowFooter.Visible = true;
            divShowMap.Visible = true;
            divBlock.Visible = true;
            divOrderBy.Visible = true;
            divOtherPayment.Visible = true;
            divGetInfo.Visible = true;
            divTimeForFilm.Visible = false;

        }


    }

    protected bool Check(int ButtonId,bool CheckForSysAdmin=false)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()) && !CheckForSysAdmin)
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
    public void BindDropDownCat()
    {
        DataTable dt = EventCategory.SelectAll(null, null,0);
        drpEventCat.DataSource = dt;
        drpEventCat.DataTextField = "Title";
        drpEventCat.DataValueField = "EventCatID";
        drpEventCat.DataBind();
    }
    public void BindDropHowToDisplay()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "HowToDisplay" });
        drpHowToDisplay.DataSource = dt;
        drpHowToDisplay.DataTextField = "Name";
        drpHowToDisplay.DataValueField = "Value";
        drpHowToDisplay.DataBind();
    }
    public void BindDropDownSubCat()
    {
        DataTable dt = EventCategory.SelectAll(null,null,Int32.Parse(drpEventCat.SelectedValue));
        drpSubCat.DataSource = dt;
        drpSubCat.DataTextField = "Title";
        drpSubCat.DataValueField = "EventCatID";
        drpSubCat.DataBind();
    }
    public void BindDropDownHall()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Hall.SelectAllHallWithParent(0);
            drpCategory.DataSource = dtCategory;
            drpCategory.TextField = "Name";
            drpCategory.ValueField = "HallId";
            drpCategory.DataBind();
            //drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                TextBox txtEventName = ddNodes.FindControl("txtEventName") as TextBox;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
               //tvNodes.ExpandAll();

            }
        }
     }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
              
        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Name"].ToString(), table.Rows[i]["HallId"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }

    protected void drpEventCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindDropDownSubCat();
        if (drpSubCat.Items.Count > 0)
            drpSubCat.Visible = true;
        else
            drpSubCat.Visible = false;
    }
   
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            int result = 0;
            string message="";
            string timestart="";
            timestart = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime timestart24 = DateTime.Parse(timestart);
            timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);
            if (Function.GetIntegerValue(Request.QueryString["Id"]) == null)
            {
                if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                    result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(StartDate.Text)).Date);
                else
                    result = DateTime.Compare(Convert.ToDateTime(DateTime.Now.Date), Convert.ToDateTime(StartDate.Text));
                
                    if (result > 0)
                    message += "تاریخ شروع برای فروش بلیت صحیح نمی باشد(تاریخ شروع نباید از تاریخ جاری کوچکتر باشد)";
            }
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                result = DateTime.Compare(((DateTime)Function.ConvertToMiladi(StartDate.Text)).Date, ((DateTime)Function.ConvertToMiladi(EndDate.Text)).Date);
            else
                result = DateTime.Compare(Convert.ToDateTime(StartDate.Text).Date, Convert.ToDateTime(EndDate.Text).Date);

            if (result == 0)
                {
                    string timeEnd0 = TimeSelectorEnd.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                    DateTime timeEnd2 = DateTime.Parse(timeEnd0);
                    timeEnd0 = timeEnd2.ToString("HH:mm", CultureInfo.CurrentCulture);
                    var t1 = TimeSpan.Parse(timeEnd0);
                    var t2 = TimeSpan.Parse(timestart);
                    if (t1 <= t2)
                    {
                        message = "تاریخ و زمان وارد شده برای بازه شروع و پایان فروش بلیت صحیح نمی باشد.";

                    }
                   
                }
               

          
            string timeEnd = TimeSelectorEnd.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime timeEnd24 = DateTime.Parse(timeEnd);
            timeEnd = timeEnd24.ToString("HH:mm", CultureInfo.CurrentCulture);
            if (Function.GetIntegerValue(Request.QueryString["Id"]) == null)
            {
                if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                    result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(EndDate.Text)).Date);
                else
                    result = DateTime.Compare(DateTime.Now.Date, Convert.ToDateTime(EndDate.Text).Date);
                if (result > 0)
                    message += "تاریخ اتمام فروش بلیت صحیح نمی باشد(تاریخ اتمام فروش نباید از تاریخ جاری کوچکتر باشد)";
                else if (result == 0)//تاریخ امروز
                {

                    var t1 = TimeSpan.Parse(timeEnd);
                    DateTime timeEnd242 = DateTime.Now;
                    var t2 = TimeSpan.Parse(timeEnd242.ToString("HH:mm", CultureInfo.CurrentCulture));
                    if (t1 <= t2)
                    {
                        message += "زمان وارد شده برای اتمام فروش بلیت صحیح نمی باشد";

                    }
                }
            }
               
               
                if (message.Length > 0)
                {
                    MessageBox.Message = message;
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
                    
            string catId="";
            if (drpSubCat.Items.Count > 0)
                catId = drpSubCat.SelectedValue;
            else
                catId = drpEventCat.SelectedValue;
            DataRow Dr_Save = null;
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                 Dr_Save = Event.InsertRow(Function.GetIntegerValue(ddNodes.KeyValue), Int32.Parse(catId), tbEventTitle.Text, txtEventDes.Html, (DateTime)PublicMethod.ConvertToMiladi(StartDate.Text), timestart, (DateTime)PublicMethod.ConvertToMiladi(EndDate.Text), timeEnd, txtFooter.Text, txtHeader.Text, chIsEnable.Checked, chShowInMainPage.Checked, chShowPrice.Checked,Int16.Parse(drpHowToDisplay.SelectedValue),txtMessage.Text, chIsBuyWithOrder.Checked, ChOtherPayment.Checked, ChManager.Checked, chShowRemainderTicket.Checked, txtlink.Text,Function.GetNotNullBooleanValue(chBuyForMembers.Checked), Function.GetNotNullBooleanValue(chShowpriceInHelp.Checked), chReceiveCustomerInfoSeparately.Checked, ((drpPrice.SelectedValue)!="-1")?Int32.Parse(drpPrice.SelectedValue): (int?)null, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "ShowExpireEventDay", ChbShowExpireEventDay.Checked, "ShowEvent", chbShow.Checked, "ShowInfoSite", chShowInfo.Checked, "ShowMapImage",ChbShowMapImage.Checked, "ShowSingleBlock", ChbShowSingleBlock.Checked, "HasTaxation", chTax.Checked , "AccessTime" ,Function.GetIntegerValue(txtFileTime.Text), "GetChildrenCount",chGetChildrenCount.Checked,"UserId", Int32.Parse(Session["Admin"].ToString()), "IpForPos",txtIP.Text, "TerminalId",txtTerminal.Text });
            else
                Dr_Save = Event.InsertRow(Function.GetIntegerValue(ddNodes.KeyValue), Int32.Parse(catId), tbEventTitle.Text, txtEventDes.Html, Convert.ToDateTime(StartDate.Text), timestart, Convert.ToDateTime(EndDate.Text), timeEnd, txtFooter.Text, txtHeader.Text, chIsEnable.Checked, chShowInMainPage.Checked, chShowPrice.Checked, Int16.Parse(drpHowToDisplay.SelectedValue), txtMessage.Text, chIsBuyWithOrder.Checked, ChOtherPayment.Checked,ChManager.Checked, chShowRemainderTicket.Checked, txtlink.Text, Function.GetNotNullBooleanValue(chBuyForMembers.Checked), Function.GetNotNullBooleanValue(chShowpriceInHelp.Checked), chReceiveCustomerInfoSeparately.Checked, ((drpPrice.SelectedValue) != "-1") ? Int32.Parse(drpPrice.SelectedValue) : (int?)null, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "ShowExpireEventDay", ChbShowExpireEventDay.Checked, "ShowEvent", chbShow.Checked, "ShowInfoSite", chShowInfo.Checked, "ShowMapImage", ChbShowMapImage.Checked, "ShowSingleBlock", ChbShowSingleBlock.Checked, "HasTaxation", chTax.Checked, "AccessTime", Function.GetIntegerValue(txtFileTime.Text), "GetChildrenCount", chGetChildrenCount.Checked, "UserId", Int32.Parse(Session["Admin"].ToString()), "IpForPos", txtIP.Text, "TerminalId", txtTerminal.Text });


            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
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

    [WebMethod]
    public static bool CheckType(int HallId)
    {
        DataRow dr = Hall.GetType(new object[] { "HallId", HallId });
        int Type = Int32.Parse(dr[0].ToString());
        if (Type==2)
            return true;
        else
          return false;



    }




    protected void txtEventName_TextChanged(object sender, EventArgs e)
    {
        TextBox txtName = (TextBox)sender;
        string name = txtName.Text;
        
    }

    //protected void btnInvoke_Click(object sender, ImageClickEventArgs e)
    //{
    //    System.Threading.Thread.Sleep(3000);
    //    //   lblText.Text = "Processing completed";
    //    lblText.Text = "";
    //    ddNodes.Value = "2";
    //    ddNodes.Text = "رودکی";
    //}
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataRow dr = Hall.GetType(new object[] { "HallId", Int32.Parse(drpCategory.Value.ToString()) });
        int type = Int32.Parse(dr[0].ToString());
        if (type == 2)
        {
           
                ddNodes.Value = drpCategory.Value.ToString();
                ddNodes.Text = drpCategory.Text;
                ddNodes.KeyValue = drpCategory.Value.ToString();
            
        }
        else
        {
            ddNodes.Value = null;
     
        }

     

    }

    protected void drpHowToDisplay_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpHowToDisplay.SelectedValue == "5")
        {
            divlink.Visible = false;
            divCustomMoney.Visible = false;
            divshowSans.Visible = false;
            divShowPrice.Visible = false;
            divshowTitlePrice.Visible = false;
            divShowRemaining.Visible = false;
            divShowFooter.Visible = false;
            divShowMap.Visible = false;
            divBlock.Visible = false;
            divOrderBy.Visible = false;
            divOtherPayment.Visible = false;
            divGetInfo.Visible = false;
            divTimeForFilm.Visible = true;

        }
        else
        {
            divlink.Visible = true;
            divCustomMoney.Visible = true;
            divshowSans.Visible = true;
            divShowPrice.Visible = true;
            divshowTitlePrice.Visible = true;
            divShowRemaining.Visible = true;
            divShowFooter.Visible = true;
            divShowMap.Visible = true;
            divBlock.Visible = true;
            divOrderBy.Visible = true;
            divOtherPayment.Visible = true;
            divGetInfo.Visible = true;
            divTimeForFilm.Visible = false;

        }

    }
}