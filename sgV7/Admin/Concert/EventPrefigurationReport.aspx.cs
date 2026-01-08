using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraGrid;
using System.Collections;
using System.Reflection;
using System.Threading;
using System.Text;
using System.IO;
using System.Net;
using System.Web.UI.DataVisualization.Charting;
using SelectPdf;
using DevExpress.Web;

public partial class Admin_Concert_EventPrefigurationReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int totalPages = 0;
    private static DataTable Maindt = null;
    private static int total = 0;
    private static Int64 totalPrice = 0;
    private static DataSet dsreport = null;
    private static int rep = 0;
   public string PriceType = "";

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }

    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx", true);
        }
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 111))
                    Response.Redirect("../NoAccess.aspx");
              
            }
            Bindgrid();
            BindDrp();

        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId", Session["Admin"].ToString() });
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
       

    }
    void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    {
        if (gridViewRows.Count > 0)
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
    }


    public void Bindgrid(bool Paging = true)
    {
        
        int totalPages = 0;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value) });
        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize);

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
    

    public void BindgridReportByPrice(bool search = false, DataTable dtsearch = null)
    {
        //براساس قیمت بلیت -مراکز فروش
        if ((!search))
        {
            DataTable dt = Maindt;
            PriceType = dt.Rows[0]["priceType"].ToString();
            var resultbyPrice =
              dt.AsEnumerable().Select(p => new
              {
                  
                  ChairTypePrice = p.Field<Int32>("ChairTypePrice"), // قیمت صندلی
                  CountTicket = p.Field<int>("CountAll"),
                  ChairTypeId = p.Field<int>("ChairTypeId"),
                  ChairTypeName = p.Field<string>("ChairTypeName"),

              })
              
                  .GroupBy(p => new { p.ChairTypePrice,p.ChairTypeName })
                  .Select(p => new { ChairTypePrice = p.Key.ChairTypePrice,  CountTicket = p.Sum(x => x.CountTicket), Price = (System.Int64)p.Sum(x => (Int64)x.ChairTypePrice*(Int64)x.CountTicket),ChairTypeName=p.Key.ChairTypeName })
                  .ToList().OrderBy(y => y.ChairTypePrice);
            DataTable dt2 = LINQToDataTable(resultbyPrice);


            GridViewReportByPrice.DataSource = dt2;
        }
        else
        {

            GridViewReportByPrice.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<Int32>("CountTicket"));
            totalPrice = dtsearch.AsEnumerable().Sum(row => row.Field<Int64>("Price"));
          
                       
           
        }
        GridViewReportByPrice.DataBind();
        if (GridViewReportByPrice.Rows.Count > 0)
        {
            ShowingGroupingDataInGridView(GridViewReportByPrice.Rows, 0, 2);
            GridViewReportByPrice.FooterRow.Cells[1].Text = "جمع کل";
            GridViewReportByPrice.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
            GridViewReportByPrice.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
            GridViewReportByPrice.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            GridViewReportByPrice.FooterRow.Cells[2].Text = total.ToString();
            GridViewReportByPrice.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
            GridViewReportByPrice.FooterRow.Cells[3].Text = totalPrice.ToString("N0")+ PriceType;
                
            GridViewReportByPrice.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
            GridViewReportByPrice.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
          
        }
        UpdatePanel1.Update();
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
  
    
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selectEvent")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            dsreport = Event.GetPrefigurationReport(Int32.Parse(info[0]));
            DataTable dtinfo = dsreport.Tables[0];
            Maindt = dtinfo.Clone();

           
    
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
            drpHallPrice.DataTextField =  "Name";
            drpHallPrice.DataValueField = "HallId";
            drpHallPrice.DataSource = dsreport.Tables[1];
            drpHallPrice.DataBind();
            drpHallPrice.Items.Insert(0, new ListItem("انتخاب کنید", "0"));

            foreach (DataRow drtableOld in dtinfo.Rows)
                {

                    Maindt.ImportRow(drtableOld);

                }
            if (dtinfo.Rows.Count > 0)
            {
                total = Int32.Parse(dtinfo.Compute("Sum(CountAll)", "").ToString());
                totalPrice = Int64.Parse(dtinfo.Compute("Sum(Total)", "").ToString());
              
            }
            hfEventId.Value = info[0];
            pnlReport.Visible = true;

            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            GridViewReportByPrice.Caption = " گزارش قیمت - مراکز فروش برای " + info[1]+" از "+siteName;
          


            if (dtinfo.Rows.Count > 0)
            {
              
                BindgridReportByPrice();
               
                
            }
            else
            {
               
                GridViewReportByPrice.DataSource = null;
                GridViewReportByPrice.DataBind();
               

            }
        }
    }

   

    protected void GridViewReportByPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportByPrice.PageIndex = e.NewPageIndex;
        BindgridReportByPrice();
        UpdatePanel1.Update();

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
   

    protected void imgbtnExportforPrice_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReportByPrice);
    }
   
         
   
    protected void imgbtnClearReportPrice_Click(object sender, ImageClickEventArgs e)
    {

        DataTable dttotal = dsreport.Tables[0];
        total = Int32.Parse(dttotal.Compute("Sum(CountAll)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Total)", "").ToString());
        drpHallPrice.SelectedValue = "0";
        BindgridReportByPrice();
    }
   
   
    protected void imgbtnSearchReportPrice_Click(object sender, ImageClickEventArgs e)
    {
        if (Maindt != null)
        {
            var h = Maindt.AsEnumerable()
       .Where(r => (r.Field<Int32>("HallId").ToString() == drpHallPrice.SelectedValue || (drpHallPrice.SelectedValue == "0")));

            if (h.Count() > 0)
            {
                DataTable query = h.CopyToDataTable();

                var query2 = query.AsEnumerable()
                     .Select(p => new
                     {
                         ChairTypePrice = p.Field<Int32>("ChairTypePrice"), // قیمت صندلی
                         CountTicket = p.Field<int>("CountAll"),
                         ChairTypeId = p.Field<int>("ChairTypeId"),
                         ChairTypeName = p.Field<string>("ChairTypeName"),

                     })
                      .GroupBy(p => new { p.ChairTypePrice, p.ChairTypeName })
                      .Select(p => new { ChairTypePrice = p.Key.ChairTypePrice, CountTicket = p.Sum(x => x.CountTicket), Price = (System.Int64)p.Sum(x => (Int64)x.ChairTypePrice *(Int64) x.CountTicket), ChairTypeName = p.Key.ChairTypeName })
                      .ToList().OrderBy(y => y.ChairTypePrice);

                DataTable dt2 = LINQToDataTable(query2);
                BindgridReportByPrice(true, dt2);
            }
            else
            {
                GridViewReportByPrice.DataSource = null;
                GridViewReportByPrice.DataBind();

            }
        }
    }
    
    
    
   
    protected void imgbtnExportByPrice_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportByPrice, arrayList);
    }
   
   

    
}