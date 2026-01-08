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
    public static DataTable dtHallSans = new DataTable();
    public static DataTable dtHallSansDate = new DataTable();
    public static DataTable dtHallSansDateSpacific = new DataTable();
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
           // chActive.Items[1].Selected = true;
            if (Request.QueryString["Id"] == null)
            {
                Response.Redirect(ViewState["RefUrl"].ToString());

            }
            lblHallName.Text = "ویرایش اطلاعات     " + Request.QueryString["Name"].ToString();
            BindDropDownPrice();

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
            dtHallSansDateSpacific.Columns.Add("MainRecord", typeof(bool));
            DataColumn columnp = new DataColumn();
            columnp.DataType = System.Type.GetType("System.Int32");
            columnp.ColumnName = "DefaultPrice";
            columnp.AllowDBNull = true;
            dtHallSansDateSpacific.Columns.Add(columnp);
            dtHallSansDateSpacific.Columns.Add("DeactiveDes", typeof(string));
            DataSet ds = Portal.HallSansDate.GetHallSansInfoForEdit(Int32.Parse(Request.QueryString["HallId"]), Int32.Parse(Request.QueryString["Id"]), 0);
            dtHallSans = ds.Tables[0];
            dtHallSansDate = ds.Tables[1];
            lblPrice.Text = Int64.Parse(dtHallSans.Rows[0]["Price"].ToString()).ToString("N0");
            lblPriceType.Text = dtHallSans.Rows[0]["PriceType"].ToString();
            hfPriceId.Value = dtHallSans.Rows[0]["SansPrice"].ToString();
            lblsansTime.Text = dtHallSans.Rows[0]["Time"].ToString();
            lblStartDate.Text = Function.ConvertToShamsi(DateTime.Parse(dtHallSans.Rows[0]["StartSansTime"].ToString()));
            lblEndDate.Text = Function.ConvertToShamsi(DateTime.Parse(dtHallSans.Rows[0]["EndSansTime"].ToString()));

            chHallSans.DataSource = dtHallSans;
            chHallSans.TextField = "SansTime";
            chHallSans.ValueField = "HallSansId";
            chHallSans.DataBind();

            DataTable dt = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumDayOfWeek));
            ChlistDay.DataSource = dt;
            ChlistDay.TextField = "Desc";
            ChlistDay.ValueField = "Id";
            ChlistDay.DataBind();

            btnNext.Visible = btnPrevious.Visible = true;
            btnNext.Enabled = true;
            btnPrevious.Enabled = false;
            DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
            lblCurentDate.Text = SDate.ToString();
            txtStartDate.Text = Function.ConvertToShamsi((DateTime)dtHallSans.Rows[0]["StartSansTime"]);
            txtEndDate.Text = Function.ConvertToShamsi((DateTime)dtHallSans.Rows[0]["EndSansTime"]);
            //chDays.ClearSelection();
            CreateDays(7);
        }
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

    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {

        Response.Redirect("HallSansManage.aspx?HallId=" + Request.QueryString["HallId"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&Id=" + Request.QueryString["Id"] + "&Name=" + Request.QueryString["Name"] + "&StartDate=" + lblStartDate.Text + "&EndDate=" + lblEndDate.Text);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (txtCount.Text != "")
        {
            string StepTime = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);

            int MaxCount = (24 * 60) / (Int32.Parse(lblsansTime.Text));
            if (Int32.Parse(txtCount.Text) > MaxCount)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  حداکثر تعداد جلسه قابل قبول با توجه به زمان هر جلسه" + MaxCount.ToString() + " می باشد "), true);
                return;

            }
            int step = 1;
            int index = 1;
            string message = "";
            DataSet ds = ChairType.SelectAll(null, null, new object[] { "HallId", Request.QueryString["HallId"] });
            DataTable dtChairType = ds.Tables[0];
            while (step <= Int32.Parse(txtCount.Text))
            {
                string timestart = "", timeend = ""; ;

                DateTime timestart24 = DateTime.Parse(StepTime);
                timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);
                timestart24 = timestart24.AddMinutes(double.Parse(lblsansTime.Text));
                timeend = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);

                StepTime = timeend;
                var k = (from r in dtHallSans.Rows.OfType<DataRow>() where r["SansTime"].ToString() == timestart + " - " + timeend select r).FirstOrDefault();
                if (k != null)
                    message = "جلسه مورد نظر قبلا تعریف شده است .";
                else
                {
                    chHallSans.Items.Insert(chHallSans.Items.Count, new DevExpress.Web.ListEditItem(timestart + " - " + timeend, step.ToString()));
                    //drpSans.Items.Insert(drpSans.Items.Count, new ListItem(timestart + " - " + timeend, step.ToString()));
                    DataRow dr = dtHallSans.NewRow();

                    dr[0] = step;
                    dr[1] = Int32.Parse(hfPriceId.Value);
                    dr[2] = lblsansTime.Text;
                    dr[3] = Int32.Parse(Request.QueryString["Id"]);
                    dr[4] = Function.ConvertToMiladi(lblStartDate.Text);
                    dr[5] = Function.ConvertToMiladi(lblEndDate.Text);
                    dr[6] = timestart;
                    dr[7] = timeend;
                    dr[8] = timestart + " - " + timeend;
                    dr[9] = lblPriceType.Text;
                    dr[10] = 0;
                    dr[11] = Int32.Parse(lblPrice.Text.Replace(",", ""));

                    dtHallSans.Rows.Add(dr);


                    DateTime StartDate = (DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text);
                    DateTime EndDate = (DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text);
                    for (var day = StartDate.Date; day.Date <= EndDate.Date; day = day.AddDays(1))
                    {
                        var persianDate = new PersianDateTime(day);
                        DataRow[] drChairType = dtChairType.Select("ChairTypeId = " + hfPriceId.Value);
                        dtHallSansDate.Rows.Add(index, day, timestart + "-" + timeend, persianDate.Date.DayOfWeek, Int64.Parse(drChairType[0]["ChairTypePrice"].ToString()), true, false, false, step, null, null, 0, hfPriceId.Value);
                        index++;
                    }


                }
                step++;
            }
            DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
            lblCurentDate.Text = SDate.ToString();
            CreateDays(7);
            txtCount.Text = "";
            TimeSelectorStart.SetTime(12, 0, MKB.TimePicker.TimeSelector.AmPmSpec.AM);
        }
    }





    public void CreateDays(int step)
    {
        if (dtHallSansDate.Rows.Count > 0)
        {

            ltrSansList.Text = @"<div>
                                     <div>
                                               <table style='width:100% !important'  id='SansTime' class='table table-bordered table-sport'>
                                               <thead>
                                               <tr>
                                               <th style='width: 12% !important'></th>";




            for (int j = 0; j < 7; j++)//ساخت هدر جدول
            {
                var persianDate = new PersianDateTime(DateTime.Parse(lblCurentDate.Text).AddDays(j));
                lblFirstDayOfWeek.Text = DateTime.Parse(lblCurentDate.Text).ToString();
                string d = persianDate.DayName + " " + persianDate.Date.Month + "/" + persianDate.Date.Day;
                ltrSansList.Text += @"<th style='width:12%;text-align: center;'> " + d + @"</th>";


            }

            ltrSansList.Text += @" </tr></thead><tbody>";
            DataView dvEvents = dtHallSansDate.DefaultView;
            if (step > 0)
                dvEvents.RowFilter = "date >= '" + DateTime.Parse(lblCurentDate.Text) + "' and date <= '" + (DateTime.Parse(lblCurentDate.Text)).AddDays(step - 1) + "'";
            else
                dvEvents.RowFilter = "date >= '" + DateTime.Parse(lblCurentDate.Text) + "' and date <= '" + (DateTime.Parse(lblCurentDate.Text)).AddDays(-(step + 1)) + "'";

            for (int i = 0; i < dtHallSans.Rows.Count; i++)

            {

                ltrSansList.Text += @"<tr> <th scope='row' style='Direction:ltr;'>" + dtHallSans.Rows[i]["SansTime"].ToString() + @"</th>";

                for (int j = 0; j < dvEvents.Count; j++)
                {
                    if (dvEvents[j]["HallSansId"].ToString() == dtHallSans.Rows[i]["HallSansId"].ToString())
                        if (bool.Parse(dvEvents[j]["IsBuy"].ToString()) && Int32.Parse(dvEvents[j]["CountReserveSansDate"].ToString()) == Int32.Parse(dvEvents[j]["MaxCountReserve"].ToString())) //isbuy=1
                            ltrSansList.Text += @" <td style='background-color:red;text-align: center;'><div>" + (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")) + @" </div></td>";

                        else if (bool.Parse(dvEvents[j]["IsReservation"].ToString())&& !bool.Parse(dvEvents[j]["IsBuy"].ToString()))
                            ltrSansList.Text += @" <td style='background-color:Yellow;text-align: center;'><div>" + (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")) + @" </div></td>";

                        else if (!bool.Parse(dvEvents[j]["IsActive"].ToString()))
                            ltrSansList.Text += @" <td style='background-color:#80808033;text-align: center;'><div>" + (dvEvents[j]["DescriptionForDeActive"].ToString().Length > 0? dvEvents[j]["DescriptionForDeActive"].ToString(): (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")))  + @" </div></td>";


                        else
                            ltrSansList.Text += @" <td style='text-align: center;' ><div>" + (dvEvents[j]["Price"].ToString().Length > 0 ? Int64.Parse(dvEvents[j]["Price"].ToString()).ToString("N0") : Int64.Parse(dtHallSans.Rows[i]["SansPrice"].ToString()).ToString("N0")) + @" </div></td>";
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


        }
    }
    protected void btnHideSansEdit_Click(object sender, EventArgs e)
    {
        pnlEditNewSans.Visible = false;
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {

        pnlEditNewSans.Visible = true;
        DataTable dtsans = dtHallSans.Select("MainRecord=0").CopyToDataTable();
        grdsans.DataSource = dtsans;
        grdsans.DataBind();

    }

    protected void btnEditSans_Click(object sender, EventArgs e)
    {
        if (dtHallSans.Rows.Count > 0)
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
            foreach (DataRow items in dtHallSans.Rows)
            {

                DateTime FromTime = DateTime.Parse(items["FromTime"].ToString(), System.Globalization.CultureInfo.CurrentCulture);
                DateTime ToTime = DateTime.Parse(items["ToTime"].ToString(), System.Globalization.CultureInfo.CurrentCulture);

                if ((items["HallSansId"].ToString() != HallSansId.ToString()) && ((dtimeEnd >= FromTime && dtimeEnd <= ToTime) || (dtimestart >= FromTime && dtimestart <= ToTime) || ((ToTime > dtimestart && dtimestart < ToTime) && (FromTime < dtimeEnd))))
                    exists = true;

                if (exists)
                    break;
                else if ((items["HallSansId"].ToString() == HallSansId.ToString()))
                {

                    items["FromTime"] = timestart;
                    items["ToTime"] = timeEnd;
                    items["SansTime"] = timestart + " - " + timeEnd;
                }

            }
            if (exists)
                msg += "جلسه درحال ویرایش  تداخل زمانی با سایر جلسه ها دارد .";

            if (msg.Length > 0)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("ShowMessage('{0}')", msg), true);
                return;
            }

            DataTable dtsans = dtHallSans.Select("MainRecord=0").CopyToDataTable();
            grdsans.DataSource = dtsans;
            grdsans.DataBind();
            DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
            lblCurentDate.Text = SDate.ToString();
            CreateDays(7);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("ShowMessage('{0}')", " ویرایش رکورد با موفقیت انجام شد"), true);


        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "HidePopup();", true);
        }

    }
    protected void grdsans_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteRow")
        {
            int HallSansId = Int32.Parse(e.CommandArgument.ToString());
            dtHallSans.AcceptChanges();
            foreach (DataRow row in dtHallSans.Rows)
            {
                if (row.ItemArray[0].ToString() == HallSansId.ToString())
                    row.Delete();
            }
            dtHallSans.AcceptChanges();
            DataTable dtsans = dtHallSans.Select("MainRecord=0").CopyToDataTable();
            grdsans.DataSource = dtsans;
            grdsans.DataBind();
            CreateDays(7);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات حذف انجام شد"), true);
        }
        else if (e.CommandName == "EditRow")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            lblModalTitle.Text = "ویرایش اطلاعات  " + info[1];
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
            ToTimeSelector.SetTime(edtime.Hour, edtime.Minute, am_pm);


            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);


        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataSet ds = ChairType.SelectAll(null, null, new object[] { "HallId", Request.QueryString["HallId"], "HallSportId", Request.QueryString["Id"] });
        DataTable dtChairType = ds.Tables[0];
        DataRow[] drChairType = dtChairType.Select("ChairTypeId = " + drpPrice.SelectedValue);
        if (dtHallSansDate.Rows.Count > 0)
        {
            if (!((((DateTime)PublicMethod.ConvertToMiladi(txtStartDate.Text)).Date >= ((DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtStartDate.Text)).Date <= ((DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtEndDate.Text)).Date >= ((DateTime)PublicMethod.ConvertToMiladi(lblStartDate.Text)))
                && (((DateTime)PublicMethod.ConvertToMiladi(txtEndDate.Text)).Date <= ((DateTime)PublicMethod.ConvertToMiladi(lblEndDate.Text)))))
            {

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "تاریخ وارد شده ،خارج از تاریخ اعتبار  می باشد  ."), true);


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

                if (Int32.Parse(drpPrice.SelectedValue) == -1)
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
                                    string day = DateTime.Parse(row.ItemArray[1].ToString()).DayOfWeek.ToString();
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
                                        if (dr != null && ((!bool.Parse(dr.ItemArray[6].ToString())) && (!bool.Parse(dr.ItemArray[7].ToString()))) || (bool.Parse(dr.ItemArray[6].ToString()) && chActive.SelectedValue == "0"))
                                        {
                                            if (Int32.Parse(drpPrice.SelectedValue) != -1)
                                            {
                                                if ((!bool.Parse(dr.ItemArray[6].ToString())) && (!bool.Parse(dr.ItemArray[7].ToString())))
                                                {
                                                    dr["Price"] = Int64.Parse(drChairType[0]["ChairTypePrice"].ToString());
                                                    dr["ChairTypeId"] = Int32.Parse(drChairType[0]["ChairTypeId"].ToString());
                                                }
                                            }
                                            else
                                                dr["Price"] = DBNull.Value;

                                            dr["IsActive"] = chActive.SelectedValue == "1" ? true : false;

                                        }
                                        if (dtHallSansDateSpacific.Rows.Count > 0)
                                        {
                                            string id = row.ItemArray[0].ToString();
                                            var rows = dtHallSansDateSpacific.Select("HallSansDateId = " + id);
                                            foreach (var rowd in rows)
                                                rowd.Delete();
                                        }
                                        if ((dr != null) && ((!bool.Parse(dr.ItemArray[6].ToString())) && (!bool.Parse(dr.ItemArray[7].ToString()))) || (bool.Parse(dr.ItemArray[6].ToString()) && chActive.SelectedValue == "0"))
                                            dtHallSansDateSpacific.Rows.Add(index, row.ItemArray[0], (Int32.Parse(drpPrice.SelectedValue) != -1) ? ((!bool.Parse(dr.ItemArray[6].ToString())) && (!bool.Parse(dr.ItemArray[7].ToString()))) ? Convert.ToInt32(drpPrice.SelectedValue) : Convert.ToInt32(row.ItemArray[12].ToString()) : (Int32?)null, chActive.SelectedValue == "1" ? true : false, row.ItemArray[11], Int32.Parse(drChairType[0]["DefaultChairType"].ToString()),txtDesNotActive.Text);

                                    }
                                }
                            }


                        }

                    }
                }
                var Mainrows = dtHallSansDateSpacific.Select("Price = " + hfPriceId.Value.ToString() + "  and MainRecord=0 and IsActive=1");//حذف رکوردهایی که قیمت آنها پیش فرض است
                foreach (var rowd in Mainrows)
                    rowd.Delete();

                var Mainrows2 = dtHallSansDateSpacific.Select("IsActive=1 and (Price =" + hfPriceId.Value.ToString() + " or Price Is NULL " + ") and MainRecord=0 ");//حذف رکوردهایی که قیمت آنها پیش فرض است
                foreach (var rowd in Mainrows2)
                    rowd.Delete();



                DateTime SDate = DateTime.Parse(dtHallSansDate.Rows[0]["Date"].ToString());
                lblCurentDate.Text = SDate.ToString();
                CreateDays(7);
                for (int i = 0; i < ChlistDay.Items.Count; i++)
                    ChlistDay.Items[i].Selected = false;
                for (int i = 0; i < chHallSans.Items.Count; i++)
                    chHallSans.Items[i].Selected = false;
                chkSel.Checked = false;
                chDays2.Checked = false;
                txtStartDate.Text = lblStartDate.Text;
                txtEndDate.Text = lblEndDate.Text;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "تغییرات اعمال شد ."), true);
            }
        }
        else
        {
            Response.Redirect("HallSansManage.aspx?HallId=" + Request.QueryString["HallId"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&Id=" + Request.QueryString["Id"] + "&Name=" + Request.QueryString["Name"] + "&StartDate=" + lblStartDate.Text + "&EndDate=" + lblEndDate.Text);


        }
    }
    protected void btnEndSave_Click(object sender, EventArgs e)
    {
        if (dtHallSans.Rows.Count > 0)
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

            DataTable dt1 = new DataTable();
            dt1.Clear();
            dt1.Columns.Add("HallSansId", typeof(int));
            dt1.Columns.Add("HallSportInfoId", typeof(int));
            dt1.Columns.Add("FromTime", typeof(string));
            dt1.Columns.Add("ToTime", typeof(string));
            dt1.Columns.Add("BulkInsertSessionID", typeof(int));
            dt1.Columns.Add("SansCaption", typeof(string));
            dt1.Columns.Add("ShowCaption", typeof(bool));
            dt1.Columns.Add("ChairCount", typeof(int));


            foreach (DataRow row in dtHallSans.Rows)
            {
                DataRow Rrow = dt1.NewRow();
                Rrow["HallSansId"] = row.ItemArray[0].ToString();
                Rrow["HallSportInfoId"] = row.ItemArray[3].ToString();
                Rrow["FromTime"] = row.ItemArray[6].ToString();
                Rrow["ToTime"] = row.ItemArray[7].ToString();
                Rrow["BulkInsertSessionID"] = bulkInsertSessionId;
                Rrow["SansCaption"] = null;
                Rrow["ShowCaption"] = false;
                DateTime d1 = (DateTime)Function.ConvertToMiladi(lblStartDate.Text);
                DateTime d2 = (DateTime)Function.ConvertToMiladi(lblEndDate.Text);
                var query = from hallsansdate in dtHallSansDate.AsEnumerable()
                            where (hallsansdate.Field<bool>("IsActive") == false) && (hallsansdate.Field<int>("HallSansId") == Int32.Parse(row.ItemArray[0].ToString()))
                            group hallsansdate by hallsansdate.Field<int>("HallSansId") into sales
                            orderby sales.Key
                            select new
                            {
                                HallSansId = sales.Key,
                                CountOfClients = sales.Count()
                            };
                if (query.Count() > 0)
                    foreach (var Sans in query)
                    {
                        if (Sans.HallSansId == Int32.Parse(row.ItemArray[0].ToString()))
                            Rrow["ChairCount"] = (((d2.Date - d1.Date).Days) + 1) - Sans.CountOfClients;

                    }
                else
                    Rrow["ChairCount"] = (((d2.Date - d1.Date).Days) + 1);

                dt1.Rows.Add(Rrow);

            }
            DataRow Dr_Savebulk = Portal.HallSansDate.HallSansUpdateBulk(dt1);



            DataTable dtMainRecord = new DataTable();//ساخت یک کپی از روی جدول اصلی
            dtHallSans.TableName = "CopyTableMainRecord";
            dtMainRecord = dtHallSans.Copy();

            dtMainRecord.AcceptChanges();
            foreach (DataRow row in dtMainRecord.Rows)
            {
                if (row.ItemArray[10].ToString() == "0")
                    row.Delete();
            }
            dtMainRecord.AcceptChanges();




            foreach (DataRow row in dtHallSans.Rows)
            {

                if (row.ItemArray[10].ToString() == "0")
                {
                    MainHallSans item = new MainHallSans();
                    item.HallSansId = Int32.Parse(row.ItemArray[0].ToString());
                    item.HallSportId = Int32.Parse(row.ItemArray[3].ToString());
                    item.FromTime = row.ItemArray[6].ToString();
                    item.ToTime = row.ItemArray[7].ToString();
                    item.SansCaption = "";
                    item.ShowCaption = false;
                    DateTime d1 = (DateTime)Function.ConvertToMiladi(lblStartDate.Text);
                    DateTime d2 = (DateTime)Function.ConvertToMiladi(lblEndDate.Text);
                    var query = from hallsansdate in dtHallSansDate.AsEnumerable()
                                where (hallsansdate.Field<bool>("IsActive") == false) && (hallsansdate.Field<int>("HallSansId") == Int32.Parse(row.ItemArray[0].ToString()))
                                group hallsansdate by hallsansdate.Field<int>("HallSansId") into sales
                                orderby sales.Key
                                select new
                                {
                                    HallSansId = sales.Key,
                                    CountOfClients = sales.Count()
                                };
                    if (query.Count() > 0)
                        foreach (var Sans in query)
                        {
                            if (Sans.HallSansId == Int32.Parse(row.ItemArray[0].ToString()))
                                item.ChairCount = (((d2.Date - d1.Date).Days) + 1) - Sans.CountOfClients;

                        }
                    else
                        item.ChairCount = (((d2.Date - d1.Date).Days) + 1);

                    item.BulkInsertSessionID = bulkInsertSessionId;
                    MainHallSansList.Add(item);
                }

            }
            bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.HallSans", MainHallSansList);//ذخیره اطلاعات جدول HallSans
            if (result)//ذخیره اطلاعات جدول HallSansDate
            {
                DataTable dtGetHallSansId = Hall.HallSans_GetHallSansListId(bulkInsertSessionId);


                for (int i = 0; i < dtHallSans.Rows.Count; i++)
                {
                    //نگهداری داده های جدید
                    dtGetHallSansId.Rows[i]["SansId"] = dtHallSans.Rows[i].ItemArray[0];


                }

                DataTable dtHallSansDate_copy = new DataTable();//ساخت یک کپی از روی جدول اصلی
                dtHallSansDate.TableName = "CopyTable";
                dtHallSansDate_copy = dtHallSansDate.Copy();

                dtHallSansDate_copy.AcceptChanges();//نگهداری داده های جدید
                foreach (DataRow row in dtHallSansDate_copy.Rows)
                {
                    if (row.ItemArray[11].ToString() == "1")
                        row.Delete();
                }
                dtHallSansDate_copy.AcceptChanges();
                var results = (from table1 in dtHallSansDate_copy.AsEnumerable()
                               join table2 in dtGetHallSansId.AsEnumerable() on (Int32)table1["HallSansId"] equals (Int32)table2["SansId"]
                               select new
                               {
                                   Id = (Int32)table1["Id"],
                                   HallSansId = (Int32)table2["HallSansId"],
                                   Date = (DateTime)table1["Date"],
                                   DayId = (Byte)table1["DayId"],
                                   IsActive = (bool)true

                               }).ToList();

                bool resultSansDate = connManager.Connection.ExecuteSqlBulkCopy("Concert.HallSansDate", results);//ذخیره اطلاعات جدول HallSansDate
                if (resultSansDate)
                {
                    if (dtHallSansDateSpacific.Rows.Count > 0)
                    {

                        DataTable dtHallSansDatelist = Hall.HallSansDate_GetHallSansDateList(bulkInsertSessionId);
                        for (int k = 0; k < dtHallSansDatelist.Rows.Count; k++)
                        {
                            for (int i = 0; i < dtHallSansDate.Rows.Count; i++)
                            {
                                if (dtHallSansDatelist.Rows[k]["HallSansDateId"].ToString() == dtHallSansDate.Rows[i].ItemArray[0].ToString())
                                    dtHallSansDatelist.Rows[k]["DateId"] = dtHallSansDate.Rows[i].ItemArray[0];
                            }
                        }

                        //for (int i = 0; i < dtHallSansDate.Rows.Count; i++)
                        //{
                        //    //نگهداری داده های جدید
                        //    if (dtHallSansDatelist.Rows[i]["HallSansDateId"].ToString() == dtHallSansDate.Rows[i].ItemArray[0].ToString())
                        //        dtHallSansDatelist.Rows[i]["DateId"] = dtHallSansDate.Rows[i].ItemArray[0];



                        //}
                        int index = 1;
                        for (int i = 0; i < dtHallSansDatelist.Rows.Count; i++)
                        {
                            //نگهداری داده های جدید
                            if (dtHallSansDatelist.Rows[i]["HallSansDateId"].ToString() != dtHallSansDatelist.Rows[i]["DateId"].ToString())

                            {
                                dtHallSansDatelist.Rows[i]["DateId"] = index;
                                index++;
                            }


                        }

                        DataTable dtResult = new DataTable();
                        if (dtHallSansDateSpacific.Select("MainRecord=0").FirstOrDefault() == null)
                        {
                            var DateSpacificresults = (from table1 in dtHallSansDateSpacific.AsEnumerable()
                                                       join table2 in dtHallSansDatelist.AsEnumerable() on (Int32)table1["HallSansDateId"] equals (Int32)table2["HallSansDateId"]
                                                       select new
                                                       {
                                                           Id = (int)table1["Id"],
                                                           HallSansDateId = (int)table2["HallSansDateId"],
                                                           Price = (table1["Price"].ToString().Length == 0 ? (Int32?)null : (Int32)table1["Price"]),
                                                           IsActive = (table1["IsActive"].ToString().Length == 0 ? (bool?)null : Convert.ToBoolean(table1["IsActive"])),
                                                           IsDeleteHallSansDate = false,
                                                           DescriptionForDeActive= (string)table1["DeactiveDes"],
                                                           BulkInsertSessionID = bulkInsertSessionId//for set identity 

                                                       }).ToList();


                            if (DateSpacificresults.Count > 0)
                                dtResult = Helper.LINQToDataTable(DateSpacificresults);
                            else
                            {
                                dtResult.Clear();
                                dtResult.Columns.Add("Id", typeof(int));
                                dtResult.Columns.Add("HallSansDateId", typeof(int));
                                DataColumn column = new DataColumn();
                                column.DataType = System.Type.GetType("System.Int32");
                                column.ColumnName = "Price";
                                column.AllowDBNull = true;
                                dtResult.Columns.Add(column);
                                dtResult.Columns.Add("IsActive", typeof(bool));
                                dtResult.Columns.Add("IsDeleteHallSansDate", typeof(bool));
                                dtResult.Columns.Add("BulkInsertSessionID", typeof(int));


                            }
                        }
                        else
                        {
                            var DateSpacificresults1 = (from table1 in dtHallSansDateSpacific.AsEnumerable()
                                                        join table2 in dtHallSansDatelist.AsEnumerable() on (Int32)table1["HallSansDateId"] equals (Int32)table2["DateId"]
                                                        select new
                                                        {
                                                            Id = (int)table1["Id"],
                                                            HallSansDateId = (int)table2["HallSansDateId"],
                                                            Price = (Int32)table1["Price"],
                                                            IsActive = (table1["IsActive"].ToString().Length == 0 ? (bool?)null : Convert.ToBoolean(table1["IsActive"])),
                                                            IsDeleteHallSansDate = false,
                                                            BulkInsertSessionID = bulkInsertSessionId //for set identity 
                                                                                                      // HallSansId = (int)table2["HallSansId"],
                                                        }).ToList();

                            if (DateSpacificresults1.Count > 0)
                                dtResult = Helper.LINQToDataTable(DateSpacificresults1);


                            else
                            {
                                dtResult.Clear();
                                dtResult.Columns.Add("Id", typeof(int));
                                dtResult.Columns.Add("HallSansDateId", typeof(int));
                                DataColumn column = new DataColumn();
                                column.DataType = System.Type.GetType("System.Int32");
                                column.ColumnName = "Price";
                                column.AllowDBNull = true;
                                dtResult.Columns.Add(column);
                                dtResult.Columns.Add("IsActive", typeof(bool));
                                dtResult.Columns.Add("BulkInsertSessionID", typeof(int));

                            }

                        }




                        dtResult.Columns.RemoveAt(6);//4

                        DataRow Dr_Save = Portal.HallSansDate.HallSansDateExceptionUpdate(dtResult);

                        if (Dr_Save != null)
                            if (!Convert.ToBoolean(Dr_Save[0]))
                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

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

                    }

                }

            }
            DataRow Dr_SaveChange = Portal.Hall.SaleStatisticsHallUpdate(new object[] { "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]), "HallSportInfoId", Function.GetIntegerValue(Request.QueryString["Id"]) });
            dtHallSansDate = null;
            dtHallSansDateSpacific = null;
            dtHallSans = null;
            Response.Redirect("HallSansManage.aspx?HallId=" + Request.QueryString["HallId"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&Id=" + Request.QueryString["Id"] + "&Name=" + Request.QueryString["Name"] + "&StartDate=" + lblStartDate.Text + "&EndDate=" + lblEndDate.Text);


        }
        else
        {
            pnlDetaildate.Visible = false;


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
        public string FromTime { get; set; }
        public string ToTime { get; set; }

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

    protected void chDays_SelectedIndexChanged(object sender, EventArgs e)
    {
        //switch (chDays.SelectedValue)
        //{
        //    case "0":
        //    case "1":
        //    case "2":
        //    case "3":
        //    case "4":
        //    case "5":
        //    case "6":
        //        chDays.Items[0].Selected = false;
        //        break;



        //}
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




    protected void chActive_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList radioButtonList = (RadioButtonList)sender;
        if (radioButtonList.Items[0].Selected)
            trdesdeactive.Visible = true;
        else
            trdesdeactive.Visible = false;
    }
}