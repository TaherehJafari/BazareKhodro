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

public partial class Admin_Concert_EventReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int totalPages = 0;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 96))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 96);
                    ViewState.Add("Permission", dtpermisson);



                }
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
        drpCategory.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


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
    public void BindgridReport(bool search = false, DataTable dtsearch = null)
    {

        Int64 sss = 228300000000;
        //براساس زمان اجرا-مراکز فروش
        if ((!search) || ((drpTypePaymentDate.SelectedValue == "0") && (drpHallDate.SelectedValue == "0") && (txtSearchDate.Text.Length == 0)))
        {


            var result =
                   dt.AsEnumerable().Select(p => new
                   {
                       shamsidate = p.Field<String>("ShamsiDate"),
                       CompanyName = p.Field<String>("CompanyName"),
                       EventDayId = p.Field<Int32>("EventDayId"),
                       AdminId = p.Field<Int32>("AdminId"),
                       CountTicket = p.Field<Int32>("CountTicket"),
                       MainPrice = p.Field<Int32>("MainPrice"),

                   })

                       .GroupBy(p => new { p.shamsidate, p.CompanyName, p.EventDayId, p.AdminId })
                       .Select(p => new { shamsidate = p.Key.shamsidate, CompanyName = p.Key.CompanyName, AdminId = p.Key.AdminId, EventDayId = p.Key.EventDayId, CountTicket = p.Sum(x => x.CountTicket), Price = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.MainPrice) })
                       .ToList();



            //var result =
            //    dt.AsEnumerable().Select(p => new
            //        {
            //            shamsidate = p.Field<String>("ShamsiDate"),
            //            CompanyName = p.Field<String>("CompanyName"),
            //            CountTicket = p.Field<Int32>("CountTicket"),
            //            MainPrice = p.Field<Int64>("MainPrice"),
            //            EventDayId= p.Field<Int32>("EventDayId"),
            //            AdminId= p.Field<Int32>("AdminId")
            //        })
            //        .GroupBy(p => new { p.shamsidate, p.CompanyName, p.EventDayId, p.AdminId })// Price = p.Sum(x => (Int64)x.MainPrice * (Int32)x.CountTicket), ChairTypePrice = p.Sum(x => (long)x.MainPrice)
            //        .Select(p => new { shamsidate = p.Key.shamsidate, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), EventDayId = p.Key.EventDayId, AdminId = p.Key.AdminId})
            //        //.Select(grp => new
            //        // {
            //        //    resource_name1 = grp.Key.shamsidate,
            //        //    day_date1 = grp.Key.CompanyName,
            //        //    Sum = grp.Sum(r =>r.MainPrice)
            //        //});
            //        .ToList();
            DataTable dt2 = LINQToDataTable(result);

            GridViewReport.DataSource = dt2;
        }
        else
        {

            GridViewReport.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<int>("Price"));
            DataTable dttotal = dsreport.Tables[1];
            // var filteredDataTable = dttotal.Select(@"PaymentType=" + dtsearch.Rows[0]["PaymentType"].ToString());
            //totalPrice = Int64.Parse(filteredDataTable.FirstOrDefault().ItemArray[2].ToString());

            GridViewReport.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<int>("Price"));
            DataRow[] filteredDataTable = null;

            if ((drpTypePaymentDate.SelectedValue != "0") && (drpHallDate.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentDate.SelectedValue + " and HallId=" + drpHallDate.SelectedValue);
            else if ((drpTypePaymentDate.SelectedValue != "0") && (drpHallDate.SelectedValue == "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentDate.SelectedValue);
            else if ((drpTypePaymentDate.SelectedValue == "0") && (drpHallDate.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallDate.SelectedValue);
            // totalPrice = Int64.Parse(filteredDataTable.FirstOrDefault().ItemArray[3].ToString());

            if (filteredDataTable != null)
                totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
            else
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
            
            totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
            totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());



        }
        GridViewReport.DataBind();

        ShowingGroupingDataInGridView(GridViewReport.Rows, 0, 2);
        GridViewReport.FooterRow.Cells[1].Text = Resources.Resource.Sum;
        GridViewReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[2].Text = total.ToString();
        GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[3].Text =Resources.Resource.ExcludingDiscounts+ " :" + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Sum + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        //"بدون احتساب تخفیفات :" + totalMainPrice.ToString("N0") + PriceType + "<br/>" + "با احتساب تخفیفات و مالیات: " + totalPrice.ToString("N0") + PriceType;
        GridViewReport.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel4.Update();





    }

    public void BindgridReportByPrice(bool search = false, DataTable dtsearch = null)
    {
        //براساس قیمت بلیت -مراکز فروش
        if ((!search) || ((drpTypePaymentPrice.SelectedValue == "0") && (drpHallPrice.SelectedValue == "0") && (txtSearchPrice.Text.Length == 0)))
        {
            DataTable dt = Maindt;
            var resultbyPrice =
              dt.AsEnumerable().Select(p => new
              {

                  ChairTypePrice = p.Field<Int32>("MainPrice"), // قیمت صندلی
                  CompanyName = p.Field<string>("CompanyName"),
                  CountTicket = p.Field<int>("CountTicket"),
                  ChairTypeId = p.Field<int>("ChairTypeId"),
                  AdminId = p.Field<int>("AdminId"),


              })



                  .GroupBy(p => new { p.ChairTypePrice, p.CompanyName, p.AdminId, p.ChairTypeId })
                  .Select(p => new { ChairTypePrice = p.Key.ChairTypePrice, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), Price = (System.Int64)p.Sum(x => (Int64)x.ChairTypePrice * (Int64)x.CountTicket), AdminId = p.Key.AdminId, ChairTypeId = p.Key.ChairTypeId })
                  .ToList().OrderBy(y => y.ChairTypePrice);
            DataTable dt2 = LINQToDataTable(resultbyPrice);


            GridViewReportByPrice.DataSource = dt2;
        }
        else
        {

            GridViewReportByPrice.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<int>("Price"));
            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;
            if ((drpTypePaymentPrice.SelectedValue != "0") && (drpHallPrice.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentPrice.SelectedValue + " and HallId=" + drpHallPrice.SelectedValue);
            else if ((drpTypePaymentPrice.SelectedValue != "0") && (drpHallPrice.SelectedValue == "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentPrice.SelectedValue);
            else if ((drpTypePaymentPrice.SelectedValue == "0") && (drpHallPrice.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallPrice.SelectedValue);
            //totalPrice = Int64.Parse(filteredDataTable.FirstOrDefault().ItemArray[3].ToString());

            if (filteredDataTable != null)
                totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
            else
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
            totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
            totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());

        }
        GridViewReportByPrice.DataBind();
        if (GridViewReportByPrice.Rows.Count > 0)
        {
            ShowingGroupingDataInGridView(GridViewReportByPrice.Rows, 0, 2);
            GridViewReportByPrice.FooterRow.Cells[1].Text = Resources.Resource.Sum;
            GridViewReportByPrice.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
            GridViewReportByPrice.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
            GridViewReportByPrice.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            GridViewReportByPrice.FooterRow.Cells[2].Text = total.ToString();
            GridViewReportByPrice.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
            GridViewReportByPrice.FooterRow.Cells[3].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Sum + " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;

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
    public void BindgridReportByTimePrice(bool search = false, DataTable dtsearch = null)
    {
        //براساس زمان اجرا-قیمت بلیت -مراکز فروش
        if ((!search) || ((drpTypePaymentTimePrice.SelectedValue == "0") && (drpHallTimePrice.SelectedValue == "0") && (txtSearchTimePrice.Text.Length == 0)))
        {
            DataTable dt = Maindt;
            var resultbyTimePrice =
              dt.AsEnumerable().Select(p => new
              {
                  shamsidate = p.Field<String>("ShamsiDate"),
                  ChairTypePrice = p.Field<Int32>("MainPrice"),
                  CompanyName = p.Field<string>("CompanyName"),
                  CountTicket = p.Field<int>("CountTicket"),
                  EventDayId = p.Field<int>("EventDayId"),
                  AdminId = p.Field<int>("AdminId"),
                  ChairTypeId = p.Field<int>("ChairTypeId"),

              })


                  .GroupBy(p => new { p.shamsidate, p.ChairTypePrice, p.CompanyName, p.EventDayId, p.ChairTypeId, p.AdminId })
                  .Select(p => new { shamsidate = p.Key.shamsidate, ChairTypePrice = p.Key.ChairTypePrice, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), Price = (System.Int64)p.Sum(x => (Int64)x.ChairTypePrice * (Int64)x.CountTicket), EventDayId = p.Key.EventDayId, ChairTypeId = p.Key.ChairTypeId, AdminId = p.Key.AdminId })
                  .ToList().OrderBy(y => y.shamsidate).ThenBy(x => x.ChairTypePrice);
            DataTable dt2 = LINQToDataTable(resultbyTimePrice);


            GridViewReportbyTimePrice.DataSource = dt2;
        }
        else
        {

            GridViewReportbyTimePrice.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<int>("Price"));
            DataTable dttotal = dsreport.Tables[1];
            // var filteredDataTable = dttotal.Select(@"PaymentType=" + dtsearch.Rows[0]["PaymentType"].ToString());
            //totalPrice = Int64.Parse(filteredDataTable.FirstOrDefault().ItemArray[2].ToString());
            DataRow[] filteredDataTable = null;
            if ((drpTypePaymentTimePrice.SelectedValue != "0") && (drpHallTimePrice.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentTimePrice.SelectedValue + " and HallId=" + drpHallTimePrice.SelectedValue);
            else if ((drpTypePaymentTimePrice.SelectedValue != "0") && (drpHallTimePrice.SelectedValue == "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePaymentTimePrice.SelectedValue);
            else if ((drpTypePaymentTimePrice.SelectedValue == "0") && (drpHallTimePrice.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"HallId=" + drpHallTimePrice.SelectedValue);

            if (filteredDataTable != null)
                totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
            else
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
            totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
            totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());

        }
        GridViewReportbyTimePrice.DataBind();
        ShowingGroupingDataInGridView(GridViewReportbyTimePrice.Rows, 0, 2);
        GridViewReportbyTimePrice.FooterRow.Cells[2].Text = Resources.Resource.Sum;
        GridViewReportbyTimePrice.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportbyTimePrice.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyTimePrice.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
        GridViewReportbyTimePrice.FooterRow.Cells[3].Text = total.ToString();
        GridViewReportbyTimePrice.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyTimePrice.FooterRow.Cells[4].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" +Resources.Resource.Sum+ " : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewReportbyTimePrice.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
        GridViewReportbyTimePrice.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel2.Update();

    }
    public void BindgridReportBySeller(bool search = false, DataTable dtsearch = null)
    {
        //براساس مراکز فروش
        if ((!search) || ((drpTypePayment.SelectedValue == "0") && (drpHall.SelectedValue == "0") && (txtSearchCompany.Text.Length == 0)))
        {
            DataTable dt = Maindt;
            var resultbySeller =
              dt.AsEnumerable().Select(p => new
              {

                  MainPrice = p.Field<Int32>("MainPrice"),
                  CompanyName = p.Field<string>("CompanyName"),
                  CountTicket = p.Field<int>("CountTicket"),
                  AdminId = p.Field<int>("AdminId"),

              })

                  .GroupBy(p => new { p.CompanyName, p.AdminId })
                  .Select(p => new { CompanyName = p.Key.CompanyName, Price = (System.Int64)p.Sum(x => (Int64)x.CountTicket * (Int64)x.MainPrice), CountTicket = p.Sum(x => x.CountTicket), AdminId = p.Key.AdminId })
                  .ToList().OrderBy(y => y.CompanyName);
            DataTable dt2 = LINQToDataTable(resultbySeller);
            GridViewSeller.DataSource = dt2;
        }
        else
        {

            GridViewSeller.DataSource = dtsearch;
            total = dtsearch.AsEnumerable().Sum(row => row.Field<int>("CountTicket"));
            totalMainPrice = dtsearch.AsEnumerable().Sum(x => x.Field<int>("Price"));
            DataTable dttotal = dsreport.Tables[1];
            DataRow[] filteredDataTable = null;



            if ((drpTypePayment.SelectedValue != "0") && (drpHall.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePayment.SelectedValue + " and HallId=" + drpHall.SelectedValue);
            else if ((drpTypePayment.SelectedValue != "0") && (drpHall.SelectedValue == "0"))
                filteredDataTable = dttotal.Select(@"PaymentType=" + drpTypePayment.SelectedValue);
            else if ((drpTypePayment.SelectedValue == "0") && (drpHall.SelectedValue != "0"))
                filteredDataTable = dttotal.Select(@"HallId=" + drpHall.SelectedValue);


            if (filteredDataTable != null)
                totalPrice = Int64.Parse(filteredDataTable.AsEnumerable().Sum(s => s.Field<Int64>("Price")).ToString());
            else
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
            totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
            totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());

        }



        GridViewSeller.DataBind();
        ShowingGroupingDataInGridView(GridViewSeller.Rows, 0, 1);
        GridViewSeller.FooterRow.Cells[0].Text = Resources.Resource.Sum;
        GridViewSeller.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
        GridViewSeller.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
        GridViewSeller.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
        GridViewSeller.FooterRow.Cells[1].Text = total.ToString();
        GridViewSeller.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
        GridViewSeller.FooterRow.Cells[2].Text = Resources.Resource.ExcludingDiscounts + " : " + totalMainPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.IncludingDiscount + " : " + totalPrice.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Tax + " : " + totalTax.ToString("N0") + PriceType + "<br/>" + Resources.Resource.Sum+" : " + totalPriceWithDiscountAndTax.ToString("N0") + PriceType;
        GridViewSeller.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewSeller.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        UpdatePanel3.Update();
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
            if (bool.Parse(Session["IsSysAdmin"].ToString()))
                dsreport = Event.GetReportAll(null, null, Int32.Parse(info[0]), null);
            else
                dsreport = Event.GetReportAll(null, null, Int32.Parse(info[0]), Int32.Parse(Session["Admin"].ToString()));
            dt = dsreport.Tables[0];
            Maindt = dt.Clone();

            DataTable dttype = TbPublic.SelectAll(null, null, "Keyword", "ConcertPayment");
            drpTypePayment.DataTextField = drpTypePaymentDate.DataTextField = drpTypePaymentPrice.DataTextField = drpTypePaymentTimePrice.DataTextField = "Name";
            drpTypePayment.DataValueField = drpTypePaymentDate.DataValueField = drpTypePaymentPrice.DataValueField = drpTypePaymentTimePrice.DataValueField = "Value";
            drpTypePayment.DataSource = drpTypePaymentDate.DataSource = drpTypePaymentPrice.DataSource = drpTypePaymentTimePrice.DataSource = dttype;
            drpTypePayment.DataBind();
            drpTypePaymentDate.DataBind();
            drpTypePaymentPrice.DataBind();
            drpTypePaymentTimePrice.DataBind();
            drpHall.DataTextField = drpHallDate.DataTextField = drpHallPrice.DataTextField = drpHallTimePrice.DataTextField = "Name";
            drpHall.DataValueField = drpHallDate.DataValueField = drpHallPrice.DataValueField = drpHallTimePrice.DataValueField = "HallId";
            drpHall.DataSource = drpHallDate.DataSource = drpHallPrice.DataSource = drpHallTimePrice.DataSource = dsreport.Tables[3];
            drpHall.DataBind();
            drpHallDate.DataBind();
            drpHallPrice.DataBind();
            drpHallTimePrice.DataBind();
            drpTypePaymentDate.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpTypePaymentPrice.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpTypePaymentTimePrice.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpTypePayment.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHall.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallDate.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallPrice.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            drpHallTimePrice.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));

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

            PriceType = dsreport.Tables[2].Rows[0]["priceType"].ToString();
            DataTable dttotal = dsreport.Tables[1];

            foreach (DataRow drtableOld in dt.Rows)
            {

                Maindt.ImportRow(drtableOld);

            }
            if (dt.Rows.Count>0 && dttotal.Rows.Count > 0)
            {
                total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
                totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
                totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//بدون تخفیف
                totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
                totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
            }
            hfEventId.Value = info[0];
            pnlReport.Visible = true;
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            GridViewReport.Caption = Resources.Resource.RuntimeReportSales + " " + info[1];//+" "+ Resources.Resource.From + siteName;
            GridViewSeller.Caption = Resources.Resource.GeneralReportOfSales + " " + info[1];//+ " " + Resources.Resource.From + siteName;
            GridViewReportByPrice.Caption = Resources.Resource.PriceReportSales + " " + info[1]; //+ " " + Resources.Resource.From + siteName;
            GridViewReportbyTimePrice.Caption = Resources.Resource.RunTimeReportPrice + " " + info[1]; //+ " " + Resources.Resource.From + siteName;


            if (dt.Rows.Count > 0)
            {
                imgbtnReportSellerXls.Visible = imgbtnExportforPrice.Visible = btnExport.Visible = imgbtnExportbyTimePrice.Visible = true;
                btnPrintDate.Visible = btnPrintPrice.Visible = btnPrintDatePrice.Visible = btnPrintReportSeller.Visible = imgbtnExportSeller.Visible = imgbtnExportPdfByTimePrice.Visible = imgbtnExportByPrice.Visible = imgbtnExportPdfByTime.Visible = true;
                BindgridReport();
                BindgridReportByPrice();
                BindgridReportByTimePrice();
                BindgridReportBySeller();
                Bindchart();
            }
            else
            {
                imgbtnReportSellerXls.Visible = imgbtnExportforPrice.Visible = btnExport.Visible = imgbtnExportbyTimePrice.Visible = false;
                btnPrintDate.Visible = btnPrintPrice.Visible = btnPrintDatePrice.Visible = btnPrintReportSeller.Visible = imgbtnExportSeller.Visible = imgbtnExportPdfByTimePrice.Visible = imgbtnExportByPrice.Visible = imgbtnExportPdfByTime.Visible = false;
                GridViewReport.DataSource = null;
                GridViewReport.DataBind();
                GridViewReportByPrice.DataSource = null;
                GridViewReportByPrice.DataBind();
                GridViewReportbyTimePrice.DataSource = null;
                GridViewReportbyTimePrice.DataBind();
                GridViewSeller.DataSource = null;
                GridViewSeller.DataBind();

            }
        }
    }

    protected void GridViewReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReport.PageIndex = e.NewPageIndex;
        BindgridReport();
        UpdatePanel4.Update();
    }

    protected void GridViewReportByPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportByPrice.PageIndex = e.NewPageIndex;
        BindgridReportByPrice();
        UpdatePanel1.Update();

    }
    protected void GridViewReportbyTimePrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportbyTimePrice.PageIndex = e.NewPageIndex;
        BindgridReportByTimePrice();
        UpdatePanel2.Update();

    }


    protected void imgbtnxls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReport);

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
    protected void imgbtnExportbyTimePrice_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReportbyTimePrice);
    }
    protected void GridViewSeller_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewSeller.PageIndex = e.NewPageIndex;
        BindgridReportBySeller();
        UpdatePanel3.Update();
    }

    protected void imgbtnReportSellerXls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewSeller);

    }

    protected void imgbtnSearch_Click(object sender, ImageClickEventArgs e)
    {



        if (Maindt != null)
        {
            var h = Maindt.AsEnumerable()
           .Where(r => (r.Field<string>("CompanyName").Contains(txtSearchCompany.Text) || (txtSearchCompany.Text.Length == 0)) && (r.Field<Int16>("PaymentType").ToString() == drpTypePayment.SelectedValue || (drpTypePayment.SelectedValue == "0")) && (r.Field<Int32>("HallId").ToString() == drpHall.SelectedValue || (drpHall.SelectedValue == "0")));

            if (h.Count() > 0)
            {
                DataTable query = h.CopyToDataTable();
                var query2 = query.AsEnumerable()
                     .Select(p => new
                     {


                         MainPrice = p.Field<int>("MainPrice"),
                         CompanyName = p.Field<string>("CompanyName"),
                         CountTicket = p.Field<int>("CountTicket"),
                         PaymentType = p.Field<Int16>("PaymentType"),
                         AdminId = p.Field<Int32>("AdminId"),

                     })
                  .GroupBy(p => new { p.CompanyName, p.PaymentType, p.AdminId })
                 .Select(p => new { CompanyName = p.Key.CompanyName, PaymentType = p.Key.PaymentType, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = p.Sum(x => x.MainPrice), Price = p.Sum(x => x.CountTicket * x.MainPrice), AdminId = p.Key.AdminId })
                 .ToList().OrderBy(y => y.CompanyName);
                DataTable dt2 = LINQToDataTable(query2);

                BindgridReportBySeller(true, dt2);
            }
            else
            {
                GridViewSeller.DataSource = null;
                GridViewSeller.DataBind();

            }
        }
    }
    protected void imgbtnClear_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchCompany.Text = "";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//ب
        drpTypePayment.SelectedValue = "0";
        drpHall.SelectedValue = "0";
        BindgridReportBySeller();

    }
    protected void imgClearReportTimePrice_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchCompany.Text = "";
        drpTypePaymentTimePrice.SelectedValue = "0";
        drpHallTimePrice.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//ب
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportByTimePrice();
    }
    protected void imgbtnClearReportPrice_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchCompany.Text = "";
        drpTypePaymentPrice.SelectedValue = "0";
        drpHallPrice.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//ب
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReportByPrice();
    }
    protected void imgbtnClearReportDate_Click(object sender, ImageClickEventArgs e)
    {
        txtSearchCompany.Text = "";
        drpTypePaymentDate.SelectedValue = "0";
        drpHallDate.SelectedValue = "0";
        DataTable dttotal = dsreport.Tables[1];
        total = Int32.Parse(dttotal.Compute("Sum(CountTicket)", "").ToString());
        totalPrice = Int64.Parse(dttotal.Compute("Sum(Price)", "").ToString());//با تخفیف
        totalMainPrice = Int64.Parse(dttotal.Compute("Sum(PriceAll)", "").ToString());//ب
        totalTax = Int64.Parse(dttotal.Compute("Sum(Tax)", "").ToString());//مالیات
        totalPriceWithDiscountAndTax = Int64.Parse(dttotal.Compute("Sum(PriceWithDiscountAndTax)", "").ToString());
        BindgridReport();
    }
    protected void imgbtnSearchReportDate_Click(object sender, ImageClickEventArgs e)
    {

        var h = Maindt.AsEnumerable()
      .Where(r => (r.Field<string>("CompanyName").Contains(txtSearchCompany.Text) || (txtSearchCompany.Text.Length == 0)) && (r.Field<Int16>("PaymentType").ToString() == drpTypePaymentDate.SelectedValue || (drpTypePaymentDate.SelectedValue == "0")) && (r.Field<Int32>("HallId").ToString() == drpHallDate.SelectedValue || (drpHallDate.SelectedValue == "0")));

        if (h.Count() > 0)
        {
            DataTable query = h.CopyToDataTable();


            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {

                     shamsidate = p.Field<String>("ShamsiDate"),
                     CompanyName = p.Field<string>("CompanyName"),
                     CountTicket = p.Field<int>("CountTicket"),
                     MainPrice = p.Field<int>("MainPrice"),
                     PaymentType = p.Field<Int16>("PaymentType"),


                 })
              .GroupBy(p => new { p.shamsidate, p.CompanyName, p.PaymentType })
             .Select(p => new { shamsidate = p.Key.shamsidate, PaymentType = p.Key.PaymentType, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = p.Sum(x => x.MainPrice), Price = p.Sum(x => x.MainPrice * x.CountTicket) })
             .ToList();
            DataTable dt2 = LINQToDataTable(query2);
            GridViewReport.DataSource = dt2;
            BindgridReport(true, dt2);
        }
        else
        {
            GridViewReport.DataSource = null;
            GridViewReport.DataBind();

        }
    }
    protected void imgbtnSearchReportPrice_Click(object sender, ImageClickEventArgs e)
    {

        var h = Maindt.AsEnumerable()
   .Where(r => (r.Field<string>("CompanyName").Contains(txtSearchCompany.Text) || (txtSearchCompany.Text.Length == 0)) && (r.Field<Int16>("PaymentType").ToString() == drpTypePaymentPrice.SelectedValue || (drpTypePaymentPrice.SelectedValue == "0")) && (r.Field<Int32>("HallId").ToString() == drpHallPrice.SelectedValue || (drpHallPrice.SelectedValue == "0")));

        if (h.Count() > 0)
        {
            DataTable query = h.CopyToDataTable();

            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {

                         //Price = p.Field<int>("Price"),
                         MainPrice = p.Field<int>("MainPrice"),
                     CompanyName = p.Field<string>("CompanyName"),
                     CountTicket = p.Field<int>("CountTicket"),
                     PaymentType = p.Field<Int16>("PaymentType"),



                 })
              .GroupBy(p => new { p.MainPrice, p.CompanyName, p.PaymentType })
             .Select(p => new { ChairTypePrice = p.Key.MainPrice, PaymentType = p.Key.PaymentType, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), Price = p.Sum(x => x.MainPrice * x.CountTicket) })
             .ToList().OrderBy(y => y.Price);
            DataTable dt2 = LINQToDataTable(query2);
            BindgridReportByPrice(true, dt2);
        }
        else
        {
            GridViewReportByPrice.DataSource = null;
            GridViewReportByPrice.DataBind();

        }
    }
    protected void imgbtnSearchReportTimePrice_Click(object sender, ImageClickEventArgs e)
    {

        var h = Maindt.AsEnumerable()
        .Where(r => (r.Field<string>("CompanyName").Contains(txtSearchCompany.Text) || (txtSearchCompany.Text.Length == 0)) && (r.Field<Int16>("PaymentType").ToString() == drpTypePaymentTimePrice.SelectedValue || (drpTypePaymentTimePrice.SelectedValue == "0")) && (r.Field<Int32>("HallId").ToString() == drpHallTimePrice.SelectedValue || (drpHallTimePrice.SelectedValue == "0")));

        if (h.Count() > 0)
        {
            DataTable query = h.CopyToDataTable();

            var query2 = query.AsEnumerable()
                 .Select(p => new
                 {
                     shamsidate = p.Field<String>("ShamsiDate"),
                     MainPrice = p.Field<int>("MainPrice"),
                     CompanyName = p.Field<string>("CompanyName"),
                     CountTicket = p.Field<int>("CountTicket"),
                     PaymentType = p.Field<Int16>("PaymentType"),


                 })
              .GroupBy(p => new { p.shamsidate, p.MainPrice, p.CompanyName, p.PaymentType })
             .Select(p => new { shamsidate = p.Key.shamsidate, PaymentType = p.Key.PaymentType, ChairTypePrice = p.Key.MainPrice, CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), Price = p.Sum(x => x.MainPrice * x.CountTicket) })
             .ToList().OrderBy(y => y.shamsidate).ThenBy(x => x.Price);
            DataTable dt2 = LINQToDataTable(query2);

            BindgridReportByTimePrice(true, dt2);
        }
        else
        {
            GridViewReportbyTimePrice.DataSource = null;
            GridViewReportbyTimePrice.DataBind();

        }
    }
    private void Bindchart()
    {
        DataTable dt = Maindt;
        var resultbySeller =
          dt.AsEnumerable().Select(p => new
          {

              MainPrice = p.Field<Int32>("MainPrice"),
              CompanyName = p.Field<string>("CompanyName"),
              CountTicket = p.Field<int>("CountTicket"),


          })

              .GroupBy(p => new { p.CompanyName })
              .Select(p => new { CompanyName = p.Key.CompanyName, CountTicket = p.Sum(x => x.CountTicket), ChairTypePrice = (System.Int64)p.Sum(x => (Int64)x.MainPrice * (Int64)x.CountTicket) })
              .ToList().OrderBy(y => y.CompanyName);
        DataTable ChartData = LINQToDataTable(resultbySeller);

        // DataTable ChartData = ds.Tables[0];  

        //storing total rows count to loop on each Record  
        string[] XPointMember = new string[ChartData.Rows.Count];
        Int64[] YPointMember = new Int64[ChartData.Rows.Count];

        for (int count = 0; count < ChartData.Rows.Count; count++)
        {
            //storing Values for X axis  
            XPointMember[count] = ChartData.Rows[count]["CompanyName"].ToString();
            //storing values for Y Axis  
            YPointMember[count] = (Int64)(ChartData.Rows[count]["ChairTypePrice"]);

        }
        //binding chart control  
        Chart1.Series[0].Points.DataBindXY(XPointMember, YPointMember);

        //Setting width of line  
        Chart1.Series[0].BorderWidth = 10;
        //setting Chart type   
        Chart1.Series[0].ChartType = SeriesChartType.Pie;
        Chart1.Legends[0].Title = "";
        //Chart1.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = true;  

        foreach (Series charts in Chart1.Series)
        {
            foreach (DataPoint point in charts.Points)
            {
                switch (point.AxisLabel)
                {
                    case "Q1": point.Color = Color.RoyalBlue; break;
                    case "Q2": point.Color = Color.SaddleBrown; break;
                    case "Q3": point.Color = Color.SpringGreen; break;
                }
                point.Label = string.Format("{0:0} - {1}", point.YValues[0], point.AxisLabel);

            }
        }


        //Enabled 3D  
        Chart1.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = true;



    }

    protected void imgbtnExportPdfByTime_Click(object sender, ImageClickEventArgs e)
    {

        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportByDate, arrayList);
    }
    protected void imgbtnExportByPrice_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportByPrice, arrayList);
    }
    protected void imgbtnExportPdfByTimePrice_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportbyTimePrice, arrayList);
    }
    protected void imgbtnExportSeller_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportSeller, arrayList);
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
    protected void GridViewSeller_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {
            if (Check(82))
            {
                string[] info = e.CommandArgument.ToString().Split('~');
                //string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
                string AdminId = Helper.Encode(info[0]);
                string url = "EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&type=1" + "&AdminId=" + AdminId;
                //string encoded = System.Web.HttpUtility.UrlEncode(url);
                Response.Redirect(url);//admin
            }


        }

    }

    protected void GridViewReportbyTimePrice_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "ShowDetail")
        //{
        //    if (Check(82))
        //    {
        //        string[] info = e.CommandArgument.ToString().Split('~');
        //        //string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
        //        string AdminId = Helper.Encode(info[0]);
        //        string url = "EventReportBlock_Detail.aspx?eId=" + hfEventId.Value+"&edId="+info[1]+ "&ChairTypeId="+info[2] + "&type=1" + "&AdminId=" + AdminId;
        //        //string encoded = System.Web.HttpUtility.UrlEncode(url);
        //        Response.Redirect(url);//admin
        //    }


        //}

    }

    protected void GridViewReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {
            if (Check(82))
            {
                string[] info = e.CommandArgument.ToString().Split('~');
                //string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
                string AdminId = Helper.Encode(info[0]);
                string url = "EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&edId=" + info[1] + "&type=1" + "&AdminId=" + AdminId;
                //string encoded = System.Web.HttpUtility.UrlEncode(url);
                Response.Redirect(url);//admin
            }


        }
    }

    protected void GridViewReportByPrice_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {
            if (Check(82))
            {
                string[] info = e.CommandArgument.ToString().Split('~');
                //string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
                string AdminId = Helper.Encode(info[0]);
                string url = "EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&ChairTypeId=" + info[1] + "&type=1" + "&AdminId=" + AdminId;
                //string encoded = System.Web.HttpUtility.UrlEncode(url);
                Response.Redirect(url);//admin
            }


        }
    }

    protected void GridViewReportbyTimePrice_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (Check(82))
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            //string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
            string AdminId = Helper.Encode(info[0]);
            string url = "EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&edId=" + info[1] + "&ChairTypeId=" + info[2] + "&type=1" + "&AdminId=" + AdminId;
            //string encoded = System.Web.HttpUtility.UrlEncode(url);
            Response.Redirect(url);//admin
        }

    }
}