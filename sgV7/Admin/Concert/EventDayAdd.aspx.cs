using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventDayAdd : System.Web.UI.Page
{
    public static DataTable DateFormat = null;
    public static DataRow[] dtDateFormat = null;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
       
            Response.Redirect("~/Admin/Login.aspx", true);
           
       
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
      

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }

      
        btnBack.PostBackUrl = "EventDayManage.aspx?EventId=" + Request.QueryString["EventId"];
        MessageBox.Visible = false;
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

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 92))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 92);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            BindDrop();


            if (Request.QueryString["edId"] != null)
            {


                DataSet ds= EventDayBlock.SelectAll(null, null, new object[] { "Id", Int32.Parse(Request.QueryString["edId"]) });//بلاک ها با صندلی های ثابت سالن
                DataTable dt = ds.Tables[1];
                DataTable dthall = ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    grvSelectBlock.DataSource = dt;
                    grvSelectBlock.DataBind();
                }
               if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
                 {
                    DataTable dtCategory = Hall.SelectAllHallWithParent(0);
                  
                    if (dtCategory.Rows.Count > 0)
                    {
                        ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                        CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
               

                    }
                 }
                // ddNodes.KeyValue = Request.QueryString["HallId"];
               // ddNodes.KeyValue = dt.Rows[0]["HallId"];
                ddNodes.Text = dthall.Rows[0]["HallName"].ToString();
                ddNodes.KeyValue = dthall.Rows[0]["HallId"].ToString();
                ddNodes.Enabled = false;//امکان ویرایش سالن وجود ندارد درصورت لزوم باید سانس حذف و دوباره ایجاد شودبه خاطر تغییرات آماری
                drpHallCategory.Enabled = false;
                BindData();
            }
            else
            {
                BindDropDownHall();
                List<Block> EventDayBlock = null;
                grvSelectBlock.DataSource = EventDayBlock;
                grvSelectBlock.DataBind();
            }




        }
    }


    public void BindDrop()

    {

       DataTable dt= Portal.EventDayParent.SelectAll((int?)null, (int?) null, new object[] { "EventId", Request.QueryString["EventId"] });
        if (dt.Rows.Count > 0)
        {
            drpCategory.DataSource = dt;
            drpCategory.DataValueField = "Id";
            drpCategory.DataTextField = "Title";
            drpCategory.DataBind();
            drpCategory.Items.Insert(0,new ListItem ( "انتخاب کنید", "" ));
        }

    }
    public void BindDropDownHall(int? hallId=null)
    {
        
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Hall.SelectAllHallWithParent(0);
            drpHallCategory.DataSource = dtCategory;
            drpHallCategory.TextField = "Name";
            drpHallCategory.ValueField = "HallId";
            drpHallCategory.DataBind();

            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
               

            }
        }



        DataTable dtEventInfo = Event.SelectRow(Int32.Parse(Request.QueryString["EventId"]));
        if (Request.QueryString["edId"] == null)
        lblEventName.Text = " ثبت سانس جدید برای " + dtEventInfo.Rows[0]["EventName"].ToString();
        if ((dtEventInfo.Rows[0]["HallId"].ToString().Length != 0)&&(dtEventInfo.Rows[0]["Type"].ToString() != "1")) //برای کنسرت سالن مشخص شده و باید انتخاب سالن بسته شود
        {
            ddNodes.Text = dtEventInfo.Rows[0]["HallName"].ToString();
            ddNodes.KeyValue = dtEventInfo.Rows[0]["HallId"].ToString(); 
            // ddNodes.Value = dtEventInfo.Rows[0]["HallId"].ToString();
            ddNodes.Enabled = false;
            drpHallCategory.Enabled = false;
            if (bool.Parse(dtEventInfo.Rows[0]["HallIsLessChair"].ToString()))
                divBlock.Visible = false;
            else
            {
                BindDropDownPisition();
                BindGridBlock("", null);
                divBlock.Visible = true;
            }
        }
        else if (hallId != null)
        {
            if (!Hall.CheckForHallIsLessChair(new object[] { "HallId", hallId }))
            {
                ddNodes.KeyValue = hallId.ToString();
                BindDropDownPisition();
                BindGridBlock("", hallId);
                divBlock.Visible = true;
            }
            else
                divBlock.Visible = false;
        
        }
        else
            divBlock.Visible = false;
        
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
    protected void drpHall_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Hall.CheckForHallIsLessChair(new object[] { "HallId", ddNodes.Value }))
            divBlock.Visible = false;
        else
        {
            BindDropDownPisition();
            BindGridBlock("", null);
            divBlock.Visible = true;
        
        }
       
       
    }
    public void BindData()
    {
        DataTable dt = EventDay.SelectRow(Convert.ToInt32(Request.QueryString["edId"]));
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            System.Threading.Thread.CurrentThread.CurrentCulture = ci;
            System.Threading.Thread.CurrentThread.CurrentUICulture = ci;
            ci.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            ci.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
            ci.DateTimeFormat.DateSeparator = "/";
          
            StartDate.Text = Function.ConvertToShamsi(DateTime.Parse(dt.Rows[0]["EventDayDate"].ToString()));
            EndDate.Text = Function.ConvertToShamsi(DateTime.Parse(dt.Rows[0]["EndEventDayDate"].ToString()));
        }
        else
        {
          
            StartDate.Text =dt.Rows[0]["EventDayDate"].ToString();
            EndDate.Text = dt.Rows[0]["EndEventDayDate"].ToString();

        }
        MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
       
        lblEventName.Text = " ویرایش اطلاعات  " + dt.Rows[0]["EventDayName"].ToString();
        drpCategory.Text =  dt.Rows[0]["CategoryId"].ToString();
        tbEventDayName.Text = dt.Rows[0]["EventDayName"].ToString();
        tbDescription.Text = dt.Rows[0]["EventDayDes"].ToString();
        chIsEnable.Checked = bool.Parse(dt.Rows[0]["IsActive"].ToString());
        chIsActiveForAdmin.Checked = bool.Parse(dt.Rows[0]["IsManagmentActive"].ToString());
        chOneChairEnable.Checked = bool.Parse(dt.Rows[0]["OneChairRestrictions"].ToString());
        chShowDiscount.Checked = bool.Parse(dt.Rows[0]["ShowDiscount"].ToString());
        chReducedAmountWithDiscount.Checked = bool.Parse(dt.Rows[0]["ReducedAmountWithDiscount"].ToString());
        chDisplay.Checked = bool.Parse(dt.Rows[0]["Display"].ToString());
        txtAlarm.Text = dt.Rows[0]["AlarmMessage"].ToString();
        if (!String.IsNullOrEmpty(dt.Rows[0]["ExpireTime"].ToString()))
        {
            CheckboxExpire.Checked = true;
            tblExpire.Visible = true;
            DateTime dtExpireTime = DateTime.Parse(dt.Rows[0]["ExpireTime"].ToString());
                       
            if (dtExpireTime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;

            TimeSelectorExpire.SetTime(dtExpireTime.Hour, dtExpireTime.Minute, am_pm);

        }
      
            DateTime dtime = DateTime.Parse(dt.Rows[0]["EventDayStartTime"].ToString());


            if (dtime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;

            TimeSelectorStart.SetTime(dtime.Hour, dtime.Minute, am_pm);

            DateTime dtime2 = DateTime.Parse(dt.Rows[0]["EventDayEndTime"].ToString());
            MKB.TimePicker.TimeSelector.AmPmSpec am_pm2;
            if (dtime2.Hour >= 12)
                am_pm2 = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm2 = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            TimeSelectorEnd.SetTime(dtime2.Hour >= 13 ? dtime2.Hour - 12 : dtime2.Hour, dtime2.Minute, am_pm2);
       

        if (bool.Parse(dt.Rows[0]["HallIsLessChair"].ToString()))
            divBlock.Visible = false;
        else
        {
            divBlock.Visible = true;
            BindDropDownPisition();
            BindGridBlock("", null);
        }

        //System.Globalization.CultureInfo ci2 = new System.Globalization.CultureInfo("fa-IR");
        //System.Threading.Thread.CurrentThread.CurrentCulture = ci2;
        //System.Threading.Thread.CurrentThread.CurrentUICulture = ci2;
        //ci2.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        //ci2.DateTimeFormat.LongDatePattern = "dddd, MMMM dd, yyyy";
        //ci2.DateTimeFormat.DateSeparator = "/";
    }
    protected void drpPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridBlock("",null);
    }
    protected void grvBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SelectAllRow")
        {
            List<Block> EventDayBlock = null;
            if (ViewState["EventDayBlock"] == null)
                EventDayBlock = new List<Block>();
            else
                EventDayBlock = (List<Block>)ViewState["EventDayBlock"];
            for (int i = 0; i < grvBlock.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grvBlock.Rows[i].FindControl("chbSelect");
                Label lblBlockId = (Label)grvBlock.Rows[i].FindControl("lblBlockId");
                Label lblBlockName = (Label)grvBlock.Rows[i].FindControl("lblBlockName");
                Label lblDirection = (Label)grvBlock.Rows[i].FindControl("lblDirection");
                if (ch.Checked)
                {
                    IEnumerable<Block> results = EventDayBlock.Where(x => x.BlockId == Int32.Parse(lblBlockId.Text));
                    if (results.Count() == 0)
                    // if (EventDayBlock.Select(b => b.BlockId == Int32.Parse(lblBlockId.Text)).Count() == 0)
                    {
                        EventDayBlock.Add(new Block()
                        {
                            BlockId = Int32.Parse(lblBlockId.Text),
                            BlockName = lblBlockName.Text,
                            edbId = null,
                            PositionName = drpPosition.SelectedItem.Text,
                            Direction = lblDirection.Text,
                            ChairTypeId = 0,
                            IsEnable = true,
                            Enable = "فعال"
                        });
                        ch.Checked = false;
                    }
                }
            }

            grvSelectBlock.DataSource = EventDayBlock;
            grvSelectBlock.DataBind();
            ViewState["EventDayBlock"] = EventDayBlock;


        }
    }
    protected void grvSelectBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            List<Block> EventDayBlock = null;
            EventDayBlock = (List<Block>)ViewState["EventDayBlock"];

            for (int i = 0; i < grvSelectBlock.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grvSelectBlock.Rows[i].FindControl("chbDelete");
                Label lblBlockId = (Label)grvSelectBlock.Rows[i].FindControl("lblBlockId");
                Label lbledbId = (Label)grvSelectBlock.Rows[i].FindControl("lbledbId");
                if (ch.Checked)
                {
                    // if(Request.QueryString["edId"]!=null)
                    // Dr_Delete = Block.CheckForDeleteRow(Int32.Parse(lblBlockId.Text), Int32.Parse(Request.QueryString["edId"]), Function.GetIntegerValue(lbledbId.Text));
                    //else
                    DataRow Dr_Delete = Block.CheckForDeleteRow(Int32.Parse(lblBlockId.Text), Function.GetIntegerValue(Request.QueryString["edId"]), Function.GetIntegerValue(lbledbId.Text));

                    if ((Dr_Delete[0].ToString() == "1" )||(bool.Parse(Dr_Delete[0].ToString())))
                    {
                        Block blc = EventDayBlock.Where(z => z.BlockId == Int32.Parse(lblBlockId.Text)).FirstOrDefault();
                        EventDayBlock.Remove(blc);
                    }
                    else
                    {
                        MessageBox.Message = "امکان حذف جایگاه فوق به دلیل انجام فرایند فروش بلیت در آن امکان پذیر نیست";
                        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                        MessageBox.Visible = true;
                        return;

                    }

                }
            }

            grvSelectBlock.DataSource = EventDayBlock;
            grvSelectBlock.DataBind();
            ViewState["EventDayBlock"] = EventDayBlock;

        }
        else if (e.CommandName == "PriceManage")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddParam('{0}','{1}','{2}')", info[0], "EventDaySetPrice.aspx", info[1] + "~" + Request.QueryString["EventId"]), true);


        }
        else if (e.CommandName == "showPrice")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddParam('{0}','{1}')", Request.QueryString["EventId"], "ShowPrice.aspx"), true);

        }
    }

    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlEnableStatus = (e.Row.FindControl("ddlEnableStatus") as DropDownList);
            ddlEnableStatus.Items.Add(new ListItem("غیرفعال", "0"));
            ddlEnableStatus.Items.Add(new ListItem("فعال", "1"));
            ddlEnableStatus.Items[1].Selected = true;


            DropDownList ddlChairType = (e.Row.FindControl("ddlChairType") as DropDownList);
            DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) });
            ddlChairType.DataSource = dsinfo.Tables[0];
            ddlChairType.DataTextField = "ChairTypeName";
            ddlChairType.DataValueField = "ChairTypeId";
            ddlChairType.DataBind();
            if (Request.QueryString["edId"] != null)
            {
                Label lblChairTypeId = (Label)e.Row.FindControl("lblChairTypeId");
                Label lblBlockId = (Label)e.Row.FindControl("lblBlockId");
                ddlChairType.SelectedValue = lblChairTypeId.Text;
                Label lblBlockEnable = (Label)e.Row.FindControl("lblBlockEnable");
                ddlEnableStatus.SelectedValue = (lblBlockEnable.Text == "فعال") ? "1" : "0";

            }


        }
    }

    public void BindDropDownPisition()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PositionBlock" });
       drpPosition.DataSource = dt;
       drpPosition.DataTextField = "Name";
       drpPosition.DataValueField = "Value";
       drpPosition.DataBind();
    }

    public void BindGridBlock(string hallName, int? hallId = null)
    {
        string EventId = "";
        int? HallId = null;
        if (hallId == null)
            HallId = Function.GetIntegerValue(ddNodes.KeyValue);
           
        else
           HallId = hallId;
        EventId = Request.QueryString["EventId"];
        DataTable dt = Block.GetBlokForEvent(Int32.Parse(EventId), Int32.Parse(drpPosition.SelectedValue),HallId);
        grvBlock.DataSource = dt;
        grvBlock.DataBind();
        if (Request.QueryString["edId"] != null)
        {
            DataTable dtEventDayBlock = Block.GetBlokForExistEventDay(Int32.Parse(Request.QueryString["edId"]), new object[] { "IsForLessChair", 0 });
            ViewState["EventDayBlock"] = dataTableToList(dtEventDayBlock);
        }
        if (hallId != null)
        {
            ddNodes.Text = hallName;
            ddNodes.KeyValue = HallId;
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

    private List<Block> dataTableToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new Block()
                             {
                                 BlockId = Convert.ToInt32(rw[0]),
                                 BlockName = rw[3].ToString(),
                                 PositionName = rw[7].ToString(),
                                 Direction = rw[6].ToString(),
                                 ChairTypeId = Int32.Parse(rw[1].ToString()),
                                 IsEnable = bool.Parse(rw[2].ToString()) ? true : false,
                                 Enable = bool.Parse(rw[2].ToString()) ? "فعال" : "غیر فعال",
                                 edbId = (int?)Function.GetIntegerValue(rw[8]),


                             }).ToList();

        return convertedList;
    }
    protected void btnInsert_Click(object sender, EventArgs e)
    {
      

       if ((divBlock.Visible)&& (grvSelectBlock.Rows.Count == 0) )
        {
            MessageBox.Message = "هیچ جایگاهی برای برگزاری کنسرت انتخاب نشده ";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }
        string EnterTime = "", EndTimestr = "";
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {
            if (DateTime.Compare((DateTime)Function.ConvertToMiladi(StartDate.Text), (DateTime)Function.ConvertToMiladi(EndDate.Text)) > 0)
            {
                MessageBox.Message = "تاریخ وارد شده برای شروع و پایان سانس قابل قبول نمی باشد.  ";
                MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                MessageBox.Visible = true;
                return;


            }
            int dtCmpr = Convert.ToInt32(DateTime.Compare(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())), Convert.ToDateTime(Function.ConvertToMiladi(EndDate.Text.ToString()))));

            if (dtCmpr == 0)//کنسرت در یک روز و تاریخ یکسان
            {
                string aa = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString()))).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string[] EnterTimeArr = starttime.ToString().Split(':');

                string[] EndTime = endtime.ToString().Split(':');



                if (((Int32.Parse(EnterTimeArr[0]) < Int32.Parse(CurrentTimeArr[0])) && (DateTime.Now == Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())))) || ((Int32.Parse(EnterTimeArr[0]) == Int32.Parse(CurrentTimeArr[0])) && (Int32.Parse(EnterTimeArr[1]) < Int32.Parse(CurrentTimeArr[1])) && (DateTime.Now == Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString())))))
                {
                    MessageBox.Message = "زمان وارد شده برای اجرای سانس فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                if ((Int32.Parse(EnterTimeArr[0]) > Int32.Parse(EndTime[0])) && (DateTime.Compare(DateTime.Parse(StartDate.Text), DateTime.Parse(EndDate.Text)) == 0))
                {
                    MessageBox.Message = "بازه زمانی تعریف شده برای سانس فوق صحیح نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }
            else if (dtCmpr == -1)//تاریخ شروع  و پایان یکی نیست
            {
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string aa = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(Function.ConvertToMiladi(StartDate.Text.ToString()))).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }


                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                EnterTime = starttime.ToString();
                string[] EnterTimeArr = EnterTime.Split(':');
                EndTimestr = endtime.ToString();
                string[] EndTime = EndTimestr.Split(':');
                if (Int32.Parse(CurrentTimeArr[0]) >= Int32.Parse(EnterTimeArr[0]))
                {
                    if (Int32.Parse(CurrentTimeArr[1]) == Int32.Parse(EnterTimeArr[1]))
                    {
                        MessageBox.Message = "زمان تعریف شده برای شروع سانس قابل قبول نمی باشد.";
                        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                        MessageBox.Visible = true;
                        return;
                    }
                }
            }
        }
        else
        {
            if (DateTime.Compare(Convert.ToDateTime(StartDate.Text), Convert.ToDateTime(EndDate.Text)) > 0)
            {
                MessageBox.Message = "تاریخ وارد شده برای شروع و پایان سانس قابل قبول نمی باشد.  ";
                MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                MessageBox.Visible = true;
                return;


            }
            int dtCmpr = Convert.ToInt32(DateTime.Compare(Convert.ToDateTime(StartDate.Text.ToString()), Convert.ToDateTime(EndDate.Text.ToString())));

            if (dtCmpr == 0)//کنسرت در یک روز و تاریخ یکسان
            {
                string aa = Convert.ToDateTime(DateTime.Now).Subtract(Convert.ToDateTime(StartDate.Text.ToString())).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string[] EnterTimeArr = starttime.ToString().Split(':');

                string[] EndTime = endtime.ToString().Split(':');



                if (((Int32.Parse(EnterTimeArr[0]) < Int32.Parse(CurrentTimeArr[0])) && (DateTime.Now.Date == Convert.ToDateTime(StartDate.Text.ToString()))) || ((Int32.Parse(EnterTimeArr[0]) == Int32.Parse(CurrentTimeArr[0])) && (Int32.Parse(EnterTimeArr[1]) < Int32.Parse(CurrentTimeArr[1])) && (DateTime.Now.Date == Convert.ToDateTime(StartDate.Text.ToString()))))
                {
                    MessageBox.Message = "زمان وارد شده برای اجرای سانس فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

                if ((Int32.Parse(EnterTimeArr[0]) > Int32.Parse(EndTime[0])) && (DateTime.Compare(DateTime.Parse(StartDate.Text), DateTime.Parse(EndDate.Text)) == 0))
                {
                    MessageBox.Message = "بازه زمانی تعریف شده برای سانس فوق صحیح نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }
            else if (dtCmpr == -1)//تاریخ شروع  و پایان یکی نیست
            {
                var starttime = TimeSelectorStart.Date.TimeOfDay;
                var endtime = TimeSelectorEnd.Date.TimeOfDay;
                string aa = Convert.ToDateTime(DateTime.Now.Date).Subtract(Convert.ToDateTime(StartDate.Text.ToString())).Days.ToString();
                if (Int32.Parse(aa) > 0)
                {
                    MessageBox.Message = "تاریخ  وارد شده برای اجرای سانس  فوق قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }


                string CurrentTime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();
                string[] CurrentTimeArr = CurrentTime.Split(':');
                EnterTime = starttime.ToString();
                string[] EnterTimeArr = EnterTime.Split(':');
                EndTimestr = endtime.ToString();
                string[] EndTime = EndTimestr.Split(':');
                if (Int32.Parse(CurrentTimeArr[0]) >= Int32.Parse(EnterTimeArr[0]))
                {
                    MessageBox.Message = "زمان تعریف شده برای شروع سانس قابل قبول نمی باشد.";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
            }




        }

        string timestart = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timestart24 = DateTime.Parse(timestart);
        timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);

        string timeEnd = TimeSelectorEnd.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timeEnd24 = DateTime.Parse(timeEnd);
        timeEnd = timeEnd24.ToString("HH:mm", CultureInfo.CurrentCulture);

        DataTable Dt_EventInfo = Event.SelectRow(Convert.ToInt32(Request.QueryString["EventId"]));
        int hallId = 0;
        if ((Dt_EventInfo.Rows[0]["HallId"].ToString().Length > 0)&&(Dt_EventInfo.Rows[0]["Type"].ToString()=="2"))
            hallId = Int32.Parse(Function.GetIntegerValue(Dt_EventInfo.Rows[0]["HallId"]).ToString());
        else
            hallId =Int32.Parse(ddNodes.KeyValue.ToString());
       

        if (Request.QueryString["edId"] != null)//ویرایش
        {
           
            bool IsForLessChair = true;//بدون انتخاب صندلی
            if (!Hall.CheckForHallIsLessChair(new object[] { "HallId", hallId }))//با انتخاب صندلی
                IsForLessChair = false;
            string Xml = "<root>";

            string ExprireTime = null;
            
            if (CheckboxExpire.Checked)
            {
                ExprireTime = TimeSelectorExpire.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                DateTime ExprireTime24 = DateTime.Parse(ExprireTime);
                ExprireTime = ExprireTime24.ToString("HH:mm", CultureInfo.CurrentCulture);
            }
            foreach (GridViewRow item in grvSelectBlock.Rows)
            {
                DropDownList ddltyp = item.FindControl("ddlChairType") as DropDownList;
                DropDownList ddlEnableStatus = item.FindControl("ddlEnableStatus") as DropDownList;
                Label lblBlockId = (Label)item.FindControl("lblBlockId");
                Label lbledbId = (Label)item.FindControl("lbledbId");

                Xml += "<item><edbId>" + lbledbId.Text + "</edbId><BlockId>" + lblBlockId.Text + "</BlockId><ChairTypeId>" + ddltyp.SelectedValue + "</ChairTypeId><Enable>" + ddlEnableStatus.SelectedValue + "</Enable><IsForLessChair>" + IsForLessChair + "</IsForLessChair></item>";


            }
            Xml += "</root>";
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                 EventDay.InsertRow(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, (DateTime)Function.ConvertToMiladi(StartDate.Text), (DateTime)Function.ConvertToMiladi(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked, chShowDiscount.Checked, hallId,chDisplay.Checked, ExprireTime, chReducedAmountWithDiscount.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["edId"]), "Data", Xml, "CategoryId", Function.GetIntegerValue(drpCategory.SelectedValue), "AlarmMessage", txtAlarm.Text });
            else
                EventDay.InsertRow(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, Convert.ToDateTime(StartDate.Text), Convert.ToDateTime(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked, chShowDiscount.Checked, hallId, chDisplay.Checked, ExprireTime, chReducedAmountWithDiscount.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["edId"]), "Data", Xml, "CategoryId", Function.GetIntegerValue(drpCategory.SelectedValue), "AlarmMessage", txtAlarm.Text });

            Response.Redirect("EventDayManage.aspx?EventId=" + Request.QueryString["EventId"] + "&HallType=" + (IsForLessChair?"1":"0" )+ "&Name=" + Request.QueryString["Name"]);

        }
        else//ثبت
        {
            string Xml = "<root>";
            bool IsForLessChair = true;//بدون انتخاب صندلی
            if (((Request.QueryString["HallType"] != null) && (Request.QueryString["HallType"] == "0")))//با انتخاب صندلی
                IsForLessChair = false;
            

            foreach (GridViewRow item in grvSelectBlock.Rows)
            {
                DropDownList ddltyp = item.FindControl("ddlChairType") as DropDownList;
                DropDownList ddlEnableStatus = item.FindControl("ddlEnableStatus") as DropDownList;
                Label lblBlockId = (Label)item.FindControl("lblBlockId");
                
                Xml += "<item><BlockId>" + lblBlockId.Text + "</BlockId><ChairTypeId>" + ddltyp.SelectedValue + "</ChairTypeId><Enable>" + ddlEnableStatus.SelectedValue + "</Enable><IsForLessChair>" + IsForLessChair + "</IsForLessChair></item>";


            }
            Xml += "</root>";

            string ExprireTime = null;
           

            if (CheckboxExpire.Checked)
            {
                ExprireTime= TimeSelectorExpire.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                DateTime ExprireTime24 = DateTime.Parse(ExprireTime);
                ExprireTime = ExprireTime24.ToString("HH:mm", CultureInfo.CurrentCulture);
            }
            DataRow Dr_Save = null;
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                Dr_Save = EventDay.InsertRow(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, (DateTime)Function.ConvertToMiladi(StartDate.Text), (DateTime)Function.ConvertToMiladi(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked, chShowDiscount.Checked, hallId,chDisplay.Checked,ExprireTime, chReducedAmountWithDiscount.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["edId"]), "Data", Xml ,"CategoryId",Function.GetIntegerValue(drpCategory.SelectedValue), "AlarmMessage",txtAlarm.Text });
            else
                Dr_Save = EventDay.InsertRow(Convert.ToInt32(Request.QueryString["EventId"]), tbEventDayName.Text, Convert.ToDateTime(StartDate.Text), Convert.ToDateTime(EndDate.Text), timestart, timeEnd, tbDescription.Text, chOneChairEnable.Checked, chIsEnable.Checked, chIsActiveForAdmin.Checked, chShowDiscount.Checked, hallId, chDisplay.Checked, ExprireTime, chReducedAmountWithDiscount.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["edId"]), "Data", Xml, "CategoryId", Function.GetIntegerValue(drpCategory.SelectedValue), "AlarmMessage", txtAlarm.Text });


            Response.Redirect("EventDayManage.aspx?EventId=" + Request.QueryString["EventId"] + "&HallType=" + (IsForLessChair ? "1" : "0") + "&Name=" + Request.QueryString["Name"]);
        }




    }

    [WebMethod]
    public static bool CheckType(int HallId)
    {
        DataRow dr = Hall.GetType(new object[] { "HallId", HallId });
        int type = Int32.Parse(dr[0].ToString());

        if (type == 2)

            return true;

        else
            return false;



       



    }
  
  

   

    protected void tvNodes_NodeClick(object source, TreeViewNodeEventArgs e)
    {
        DataRow dr= Hall.GetType(new object[] { "HallId", Int32.Parse(e.Node.Name.ToString()) });
        int type = Int32.Parse(dr[0].ToString());
        ddNodes.Text = e.Node.Text;
        ddNodes.KeyValue = e.Node.Name;
        if (type== 2)
        {
            if (!bool.Parse(dr[1].ToString()))
            {
                BindDropDownPisition();
                BindGridBlock(e.Node.Text, Int32.Parse(e.Node.Name.ToString()));
                divBlock.Visible = true;
            }
            else
                divBlock.Visible = false;
        }
    }

    protected void chCheckboxExpire_CheckedChanged(object sender, EventArgs e)
    {
        if(CheckboxExpire.Checked)
            tblExpire.Visible = true;
        else
            tblExpire.Visible = false;
        //tblExpire.Visible = true;
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {


       
        DataRow dr = Hall.GetType(new object[] { "HallId", Int32.Parse(drpHallCategory.Value.ToString()) });
        int type = Int32.Parse(dr[0].ToString());
        if (type == 2)
        {
            if (!bool.Parse(dr[1].ToString()))
            {
                BindDropDownPisition();
                BindGridBlock(drpHallCategory.Text, Int32.Parse(drpHallCategory.Value.ToString()));
                divBlock.Visible = true;
                ddNodes.Value = drpHallCategory.Value.ToString();
                ddNodes.Text = drpHallCategory.Text;
                ddNodes.KeyValue = drpHallCategory.Value.ToString();
            }
            else
            {
                divBlock.Visible = false;
                ddNodes.Value = drpHallCategory.Value.ToString();
                ddNodes.Text = drpHallCategory.Text;
                ddNodes.KeyValue = drpHallCategory.Value.ToString();
            }
        }
        else
        {
            ddNodes.Value = null;
            divBlock.Visible = false;

        }

    }
}