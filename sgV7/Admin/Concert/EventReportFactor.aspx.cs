using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Admin_Concert_EventReportFactor : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    private static bool SelectedEvent = false;
    private DataTable dtCustomersAll;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
      
            Response.Redirect("~/Admin/Login.aspx");
      
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value != null)
            BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));
       
    }

    private void BindDrpSans(Int32 EventId)
    {
        drpSans.Value = null;
        
        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }

    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 100))
                    Response.Redirect("../NoAccess.aspx");

            }
           
            BindGrid(0);
            BindDrp();
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            //GridViewReportDetail.Caption = Resources.Resource.UserPurchaseReport + " "+Resources.Resource.From+siteName;

        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }

    private void BindGrid(int pageIndex)
    {
        DataTable dt = GetTicketsWithDetails(0);
        GridViewMain.DataSource = dt;
        GridViewMain.DataBind();
    }
    
    private DataTable GetTicketsWithDetails(int pageIndex)
    {
        int pageSize = GridViewMain.PageSize;
           int start = pageIndex * pageSize;
            int end = pageSize;


        DataSet ds = Event.GetEventReportFactorByCustomerInfo(start, end,
                     new object[] {
                "EventId", Function.GetIntegerValue(drpCategory.Value),
                "EventDayId", Function.GetIntegerValue(drpSans.Value),
                "FactorId", Function.GetIntegerValue(txtFactorId.Text),
                "BuyDatefrom", StartDate.Text.Length>0 ? (object)DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date : DBNull.Value,
                "BuyDateEnd", EndDate.Text.Length>0 ? (object)DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date : DBNull.Value,
                "BuyerName", Function.GetNullString(txtBuyer.Text),
                "Mobile", Function.GetNullString(txtMobile.Text),
                "UserId", Session["Admin"],
                "NationalCode", Function.GetNullString(txtCodeMeli.Text),
                "UserName", Function.GetNullString(txtUserName.Text),
                "IdentificationCode", Function.GetNullString(txtIdentificationCode.Text)
                     });

        int totalPages =Int32.Parse(ds.Tables[1].Rows[0][0].ToString());
            
        int Pages = totalPages % GridViewMain.PageSize == 0 ? totalPages / GridViewMain.PageSize : totalPages / GridViewMain.PageSize + 1;
        PagerDetail.TotalPages = Pages;
        Pager p = (Pager)PgDetail.FindControl("PagerDetail"); p.BindPaging2(Pages, pageindex);
        // فرض کنید این DataTable از SP شما گرفته شده و شامل ستون های FactorId، Name، LastName، Mobile و جزئیات ماشین است
        DataTable dtFromDB = ds.Tables[0]; // همان SP
        dtCustomersAll = dtFromDB;
        // DataTable جدید با ردیف های اصلی و جزئیات
        DataTable dt = new DataTable();
        dt.Columns.Add("FactorId", typeof(int));
        dt.Columns.Add("EventName", typeof(string));
        dt.Columns.Add("EventDayName", typeof(string));
        dt.Columns.Add("ShamsiDateBuy", typeof(string));
        dt.Columns.Add("time", typeof(string));
        dt.Columns.Add("CountTicket", typeof(int));
        dt.Columns.Add("Price", typeof(decimal));
        dt.Columns.Add("TrackingBank", typeof(string));
        dt.Columns.Add("TrackingCode", typeof(string));
        dt.Columns.Add("DetailHtml", typeof(string)); // HTML جزئیات ماشین

        // گروه‌بندی بر اساس FactorId
        var groups = dtFromDB.AsEnumerable()
                             .GroupBy(r => r.Field<int>("FactorId"));

        foreach (var g in groups)
        {
            DataRow dr = dt.NewRow();

            // اطلاعات ردیف اصلی (هر فاکتور فقط یک ردیف)
            DataRow first = g.First();
            dr["FactorId"] = first["FactorId"];
            dr["EventName"] = first["EventName"];
            dr["EventDayName"] = first["EventDayName"];
            dr["ShamsiDateBuy"] = first["ShamsiDateBuy"];
            dr["time"] = first["time"];
            dr["CountTicket"] = first["CountTicket"];
            dr["Price"] = first["Price"];
            dr["TrackingBank"] = first["TrackingBank"];
            dr["TrackingCode"] = first["TrackingCode"];
            // تولید HTML جزئیات ماشین
            StringBuilder sb = new StringBuilder();
            sb.Append("<div style='padding:5px; background:#f9f9f9;'>");
            sb.Append("<table style='width:100%; border-collapse:collapse;'>");
            sb.Append("<tr style='font-weight:bold; background:#ddd;'>");
            sb.Append("<td>نام مالک</td><td>نام خانوادگی</td><td>کد ملی</td><td>موبایل</td><td>نام خودرو</td><td>شماره خودرو</td><td>نوع خودرو</td><td>شرکت ساخت</td><td>تیپ</td><td>مدل ساخت</td><td>نوع سوخت</td><td>رنگ</td><td>قیمت پیشنهادی</td><td>کارت خودرو</td>");
            sb.Append("</tr>");


            foreach (DataRow detail in g)
            {
                sb.Append("<tr style='border-bottom:1px solid #ccc;'>");
                sb.AppendFormat("<td>{0}</td>", detail["Name"]);
                sb.AppendFormat("<td>{0}</td>", detail["LastName"]);
                sb.AppendFormat("<td>{0}</td>", detail["NationalCode"]);
                sb.AppendFormat("<td>{0}</td>", detail["Mobile"]);
                sb.AppendFormat("<td>{0}</td>", detail["NameOfCar"]);
                sb.AppendFormat("<td>{0}</td>", detail["NumberOfCar"]);
                object TypeOfCarValue = detail["TypeOfCar"];
                string TypeOfCarName = "";

                if (TypeOfCarValue != DBNull.Value && !string.IsNullOrEmpty(TypeOfCarValue.ToString()))
                {
                    TypeOfCarName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.EnumTypeOfCar>(
                                    Convert.ToInt32(TypeOfCarValue));
                }
                sb.AppendFormat("<td>{0}</td>", TypeOfCarName);


                object companyValue = detail["CompanyOfCar"];
                string companyName = "";

                if (companyValue != DBNull.Value && !string.IsNullOrEmpty(companyValue.ToString()))
                {
                    companyName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.CompanyOfCar>(
                                    Convert.ToInt32(companyValue));
                }
                
                sb.AppendFormat("<td>{0}</td>", companyName);
                sb.AppendFormat("<td>{0}</td>", detail["TipOfCar"]);
                object TypeOfSokhtValue = detail["TypeOfSokht"];
                string TypeOfSokhtName = "";

                if (TypeOfSokhtValue != DBNull.Value && !string.IsNullOrEmpty(TypeOfSokhtValue.ToString()))
                {
                    TypeOfSokhtName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.TypeOfSokht>(
                                    Convert.ToInt32(TypeOfSokhtValue));
                }
                sb.AppendFormat("<td>{0}</td>", TypeOfSokhtName);

                
                sb.AppendFormat("<td>{0}</td>", detail["ModelOfCar"]);
                sb.AppendFormat("<td>{0}</td>", detail["ColorOfCar"]);
                sb.AppendFormat("<td>{0:N0}</td>", detail["PriceOfCar"]);
                // نمایش عکس
                if (detail["ImageOfCarKart"] != DBNull.Value && !string.IsNullOrEmpty(detail["ImageOfCarKart"].ToString()))
                {
                    string imageUrl = detail["ImageOfCarKart"].ToString();
                    sb.AppendFormat("<td><a href='{0}' target='_blank'><img src='{0}' style='width:70px; height:50px; border:1px solid #ccc;' /></a></td>","/Upload/FileUpload/"+ imageUrl);
                }
                else
                {
                    sb.Append("<td><span style='color:gray;'>ندارد</span></td>");
                }

                sb.Append("</tr>");
            }

            sb.Append("</table></div>");
            dr["DetailHtml"] = sb.ToString();

            dt.Rows.Add(dr);
        }

        return dt;
    }
    protected void GridViewMain_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintSetting", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, true);
            Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            RpPrint.DataSource = dt;
            RpPrint.DataBind();

        }
    }

    // صفحه‌بندی GridView اصلی
    protected void GridViewMain_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewMain.PageIndex = e.NewPageIndex;
        BindGrid(e.NewPageIndex);
    }
    
    
    private void BindDrp()
    {
        DataTable Dt_Category = null;
        if (Session["Admin"] != null)
            Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId ", Function.GetIntegerValue(Session["Admin"].ToString()) });
        else
            Dt_Category = Event.SelectAll_custom(null, null);
        ///DataTable Dt_Category = Event.SelectAll_custom(null, null);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };

        
        dt.Columns["FullName"].ColumnName = "نام و نام خانوادگی ";
        dt.Columns["Mobile"].ColumnName = "موبایل";
        dt.Columns["FactorId"].ColumnName = "شماره فاکتور ";
        dt.Columns["EventDayName"].ColumnName = "عنوان سانس";
        dt.Columns["BlockName"].ColumnName = "عنوان جایگاه ";
        dt.Columns["IpAddress"].ColumnName = "آدرس IP";
        dt.Columns["ShamsiDateBuy"].ColumnName = "تاریخ خرید ";
        dt.Columns["time"].ColumnName = "زمان خرید";
        dt.Columns["CountTicket"].ColumnName = "تعداد بلیت ";
        dt.Columns["Price"].ColumnName = "قیمت";
        dt.Columns["Description"].ColumnName = "توضیحات";
        DataGrid dgGrid = new DataGrid();
        dgGrid.Caption = dt.Rows[0]["EventName"].ToString();
        dt.Columns.Remove("EventName");
        dgGrid.DataSource = dt;
        dgGrid.DataBind();
        Helper.ConvertToPdf(dgGrid, arrayList);
    }
    protected void imgbtnReportXls_Click(object sender, ImageClickEventArgs e)
    {
        //ExportGridToExcel(GridViewReportDetail);
        
        if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1))||((SelectedEvent==false) && (Int32.Parse(drpCategory.Value.ToString()) != -1)))

        //if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1))||(SelectedEvent && Int32.Parse(drpCategory.Value.ToString())!=-1))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " برای گرفتن خروجی،برنامه مورد نظر را فیلتر کنید. "), true);
            drpCategory.Focus();
        }
        else
        {
            ExportToExcelAll(dt);
        }
    }
    private void ExportGridToExcel(GridView grvReport)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ClearContent();
        Response.ClearHeaders();
        Response.Charset = "";
        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
        grvReport.GridLines = GridLines.Both;
        grvReport.HeaderStyle.Font.Bold = true;
        grvReport.RenderControl(htmltextwrtter);
        Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
               "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

        Response.Write(strwritter.ToString());
        Response.End();

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        SelectedEvent = true;
        BindGrid(0);
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtBuyer.Text =  txtFactorId.Text = txtMobile.Text =StartDate.Text=EndDate.Text=txtCodeMeli.Text= "";
        drpCategory.Value = null;
        
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void PagerDetail_PageChanged(object sender, CustomPageChangeArgs e)
    {
        //GridViewReportDetail.PageSize = e.CurrentPageSize;
        //GridViewReportDetail.PageIndex = e.CurrentPageNumber;
        //pageindex = e.CurrentPageNumber;
        //BindgridDetail();
    }
       

    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "FullName", "Mobile"});
            dtQueryTable.Columns["FullName"].ColumnName = "خریدار ";
            dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            dgGrid.Caption = " گزارش خرید کاربران از " + siteName;
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }
    public void ExportToExcelAll(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "FactorId", "EventName", "EventDayName", "BlockName", "TicketList", "FullName", "Mobile", "NationalCode", "IpAddress", "ShamsiDateBuy", "time", "CountTicket", "Price", "TrackingBank" });
            dtQueryTable.Columns["FactorId"].ColumnName = "شماره فاکتور ";
            dtQueryTable.Columns["EventName"].ColumnName = "عنوان برنامه";
            dtQueryTable.Columns["EventDayName"].ColumnName = "عنوان سانس ";
            dtQueryTable.Columns["BlockName"].ColumnName = "عنوان جایگاه";
            dtQueryTable.Columns["TicketList"].ColumnName = "صندلی های خریداری شده";
            dtQueryTable.Columns["FullName"].ColumnName = "نام خریدار ";
            dtQueryTable.Columns["Mobile"].ColumnName = " موبایل ";
            dtQueryTable.Columns["NationalCode"].ColumnName = "کد ملی ";
            dtQueryTable.Columns["IpAddress"].ColumnName = "آدرس IP ";
            dtQueryTable.Columns["ShamsiDateBuy"].ColumnName = "تاریخ خرید ";
            dtQueryTable.Columns["time"].ColumnName = "زمان خرید ";
            dtQueryTable.Columns["CountTicket"].ColumnName = "تعداد ";
            dtQueryTable.Columns["Price"].ColumnName = "مبلغ";
            dtQueryTable.Columns["TrackingBank"].ColumnName = "رهگیری بانک ";


            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }

    protected void imgbtAllInfoExort_Click(object sender, EventArgs e)
    {
        DateTime? startdate = null;
        DateTime? enddate = null;
        if (StartDate.Text.Length > 0)
        {
            startdate = DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date;

        }
        if (EndDate.Text.Length > 0)
        {
            enddate = DateTime.Parse(Function.ConvertToMiladi(EndDate.Text).ToString()).Date;
        }
        //if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1)) || ((SelectedEvent == false) && (Int32.Parse(drpCategory.Value.ToString()) != -1)))
        //{
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " برای گرفتن خروجی،عنوان برنامه را مشخص کنید. "), true);
        //    drpCategory.Focus();
        //}
        //else
        //{
        DataTable dt = Event.GetEventReportFactorByMobile(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "FactorId", Function.GetIntegerValue(txtFactorId.Text), "BuyDatefrom", startdate, "BuyDateEnd", enddate, "BuyerName", Function.GetNullString(txtBuyer.Text), "Mobile", Function.GetNullString(txtMobile.Text), "UserId", Session["Admin"], "NationalCode", Function.GetNullString(txtCodeMeli.Text) });

            ExportToExcel(dt);
        //}
    }
    //protected void GridViewMain2_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "Expand")
    //    {
    //        int factorId = Convert.ToInt32(e.CommandArgument);

    //        // دیتای ماشین‌های همین فاکتور
    //        DataRow[] details = dtCustomersAll.Select("FactorId=" + factorId);

    //        // ردیف گرید اصلی که expand شده
    //        GridViewRow row = ((LinkButton)e.CommandSource).NamingContainer as GridViewRow;

    //        // ساخت ردیف جدید زیر همین ردیف
    //        GridViewRow detailRow = new GridViewRow(0, 0, DataControlRowType.DataRow, DataControlRowState.Normal);
    //        TableCell cell = new TableCell();
    //        cell.ColumnSpan = GridViewMain2.Columns.Count;
    //        cell.Controls.Add(BuildDetailsTable(details));
    //        detailRow.Cells.Add(cell);

    //        // درج ردیف بعد از ردیف اصلی
    //        int rowIndex = row.RowIndex + 1;
    //        GridViewMain2.Controls[0].Controls.AddAt(rowIndex, detailRow);
    //    }
    //}

    //private Table BuildDetailsTable(DataRow[] details)
    //{
    //    Table tbl = new Table();
    //    tbl.CssClass = "table table-sm table-striped";

    //    // Header
    //    TableHeaderRow header = new TableHeaderRow();
    //    header.Cells.Add(new TableHeaderCell { Text = "نام ماشین" });
    //    header.Cells.Add(new TableHeaderCell { Text = "شماره ماشین" });
    //    header.Cells.Add(new TableHeaderCell { Text = "مدل" });
    //    tbl.Rows.Add(header);

    //    // Rows
    //    foreach (DataRow dr in details)
    //    {
    //        TableRow tr = new TableRow();
    //        tr.Cells.Add(new TableCell { Text = dr["NameOfCar"].ToString() });
    //        tr.Cells.Add(new TableCell { Text = dr["PlateNumber"].ToString() });
    //        tr.Cells.Add(new TableCell { Text = dr["CarModel"].ToString() });
    //        tbl.Rows.Add(tr);
    //    }

    //    return tbl;
    //}


}