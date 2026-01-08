using ConnLibrary;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddSansHall : System.Web.UI.Page
{
    public static List<HallSans> HallSansList = new List<HallSans>();
    public static DataTable dtHallSansDate = new DataTable();
    public static DataTable dtHallSansDateSpacific = new DataTable();
    public static int Countdisable = 0;
    public static int HallSansDateId;
    public static int HallSansId;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");

        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (Request.UrlReferrer != null)
            {
                ViewState["RefUrl"] = Request.UrlReferrer;//آدرس صفحه ای که از آن به این آمده ایم
            }

            if (Request.QueryString["Id"] == null)
            {
                Response.Redirect(ViewState["RefUrl"].ToString());

            }
            lblHallName.Text = "ایجاد جلسه برای   " + Request.QueryString["Name"].ToString();
            lblsansTime.Text = Request.QueryString["SansTime"].ToString();
            lblStartDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["StartDate"]));
            lblEndDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["EndDate"]));
            lblPrice.Text = Int64.Parse(Request.QueryString["Price"].ToString()).ToString("N0");
            lblPriceType.Text = Request.QueryString["PriceType"].ToString();

        }
    }


    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {
        //HallSportInfoManage.aspx? HallId = 2196 & PageIndex = 0 & Name = سالن3
        Response.Redirect("HallSansManage.aspx?HallId=" + Request.QueryString["HallId"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&Id=" + Request.QueryString["Id"] + "&Name=" + Request.QueryString["Name"] + "&StartDate=" + Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["StartDate"])) + "&EndDate=" + Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["EndDate"])));

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        dtHallSansDate = new DataTable();
        dtHallSansDate.Clear();
        dtHallSansDate.Columns.Add("Id", typeof(int));
        dtHallSansDate.Columns.Add("HallSansId", typeof(int));
        dtHallSansDate.Columns.Add("DateCaption", typeof(string));
        dtHallSansDate.Columns.Add("date", typeof(DateTime));
        dtHallSansDate.Columns.Add("DayId", typeof(int));
        dtHallSansDate.Columns.Add("Price", typeof(Int64));
        dtHallSansDate.Columns.Add("IsActive", typeof(bool));

        dtHallSansDateSpacific = new DataTable();
        dtHallSansDateSpacific.Clear();
        dtHallSansDateSpacific.Columns.Add("Id", typeof(int));
        dtHallSansDateSpacific.Columns.Add("HallSansDateId", typeof(int));
        DataColumn column = new DataColumn();
        column.DataType = System.Type.GetType("System.Int32");
        column.ColumnName = "Price";
        column.AllowDBNull = true;
        dtHallSansDateSpacific.Columns.Add(column);
        dtHallSansDateSpacific.Columns.Add("IsActive", typeof(bool));


        int step = 1;


        HallSansList = new List<HallSans>();
        string StepTime = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);

        int MaxCount = (24 * 60) / (Int32.Parse(lblsansTime.Text));
        if (Int32.Parse(txtCount.Text) > MaxCount)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  حداکثر تعداد جلسه قابل قبول با توجه به زمان هر جلسه" + MaxCount.ToString() + " می باشد "), true);
            return;

        }



        while (step <= Int32.Parse(txtCount.Text))
        {
            string timestart = "", timeend = ""; ;

            DateTime timestart24 = DateTime.Parse(StepTime);
            timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);
            timestart24 = timestart24.AddMinutes(double.Parse(lblsansTime.Text));
            timeend = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);
            StepTime = timeend;
            HallSans item = new HallSans();
            item.HallSansId = step;
            item.SansPrice = Int64.Parse(lblPrice.Text.Replace(",", ""));
            item.HallSportId = Int32.Parse(Request.QueryString["Id"]);
            item.StartSansTime = timestart;
            item.EndSansTime = timeend;
            item.IsActive = true;
            item.SansTime = timestart + "-" + timeend;
            item.SansCaption = "";
            item.ShowCaption = true;
            HallSansList.Add(item);
            step++;
        }
        Bindgrid();
        grdsans.Visible = true;
        btnshow.Visible = true;
        ltrSansList.Text = "";


    }
    public void Bindgrid()
    {
        grdsans.DataSource = HallSansList;
        grdsans.DataBind();

    }
    protected void grdsans_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdsans.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void grdsans_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteRow")
        {
            int HallSansId = Int32.Parse(e.CommandArgument.ToString());


            var obj2 = HallSansList.FirstOrDefault(x => x.HallSansId == HallSansId);

            if (obj2 != null) HallSansList.Remove(obj2);


            for (int i = HallSansId, j = 0; i <= HallSansList.Count; i++, j++)
                HallSansList.First(x => x.HallSansId == (i + 1)).HallSansId = (HallSansId) + j;

            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات حذف انجام شد"), true);
        }
        else if (e.CommandName == "EditRow")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            lblModalTitle.Text = "ویرایش اطلاعات جلسه " + info[1];
            HallSansId = Int32.Parse(info[0]);
            string[] SansTime = info[1].Split('-');
            DateTime sdtime = DateTime.Parse(SansTime[0]);
            MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
            if (sdtime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            FromTimeSelector.SetTime(sdtime.Hour, sdtime.Minute, am_pm);

            DateTime edtime = DateTime.Parse(SansTime[1]);
            if (sdtime.Hour >= 13)
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
            else
                am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
            ToTimeSelector.SetTime(edtime.Hour>12? edtime.Hour-12: edtime.Hour, edtime.Minute, am_pm);
            txtCaption.Text = info[2];
            chShowCaption.Checked = bool.Parse(info[3]);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);
        }
        else if (e.CommandName == "ShowCaption")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int SansId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            var obj2 = HallSansList.FirstOrDefault(x => x.HallSansId == SansId);
            obj2.ShowCaption = showInList;
            Bindgrid();


        }
    }
    protected void grdsans_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataRowView drv = e.Row.DataItem as DataRowView;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if ((e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                MKB.TimePicker.TimeSelector ts = (MKB.TimePicker.TimeSelector)e.Row.FindControl("tsStart");
                MKB.TimePicker.TimeSelector es = (MKB.TimePicker.TimeSelector)e.Row.FindControl("tsEnd");
                Label lblStartSansTime = (Label)e.Row.FindControl("lblstime");
                Label lblEndSansTime = (Label)e.Row.FindControl("lbletime");

                DateTime dtime = DateTime.Parse(lblStartSansTime.Text);
                MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
                if ((dtime.ToString("tt") == "AM") || (dtime.ToString("tt") == "ق.ظ"))
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                }
                else
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                }
                ts.SetTime(dtime.Hour, dtime.Minute, am_pm);

                dtime = DateTime.Parse(lblEndSansTime.Text);
                if ((dtime.ToString("tt") == "AM") || (dtime.ToString("tt") == "ق.ظ"))
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                }
                else
                {
                    am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                }
                es.SetTime(dtime.Hour, dtime.Minute, am_pm);
            }
        }
    }
    protected void btnshow_Click(object sender, EventArgs e)
    {

        if (HallSansList.Count > 0)
        {
            BindDropDownPrice();
            pnlDetaildate.Visible = true;
            dtHallSansDateSpacific.Clear();
            dtHallSansDate.Clear();
            int index = 1;
            for (int i = 0; i < HallSansList.Count; i++)
            {
                DateTime StartDate = (DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text);
                DateTime EndDate = (DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text);
                for (var day = StartDate.Date; day.Date <= EndDate.Date; day = day.AddDays(1))
                {
                    var persianDate = new PersianDateTime(day);
                    dtHallSansDate.Rows.Add(index, HallSansList[i].HallSansId, persianDate.Date, day, persianDate.Date.DayOfWeek, Int64.Parse(lblPrice.Text.Replace(",", "")), true);
                    index++;
                }


            }
            DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
            lblCurentDate.Text = SDate.ToString();
            CreateDays(7);

            pnlDetail.Visible = true;
            btnNext.Visible = btnPrevious.Visible = true;
            btnNext.Enabled = true;
            btnPrevious.Enabled = false;

            chHallSans.DataSource = HallSansList;
            chHallSans.TextField = "SansTime";
            chHallSans.ValueField = "HallSansId";
            chHallSans.DataBind();

            txtStartDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["StartDate"]));
            txtEndDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["EndDate"]));
            chActive.Checked = false;
            BindDropDays();
        }
        else
        {
            pnlDetaildate.Visible = false;
            btnshow.Visible = false;
            grdsans.Visible = false;

        }
    }

    public void CreateDays(int step)
    {
        if (dtHallSansDate.Rows.Count > 0)
        {

            ltrSansList.Text = @"<div>
                                     <div>
                                               <table style='width: 100% !important' id='SansTime' class='table table-bordered table-sport'>
                                               <thead>
                                               <tr>
                                               <th style='width: 11% !important;'></th>";




            for (int j = 0; j < 7; j++)//ساخت هدر جدول
            {
                var persianDate = new PersianDateTime(DateTime.Parse(lblCurentDate.Text).AddDays(j));
                lblFirstDayOfWeek.Text = DateTime.Parse(lblCurentDate.Text).ToString();
                string d = persianDate.DayName + " " + persianDate.Date.Month + "/" + persianDate.Date.Day;
                ltrSansList.Text += @"<th style='width: 13%;text-align: center'> " + d + @"</th>";


            }

            ltrSansList.Text += @" </tr></thead><tbody>";
            DataView dvEvents = dtHallSansDate.DefaultView;
            if (step > 0)
                dvEvents.RowFilter = "date >= '" + DateTime.Parse(lblCurentDate.Text) + "' and date <= '" + (DateTime.Parse(lblCurentDate.Text)).AddDays(step - 1) + "'";
            else
                dvEvents.RowFilter = "date >= '" + DateTime.Parse(lblCurentDate.Text) + "' and date <= '" + (DateTime.Parse(lblCurentDate.Text)).AddDays(-(step + 1)) + "'";
            DataTable dtHallSans = Helper.LINQToDataTable(HallSansList);
            for (int i = 0; i < dtHallSans.Rows.Count; i++)

            {

                ltrSansList.Text += @"<tr> <th scope='row'>" + dtHallSans.Rows[i]["SansTime"].ToString() + @"</th>";

                for (int j = 0; j < dvEvents.Count; j++)
                {
                    if (dvEvents[j]["HallSansId"].ToString() == dtHallSans.Rows[i]["HallSansId"].ToString())
                        if (bool.Parse(dvEvents[j]["IsActive"].ToString()))
                            ltrSansList.Text += @" <td style='text-align: center;' ><div>" + (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")) + @" </div></td>";
                        else
                            ltrSansList.Text += @" <td style='background-color:#80808033;text-align: center;'><div>" + (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")) + @" </div></td>";

                }


                ltrSansList.Text += @"</tr>";
            }

            ltrSansList.Text += "  </tbody></table></div></div>";
            if (step > 0)
                lblCurentDate.Text = (DateTime.Parse(lblCurentDate.Text)).AddDays(step).ToString();
            else
                lblCurentDate.Text = (DateTime.Parse(lblCurentDate.Text)).AddDays(-(step)).ToString();
        }
        else
        {
            pnlDetaildate.Visible = false;
            btnshow.Visible = false;
            grdsans.Visible = false;

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {

        DataSet ds = ChairType.SelectAll(null, null, new object[] { "HallId", Request.QueryString["HallId"] });
        DataTable dtChairType = ds.Tables[0];
        if (dtHallSansDate.Rows.Count > 0)
        {
            if (!((((DateTime)PublicMethod.ConvertToMiladi(txtStartDate.Text)).Date >= ((DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtStartDate.Text)).Date <= ((DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtEndDate.Text)).Date >= ((DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtEndDate.Text)).Date <= ((DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text)))))
            {

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "تاریخ وارد شده ،خارج از تاریخ اعتبار جلسه می باشد  ."), true);


            }
            else
            {
                DataView dvDates = dtHallSansDate.DefaultView;

                int HallsansId = 0;
                int index = dtHallSansDateSpacific.Rows.Count;
                bool IsSelectSans = false;
                bool Isselectday = false;
                for (int i = 0; i < ChlistDay.Items.Count; i++)
                {
                    if (ChlistDay.Items[i].Selected)
                    {
                        Isselectday = true;
                        break;
                    }
                }
                for (int i = 0; i < chHallSans.Items.Count; i++)
                {
                    if (chHallSans.Items[i].Selected)
                    {
                        IsSelectSans = true;
                        break;
                    }
                }
                string message = "";
                if (!Isselectday)
                    message = "کاربر گرامی ،روز هفته را مشخص کنید." + "\\n";
                if (!IsSelectSans)
                    message += "کاربر گرامی ،جلسه مورد نظر را مشخص کنید" + "\\n";
                if (Int32.Parse(drpPrice.SelectedValue) == -1 && !chActive.Checked)
                    message += "کاربر گرامی ،عملیات تغییر قیمت و یا غیر فعال کردن جلسه را اعمال کنید. ";

                if (message.Length > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", message), true);
                    return;
                }
               
               for (int m = 0; m < chHallSans.Items.Count; m++)
                    {
                        if (chHallSans.Items[m].Selected)
                        {
                            HallsansId = Int32.Parse(chHallSans.Items[m].Value.ToString());
                            dvDates.RowFilter = "HallSansId=" + HallsansId.ToString() + " and  date >= '" + ((DateTime)PublicMethod.ConvertToMiladi(txtStartDate.Text)).Date + "' and date <= '" + ((DateTime)PublicMethod.ConvertToMiladi(txtEndDate.Text)).Date + "'";

                            foreach (DataRowView rowView in dvDates)
                            {

                                DataRow row = rowView.Row;

                                for (int i = 0; i < ChlistDay.Items.Count; i++)
                                {
                                    if (ChlistDay.Items[i].Selected)
                                    {
                                        string day = DateTime.Parse(row.ItemArray[3].ToString()).DayOfWeek.ToString();
                                        int DayId = 0;
                                        switch (day)
                                        {
                                            case "Sunday":
                                                DayId = 1;
                                                break;
                                            case "Monday":
                                                DayId = 2;
                                                break;
                                            case "Tuesday":
                                                DayId = 3;
                                                break;
                                            case "Wednesday":
                                                DayId = 4;
                                                break;
                                            case "Thursday":
                                                DayId = 5;
                                                break;
                                            case "Friday":
                                                DayId = 6;
                                                break;
                                            case "Saturday":
                                                DayId = 0;
                                                break;

                                        }
                                        if (DayId == Int16.Parse(ChlistDay.Items[i].Value.ToString()))
                                        {
                                            index++;
                                            DataRow dr = dtHallSansDate.Select("Id=" + row.ItemArray[0].ToString()).FirstOrDefault(); // finds all rows with id==2 and selects first or null if haven't found any
                                            if (dr != null)
                                            {
                                                if (Int32.Parse(drpPrice.SelectedValue) != -1)
                                                {
                                                    DataRow[] drChairType = dtChairType.Select("ChairTypeId = " + drpPrice.SelectedValue);
                                                    dr["Price"] = Int64.Parse(drChairType[0]["ChairTypePrice"].ToString());
                                                }
                                                else
                                                    dr["Price"] = DBNull.Value;

                                                dr["IsActive"] = !chActive.Checked;
                                                if (chActive.Checked)
                                                    Countdisable++;
                                            }
                                            ////////////////////////////////////////////////////////////////////////////////////
                                            DataRow drExistRecord = dtHallSansDateSpacific.Select("HallSansDateId=" + dr.ItemArray[0].ToString()).FirstOrDefault();
                                            if (drExistRecord != null)
                                            {
                                                drExistRecord["Price"] = (Int32.Parse(drpPrice.SelectedValue) != -1) ? Convert.ToInt32(drpPrice.SelectedValue) : (Int32?)null;
                                                drExistRecord["IsActive"] = !chActive.Checked;
                                            }
                                            else
                                                dtHallSansDateSpacific.Rows.Add(index, row.ItemArray[0], (Int32.Parse(drpPrice.SelectedValue) != -1) ? Convert.ToInt32(drpPrice.SelectedValue) : (Int32?)null, !chActive.Checked);
                                        }
                                    }
                                }


                            }

                        }
                    }



                    DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
                    lblCurentDate.Text = SDate.ToString();
                    CreateDays(7);
                    for (int i = 0; i < ChlistDay.Items.Count; i++)
                        ChlistDay.Items[i].Selected = false;
                    for (int i = 0; i < chHallSans.Items.Count; i++)
                        chHallSans.Items[i].Selected = false;
                    chkSel.Checked = false;
                    chDays2.Checked = false;
                    chActive.Checked = false;
                    txtStartDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["StartDate"]));
                    txtEndDate.Text = Function.ConvertToShamsi(DateTime.Parse(Request.QueryString["EndDate"]));
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "تغییرات اعمال شد ."), true);
                }
            
        }
        else
        {
            pnlDetaildate.Visible = false;
            btnshow.Visible = false;
            grdsans.Visible = false;


        }
        }
        protected void btnEndSave_Click(object sender, EventArgs e)
        {
            if (HallSansList.Count > 0)
            {
                DBConnectionManager connManager = new DBConnectionManager();
                int bulkInsertSessionId = 0;
                string connString = System.Configuration.ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;

                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connString))
                {

                    conn.Open();

                    using (System.Data.SqlClient.SqlTransaction tran = conn.BeginTransaction())
                    {

                        System.Data.SqlClient.SqlCommand cmd =
                            new System.Data.SqlClient.SqlCommand(
                                "INSERT INTO [Concert].[BulkInsertSession]([TsCreated]) VALUES (CURRENT_TIMESTAMP)", conn, tran);

                        cmd.ExecuteNonQuery();

                        cmd = new System.Data.SqlClient.SqlCommand(
                            "SELECT [BulkInsertSessionID] FROM [Concert].[BulkInsertSession] " +
                            "WHERE @@ROWCOUNT > 0 and [BulkInsertSessionID] = SCOPE_IDENTITY()", conn, tran);

                        bulkInsertSessionId = (int)cmd.ExecuteScalar();
                        tran.Commit();
                        conn.Close();

                    }
                }


                List<MainHallSans> MainHallSansList = new List<MainHallSans>();
                foreach (var hallSans in HallSansList)
                {
                    MainHallSans item = new MainHallSans();
                    item.HallSansId = hallSans.HallSansId;
                    item.HallSportId = hallSans.HallSportId;
                    item.FromTime = hallSans.StartSansTime.Trim();
                    item.ToTime = hallSans.EndSansTime.Trim();
                    item.BulkInsertSessionID = bulkInsertSessionId;
                    item.SansCaption = hallSans.SansCaption.Trim();
                    item.ShowCaption = hallSans.ShowCaption;
                    DateTime d1 = (DateTime)Function.ConvertToMiladi(lblStartDate.Text);
                    DateTime d2 = (DateTime)Function.ConvertToMiladi(lblEndDate.Text);
                    var query = from row in dtHallSansDate.AsEnumerable()
                                where (row.Field<bool>("IsActive") == false) && (row.Field<int>("HallSansId") == hallSans.HallSansId)
                                group row by row.Field<int>("HallSansId") into sales
                                orderby sales.Key
                                select new
                                {
                                    HallSansId = sales.Key,
                                    CountOfClients = sales.Count()
                                };
                    if (query.Count() > 0)
                        foreach (var Sans in query)
                        {
                            if (Sans.HallSansId == hallSans.HallSansId)
                                item.ChairCount = (((d2.Date - d1.Date).Days) + 1) - Sans.CountOfClients;

                        }
                    else
                        item.ChairCount = (((d2.Date - d1.Date).Days) + 1);


                    MainHallSansList.Add(item);

                }
                bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.HallSans", MainHallSansList);//ذخیره اطلاعات جدول HallSans
                if (result)//ذخیره اطلاعات جدول HallSansDate
                {

                    DataTable dtGetHallSansId = Hall.HallSans_GetHallSansListId(bulkInsertSessionId);

                    var results = (from table1 in dtHallSansDate.AsEnumerable()
                                   join table2 in dtGetHallSansId.AsEnumerable() on (Int32)table1["HallSansId"] equals (Int32)table2["SansId"]
                                   select new
                                   {
                                       Id = (Int32)table1["Id"],
                                       HallSansId = (Int32)table2["HallSansId"],
                                       date = (DateTime)table1["date"],
                                       DayId = (int)table1["DayId"],
                                       IsActive = true,
                                       //BulkInsertSessionID= bulkInsertSessionId
                                   }).ToList();

                    bool resultSansDate = connManager.Connection.ExecuteSqlBulkCopy("Concert.HallSansDate", results);//ذخیره اطلاعات جدول HallSansDate
                    if (resultSansDate)
                    {
                        if (dtHallSansDateSpacific.Rows.Count > 0)
                        {
                            DataTable dtHallSansDatelist = Hall.HallSansDate_GetHallSansDateList(bulkInsertSessionId);

                            var DateSpacificresults = (from table1 in dtHallSansDateSpacific.AsEnumerable()
                                                       join table2 in dtHallSansDatelist.AsEnumerable() on (Int32)table1["HallSansDateId"] equals (Int32)table2["DateId"]
                                                       where (((Int32)table1["Price"] != (Int32)table2["DefaultPrice"]) || ((Int32)table1["Price"] == (Int32)table2["DefaultPrice"] && ((bool)table1["IsActive"] == false)) || ((Int32)table1["Price"] != (Int32)table2["DefaultPrice"] && ((bool)table1["IsActive"] == false)))
                                                       select new
                                                       {
                                                           Id = (int)table1["Id"],
                                                           HallSansDateId = (int)table2["HallSansDateId"],
                                                           Price = (table1["Price"].ToString().Length == 0 ? (Int32?)null : (Int32)table1["Price"]),
                                                           IsActive = (table1["IsActive"].ToString().Length == 0 ? (bool?)null : Convert.ToBoolean(table1["IsActive"])),
                                                           BulkInsertSessionID = bulkInsertSessionId,//for set identity 
                                                           HallSansId = (int)table2["HallSansId"],
                                                       }).ToList();

                            var HallSansListStatic = DateSpacificresults.Where(item => item.IsActive == true)
                                 .GroupBy(item => new
                                 {
                                     item.HallSansId,
                                     item.Price,

                                 })
                                .Select(group => new { HallsansId = group.Key.HallSansId, ChairTypeId = group.Key.Price, CountRecord = group.ToList().Count() })
                                .ToList();

                            var DateSpacificresultsEnd = DateSpacificresults.Select(x => new { x.Id, x.HallSansDateId, x.Price, x.IsActive, x.BulkInsertSessionID }).ToList();
                            bool resultSansDateException = connManager.Connection.ExecuteSqlBulkCopy("Concert.HallSansDateException", DateSpacificresultsEnd);//ذخیره اطلاعات جدول HallSansDateException
                                                                                                                                                              //if (resultSansDateException)
                                                                                                                                                              //{
                                                                                                                                                              //    DataRow Dr_SaveChange = Portal.Hall.SaleStatisticsHallAdd(new object[] { "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]) });

                            //}


                        }
                        //if (resultSansDateException)
                        // {
                        DataRow Dr_SaveChange = Portal.Hall.SaleStatisticsHallAdd(new object[] { "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]), "HallSportInfoId", Function.GetIntegerValue(Request.QueryString["Id"]) });

                        //  }

                    }

                }
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connString))
                {

                    conn.Open();

                    using (System.Data.SqlClient.SqlTransaction tran = conn.BeginTransaction())
                    {
                        System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(
                                                                    "DELETE FROM [Concert].[BulkInsertSession] " +
                                                                    "WHERE [BulkInsertSessionID] = @bulkInsertSessionId", conn, tran);
                        cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@BulkInsertSessionID", bulkInsertSessionId));
                        cmd.ExecuteNonQuery();

                        tran.Commit();
                    }
                }
                dtHallSansDate = null;
                dtHallSansDateSpacific = null;
                HallSansList = null;
                Response.Redirect("HallSportInfoManage.aspx?HallId=" + Request.QueryString["HallId"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&Name=" + Request.QueryString["Name"]);


            }
            else
            {
                pnlDetaildate.Visible = false;
                btnshow.Visible = false;
                grdsans.Visible = false;

            }


        }
        static int ReturnDayCount(DateTime inDate)
        {
            return (inDate.Day % 7) == 0 ? (inDate.Day / 7) : (inDate.Day / 7) + 1;
        }




    public class HallSans
    {
        public int HallSansId { get; set; }
        public string StartSansTime { get; set; }
        public string EndSansTime { get; set; }
        public string SansTime { get; set; }
        public Int64 SansPrice { get; set; }
        public bool IsActive { get; set; }
        public int HallSportId { get; set; }
        public string SansCaption { get; set; }
        public bool ShowCaption { get; set; }


    }

    public class MainHallSans
    {
        public int HallSansId { get; set; }
        public int HallSportId { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public int BulkInsertSessionID { get; set; }
        public string SansCaption { get; set; }
        public bool ShowCaption { get; set; }
        public int ChairCount { get; set; }

    }

    public class HallSansDate
    {
        public Int32 HallSansDateId { get; set; }

        public Int32 HallSansId { get; set; }

        public DateTime Date { get; set; }

        public Int16 DayId { get; set; }

        public bool IsActive { get; set; }

        // public int BulkInsertSessionID { get; set; }


    }
    public class HallSansDateException
    {
        public Int32 HallSansDateExceptionId { get; set; }

        public Int32 HallSansDateId { get; set; }

        public Int64? Price { get; set; }

        public bool? IsActive { get; set; }


    }

    private List<HallSansDate> dataTableToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new HallSansDate()
                             {
                                 HallSansDateId = Convert.ToInt32(rw[0]),
                                 HallSansId = Convert.ToInt32(rw[1]),
                                 Date = Convert.ToDateTime(rw[2]),
                                 DayId = Convert.ToInt16(rw[3]),
                                 IsActive = Convert.ToBoolean(rw[4]),

                             }).ToList();

        return convertedList;
    }

    private List<HallSansDateException> dataTableDateExceptionToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new HallSansDateException()
                             {
                                 HallSansDateExceptionId = Convert.ToInt32(rw[0]),
                                 HallSansDateId = Convert.ToInt32(rw[1]),
                                 Price = Convert.ToInt16(rw[2]),
                                 IsActive = Convert.ToBoolean(rw[3]),

                             }).ToList();

        return convertedList;
    }



    protected void btnNext_Click(object sender, EventArgs e)
    {
        int Step = 0;

        if (DateTime.Parse(lblCurentDate.Text).AddDays(6) <= (DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text))
            Step = 7;

        else
        {
            int diffrent = ((DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text)).Day - DateTime.Parse(lblCurentDate.Text).Day + 1;
            Step = diffrent;
            btnNext.Enabled = false;
        }
        CreateDays(Step);
        btnPrevious.Enabled = true;
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        int Step = 0;
        bool exists = dtHallSansDate.AsEnumerable().Where(c => c.Field<DateTime>("Date").Date.Equals(lblCurentDate.Text)).Count() > 0;
        if (exists)
            lblCurentDate.Text = DateTime.Parse(lblCurentDate.Text).AddDays(-14).ToString();
        else
        {
            lblCurentDate.Text = DateTime.Parse(lblFirstDayOfWeek.Text).AddDays(-7).ToString();

        }

        if (DateTime.Parse(lblCurentDate.Text) >= (DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text))
            Step = 7;

        int diffrent = (DateTime.Parse(lblCurentDate.Text) - ((DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text))).Days;
        if (diffrent == 0)
            btnPrevious.Enabled = false;

        CreateDays(Step);
        btnNext.Enabled = true;
    }

  
    protected void btnEditSans_Click(object sender, EventArgs e)
    {
        if (HallSansList.Count > 0)
        {
            string timestart = FromTimeSelector.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime timestart24 = DateTime.Parse(timestart);
            timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);

            string timeEnd = ToTimeSelector.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime timeEnd24 = DateTime.Parse(timeEnd);
            timeEnd = timeEnd24.ToString("HH:mm", CultureInfo.CurrentCulture);
            string[] EnterStartTime = timestart.ToString().Split(':');
            string[] EnterEndTime = timeEnd.ToString().Split(':');
            string msg = "";

            if (Int32.Parse(EnterStartTime[0]) > Int32.Parse(EnterEndTime[0]))
            {
                msg = "بازه زمانی تعریف شده برای جلسه فوق صحیح نمی باشد.";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("ShowMessage('{0}')", msg), true);
                return;
            }
            DateTime dtimestart = DateTime.Parse(timestart, System.Globalization.CultureInfo.CurrentCulture);
            DateTime dtimeEnd = DateTime.Parse(timeEnd, System.Globalization.CultureInfo.CurrentCulture);
            bool exists = false;
            foreach (var items in HallSansList)
            {

                DateTime FromTime = DateTime.Parse(items.StartSansTime, System.Globalization.CultureInfo.CurrentCulture);
                DateTime ToTime = DateTime.Parse(items.EndSansTime, System.Globalization.CultureInfo.CurrentCulture);

                if ((items.HallSansId.ToString() != HallSansId.ToString()) && ((dtimeEnd > FromTime && dtimeEnd <= ToTime) || (dtimestart >= FromTime && dtimestart < ToTime) || ((ToTime > dtimestart && dtimestart < ToTime) && (FromTime < dtimeEnd))))
                    exists = true;

                if (exists)
                    break;
                else if ((items.HallSansId.ToString() == HallSansId.ToString()))
                {

                    items.StartSansTime = timestart;
                    items.EndSansTime = timeEnd;
                    items.SansTime = timestart + " - " + timeEnd;
                    items.SansCaption = txtCaption.Text;
                    items.ShowCaption = chShowCaption.Checked;
                }

            }
            if (exists)
                msg += "جلسه درحال ویرایش  تداخل زمانی با سایر جلسه ها دارد .";

            if (msg.Length > 0)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("ShowMessage('{0}')", msg), true);
                return;
            }


            grdsans.DataSource = HallSansList;
            grdsans.DataBind();
            UpdatePanel.Update();////////////////////
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("ShowMessage('{0}')", " ویرایش رکورد با موفقیت انجام شد"), true);


        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "HidePopup();", true);
        }

    }

    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }

    public void BindDropDownPrice()
    {
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "HallId", Int32.Parse(Request.QueryString["HallId"]) });
        DataTable dt = dsinfo.Tables[0];
        drpPrice.DataSource = dt;
        drpPrice.DataTextField = "ChairTypeName";
        drpPrice.DataValueField = "ChairTypeId";
        drpPrice.DataBind();
        drpPrice.Items.Insert(0, new ListItem("انتخاب قیمت", "-1")); //updated c
        drpPrice.Items[0].Selected = true;

    }

    protected void chHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chkSel.Checked && chHallSans.SelectedItems.Count != chHallSans.Items.Count)
            chkSel.Checked = false;
    }
    protected void ChlistDay_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chDays2.Checked && ChlistDay.SelectedItems.Count != ChlistDay.Items.Count)
            chDays2.Checked = false;
    }

    private void BindDropDays()
    {
        DataTable dt = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumDayOfWeek));
        ChlistDay.DataSource = dt;
        ChlistDay.TextField = "Desc";
        ChlistDay.ValueField = "Id";
        ChlistDay.DataBind();


    }
}