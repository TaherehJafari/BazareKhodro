using DevExpress.Web;
using Portal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventReportUsers : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    private static DataTable Maindt = null;
    private static int total = 0;
    private static Int64 totalPrice = 0;
    private static Int64 totalMainPrice = 0;
    private static Int64 totalTax = 0;
    private static Int64 totalPriceWithDiscountAndTax = 0;
    private static int rep = 0;
    private static DataSet dsreport = null;
    public string PriceType = "";

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }

    public void ChecKUser()
    {
        if (Session["Admin"] == null)

            Response.Redirect("~/Admin/Login.aspx", true);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 98))
                    Response.Redirect("../NoAccess.aspx");

                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 98);
                    ViewState.Add("Permission", dtpermisson);
                }

            }
            Bindgrid();
            BindDrp();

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
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value) });
        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = grdEvent.PageSize;

        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grdEvent.DataSource = Event.SelectAll_custom(Start, End, new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            grdEvent.DataSource = Event.SelectAll_custom(Start, End, new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value) });

        grdEvent.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
    }
    protected void imgbtnSearch_Click(object sender, ImageClickEventArgs e)
    {
        DataTable query = null;
        var rows = Maindt.AsEnumerable()
            .Where(r => r.Field<string>("EventName").Contains(txtSearchEventChairType.Text) && (r.Field<Int32>("HallId").ToString() == drpHallEventChairType.SelectedValue || (drpHallEventChairType.SelectedValue == "0")));

        if (rows.Any())
            query = rows.CopyToDataTable();
        if (query != null)
        {
            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {
                     EventName = p.Field<String>("EventName"),
                     EventId = p.Field<Int32>("EventId"),
                     EventDayId = p.Field<Int32>("EventDayId"),
                     shamsidate = p.Field<String>("ShamsiDate") + "-" + Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"), true),
                     BlockName = p.Field<String>("BlockName"),
                     BlockId = p.Field<Int32>("BlockId"),
                     ChairTypeName = p.Field<String>("ChairTypeName"),
                     ChairTypeId = p.Field<Int32>("ChairTypeId"),
                     CountTicket = p.Field<Int32>("CountTicket"),
                     MainPrice = p.Field<Int32>("ChairTypePrice"),

                 })
                    .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate, p.BlockId, p.BlockName, p.ChairTypeId, p.ChairTypeName })
                    .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, shamsidate = p.Key.shamsidate, BlockId = p.Key.BlockId, BlockName = p.Key.BlockName, ChairTypeId = p.Key.ChairTypeId, ChairTypeName = p.Key.ChairTypeName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice) })
                   .ToList().OrderBy(y => y.EventId).ThenBy(x => x.EventDayId).ThenBy(x => x.BlockId).ThenBy(x => x.ChairTypeId);
            DataTable dt2 = LINQToDataTable(query2);
            GridViewChairType.DataSource = dt2;
            BindgridReportEventTimeBlockChairType(true, dt2);
        }
        else
        {
            GridViewChairType.DataSource = null;
            GridViewChairType.DataBind();
        }


    }
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom(null, null);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    }
    protected void imgbtnClear_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchEventChairType.Text = "";
        drpHallEventChairType.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportEventTimeBlockChairType();

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        drpCategory.Value = null;
        Bindgrid();
    }
    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selectEvent")
        {
            string[] info = e.CommandArgument.ToString().Split('~');

            foreach (GridViewRow row in grdEvent.Rows)
            {
                Label lbl = (Label)row.FindControl("lblEventId");
                if (lbl.Text == info[0])
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#FFFFFF");

                }
            }
            dsreport = Event.GetReportEvent(Int32.Parse(info[0]));
            totalPrice = 0;
            totalMainPrice = 0;
            totalTax = 0;
            totalPriceWithDiscountAndTax = 0;
            dt = dsreport.Tables[0];
            Maindt = dt.Clone();
            PriceType = dsreport.Tables[2].Rows[0]["priceType"].ToString();
            if (dt.Rows.Count > 0)
            {
                if (rep == 0)
                {
                    Maindt = new DataTable();
                    Maindt = dt.Clone();
                    rep++;


                    foreach (DataRow drtableOld in dt.Rows)
                    {

                        Maindt.ImportRow(drtableOld);

                    }
                }
            }
            drpHallEvent.DataTextField = drpHallTime.DataTextField = drpHallTimeBlock.DataTextField = drpHallEventChairType.DataTextField = "Name";
            drpHallEvent.DataValueField = drpHallTime.DataValueField = drpHallTimeBlock.DataValueField = drpHallEventChairType.DataValueField = "HallId";
            drpHallEvent.DataSource = drpHallTime.DataSource = drpHallTimeBlock.DataSource = drpHallEventChairType.DataSource = dsreport.Tables[3];
            drpHallEvent.DataBind();
            drpHallTime.DataBind();
            drpHallTimeBlock.DataBind();
            drpHallEventChairType.DataBind();
            drpHallEvent.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallTime.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallTimeBlock.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallEventChairType.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));


            hfEventId.Value = info[0];
            pnlReport.Visible = true;
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            GridViewEvent.Caption = Resources.Resource.ReportFor + " " + info[1]; //+ " From " + siteName;
            GridViewReportByEventTime.Caption = Resources.Resource.ReportFor + " " + info[1];//+ " From " + siteName; ;
            GridViewReportbyEventTimeBlock.Caption = Resources.Resource.ReportFor + " " + info[1];// + "From " + siteName;
            GridViewChairType.Caption = Resources.Resource.ReportFor + " " + info[1];// + " From " + siteName;
            if (dt.Rows.Count > 0)
            {
                btnExport.Visible = imgbtnExportbyEventTimeBlock.Visible = btnExport.Visible = true;
                btnPrintDate.Visible = imgbtnExportPdfEvent.Visible = imgbtnReportChairTypeXls.Visible = imgbtnExportforEventTime.Visible = btnPrintEventTime.Visible = btnPrintEventTimeBlock.Visible = imgbtnExportPdfEventTime.Visible = imgbtnReportPdfChairType.Visible = imgbtnExportPdfyEventTimeBlock.Visible = btnPrintReportChairType.Visible = true;
                BindgridReportEvent();
                //BindgridReportEventTime();
                //BindgridReportEventTimeBlock();
               // BindgridReportEventTimeBlockChairType();


                // Bindchart();
            }
            else
            {
                btnExport.Visible = imgbtnExportbyEventTimeBlock.Visible = btnExport.Visible = false;
                btnPrintDate.Visible = btnPrintEventTime.Visible = imgbtnReportChairTypeXls.Visible = imgbtnExportforEventTime.Visible = imgbtnExportPdfEvent.Visible = btnPrintEventTimeBlock.Visible = imgbtnExportPdfEventTime.Visible = imgbtnReportPdfChairType.Visible = imgbtnExportPdfyEventTimeBlock.Visible = btnPrintReportChairType.Visible = false;
                GridViewEvent.DataSource = null;
                GridViewEvent.DataBind();
                GridViewReportByEventTime.DataSource = null;
                GridViewReportByEventTime.DataBind();
                GridViewReportbyEventTimeBlock.DataSource = null;
                GridViewReportbyEventTimeBlock.DataBind();
                GridViewChairType.DataSource = null;
                GridViewChairType.DataBind();

            }
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }



    protected void imgbtnPdf_Click(object sender, ImageClickEventArgs e)
    {
        // SaveAndDownloadPdf(pnlReportByEvent);
    }

    protected void imgbtnxls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewEvent);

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
    protected void imgbtnClearReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchEvent.Text = "";
        drpHallEvent.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportEvent();
    }
    protected void imgbtnSearchReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        if (Maindt != null)
        {
            DataTable query = null;
            var rows = Maindt.AsEnumerable()
                .Where(r => r.Field<string>("EventName").Contains(txtSearchEvent.Text) && (r.Field<Int32>("HallId").ToString() == drpHallEvent.SelectedValue || (drpHallEvent.SelectedValue == "0")));

            if (rows.Any())
                query = rows.CopyToDataTable();
            if (query != null)
            {
                var query2 = query.AsEnumerable()
                     .Select(p => new
                     {

                         EventName = p.Field<string>("EventName"),
                         CountTicket = p.Field<int>("CountTicket"),
                         Price = p.Field<int>("ChairTypePrice")


                     })
                  .GroupBy(p => new { p.EventName })
                 .Select(p => new { EventName = p.Key.EventName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.Price) })
                 .ToList();
                DataTable dt2 = LINQToDataTable(query2);
                GridViewEvent.DataSource = dt2;
                BindgridReportEvent(true, dt2);
            }
            else
            {
                GridViewEvent.DataSource = null;
                GridViewEvent.DataBind();
            }
        }

    }
    public DataTable LINQToDataTable<T>(IEnumerable<T> varlist)
    {
        DataTable dtReturn = new DataTable();

        // column names 
        PropertyInfo[] oProps = null;

        if (varlist == null) return dtReturn;

        foreach (T rec in varlist)
        {
            // Use reflection to get property names, to create table, Only first time, others       will follow 
            if (oProps == null)
            {
                oProps = ((Type)rec.GetType()).GetProperties();
                foreach (PropertyInfo pi in oProps)
                {
                    Type colType = pi.PropertyType;

                    if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition()
                    == typeof(Nullable<>)))
                    {
                        colType = colType.GetGenericArguments()[0];
                    }

                    dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
                }
            }

            DataRow dr = dtReturn.NewRow();

            foreach (PropertyInfo pi in oProps)
            {
                dr[pi.Name] = pi.GetValue(rec, null) == null ? DBNull.Value : pi.GetValue
                (rec, null);
            }

            dtReturn.Rows.Add(dr);
        }
        return dtReturn;
    }
    public void BindgridReportEvent(bool search = false, DataTable dtsearch = null)
    {

        //براساس برنامه ها
        if ((!search) || ((drpHallEvent.SelectedValue == "0") && (txtSearchEvent.Text.Length == 0)))
        {


            var result =
                dt.AsEnumerable().Select(p => new
                {
                    EventName = p.Field<String>("EventName"),
                    CountTicket = p.Field<Int32>("CountTicket"),
                    Price = p.Field<Int32>("ChairTypePrice"),

                })
                    .GroupBy(p => new { p.EventName })
                    .Select(p => new { EventName = p.Key.EventName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.Price) })
                    .ToList();

            DataTable dt2 = LINQToDataTable(result);
            GridViewEvent.DataSource = dt2;
            DataTable dttotal = dsreport.Tables[1];
            if (dttotal.Rows.Count > 0)
            {

                total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
                totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
                totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
                totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
            }

        }
        else
        {

            GridViewEvent.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<Int64>("ChairTypePrice"));

            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;



            if (drpHallEvent.SelectedValue != "0")
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallEvent.SelectedValue);

            totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());





        }
        GridViewEvent.DataBind();

        ShowingGroupingDataInGridView(GridViewEvent.Rows, 0, 2);
        GridViewEvent.FooterRow.Cells[0].Text = Resources.Resource.SumOrder;
        GridViewEvent.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
        GridViewEvent.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
        GridViewEvent.FooterRow.Cells[1].Text = total.ToString("N0");
        GridViewEvent.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
        GridViewEvent.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
        GridViewEvent.FooterRow.Cells[2].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.SumOrder + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewEvent.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewEvent.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel4.Update();





    }
    void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    {
        if (totalColumns == 0) return;
        int i, count = 1;
        ArrayList lst = new ArrayList();
        lst.Add(gridViewRows[0]);
        var ctrl = gridViewRows[0].Cells[startIndex];
        for (i = 1; i < gridViewRows.Count; i++)
        {
            TableCell nextTbCell = gridViewRows[i].Cells[startIndex];
            if (ctrl.Text == nextTbCell.Text)
            {
                count++;
                nextTbCell.Visible = false;
                lst.Add(gridViewRows[i]);
            }
            else
            {
                if (count > 1)
                {
                    ctrl.RowSpan = count;
                    ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
                }
                count = 1;
                lst.Clear();
                ctrl = gridViewRows[i].Cells[startIndex];
                lst.Add(gridViewRows[i]);
            }
        }
        if (count > 1)
        {
            ctrl.RowSpan = count;
            ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
        }
        count = 1;
        lst.Clear();
    }

    public void BindgridReportEventTime(bool search = false, DataTable dtsearch = null)
    {

        //براساس برنامه ها-سانس ها
        if ((!search) || ((drpHallTime.SelectedValue == "0") && (txtSearchEventTime.Text.Length == 0)))
        {
            var result =
                dt.AsEnumerable().Select(p => new
                {
                    EventName = p.Field<String>("EventName"),
                    shamsidate =p.Field<String>("ShamsiDate")+"-"+Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"),true),
                    CountTicket = p.Field<Int32>("CountTicket"),
                    MainPrice = p.Field<Int32>("ChairTypePrice"),
                    EventId = p.Field<Int32>("EventId"),
                    EventDayId = p.Field<Int32>("EventDayId"),
                    PriceWithDiscount= p.Field<Int64>("PriceWithDiscount"),
                    PriceWithDiscountAndTax=p.Field<Int64>("PriceWithDiscountAndTax")
                })
                    .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate,p.PriceWithDiscount,p.PriceWithDiscountAndTax })
                    .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, shamsidate = p.Key.shamsidate, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice), PriceWithDiscount=p.Key.PriceWithDiscount, PriceWithDiscountAndTax=p.Key.PriceWithDiscountAndTax})
                    .OrderByDescending(p=>p.EventDayId)
                    .ToList();

            DataTable dt2 = LINQToDataTable(result);
            GridViewReportByEventTime.DataSource = dt2;


            DataTable dttotal = dsreport.Tables[1];
            if (dttotal.Rows.Count > 0)
            {
                total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
                totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
                totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
                totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
            }
        }
        else
        {

            GridViewReportByEventTime.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<Int64>("ChairTypePrice"));
            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;



            if (drpHallTime.SelectedValue != "0")
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallTime.SelectedValue);

            totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
        }
        GridViewReportByEventTime.DataBind();

        ShowingGroupingDataInGridView(GridViewReportByEventTime.Rows, 0, 2);
        GridViewReportByEventTime.FooterRow.Cells[0].Text = Resources.Resource.SumOrder;
        GridViewReportByEventTime.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportByEventTime.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
        GridViewReportByEventTime.FooterRow.Cells[1].Text = total.ToString("N0");
        GridViewReportByEventTime.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportByEventTime.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
        GridViewReportByEventTime.FooterRow.Cells[2].ColumnSpan = 3;
        GridViewReportByEventTime.FooterRow.Cells[2].Text = Resources.Resource.ExcludingDiscounts+" : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.SumOrder + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewReportByEventTime.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReportByEventTime.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel1.Update();





    }
    public void BindgridReportEventTimeBlock(bool search = false, DataTable dtsearch = null)
    {

        //براساس برنامه ها-سانس ها-جایگاه ها
        if ((!search) || ((drpHallTimeBlock.SelectedValue == "0") && (txtSearchEventTimeBlock.Text.Length == 0)))
        {


            var result =
                dt.AsEnumerable().Select(p => new
                {
                    EventName = p.Field<String>("EventName"),
                    EventId = p.Field<Int32>("EventId"),
                    EventDayId = p.Field<Int32>("EventDayId"),
                    shamsidate = p.Field<String>("ShamsiDate") + "-" + Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"), true),
                    BlockName = p.Field<String>("BlockName"),
                    BlockId = p.Field<Int32>("BlockId"),
                    CountTicket = p.Field<Int32>("CountTicket"),
                    MainPrice = p.Field<Int32>("ChairTypePrice"),

                })
                    .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate, p.BlockId, p.BlockName })
                    .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, BlockName = p.Key.BlockName, BlockId = p.Key.BlockId, shamsidate = p.Key.shamsidate, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice) })
                    .ToList().OrderBy(y => y.EventId).ThenBy(x => x.EventDayId).ThenBy(x => x.BlockId);


            DataTable dt2 = LINQToDataTable(result);
            GridViewReportbyEventTimeBlock.DataSource = dt2;
            DataTable dttotal = dsreport.Tables[1];
            if (dttotal.Rows.Count > 0)
            {
                total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
                totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
                totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
                totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());








            }
        }
        else
        {

            GridViewReportbyEventTimeBlock.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<Int64>("ChairTypePrice"));
            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;

            if (drpHallTimeBlock.SelectedValue != "0")
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallTimeBlock.SelectedValue);

            totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
        }
        GridViewReportbyEventTimeBlock.DataBind();

        ShowingGroupingDataInGridView(GridViewReportbyEventTimeBlock.Rows, 0, 2);
        GridViewReportbyEventTimeBlock.FooterRow.Cells[2].Text = Resources.Resource.SumOrder;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[3].Text = total.ToString("N0");
        GridViewReportbyEventTimeBlock.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[4].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.SumOrder + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyEventTimeBlock.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel2.Update();





    }
    public void BindgridReportEventTimeBlockChairType(bool search = false, DataTable dtsearch = null)
    {

        //نوع صندلی ها-براساس برنامه ها-سانس ها-جایگاه ها
        if ((!search) || ((drpHallEventChairType.SelectedValue == "0") && (txtSearchEventChairType.Text.Length == 0)))
        {


            var result =
                dt.AsEnumerable().Select(p => new
                {
                    EventName = p.Field<String>("EventName"),
                    EventId = p.Field<Int32>("EventId"),
                    EventDayId = p.Field<Int32>("EventDayId"),
                    shamsidate = p.Field<String>("ShamsiDate") + "-" + Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"), true),
                    BlockName = p.Field<String>("BlockName"),
                    BlockId = p.Field<Int32>("BlockId"),
                    ChairTypeName = p.Field<String>("ChairTypeName"),
                    ChairTypeId = p.Field<Int32>("ChairTypeId"),
                    CountTicket = p.Field<Int32>("CountTicket"),
                    MainPrice = p.Field<Int32>("ChairTypePrice"),

                })

                    .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate, p.BlockId, p.BlockName, p.ChairTypeId, p.ChairTypeName })
                    .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, shamsidate = p.Key.shamsidate, BlockId = p.Key.BlockId, BlockName = p.Key.BlockName, ChairTypeId = p.Key.ChairTypeId, ChairTypeName = p.Key.ChairTypeName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice) })
                    .ToList().OrderBy(y => y.EventId).ThenBy(x => x.EventDayId).ThenBy(x => x.BlockId).ThenBy(x => x.ChairTypeId);

            DataTable dt2 = LINQToDataTable(result);
            GridViewChairType.DataSource = dt2;
            DataTable dttotal = dsreport.Tables[1];
            if (dttotal.Rows.Count > 0)
            {
                total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
                totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
                totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
                totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
            }


        }
        else
        {

            GridViewChairType.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<Int64>("ChairTypePrice"));
            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;



            if (drpHallEventChairType.SelectedValue != "0")
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallEventChairType.SelectedValue);

            totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
        }
        GridViewChairType.DataBind();

        ShowingGroupingDataInGridView(GridViewChairType.Rows, 0, 3);
        GridViewChairType.FooterRow.Cells[3].Text = Resources.Resource.SumOrder;
        GridViewChairType.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
        GridViewChairType.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
        GridViewChairType.FooterRow.Cells[4].Text = total.ToString("N0");
        GridViewChairType.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
        GridViewChairType.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
        GridViewChairType.FooterRow.Cells[5].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax+ " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.SumOrder + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewChairType.FooterRow.Cells[5].ForeColor = System.Drawing.Color.Red;
        GridViewChairType.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel3.Update();





    }
    protected void imgbtnSearchReportEventTime_Click(object sender, ImageClickEventArgs e)
    {
        DataTable query = null;
        var rows = Maindt.AsEnumerable()
            .Where(r => r.Field<string>("EventName").Contains(txtSearchEventTime.Text) && (r.Field<Int32>("HallId").ToString() == drpHallTime.SelectedValue || (drpHallTime.SelectedValue == "0")));

        if (rows.Any())
            query = rows.CopyToDataTable();
        if (query != null)
        {
            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {

                     EventName = p.Field<string>("EventName"),
                     shamsidate = p.Field<String>("ShamsiDate") + "-" + Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"), true),
                     CountTicket = p.Field<int>("CountTicket"),
                     Price = p.Field<int>("ChairTypePrice"),
                     EventId = p.Field<Int32>("EventId"),
                     EventDayId = p.Field<Int32>("EventDayId"),


                 })
              .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate })
              .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, shamsidate = p.Key.shamsidate, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.Price) })
             .ToList();
            DataTable dt2 = LINQToDataTable(query2);
            GridViewReportByEventTime.DataSource = dt2;
            BindgridReportEventTime(true, dt2);
        }
        else
        {
            GridViewReportByEventTime.DataSource = null;
            GridViewReportByEventTime.DataBind();
        }
    }
    protected void imgbtnClearReportEventTime_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchEventTime.Text = "";
        drpHallTime.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportEventTime();
    }

    protected void GridViewReportByEventTime_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportByEventTime.PageIndex = e.NewPageIndex;
        BindgridReportEventTime();
        UpdatePanel1.Update();
    }
    protected void imgbtnSearchReportEventTimeBlock_Click(object sender, ImageClickEventArgs e)
    {
        DataTable query = null;
        var rows = Maindt.AsEnumerable()
            .Where(r => r.Field<string>("EventName").Contains(txtSearchEventTimeBlock.Text) && (r.Field<Int32>("HallId").ToString() == drpHallTimeBlock.SelectedValue || (drpHallTimeBlock.SelectedValue == "0")));

        if (rows.Any())
            query = rows.CopyToDataTable();
        if (query != null)
        {
            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {
                     EventName = p.Field<String>("EventName"),
                     EventId = p.Field<Int32>("EventId"),
                     EventDayId = p.Field<Int32>("EventDayId"),
                     shamsidate = p.Field<String>("ShamsiDate") + "-" + Helper.GetFarsiDate(p.Field<DateTime>("EventDayDate"), true),
                     BlockName = p.Field<String>("BlockName"),
                     BlockId = p.Field<Int32>("BlockId"),
                     CountTicket = p.Field<Int32>("CountTicket"),
                     MainPrice = p.Field<Int32>("ChairTypePrice"),

                 })
                    .GroupBy(p => new { p.EventName, p.EventId, p.EventDayId, p.shamsidate, p.BlockId, p.BlockName })
                    .Select(p => new { EventName = p.Key.EventName, EventId = p.Key.EventId, EventDayId = p.Key.EventDayId, shamsidate = p.Key.shamsidate, BlockId = p.Key.BlockId, BlockName = p.Key.BlockName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice) })
                    .ToList().OrderBy(y => y.EventId).ThenBy(x => x.EventDayId).ThenBy(x => x.BlockId);
            DataTable dt2 = LINQToDataTable(query2);
            GridViewReportbyEventTimeBlock.DataSource = dt2;
            BindgridReportEventTimeBlock(true, dt2);
        }
        else
        {
            GridViewReportbyEventTimeBlock.DataSource = null;
            GridViewReportbyEventTimeBlock.DataBind();
        }


    }
    protected void imgClearReportEventTimeBlock_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchEventTimeBlock.Text = "";
        drpHallTimeBlock.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//کل بدون محاسبه هیچ پارامتری
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportEventTimeBlock();
    }

    protected void imgClearReportEventTimeBlock_Click1(object sender, ImageClickEventArgs e)
    {

    }

    protected void imgbtnPdfReportbyEventTimeBlock_Click(object sender, ImageClickEventArgs e)
    {

        // SaveAndDownloadPdf(pnlReportbyEventTimeBlock);
    }
    protected void imgbtnExportbyEventTimeBlock_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReportbyEventTimeBlock);
    }
    protected void imgbtnPdfReportByEventTime_Click(object sender, ImageClickEventArgs e)
    {
        //  SaveAndDownloadPdf(pnlReportbyEventTimeBlock);
        // GridToPdf.Download(GridViewReportByEventTime, "grid.pdf");
    }
    protected void imgbtnExportforEventTime_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReportByEventTime);
    }
    protected void GridViewReportbyEventTimeBlock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportbyEventTimeBlock.PageIndex = e.NewPageIndex;
        BindgridReportEventTimeBlock();
        UpdatePanel2.Update();
    }

    protected void imgbtnReportChairTypePdf_Click(object sender, ImageClickEventArgs e)
    {
        // SaveAndDownloadPdf(pnlReportEventTimeBlockChairType);
    }
    protected void imgbtnReportChairTypeXls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewChairType);
    }
    protected void GridViewChairType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewChairType.PageIndex = e.NewPageIndex;
        BindgridReportEventTimeBlockChairType();
        UpdatePanel3.Update();
    }
    protected void GridViewReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewEvent.PageIndex = e.NewPageIndex;
        BindgridReportEvent();
        UpdatePanel4.Update();

    }
    protected void GridViewReportByEventTime_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Detail")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            string Caption = " Report For  " + info[2] + "-" + info[3];
            Response.Redirect("EventReportBlock_Detail.aspx?eId=" + info[0] + "&edId=" + info[1] + "&type=0");

        }
    }
    protected void imgbtnExportPdfEvent_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportByEvent, arrayList);
    }
    protected void imgbtnExportPdfEventTime_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportByEventTime, arrayList);
    }
    protected void imgbtnExportPdfyEventTimeBlock_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportbyEventTimeBlock, arrayList);
    }
    protected void imgbtnReportPdfChairType_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportEventTimeBlockChairType, arrayList);
    }
    protected void GridViewReportbyEventTimeBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Detail")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            string Caption = " Report For  " + info[3] + "-" + info[4] + "-" + " Block  " + info[5];
            Response.Redirect("EventReportBlock_Detail.aspx?eId=" + info[0] + "&edId=" + info[1] + "&bId=" + info[2] + "&type=0");

        }
    }
    protected void GridViewChairType_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Detail")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            string Caption = " Report For " + info[4] + "-" + info[5] + "-" + " Block " + info[6] + "-" + "ChairType " + info[7];
            Response.Redirect("EventReportBlock_Detail.aspx?eId=" + info[0] + "&edId=" + info[1] + "&bId=" + info[2] + "&ChairTypeId=" + info[3] + "&type=0");

        }

    }
}