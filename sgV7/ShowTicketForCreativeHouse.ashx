<%@ WebHandler Language="C#" Class="ShowTicketForCreativeHouse" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;



public class ShowTicketForCreativeHouse : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    private class MyEvent : IPdfPCellEvent
    {
        string number;
        iTextSharp.text.Font FontName;
        public MyEvent(string number, iTextSharp.text.Font tahomaFont)
        {
            this.number = number;
            this.FontName = tahomaFont;
        }
        public void CellLayout(PdfPCell cell, iTextSharp.text.Rectangle position, PdfContentByte[] canvases)
        {
            ColumnText.ShowTextAligned(
                canvases[PdfPTable.TEXTCANVAS],
                Element.ALIGN_LEFT,
                new Phrase(number, FontName),
                position.Left + 2, position.Top - 16, 0);
        }
    }

    public class RoundRectangle : iTextSharp.text.pdf.IPdfPCellEvent
    {
        public int radious = 0;
        public void CellLayout(
         PdfPCell cell, iTextSharp.text.Rectangle rect, PdfContentByte[] canvas
        )
        {
            PdfContentByte cb = canvas[PdfPTable.LINECANVAS];
            cb.RoundRectangle(
              rect.Left,
              rect.Bottom,
              rect.Width,
              rect.Height,
              radious// change to adjust how "round" corner is displayed
            );
            cb.SetLineWidth(1f);

            cb.SetCMYKColorStrokeF(0f, 0f, 0f, 1f);
            cb.Stroke();
        }
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

    public static string GetDomain()
    {
        return (HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority));

    }


    public static ImageFormat Getextension(string extension)
    {
        ImageFormat PngEncoder = ImageFormat.Jpeg;
        switch (extension)
        {
            case ".gif":
                PngEncoder = ImageFormat.Gif;
                break;
            case ".png":
                PngEncoder = ImageFormat.Png;


                break;
        }
        return PngEncoder;
    }

    class dot : IPdfPCellEvent
    {

        public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
        {


            PdfContentByte cb = canvases[PdfPTable.LINECANVAS];
            cb.SetLineDash(0);
            cb.RoundRectangle(position.Left, position.Bottom, position.Width, position.Height, 5);
            cb.Stroke();
        }
    }
    class dot2 : IPdfPCellEvent
    {

        public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
        {


            PdfContentByte cb = canvases[PdfPTable.LINECANVAS];
            cb.SetLineDash(2f, 2f);

            position.BorderColor = new BaseColor(255, 255, 255);

            cb.RoundRectangle(position.Left, position.Bottom, position.Width, position.Height, 5);

            cb.SetColorFill(BaseColor.WHITE);

            cb.Stroke();

        }
    }

    class DottedCells : IPdfPTableEvent
    {


        public void TableLayout(PdfPTable table, float[][] widths, float[] heights, int headerRows, int rowStart, PdfContentByte[] canvases)
        {
            PdfContentByte canvas = canvases[PdfPTable.LINECANVAS];
            canvas.SetLineDash(1f, 1f);
            float llx = widths[0][0];
            float urx = widths[0][widths[0].Length - 1];
            for (int i = 0; i < heights.Length; i++)
            {
                canvas.MoveTo(llx, heights[i]);
                canvas.LineTo(urx, heights[i]);
            }
            for (int i = 0; i < widths.Length; i++)
            {
                for (int j = 0; j < widths[i].Length; j++)
                {
                    canvas.MoveTo(widths[i][j], heights[i]);
                    canvas.LineTo(widths[i][j], heights[i + 1]);
                }
            }
            canvas.Stroke();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    public void ProcessRequest(HttpContext context)
    {

        if (context.Request.QueryString.Keys.Count > 0)
        {
            try
            {
                int Id = Convert.ToInt32(context.Request.QueryString["i"]);
                string g = context.Request.QueryString["g"];
                string HallId = context.Request.QueryString["HallId"];
                dot evt = new dot();
                DataSet datasetinfo = null;
                if ((g != null) || (HallId != null))
                {

                    //if (EventId != null)
                    //    datasetinfo = Portal.ConcertTicket.SelectforDownloadDemo(Int32.Parse(EventId));
                    //else
                    datasetinfo = Portal.Hall.SelectforDownload(Id, Function.GetIntegerValue(context.Session["Admin"]), g);

                    if (datasetinfo.Tables.Count != 0)
                    {



                        DataTable dtinfo = datasetinfo.Tables[0];
                        DataTable dtinfoTicket = datasetinfo.Tables[1];
                        DataTable dtinfoSeller = datasetinfo.Tables[2];
                        DataTable dtinfoSellerinfo = datasetinfo.Tables[3];
                        DataTable dtCustomers = null;
                        if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "true")
                            dtCustomers = datasetinfo.Tables[4];
                        int Counter = 0;
                        Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());
                        DateTime StartDate = Convert.ToDateTime(dtinfoTicket.Compute("min([Date])", string.Empty));
                        DateTime EndDate = Convert.ToDateTime(dtinfoTicket.Compute("max([Date])", string.Empty));

                        //string dayId = dtinfoTicket.Rows[0]["DayId"].ToString();
                        //string dayName = "";

                        //switch (dayId)
                        //{
                        //    case "0":
                        //        dayName = "شنبه";
                        //        break;
                        //    case "1":
                        //        dayName = "یک شنیه";
                        //        break;
                        //    case "2":
                        //        dayName = "دوشنبه";
                        //        break;
                        //    case "3":
                        //        dayName = "سه شنبه";
                        //        break;
                        //    case "4":
                        //        dayName = "چهارشنبه";
                        //        break;
                        //    case "5":
                        //        dayName = "پنج شنبه";
                        //        break;
                        //    case "6":
                        //        dayName = "جمعه";
                        //        break;


                        //}
                        //dayName += " " + dtinfoTicket.Rows[0]["SansTime"].ToString();

                        Document doc = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
                        RoundRectangle rr = new RoundRectangle();

                        rr.radious = 4;
                        using (MemoryStream output = new MemoryStream())
                        {
                            PdfWriter wri = PdfWriter.GetInstance(doc, output);
                            doc.Open();
                            var fontPath = GetDomain() + "/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf";
                            var fontPathUs = GetDomain() + "/Themes/Public/Fonts/ARIALUNI.ttF";
                            var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                            var baseFontUs = BaseFont.CreateFont(fontPathUs, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                            var IranSansFont = new iTextSharp.text.Font(baseFontUs, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                            var tahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                            var tahomaFontwhite = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.WHITE);
                            var tahomaFontsize9 = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var tahomaFontDescript = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                            var tahomaFontTitle = new iTextSharp.text.Font(baseFont, 13, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                            var BoldtahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD, BaseColor.BLACK);

                            for (int i = 0; i < Counter; i++)
                            {
                                PdfPTable Maintable = new PdfPTable(1);

                                PdfPTable table = new PdfPTable(3);
                                table.WidthPercentage = 100;
                                table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                float[] widths = new float[] { 50f, 200f, 48f };
                                table.SetWidths(widths);

                                PdfPCell cellLogo = new PdfPCell();
                                cellLogo.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellLogo.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellLogo.Border = PdfPCell.TOP_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellLogo.Padding = 2;
                                if (datasetinfo.Tables[0].Rows[0]["HallImage"] != null && datasetinfo.Tables[0].Rows[0]["HallImage"].ToString().Length > 0)
                                {
                                    Image tif = Image.GetInstance(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[0].Rows[0]["HallImage"].ToString()));
                                    // tif.ScalePercent(7f);
                                    cellLogo.AddElement(tif);
                                }
                                else
                                    cellLogo.AddElement(new Phrase("تصویر ", BoldtahomaFont));
                                table.AddCell(cellLogo);





                                PdfPTable tblCenterHeader = new PdfPTable(3);
                                tblCenterHeader.WidthPercentage = 100;
                                tblCenterHeader.DefaultCell.Border = 0;
                                tblCenterHeader.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                PdfPCell cell = new PdfPCell(new Phrase("سازمان فرهنگی تفریحی شهرداری اصفهان" + "\n\r" + "صورتحساب استفاده از خانه خلاقیت", BoldtahomaFont));

                                cell.Colspan = 3;

                                cell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                                cell.Border = 0;
                                tblCenterHeader.AddCell(cell);

                                PdfPCell cellGap = new PdfPCell(new Phrase("                             ", tahomaFontDescript));
                                cellGap.Border = Rectangle.NO_BORDER;

                                tblCenterHeader.AddCell(cellGap);
                                tblCenterHeader.AddCell(cellGap);
                                tblCenterHeader.AddCell(cellGap);

                                if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false" || dtCustomers.Rows.Count==1)
                                {
                                    tblCenterHeader.AddCell(new Phrase("نام و نام خانوادگی  :" + dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), BoldtahomaFont));
                                    tblCenterHeader.AddCell("");
                                    tblCenterHeader.AddCell(new Phrase(" کد ملی خریدار : " + dtinfo.Rows[0]["NationalCode"].ToString(), BoldtahomaFont));
                                    tblCenterHeader.AddCell("");
                                    tblCenterHeader.AddCell(new Phrase(" ", BoldtahomaFont));
                                    tblCenterHeader.AddCell("");
                                }
                                else
                                {

                                    tblCenterHeader.AddCell(new Phrase("نام و نام خانوادگی  :" + dtCustomers.Rows[i]["Name"].ToString() + " " + dtCustomers.Rows[i]["LastName"].ToString(), BoldtahomaFont));
                                    tblCenterHeader.AddCell("");
                                    tblCenterHeader.AddCell(new Phrase(" کد ملی خریدار : " + dtCustomers.Rows[i]["NationalCode"].ToString(), BoldtahomaFont));
                                    tblCenterHeader.AddCell("");
                                    tblCenterHeader.AddCell(new Phrase(" ", BoldtahomaFont));
                                    tblCenterHeader.AddCell("");

                                }



                                PdfPCell cellTitle = new PdfPCell();
                                cellTitle.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellTitle.AddElement(tblCenterHeader);
                                cellTitle.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellTitle.Border = PdfPCell.TOP_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                                table.AddCell(cellTitle);


                                PdfPCell cellHeaderLeft = new PdfPCell();
                                cellHeaderLeft.Border = PdfPCell.TOP_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                                cellHeaderLeft.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellHeaderLeft.PaddingRight = 0;
                                PdfPTable tblleftHeader = new PdfPTable(1);
                                tblleftHeader.WidthPercentage = 100;
                                tblleftHeader.DefaultCell.Border = 0;
                                tblleftHeader.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                PdfPCell cell1 = new PdfPCell(new Phrase(" کد قرارداد : " + dtinfo.Rows[0]["TicketId"].ToString(), BoldtahomaFont));
                                cell1.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                cell1.Border = 0;
                                tblleftHeader.AddCell(cellGap);
                                tblleftHeader.AddCell(cell1);
                                tblleftHeader.AddCell(cellGap);
                                tblleftHeader.AddCell(cellGap);

                                PdfPCell cell23 = new PdfPCell(new Phrase("   ", BoldtahomaFont));
                                cell23.Border = PdfPCell.TOP_BORDER;
                                tblleftHeader.AddCell(cell23);

                                PdfPCell cell2 = new PdfPCell(new Phrase(" تاریخ : " + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, false, false, true, false, false) + "/" + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, false, false, false, false, true) + "/" + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, true, false, false, true), BoldtahomaFont));
                                cell2.HorizontalAlignment = 0; //0=Left, 1=Centre, 2=Right
                                cell2.Border = 0;
                                tblleftHeader.AddCell(cell2);
                                tblleftHeader.AddCell(cellGap);
                                cellHeaderLeft.AddElement(tblleftHeader);
                                table.AddCell(cellHeaderLeft);



                                PdfPCell cellProduct = new PdfPCell();
                                cellProduct.Colspan = 3;
                                cellProduct.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.TOP_BORDER;
                                PdfPTable cellProduct_childTable = new PdfPTable(11);
                                cellProduct_childTable.WidthPercentage = 100;
                                cellProduct_childTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                PdfPCell cellProduct_childTable_Col1 = new PdfPCell(new Phrase("ردیف", BoldtahomaFont));
                                cellProduct_childTable_Col1.Padding = 5;
                                cellProduct_childTable_Col1.Border = PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_Col1.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col1.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col1);

                                PdfPCell cellProduct_childTable_Col2 = new PdfPCell(new Phrase("عنوان مکان", BoldtahomaFont));
                                cellProduct_childTable_Col2.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col2.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Col2.Padding = 5;
                                cellProduct_childTable_Col2.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col2);



                                PdfPTable tblDateHeader = new PdfPTable(1);
                                tblDateHeader.WidthPercentage = 100;
                                tblDateHeader.DefaultCell.Border = 0;
                                tblDateHeader.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                PdfPCell dateCell = new PdfPCell(new Phrase("تاریخ شروع", BoldtahomaFont));
                                dateCell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                                dateCell.Border = 0;
                                tblDateHeader.AddCell(dateCell);
                                tblDateHeader.AddCell(cellGap);

                                tblDateHeader.AddCell(cell23);

                                PdfPCell enddateCell = new PdfPCell(new Phrase("تاریخ پایان", BoldtahomaFont));
                                enddateCell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                                enddateCell.Border = 0;
                                tblDateHeader.AddCell(enddateCell);
                                tblDateHeader.AddCell(cellGap);



                                PdfPCell cellProduct_childTable_Col3 = new PdfPCell();
                                cellProduct_childTable_Col3.AddElement(tblDateHeader);
                                cellProduct_childTable_Col3.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col3.Padding = 5;
                                cellProduct_childTable_Col3.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col3);

                                PdfPCell cellProduct_childTable_Col4 = new PdfPCell(new Phrase("روز - ساعت", BoldtahomaFont));
                                cellProduct_childTable_Col4.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col4.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Col4.Padding = 5;
                                cellProduct_childTable_Col4.Colspan = 2;
                                cellProduct_childTable_Col4.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col4);

                                PdfPCell cellProduct_childTable_Col5 = new PdfPCell(new Phrase("مبلغ  (" + dtinfo.Rows[0]["PriceType"].ToString() + ")", BoldtahomaFont));
                                cellProduct_childTable_Col5.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col5.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Col5.Padding = 5;
                                cellProduct_childTable_Col5.Colspan = 2;
                                cellProduct_childTable_Col5.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col5);

                                PdfPCell cellProduct_childTable_Col6 = new PdfPCell(new Phrase("تعداد", BoldtahomaFont));
                                cellProduct_childTable_Col6.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col6.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Col6.Padding = 5;
                                cellProduct_childTable_Col6.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col6);

                                PdfPCell cellShopProduct_childTable_Col6 = new PdfPCell(new Phrase("خدمات دریافت شده", BoldtahomaFont));
                                cellShopProduct_childTable_Col6.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellShopProduct_childTable_Col6.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellShopProduct_childTable_Col6.Padding = 5;
                                cellShopProduct_childTable_Col6.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellShopProduct_childTable_Col6);




                                PdfPCell cellProduct_childTable_Col7 = new PdfPCell(new Phrase("جمع کل(" + dtinfo.Rows[0]["PriceType"].ToString() + ")", BoldtahomaFont));
                                cellProduct_childTable_Col7.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Col7.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Col7.Padding = 5;
                                cellProduct_childTable_Col7.Colspan = 3;
                                cellProduct_childTable_Col7.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Col7);




                                PdfPCell cellProduct_childTable_Radif = new PdfPCell(new Phrase("1", tahomaFontDescript));
                                cellProduct_childTable_Radif.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Radif.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_Radif.Padding = 5;
                                cellProduct_childTable_Radif.Border = PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Radif);

                                PdfPCell cellProduct_childTable_ProductCode = new PdfPCell(new Phrase(dtinfo.Rows[0]["HallName"].ToString(), tahomaFontDescript));
                                cellProduct_childTable_ProductCode.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_ProductCode.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cellProduct_childTable_ProductCode.Padding = 5;
                                cellProduct_childTable_ProductCode.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_ProductCode);


                                PdfPTable tblDateBody = new PdfPTable(1);
                                tblDateBody.WidthPercentage = 100;
                                tblDateBody.DefaultCell.Border = 0;
                                tblDateBody.RunDirection = PdfWriter.RUN_DIRECTION_LTR;

                                PdfPCell datebodyCell = new PdfPCell(new Phrase(StartDate.ToString("yyyy/MM/dd"), tahomaFontDescript));
                                datebodyCell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                                datebodyCell.Border = 0;
                                tblDateBody.AddCell(datebodyCell);
                                tblDateBody.AddCell(cellGap);

                                tblDateBody.AddCell(cell23);

                                PdfPCell enddatebodyCell = new PdfPCell(new Phrase(EndDate.ToString("yyyy/MM/dd"), tahomaFontDescript));
                                enddatebodyCell.HorizontalAlignment = 1; //0=Left, 1=Centre, 2=Right
                                enddatebodyCell.Border = 0;
                                tblDateBody.AddCell(enddatebodyCell);
                                tblDateBody.AddCell(cellGap);

                                PdfPCell cellProduct_childTable_ProductDes = new PdfPCell();
                                cellProduct_childTable_ProductDes.AddElement(tblDateBody);
                                cellProduct_childTable_ProductDes.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_ProductDes.VerticalAlignment = Element.ALIGN_MIDDLE;

                                cellProduct_childTable_ProductDes.Padding = 5;
                                cellProduct_childTable_ProductDes.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_ProductDes);

                                string disprice = dtinfo.Rows[0]["HallSansPrice"].ToString();
                                Int64 pricewithdis = Int64.Parse(disprice.Split(',')[0].ToString());
                                if (Int32.Parse(dtinfo.Rows[0]["DiscountEncouragingMembershipVal"].ToString()) > 0 && i ==0)
                                {
                                    if (Int32.Parse(dtinfo.Rows[0]["DiscountTypeEncouragingMembershipVal"].ToString()) == 1)//تخفیف درصدی
                                        disprice = long.Parse((long.Parse(dtinfoSellerinfo.Rows[0]["Price"].ToString()) - (long.Parse(dtinfoSellerinfo.Rows[0]["Price"].ToString()) * Int32.Parse(dtinfo.Rows[0]["DiscountEncouragingMembershipVal"].ToString()) / 100)).ToString()).ToString();
                                    else
                                        disprice = long.Parse((long.Parse(dtinfoSellerinfo.Rows[0]["Price"].ToString()) - Int32.Parse(dtinfo.Rows[0]["DiscountEncouragingMembershipVal"].ToString())).ToString()).ToString();


                                }


                                PdfPCell cellProduct_childTable_Count = new PdfPCell(new Phrase(dtinfo.Rows[0]["HallSansname"].ToString().Replace(",", "\n\r"), tahomaFontDescript));
                                cellProduct_childTable_Count.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Count.VerticalAlignment = Element.ALIGN_MIDDLE;

                                cellProduct_childTable_Count.Padding = 5;
                                cellProduct_childTable_Count.Colspan = 2;
                                cellProduct_childTable_Count.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Count);

                                PdfPCell cellProduct_childTable_Unit = new PdfPCell(new Phrase(disprice.Replace(",", "\n\r"), tahomaFontDescript));
                                cellProduct_childTable_Unit.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_Unit.VerticalAlignment = Element.ALIGN_MIDDLE;

                                cellProduct_childTable_Unit.Padding = 5;
                                cellProduct_childTable_Unit.Colspan = 2;
                                cellProduct_childTable_Unit.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_Unit);

                                PdfPCell cellProduct_childTable_MainPrice = new PdfPCell(new Phrase(dtinfo.Rows[0]["HallSanschaircount"].ToString().Replace(",", "\n\r")+" از "+dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFontDescript));
                                cellProduct_childTable_MainPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_MainPrice.VerticalAlignment = Element.ALIGN_MIDDLE;

                                cellProduct_childTable_MainPrice.Padding = 5;
                                cellProduct_childTable_MainPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellProduct_childTable_MainPrice);

                                PdfPCell cellShopProductCount_childTable = new PdfPCell(new Phrase(dtinfo.Rows[0]["ShopProducts"].ToString().Replace(",", "\n\r"), tahomaFontDescript));
                                cellShopProductCount_childTable.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellShopProductCount_childTable.VerticalAlignment = Element.ALIGN_MIDDLE;

                                cellShopProductCount_childTable.Padding = 5;
                                cellShopProductCount_childTable.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable.AddCell(cellShopProductCount_childTable);



                                if (Int32.Parse(dtinfo.Rows[0]["TicketInstallPaymentPercent"].ToString()) > 0 && bool.Parse(dtinfo.Rows[0]["ConfirmInstallPayment"].ToString()))
                                {
                                    PdfPCell cellProduct_childTable_TotalPrice = new PdfPCell(new Phrase("پرداخت آنلاین : " + long.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "\n\r" + "پرداخت اقساط :" + long.Parse(dtinfo.Rows[0]["InstallmentPrice"].ToString()).ToString("N0"), tahomaFontDescript));
                                    cellProduct_childTable_TotalPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cellProduct_childTable_TotalPrice.VerticalAlignment = Element.ALIGN_MIDDLE;

                                    cellProduct_childTable_TotalPrice.Padding = 5;
                                    cellProduct_childTable_TotalPrice.Colspan = 3;
                                    cellProduct_childTable_TotalPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                    cellProduct_childTable.AddCell(cellProduct_childTable_TotalPrice);
                                }
                                else if (Int64.Parse(dtinfo.Rows[0]["PriceForPaymentByOrder"].ToString()) > 0 && bool.Parse(dtinfo.Rows[0]["ConfirmStatusForPaymentByOrder"].ToString()))
                                {
                                    PdfPCell cellProduct_childTable_TotalPrice = new PdfPCell(new Phrase(long.Parse(dtinfo.Rows[0]["PriceForPaymentByOrder"].ToString()).ToString("N0"), tahomaFontDescript));
                                    cellProduct_childTable_TotalPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cellProduct_childTable_TotalPrice.VerticalAlignment = Element.ALIGN_MIDDLE;

                                    cellProduct_childTable_TotalPrice.Padding = 5;
                                    cellProduct_childTable_TotalPrice.Colspan = 3;
                                    cellProduct_childTable_TotalPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                    cellProduct_childTable.AddCell(cellProduct_childTable_TotalPrice);
                                }
                                else
                                {
                                    PdfPCell cellProduct_childTable_TotalPrice = new PdfPCell(new Phrase(long.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0"), tahomaFontDescript));
                                    cellProduct_childTable_TotalPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cellProduct_childTable_TotalPrice.VerticalAlignment = Element.ALIGN_MIDDLE;

                                    cellProduct_childTable_TotalPrice.Padding = 5;
                                    cellProduct_childTable_TotalPrice.Colspan = 3;
                                    cellProduct_childTable_TotalPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                                    cellProduct_childTable.AddCell(cellProduct_childTable_TotalPrice);
                                }
                                cellProduct.AddElement(cellProduct_childTable);
                                table.AddCell(cellProduct);

                                PdfPCell cellFooter = new PdfPCell();
                                cellFooter.Colspan = 3;
                                cellFooter.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                                Paragraph pfooter = new Paragraph();
                                if (Int32.Parse(dtinfo.Rows[0]["DiscountEncouragingMembershipVal"].ToString()) > 0 && i == 0)
                                {
                                    pfooter.Add(new Phrase("**بلیت شما به علت،عضویت در سایت مشمول تخیف می باشد.مبلغ قابل پرداخت توسط شما :" + disprice + " " + dtinfo.Rows[0]["PriceType"].ToString() + "**", tahomaFontsize9));
                                    pfooter.Add(new Phrase("\n\r", tahomaFontsize9));
                                }

                                pfooter.Add(new Phrase("تاخیر یا عدم حضور در زمان قید شده در بلیت به منزله ابطال بلیت بوده و هزینه غیر قابل برگشت می باشد .", tahomaFontsize9));
                                pfooter.Add(new Phrase("\n\r", tahomaFontsize9));
                                pfooter.Add(new Phrase("حضور شخصی که بلیت به نام او صادر شده است ،همراه با کارت ملی  الزامی می باشد.  ", tahomaFontsize9));
                                pfooter.Add(new Phrase("\n\r", tahomaFontsize9));
                                // pfooter.Add(new Phrase("10دقیقه پیش ازآغاز زمان بازدید در محل حاضر باشید و بلیت خود را به مسئول چک بلیت ارائه دهید.", tahomaFontsize9));
                                cellFooter.AddElement(pfooter);

                                //PdfPCell cellGap2 = new PdfPCell(new Phrase("                               ", tahomaFontDescript));
                                //cellGap2.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                                //cellGap2.Colspan = 3;
                                //table.AddCell(cellGap2);
                                table.AddCell(cellFooter);
                                // table.AddCell(cellGap2);
                                string tracking = "";
                                tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                Barcode128 bc39 = new Barcode128();
                                PdfContentByte cb = wri.DirectContent;
                                bc39.Code = (tracking + dtinfo.Rows[0]["TicketId"].ToString() + "." + (i + 1).ToString());
                                bc39.Font = null;
                                iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
                                barCodeImage.ScaleAbsolute(300, 300);




                                BarcodeQRCode barcodeQRCode = new BarcodeQRCode(tracking + dtinfo.Rows[0]["TicketId"].ToString() + "." + (i + 1).ToString(), 1000, 1000, null);

                                PdfPCell cellbarcode = new PdfPCell();
                                cellbarcode.Colspan = 3;
                                cellbarcode.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                Paragraph pbarcode = new Paragraph();

                                iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                codeQrImage.ScaleAbsolute(100, 100);

                                cellbarcode.AddElement(barCodeImage);
                                cellbarcode.AddElement(codeQrImage);
                                table.AddCell(cellbarcode);

                                Maintable.AddCell(table);



                                doc.Add(table);
                                doc.NewPage();

                            }

                            doc.Close();
                            byte[] f = output.ToArray();
                            context.Response.ClearContent();
                            context.Response.ClearHeaders();
                            context.Response.ContentType = "application/pdf";
                            context.Response.AddHeader("content-disposition", "attachment;filename=file.pdf");
                            context.Response.BinaryWrite(f);
                            context.Response.End();
                            context.Response.Flush();
                            context.Response.Clear();
                        }
                    }


                }
            }

            catch (Exception ex)
            {
            }

        }

    }


}