using ClosedXML.Excel;
using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventEntryReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    private static bool SelectedEvent = false;
    private DataTable AllData
    {
        get { return ViewState["AllData"] as DataTable; }
        set { ViewState["AllData"] = value; }
    }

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
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        DateTime? startdate = null;
        DateTime? enddate = null;
        //if (StartDate.Text.Length > 0)
        //{
        //    startdate = DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date;

        //}
        //if (EndDate.Text.Length > 0)
        //{
        //    enddate = DateTime.Parse(Function.ConvertToMiladi(EndDate.Text).ToString()).Date;
        //}
        bool? enter = null;
        //if (drpEnter.SelectedValue.ToString() != "-1")
        //    enter = drpEnter.SelectedValue.ToString() == "1" ? true : false;
        DataTable dt = Event.GetEventReportForEntryToExcel(0, null, new object[] { "FactorId", Function.GetIntegerValue(txtFactorId.Text), "Mobile", Function.GetNullString(txtMobile.Text),  "NationalCode", Function.GetNullString(txtCodeMeli.Text), "NumberOfCar", Function.GetNullString(txtSearchPlate.Text),  "Entry", enter });
                ExportToExcel(dt);
    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        Bindgrid(); // فیلتر با مقدار txtSearchPlate
    }
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {

            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "FullName", "Mobile", "FactorId", "EventName", "EventDayName", "BlockName",  "ShamsiDateBuy", "time", "CountTicket", "Price", "Description", "TrackingCode", "NationalCode", "Ticketlist", "EnterFactor" });


            dtQueryTable.Columns["FullName"].ColumnName = Resources.Resource.Name;
            dtQueryTable.Columns["Mobile"].ColumnName = Resources.Resource.Mobile;
            dtQueryTable.Columns["FactorId"].ColumnName = Resources.Resource.Factor;
            dtQueryTable.Columns["EventName"].ColumnName = Resources.Resource.EventTilte;
            dtQueryTable.Columns["EventDayName"].ColumnName = Resources.Resource.SansTitle;
            dtQueryTable.Columns["BlockName"].ColumnName = Resources.Resource.BlockTitle;
            dtQueryTable.Columns["ShamsiDateBuy"].ColumnName = Resources.Resource.Date;
            dtQueryTable.Columns["time"].ColumnName = Resources.Resource.Time;
            dtQueryTable.Columns["CountTicket"].ColumnName = Resources.Resource.CountTicket;
            dtQueryTable.Columns["Price"].ColumnName = Resources.Resource.Price;
            dtQueryTable.Columns["Description"].ColumnName = Resources.Resource.Description;
            dtQueryTable.Columns["TrackingCode"].ColumnName = Resources.Resource.TrackingCode;
            dtQueryTable.Columns["NationalCode"].ColumnName = Resources.Resource.NationalCode;
            dtQueryTable.Columns["Ticketlist"].ColumnName = Resources.Resource.Chair;
            dtQueryTable.Columns["EnterFactor"].ColumnName = Resources.Resource.Entry;
            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            //dgGrid.DataSource = dt;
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
    //protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    if (drpCategory.Value != null)
    //        BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));

    //}

    //private void BindDrpSans(Int32 EventId)
    //{
    //    DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
    //    drpSans.DataSource = Dt_sans;
    //    drpSans.TextField = "EventDayName";
    //    drpSans.ValueField = "EventDayId";
    //    drpSans.DataBind();
    //    drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
    //    drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    //}

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 126))
                    Response.Redirect("../NoAccess.aspx");

            }
            grdEvent.PageIndex = 0;
            Bindgrid();
            // BindDrp();

        }
        else
        {

            string eventTarget = Request["__EVENTTARGET"];
            string eventArgument = Request["__EVENTARGUMENT"];

            if (eventTarget == grdEvent.UniqueID && eventArgument == "SearchPlateChanged")
            {
                grdEvent.PageIndex = 0; // وقتی TextBox تغییر کرد، صفحه اول شود
                Bindgrid(false);         // داده‌ها را بگیر
            }
        }

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        bool? enter = null;
        //if (drpEnter.SelectedValue.ToString() != "-1")
        //    enter = drpEnter.SelectedValue.ToString() == "1" ? true : false;
       
        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize);
        string plate = txtSearchPlate.Text.Trim();
        string mobile = txtMobile.Text.Trim();
        string factor = txtFactorId.Text.Trim();
        string meli = txtCodeMeli.Text.Trim();
        object numberOfCar = string.IsNullOrWhiteSpace(txtSearchPlate.Text) ? (object)DBNull.Value : txtSearchPlate.Text;
        
        DataSet ds = Event.GetEventReportForEntryByCustomerDetail(Start, End, new object[] { "FactorId", factor, "Mobile", mobile, "NationalCode", meli, "NumberOfCar", numberOfCar,  "Entry", enter });
        grdEvent.DataSource = ds.Tables[0];
        grdEvent.DataBind();
        AllData = ds.Tables[0]; 
        totalPages =Int32.Parse(ds.Tables[1].Rows[0][0].ToString());
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

    }

    protected void txtSearchPlate_TextChanged(object sender, EventArgs e)
    {
        grdEvent.PageIndex = 0; // اگر صفحه‌بندی دارید
        Bindgrid(false);         // داده‌ها را با مقدار TextBox فیلتر کنید
    }
    [System.Web.Services.WebMethod]
    public static string FilterGrid(string plate)
    {
        object numberOfCar = string.IsNullOrWhiteSpace(plate) ? (object)DBNull.Value : plate;

        DataSet ds = Event.GetEventReportForEntryByCustomerDetail(0, 500, new object[] {
        "FactorId", DBNull.Value,
        "Mobile", DBNull.Value,
        "NationalCode", DBNull.Value,
        "NumberOfCar", numberOfCar,
        "Entry", DBNull.Value
    });

        // تبدیل به HTML جدول
        StringBuilder sb = new StringBuilder();
        sb.Append("<table class='custom-grid'>");
        sb.Append("<tr><th>شماره فاکتور</th><th>نام</th><th>نام خانوادگی</th><th>شماره پلاک</th></tr>");
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            sb.Append("<tr>");
            sb.AppendFormat("<td>{0}</td>", row["FactorId"]);
            sb.AppendFormat("<td>{0}</td>", row["Name"]);
            sb.AppendFormat("<td>{0}</td>", row["LastName"]);
            sb.AppendFormat("<td>{0}</td>", row["NumberOfCar"]);
            sb.Append("</tr>");
        }
        sb.Append("</table>");
        return sb.ToString();
    }



    //private void BindDrp()
    //{
    //    DataTable Dt_Category = null;
    //    if (Session["Admin"] != null)
    //        Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId ", Function.GetIntegerValue(Session["Admin"].ToString()) });
    //    else
    //        Dt_Category = Event.SelectAll_custom(null, null);
    //    ///DataTable Dt_Category = Event.SelectAll_custom(null, null);
    //    drpCategory.DataSource = Dt_Category;
    //    drpCategory.TextField = "EventName";
    //    drpCategory.ValueField = "EventId";
    //    drpCategory.DataBind();
    //    drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    //}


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
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
       txtFactorId.Text = txtMobile.Text = txtCodeMeli.Text = txtSearchPlate.Text = "";
           // = StartDate.Text = EndDate.Text   = txtUserName.Text = "";
        //drpCategory.Value = null;
        //  rbEnter.ClearSelection();
        Bindgrid();
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void grdEvent_DataBound(object sender, EventArgs e)
    {
        //for (int i = 0; i < grdEvent.Rows.Count; i++)
        //{
        //    Label lblIsForLessChair = (Label)(grdEvent.Rows[i].FindControl("lblIsForLessChair"));
        //    Label lblTicketId = (Label)(grdEvent.Rows[i].FindControl("lblTicketId"));
        //    //if (!bool.Parse(lblIsForLessChair.Text))
        //    //{
        //    //    grdEvent.Rows[i].Cells[12].Visible = false;
        //    //}

        //    if (!bool.Parse(lblIsForLessChair.Text))
        //    {

        //        DataTable dtChairList = Event.GetChairListForEntry(Int32.Parse(lblTicketId.Text));
        //        GridView grvChair = (GridView)(grdEvent.Rows[i].FindControl("grvChair"));
        //        grvChair.DataSource = dtChairList;
        //        grvChair.DataBind();

        //    }



        //}
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        Bindgrid();
    }

    //protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    if (drpSans.Value != null)
    //        BindDrpBlock(Int32.Parse(drpSans.Value.ToString()));
     
    //}
    //private void BindDrpBlock(Int32 EventDayId)
    //{
    //    DataTable Dt_block = EventDayBlock.GetListBlockForEventDay(EventDayId);
    //    Dt_block.DefaultView.Sort = "BlockName";
    //    Dt_block = Dt_block.DefaultView.ToTable();
    //    drpBlock.DataSource = Dt_block;
    //    drpBlock.TextField = "BlockName";
    //    drpBlock.ValueField = "BlockID";
    //    drpBlock.DataBind();
    //    drpBlock.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
    //    drpBlock.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));
      


    //}

    //    protected void grdEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    //    {

    //        if (e.Row.RowType == DataControlRowType.DataRow)
    //        {
    //            DataRowView dr = (DataRowView)e.Row.DataItem;

    //            Label lblIsForLessChair = (Label)e.Row.FindControl("lblIsForLessChair");
    //            Label lblTicketId = (Label)e.Row.FindControl("lblTicketId");
    //            System.Web.UI.HtmlControls.HtmlImage imgExpand = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("imgExpand");

    //            bool isForLessChair = bool.Parse(lblIsForLessChair.Text);

    //            // نمایش یا مخفی کردن دکمه وضعیت ورود
    //            LinkButton btnEntryFactor = (LinkButton)e.Row.FindControl("btnEntryFactor");
    //            if (isForLessChair)
    //                btnEntryFactor.Visible = true;
    //            else if (!isForLessChair && bool.Parse(dr["EnterFactor"].ToString()))
    //                btnEntryFactor.Visible = true;
    //            else
    //                btnEntryFactor.Visible = false;

    //            if (!isForLessChair)
    //            {
    //                imgExpand.Src = "../../Themes/Admintheme/Image/Grid/minus.png";
    //                imgExpand.Visible = true;

    //                Panel pnlEventDay = (Panel)e.Row.FindControl("pnlEventDay");
    //                pnlEventDay.Style["display"] = "block";

    //                GridView grvChair = (GridView)e.Row.FindControl("grvChair");
    //                DataTable dtChairList = Event.GetChairListForEntry(int.Parse(lblTicketId.Text));
    //                grvChair.DataSource = dtChairList;
    //                grvChair.DataBind();
    //            }
    //            else
    //            {
    //                // اگر IsForLessChair=true بود، آیکون رو مخفی کن
    //                if (imgExpand != null)
    //                    imgExpand.Visible = false;
    //            }
    //        }

    //    //if (e.Row.RowType == DataControlRowType.DataRow)
    //    //{
    //    //    DataRowView dr = (DataRowView)e.Row.DataItem;

    //    //    LinkButton btnEntryFactor = (LinkButton)e.Row.FindControl("btnEntryFactor");
    //    //    Label lblIsForLessChair = (Label)e.Row.FindControl("lblIsForLessChair");
    //    //    Label lblTicketId = (Label)e.Row.FindControl("lblTicketId");

    //    //    bool isForLessChair = bool.Parse(lblIsForLessChair.Text);

    //    //    if (isForLessChair)
    //    //        btnEntryFactor.Visible = true;
    //    //    else if (!isForLessChair && bool.Parse(dr["EnterFactor"].ToString()))
    //    //        btnEntryFactor.Visible = true;
    //    //    else
    //    //        btnEntryFactor.Visible = false;

    //    //    if (!isForLessChair)
    //    //    {
    //    //        System.Web.UI.HtmlControls.HtmlImage imgExpand = (System.Web.UI.HtmlControls.HtmlImage)e.Row.FindControl("imgExpand");
    //    //        Panel pnlEventDay = (Panel)e.Row.FindControl("pnlEventDay");

    //    //        imgExpand.Src = "../../Themes/Admintheme/Image/Grid/minus.png";
    //    //        pnlEventDay.Style["display"] = "block";
    //    //        // بایند گرید داخلی
    //    //        GridView grvChair = (GridView)e.Row.FindControl("grvChair");
    //    //        DataTable dtChairList = Event.GetChairListForEntry(Int32.Parse(lblTicketId.Text));
    //    //        grvChair.DataSource = dtChairList;
    //    //        grvChair.DataBind();

    //    //        // ساخت ردیف دوم
    //    //        GridViewRow extraRow = new GridViewRow(-1, -1, DataControlRowType.DataRow, DataControlRowState.Normal);
    //    //        TableCell cell = new TableCell();
    //    //        cell.ColumnSpan = grdEvent.Columns.Count;
    //    //        cell.Controls.Add(pnlEventDay); // انتقال پنل به ردیف دوم
    //    //        extraRow.Cells.Add(cell);

    //    //        Table table = (Table)grdEvent.Controls[0];
    //    //        table.Rows.AddAt(table.Rows.GetRowIndex(e.Row) + 1, extraRow);
    //    //    }
    //    //}
    //}


    protected void grdEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var factorId = DataBinder.Eval(e.Row.DataItem, "FactorId").ToString();
            var grvChair = (GridView)e.Row.FindControl("grvChair");

            if (grvChair != null)
            {
                grvChair.DataSource = Event.GetChairListForEntry(int.Parse(factorId));
                grvChair.DataBind();
            }


        }
    }
   
    protected void grvChair_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Entry")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int ticketId = Int32.Parse(info[0]);
            int chairId = Int32.Parse(info[1]);
            bool enter = Convert.ToBoolean(info[2]);
            bool show = false, showInList = false;
            show = (enter ? true : false);
            showInList = !show;
            if (!enter)
                ConcertTicket.UpdateEntryStatus(ticketId, showInList, chairId);

            Bindgrid();
        }
    }
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Entry")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int ticketId = Int32.Parse(info[0]);
            bool enter = Convert.ToBoolean(info[1]);
            bool show = false, showInList = false;
            show = (enter ? true : false);
            showInList = !show;
            if (!enter)
                ConcertTicket.UpdateEntryStatus(ticketId, showInList, null);
            Bindgrid();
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


    protected void ExportExcel(object sender, EventArgs e)
    {
        //DataTable dt = new DataTable("GridView_Data");
        //GridView gvOrders = (GridView)grdEvent.Rows[2].FindControl("grvChair");
        //GridView gvOrders0 = (GridView)grdEvent.FindControl("grvChair");
        //foreach (TableCell cell in grdEvent.HeaderRow.Cells)
        //{
        //    dt.Columns.Add(cell.Text);
        //}
        //dt.Columns.Add("ردیف");
        //dt.Columns.Add("صندلی");
        ////foreach (TableCell cell in gvOrders.HeaderRow.Cells)
        ////{
        ////    dt.Columns.Add(cell.Text);
        ////}
        //dt.Columns.RemoveAt(0);

        //foreach (GridViewRow row in grdEvent.Rows)
        //{
        //    GridView gvOrderscell = (row.FindControl("grvChair") as GridView);
        //    for (int j = 0; j < gvOrderscell.Rows.Count; j++)
        //    {
        //        dt.Rows.Add(row.Cells[1].Text, row.Cells[2].Text, row.Cells[3].Text, row.Cells[4].Text, row.Cells[5].Text, row.Cells[6].Text, row.Cells[7].Text, row.Cells[8].Text, row.Cells[9].Text, row.Cells[10].Text, row.Cells[11].Text, row.Cells[12].Text, gvOrderscell.Rows[j].Cells[0].Text, gvOrderscell.Rows[j].Cells[1].Text);
        //    }
        //}
        //using (XLWorkbook wb = new XLWorkbook())
        //{
        //    wb.Worksheets.Add(dt);

        //    Response.Clear();
        //    Response.Buffer = true;
        //    Response.Charset = "";
        //    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //    Response.AddHeader("content-disposition", "attachment;filename=GridView.xlsx");
        //    using (MemoryStream MyMemoryStream = new MemoryStream())
        //    {
        //        wb.SaveAs(MyMemoryStream);
        //        MyMemoryStream.WriteTo(Response.OutputStream);
        //        Response.Flush();
        //        Response.End();
        //    }
        //}
    }

    protected void grvChair_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
}