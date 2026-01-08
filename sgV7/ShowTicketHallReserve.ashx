<%@ WebHandler Language="C#" Class="ShowTicketHallReserve" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;



public class ShowTicketHallReserve : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
                        int Counter = 0;
                        Counter = dtinfoTicket.Rows.Count;

                        Document doc = new Document(PageSize.A4.Rotate(), 7, 7, 7, 7);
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
                            //iTextSharp.text.Image jpgcalendar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/calendar.png");
                            //iTextSharp.text.Image jpgTime = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/Time.png");
                            //iTextSharp.text.Image jpggps = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/gps.png");
                            //iTextSharp.text.Image jpgmusic = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/music-icon-min.png");
                            //iTextSharp.text.Image jpgKharidar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/person-icon-min.png");
                            //iTextSharp.text.Image jpgMobile = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/mobile-icon-min.png");

                            PdfPTable Maintable = new PdfPTable(1);

                            PdfPTable table = new PdfPTable(3);
                            table.WidthPercentage = 100;
                            table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;



                            PdfPCell cellFactorNumber = new PdfPCell(new Phrase("شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString(), tahomaFontDescript));
                            cellFactorNumber.Border = Rectangle.NO_BORDER;
                            table.AddCell(cellFactorNumber);

                            PdfPCell cellGap = new PdfPCell(new Phrase("                               ", tahomaFontDescript));
                            cellGap.Border = Rectangle.NO_BORDER;
                            table.AddCell(cellGap);

                            PdfPCell cellDate = new PdfPCell(new Phrase("تاریخ  : " + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, false, false, true, false, false) + "/" + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, false, false, false, false, true) + "/" + Helper.GetFarsiDate(dtinfo.Rows[0]["DateReserve"].ToString(), true, true, false, false, true), tahomaFontDescript));
                            cellDate.Border = Rectangle.NO_BORDER;
                            cellDate.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellDate.PaddingRight = 200;
                            table.AddCell(cellDate);


                            PdfPCell cellTitle = new PdfPCell(new Phrase("صورت حساب فروش کالا و خدمات سازمان فرهنگی تفریحی شهرداری اصفهان", BoldtahomaFont));
                            cellTitle.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellTitle.Border = Rectangle.NO_BORDER;
                            cellTitle.Colspan = 3;
                            cellTitle.HorizontalAlignment = Element.ALIGN_CENTER;
                            table.AddCell(cellTitle);

                            PdfPCell cellFactorSerial = new PdfPCell(new Phrase("سریال قرارداد : " + "10258", tahomaFontDescript));
                            cellFactorSerial.Border = Rectangle.NO_BORDER;
                            table.AddCell(cellFactorSerial);

                            table.AddCell(cellGap);
                            PdfPCell cellPage = new PdfPCell(new Phrase("صفحه : " + "1 از 1", tahomaFontDescript));
                            cellPage.Border = Rectangle.NO_BORDER;
                            cellPage.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                            cellPage.PaddingRight = 200;
                            table.AddCell(cellPage);

                            PdfPCell cellNewLine = new PdfPCell();
                            cellNewLine.Colspan = 3;
                            cellNewLine.Border = Rectangle.NO_BORDER;

                            cellNewLine.AddElement(new Chunk("\n"));
                            table.AddCell(cellNewLine);



                            PdfPCell cellseller = new PdfPCell();
                            cellseller.Colspan = 3;
                            cellseller.Border = PdfPCell.TOP_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;



                            PdfPTable childTableSeller = new PdfPTable(3);
                            childTableSeller.WidthPercentage = 100;
                            childTableSeller.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            childTableSeller.DefaultCell.Border = Rectangle.NO_BORDER;
                            PdfPCell cellTitleSeller = new PdfPCell(new Phrase("مشخصات فروشنده ", tahomaFontDescript));
                            cellTitleSeller.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellTitleSeller.Padding = 5;
                            cellTitleSeller.Colspan = 3;
                            cellTitleSeller.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellTitleSeller.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableSeller.AddCell(cellTitleSeller);

                            PdfPCell cellTableSeller_Seller = new PdfPCell(new Phrase("نام شخص حقیقی/حقوقی : " + dtinfoSeller.Rows[0]["Name"].ToString(), tahomaFontDescript));
                            cellTableSeller_Seller.Border = Rectangle.NO_BORDER;
                            childTableSeller.AddCell(cellTableSeller_Seller);

                            PdfPCell cellTableSeller_EconomicCode = new PdfPCell(new Phrase("شماره اقتصادی : " + dtinfoSeller.Rows[0]["EconomicCode"].ToString(), tahomaFontDescript));
                            cellTableSeller_EconomicCode.Border = Rectangle.NO_BORDER;
                            cellTableSeller_EconomicCode.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableSeller.AddCell(cellTableSeller_EconomicCode);

                            PdfPCell cellTableSeller_RegistrationNumber = new PdfPCell(new Phrase("شماره ثبت/شماره ملی : " + dtinfoSeller.Rows[0]["RegistrationNumber"].ToString(), tahomaFontDescript));
                            cellTableSeller_RegistrationNumber.Border = Rectangle.NO_BORDER;
                            cellTableSeller_RegistrationNumber.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableSeller.AddCell(cellTableSeller_RegistrationNumber);

                            PdfPCell cellTableSeller_Address = new PdfPCell(new Phrase("نشانی : " + dtinfoSeller.Rows[0]["Address"].ToString(), tahomaFontDescript));
                            cellTableSeller_Address.Border = Rectangle.NO_BORDER;
                            childTableSeller.AddCell(cellTableSeller_Address);

                            PdfPCell cellTableSeller_PostalCode = new PdfPCell(new Phrase("کد پستی ده رقمی : " + dtinfoSeller.Rows[0]["PostCode"].ToString(), tahomaFontDescript));
                            cellTableSeller_PostalCode.Border = Rectangle.NO_BORDER;
                            cellTableSeller_PostalCode.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableSeller.AddCell(cellTableSeller_PostalCode);

                            PdfPCell cellTableSeller_NationalIDcard = new PdfPCell(new Phrase("شناسنامه ملی : " + dtinfoSeller.Rows[0]["NationalIDcard"].ToString(), tahomaFontDescript));
                            cellTableSeller_NationalIDcard.Border = Rectangle.NO_BORDER;
                            cellTableSeller_NationalIDcard.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableSeller.AddCell(cellTableSeller_NationalIDcard);

                            PdfPCell cellTableSeller_Phone = new PdfPCell(new Phrase("شماره تلفن-نمابر : " + dtinfoSeller.Rows[0]["Tell"].ToString(), tahomaFontDescript));
                            cellTableSeller_Phone.Border = Rectangle.NO_BORDER;
                            cellTableSeller_Phone.Colspan = 3;
                            childTableSeller.AddCell(cellTableSeller_Phone);

                            cellseller.AddElement(childTableSeller);
                            table.AddCell(cellseller);

                            PdfPCell cellBuyer = new PdfPCell();
                            cellBuyer.Colspan = 3;
                            cellBuyer.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                            PdfPTable childTableBuyer = new PdfPTable(3);
                            childTableBuyer.WidthPercentage = 100;
                            childTableBuyer.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            childTableBuyer.DefaultCell.Border = Rectangle.NO_BORDER;
                            PdfPCell CellTableBuyer_Title = new PdfPCell(new Phrase("مشخصات خریدار ", tahomaFontDescript));
                            CellTableBuyer_Title.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            CellTableBuyer_Title.Padding = 5;
                            CellTableBuyer_Title.Colspan = 3;
                            CellTableBuyer_Title.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            CellTableBuyer_Title.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableBuyer.AddCell(CellTableBuyer_Title);

                            PdfPCell cellTableBuyer_Buyer = new PdfPCell(new Phrase("نام شخص حقیقی / حقوقی : " + dtinfo.Rows[0]["Name"].ToString(), tahomaFontDescript));
                            cellTableBuyer_Buyer.Border = Rectangle.NO_BORDER;
                            childTableBuyer.AddCell(cellTableBuyer_Buyer);

                            PdfPCell cellTableBuyer_EconomicCode = new PdfPCell(new Phrase("شماره اقتصادی : " + "", tahomaFontDescript));
                            cellTableBuyer_EconomicCode.Border = Rectangle.NO_BORDER;
                            cellTableBuyer_EconomicCode.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableBuyer.AddCell(cellTableBuyer_EconomicCode);

                            PdfPCell cellTableBuyer_RegistrationNumber = new PdfPCell(new Phrase("شماره ثبت/شماره ملی : " + "", tahomaFontDescript));
                            cellTableBuyer_RegistrationNumber.Border = Rectangle.NO_BORDER;
                            cellTableBuyer_RegistrationNumber.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableBuyer.AddCell(cellTableBuyer_RegistrationNumber);

                            PdfPCell cellTableBuyer_Address = new PdfPCell(new Phrase("نشانی : " + "اصفهان ، خیابان 22 بهمن", tahomaFontDescript));
                            cellTableBuyer_Address.Border = Rectangle.NO_BORDER;
                            childTableBuyer.AddCell(cellTableBuyer_Address);

                            PdfPCell cellTableBuyer_PostalCode = new PdfPCell(new Phrase("کد پستی ده رقمی : " + "", tahomaFontDescript));
                            cellTableBuyer_PostalCode.Border = Rectangle.NO_BORDER;
                            cellTableBuyer_PostalCode.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableBuyer.AddCell(cellTableBuyer_PostalCode);

                            PdfPCell cellTableBuyer_Meli = new PdfPCell(new Phrase("شناسنامه ملی : " + "", tahomaFontDescript));
                            cellTableBuyer_Meli.Border = Rectangle.NO_BORDER;
                            cellTableBuyer_Meli.HorizontalAlignment = Element.ALIGN_CENTER;
                            childTableBuyer.AddCell(cellTableBuyer_Meli);

                            PdfPCell cellTableBuyer_Phone = new PdfPCell(new Phrase("شماره تلفن - نمابر : " + dtinfo.Rows[0]["Mobile"].ToString(), tahomaFontDescript));
                            cellTableBuyer_Phone.Border = Rectangle.NO_BORDER;
                            cellTableBuyer_Phone.Colspan = 3;
                            childTableBuyer.AddCell(cellTableBuyer_Phone);

                            cellBuyer.AddElement(childTableBuyer);
                            table.AddCell(cellBuyer);

                            PdfPCell cellProduct = new PdfPCell();
                            cellProduct.Colspan = 3;
                            cellProduct.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                            PdfPTable cellProduct_childTable = new PdfPTable(11);
                            cellProduct_childTable.WidthPercentage = 100;
                            cellProduct_childTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            PdfPCell cellProduct_childTable_Title = new PdfPCell(new Phrase("مشخصات کالا یا خدمات مورد معامله", tahomaFontDescript));
                            cellProduct_childTable_Title.Padding = 5;
                            cellProduct_childTable_Title.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable_Title.Colspan = 11;
                            cellProduct_childTable_Title.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellProduct_childTable_Title.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable.AddCell(cellProduct_childTable_Title);

                            PdfPCell cellProduct_childTable_Col1 = new PdfPCell(new Phrase("1", tahomaFontDescript));
                            cellProduct_childTable_Col1.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col1.Padding = 3;
                            cellProduct_childTable_Col1.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col1.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col1);

                            PdfPCell cellProduct_childTable_Col2 = new PdfPCell(new Phrase("2", tahomaFontDescript));
                            cellProduct_childTable_Col2.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col2.Padding = 3;
                            cellProduct_childTable_Col2.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col2.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col2);

                            PdfPCell cellProduct_childTable_Col3 = new PdfPCell(new Phrase("3", tahomaFontDescript));
                            cellProduct_childTable_Col3.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col3.Padding = 3;
                            cellProduct_childTable_Col3.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col3.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col3);

                            PdfPCell cellProduct_childTable_Col4 = new PdfPCell(new Phrase("4", tahomaFontDescript));
                            cellProduct_childTable_Col4.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col4.Padding = 3;
                            cellProduct_childTable_Col4.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col4.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col4);

                            PdfPCell cellProduct_childTable_Col5 = new PdfPCell(new Phrase("5", tahomaFontDescript));
                            cellProduct_childTable_Col5.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col5.Padding = 3;
                            cellProduct_childTable_Col5.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col5.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col5);

                            PdfPCell cellProduct_childTable_Col6 = new PdfPCell(new Phrase("6", tahomaFontDescript));
                            cellProduct_childTable_Col6.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col6.Padding = 3;
                            cellProduct_childTable_Col6.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col6.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col6);

                            PdfPCell cellProduct_childTable_Col7 = new PdfPCell(new Phrase("7", tahomaFontDescript));
                            cellProduct_childTable_Col7.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col7.Padding = 3;
                            cellProduct_childTable_Col7.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col7.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col7);

                            PdfPCell cellProduct_childTable_Col8 = new PdfPCell(new Phrase("8", tahomaFontDescript));
                            cellProduct_childTable_Col8.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col8.Padding = 3;
                            cellProduct_childTable_Col8.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col8.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col8);

                            PdfPCell cellProduct_childTable_Col9 = new PdfPCell(new Phrase("9", tahomaFontDescript));
                            cellProduct_childTable_Col9.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col9.Padding = 3;
                            cellProduct_childTable_Col9.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col9.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col9);

                            PdfPCell cellProduct_childTable_Col10 = new PdfPCell(new Phrase("10", tahomaFontDescript));
                            cellProduct_childTable_Col10.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col10.Padding = 3;
                            cellProduct_childTable_Col10.Border = PdfPCell.RIGHT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col10.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col10);

                            PdfPCell cellProduct_childTable_Col11 = new PdfPCell(new Phrase("11", tahomaFontDescript));
                            cellProduct_childTable_Col11.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Col11.Padding = 3;
                            cellProduct_childTable_Col11.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Col11.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Col11);


                            PdfPCell cellProduct_childTable_Radif = new PdfPCell(new Phrase("ردیف", tahomaFontDescript));
                            cellProduct_childTable_Radif.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Radif.Padding = 3;
                            cellProduct_childTable_Radif.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Radif.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Radif);

                            PdfPCell cellProduct_childTable_ProductCode = new PdfPCell(new Phrase("کد کالا", tahomaFontDescript));
                            cellProduct_childTable_ProductCode.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_ProductCode.Padding = 3;
                            cellProduct_childTable_ProductCode.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_ProductCode.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_ProductCode);

                            PdfPCell cellProduct_childTable_ProductDes = new PdfPCell(new Phrase("شرح کالا یا خدمات", tahomaFontDescript));
                            cellProduct_childTable_ProductDes.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_ProductDes.Padding = 3;
                            cellProduct_childTable_ProductDes.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_ProductDes.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_ProductDes);

                            PdfPCell cellProduct_childTable_Count = new PdfPCell(new Phrase("تعداد/مقدار", tahomaFontDescript));
                            cellProduct_childTable_Count.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Count.Padding = 3;
                            cellProduct_childTable_Count.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Count.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Count);

                            PdfPCell cellProduct_childTable_Unit = new PdfPCell(new Phrase("واحد اندازه گیری", tahomaFontDescript));
                            cellProduct_childTable_Unit.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Unit.Padding = 3;
                            cellProduct_childTable_Unit.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Unit.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Unit);

                            PdfPCell cellProduct_childTable_MainPrice = new PdfPCell(new Phrase("مبلغ واحد(ریال)", tahomaFontDescript));
                            cellProduct_childTable_MainPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_MainPrice.Padding = 3;
                            cellProduct_childTable_MainPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_MainPrice.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_MainPrice);

                            PdfPCell cellProduct_childTable_TotalPrice = new PdfPCell(new Phrase("مبلغ کل(ریال)", tahomaFontDescript));
                            cellProduct_childTable_TotalPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_TotalPrice.Padding = 3;
                            cellProduct_childTable_TotalPrice.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_TotalPrice.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_TotalPrice);

                            PdfPCell cellProduct_childTable_Discount = new PdfPCell(new Phrase("مبلغ تخفیف(ریال)", tahomaFontDescript));
                            cellProduct_childTable_Discount.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Discount.Padding = 3;
                            cellProduct_childTable_Discount.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Discount.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Discount);

                            PdfPCell cellProduct_childTable_TotalWithDiscount = new PdfPCell(new Phrase("مبلغ کل پس از تخفیف(ریال)", tahomaFontDescript));
                            cellProduct_childTable_TotalWithDiscount.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_TotalWithDiscount.Padding = 3;
                            cellProduct_childTable_TotalWithDiscount.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_TotalWithDiscount.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_TotalWithDiscount);

                            PdfPCell cellProduct_childTable_Maliyat = new PdfPCell(new Phrase("جمع مالیات و عوارض(ریال))", tahomaFontDescript));
                            cellProduct_childTable_Maliyat.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Maliyat.Padding = 3;
                            cellProduct_childTable_Maliyat.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Maliyat.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Maliyat);


                            PdfPCell cellProduct_childTable_Total = new PdfPCell(new Phrase("جمع مبلغ کل بعلاوه جمع مالیات و عوارض(ریال)", tahomaFontDescript));
                            cellProduct_childTable_Total.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Total.Padding = 3;
                            cellProduct_childTable_Total.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Total.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Total);


                            PdfPCell cellProduct_childTable_ByColumn = new PdfPCell(new Phrase("نحوه محاسبه براساس شماره ستون", tahomaFontDescript));
                            cellProduct_childTable_ByColumn.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_ByColumn.Padding = 3;
                            cellProduct_childTable_ByColumn.Rowspan = 6;
                            cellProduct_childTable_ByColumn.Colspan = 6;
                            cellProduct_childTable_ByColumn.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_ByColumn.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_ByColumn);



                            PdfPCell cellProduct_childTable_4by6 = new PdfPCell(new Phrase("(4*6)", tahomaFontDescript));
                            cellProduct_childTable_4by6.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_4by6.Padding = 3;
                            cellProduct_childTable_4by6.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_4by6.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_4by6);


                            PdfPCell cellProduct_childTable_Minus = new PdfPCell(new Phrase("-", tahomaFontDescript));
                            cellProduct_childTable_Minus.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_Minus.Padding = 3;
                            cellProduct_childTable_Minus.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_Minus.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_Minus);



                            PdfPCell cellProduct_childTable_7by8 = new PdfPCell(new Phrase("(7-8)", tahomaFontDescript));
                            cellProduct_childTable_7by8.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_7by8.Padding = 3;
                            cellProduct_childTable_7by8.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_7by8.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_7by8);


                            PdfPCell cellProduct_childTable_sum = new PdfPCell(new Phrase("(مجموع نرخ مالیات وعوارض 10)", tahomaFontDescript));
                            cellProduct_childTable_sum.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_sum.Padding = 3;
                            cellProduct_childTable_sum.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_sum.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_sum);


                            PdfPCell cellProduct_childTable_9by10 = new PdfPCell(new Phrase("(9+10)", tahomaFontDescript));
                            cellProduct_childTable_9by10.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_9by10.Padding = 3;
                            cellProduct_childTable_9by10.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_9by10.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            cellProduct_childTable.AddCell(cellProduct_childTable_9by10);

                            cellProduct.AddElement(cellProduct_childTable);

                            PdfPTable childTable7 = new PdfPTable(1);
                            childTable7.WidthPercentage = 100;
                            childTable7.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                            int CounterFactor = 1;
                            double Sumtotal = 0;
                            double SumTotalWithDiscount = 0;
                            double SumTax = 0;
                            double SumEndTotal = 0;
                            double SumDiscount = 0;
                            float TaxRaite = 0;
                            foreach (DataRow row in dtinfoSellerinfo.Rows)
                            {
                                PdfPTable childTable000 = new PdfPTable(11);
                                childTable000.WidthPercentage = 100;
                                childTable000.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                PdfPCell  childTable7_cell1= new PdfPCell(new Phrase(CounterFactor.ToString(), tahomaFontDescript));
                                childTable7_cell1.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_cell1.Padding = 5;
                                childTable000.AddCell(childTable7_cell1);

                                PdfPCell childTable7_cell2 = new PdfPCell(new Phrase(dtinfo.Rows[0]["HallName"].ToString(), tahomaFontDescript));
                                childTable7_cell2.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_cell2.Padding = 5;
                                childTable7_cell2.Rowspan = 2;
                                childTable7_cell2.Colspan = 2;
                                childTable000.AddCell(childTable7_cell2);

                                PdfPCell childTable7_cellCount = new PdfPCell(new Phrase(row["CountTicket"].ToString(), tahomaFontDescript));
                                childTable7_cellCount.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_cellCount.Padding = 5;
                                childTable000.AddCell(childTable7_cellCount);

                                PdfPCell childTable7_cellUnit = new PdfPCell(new Phrase("روز", tahomaFontDescript));
                                childTable7_cellUnit.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_cellUnit.Padding = 5;
                                childTable000.AddCell(childTable7_cellUnit);

                                TaxRaite =float.Parse(dtinfo.Rows[0]["TaxRaite"].ToString());

                                PdfPCell childTable7_MainPrice= new PdfPCell(new Phrase((double.Parse(row["Price"].ToString())- (Math.Ceiling((double.Parse(row["Price"].ToString())*TaxRaite)/100))).ToString("N0"), tahomaFontDescript));
                                childTable7_MainPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_MainPrice.Padding = 5;
                                childTable000.AddCell(childTable7_MainPrice);



                                PdfPCell childTable7_TotalPrice= new PdfPCell(new Phrase((double.Parse(row["TotalPrice"].ToString())- (Math.Ceiling((double.Parse(row["TotalPrice"].ToString())*TaxRaite)/100))).ToString("N0"), tahomaFontDescript));
                                childTable7_TotalPrice.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_TotalPrice.Padding = 5;
                                childTable000.AddCell(childTable7_TotalPrice);
                                Sumtotal += double.Parse(row["TotalPrice"].ToString()) - (Math.Ceiling((double.Parse(row["TotalPrice"].ToString()) * TaxRaite) / 100));

                                PdfPCell childTable7_DiscountTotal= new PdfPCell(new Phrase((double.Parse(row["DiscountPrice"].ToString())- (Math.Ceiling((double.Parse(row["DiscountPrice"].ToString())*TaxRaite)/100))).ToString("N0"), tahomaFontDescript));
                                childTable7_DiscountTotal.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_DiscountTotal.Padding = 5;
                                childTable000.AddCell(childTable7_DiscountTotal);
                                SumDiscount += double.Parse(row["DiscountPrice"].ToString()) - (Math.Ceiling((double.Parse(row["DiscountPrice"].ToString()) * TaxRaite) / 100));

                                PdfPCell childTable7_TotalByDiscount= new PdfPCell(new Phrase((double.Parse(row["TotalPriceWithDiscount"].ToString())- (Math.Ceiling((double.Parse(row["TotalPriceWithDiscount"].ToString())*TaxRaite)/100))).ToString("N0"), tahomaFontDescript));
                                childTable7_TotalByDiscount.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_TotalByDiscount.Padding = 5;
                                childTable000.AddCell(childTable7_TotalByDiscount);
                                SumTotalWithDiscount += double.Parse(row["TotalPriceWithDiscount"].ToString()) - (Math.Ceiling((double.Parse(row["TotalPriceWithDiscount"].ToString()) * TaxRaite) / 100));

                                var d = ((double.Parse(row["TotalPriceWithDiscount"].ToString()) - (Math.Ceiling((double.Parse(row["TotalPriceWithDiscount"].ToString()) * TaxRaite) / 100))) + Math.Ceiling((double.Parse(row["TotalPriceWithDiscount"].ToString()) * TaxRaite) / 100));
                                PdfPCell childTable7_tax= new PdfPCell(new Phrase((Math.Ceiling((d*TaxRaite)/100)).ToString("N0"), tahomaFontDescript));
                                childTable7_tax.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_tax.Padding = 5;
                                childTable000.AddCell(childTable7_tax);
                                SumTax += Math.Ceiling((d * TaxRaite) / 100);



                                PdfPCell childTable7_PriceWithtax= new PdfPCell(new Phrase(d.ToString("N0"), tahomaFontDescript));
                                childTable7_PriceWithtax.HorizontalAlignment = Element.ALIGN_CENTER;
                                childTable7_PriceWithtax.Padding = 5;
                                childTable000.AddCell(childTable7_PriceWithtax);
                                cellProduct.AddElement(childTable000);
                                SumEndTotal += d;
                                ++CounterFactor;

                            }


                            PdfPTable childTable8 = new PdfPTable(11);
                            childTable8.WidthPercentage = 100;
                            childTable8.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                            PdfPCell cellProduct_childTable_sumtotal = new PdfPCell(new Phrase("جمع کل", tahomaFontDescript));
                            cellProduct_childTable_sumtotal.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_sumtotal.Padding = 5;
                            cellProduct_childTable_sumtotal.Colspan = 6;
                            cellProduct_childTable_sumtotal.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_sumtotal.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_sumtotal);

                            PdfPCell cellProduct_childTable_col7 = new PdfPCell(new Phrase(Sumtotal.ToString("N0"), tahomaFontDescript));
                            cellProduct_childTable_col7.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_col7.Padding = 5;
                            cellProduct_childTable_col7.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_col7.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_col7);


                            PdfPCell cellProduct_childTable_col8 = new PdfPCell(new Phrase(SumDiscount.ToString("N0"), tahomaFontDescript));
                            cellProduct_childTable_col8.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_col8.Padding = 5;
                            cellProduct_childTable_col8.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_col8.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_col8);

                            PdfPCell cellProduct_childTable_col9 = new PdfPCell(new Phrase(SumTotalWithDiscount.ToString("N0"), tahomaFontDescript));
                            cellProduct_childTable_col9.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_col9.Padding = 5;
                            cellProduct_childTable_col9.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_col9.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_col9);

                            PdfPCell cellProduct_childTable_col10 = new PdfPCell(new Phrase(SumTax.ToString("N0"), tahomaFontDescript));
                            cellProduct_childTable_col10.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_col10.Padding = 5;
                            cellProduct_childTable_col10.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_col10.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_col10);

                            PdfPCell cellProduct_childTable_col11 = new PdfPCell(new Phrase(SumEndTotal.ToString("N0"), tahomaFontDescript));
                            cellProduct_childTable_col11.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellProduct_childTable_col11.Padding = 5;
                            cellProduct_childTable_col11.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                            cellProduct_childTable_col11.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                            childTable8.AddCell(cellProduct_childTable_col11);



                            cellProduct.AddElement(childTable8);
                            if (Int32.Parse(dtinfoSellerinfo.Rows[0]["AmountType"].ToString()) > 0 && (dtinfoSellerinfo.Rows[0]["Typedis"].ToString()=="2"))
                            {

                                PdfPTable childTableKopon = new PdfPTable(11);
                                childTableKopon.WidthPercentage = 100;
                                childTableKopon.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                PdfPCell cellProduct_childTable_sumtotalKopon = new PdfPCell(new Phrase("جمع کل به همراه کپن تخفیف", tahomaFontDescript));
                                cellProduct_childTable_sumtotalKopon.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_sumtotalKopon.Padding = 5;
                                cellProduct_childTable_sumtotalKopon.Colspan = 6;
                                cellProduct_childTable_sumtotalKopon.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_sumtotalKopon.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_sumtotalKopon);

                                PdfPCell cellProduct_childTable_colKopon7 = new PdfPCell(new Phrase("-", tahomaFontDescript));
                                cellProduct_childTable_colKopon7.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_colKopon7.Padding = 5;
                                cellProduct_childTable_colKopon7.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_colKopon7.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_colKopon7);


                                PdfPCell cellProduct_childTable_colKopon8 =new PdfPCell(new Phrase((double.Parse(dtinfoSellerinfo.Rows[0]["AmountType"].ToString()).ToString("N0")), tahomaFontDescript));
                                cellProduct_childTable_colKopon8.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_colKopon8.Padding = 5;
                                cellProduct_childTable_colKopon8.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_colKopon8.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_colKopon8);

                                PdfPCell cellProduct_childTable_colKopon9 = new PdfPCell(new Phrase("-", tahomaFontDescript));
                                cellProduct_childTable_colKopon9.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_colKopon9.Padding = 5;
                                cellProduct_childTable_colKopon9.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_colKopon9.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_colKopon9);

                                PdfPCell cellProduct_childTable_colKopon10 = new PdfPCell(new Phrase("-", tahomaFontDescript));
                                cellProduct_childTable_colKopon10.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_colKopon10.Padding = 5;
                                cellProduct_childTable_colKopon10.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_colKopon10.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_colKopon10);

                                PdfPCell cellProduct_childTable_colKopon11 = new PdfPCell(new Phrase((SumEndTotal-double.Parse(dtinfoSellerinfo.Rows[0]["AmountType"].ToString())).ToString("N0"), tahomaFontDescript));
                                cellProduct_childTable_colKopon11.HorizontalAlignment = Element.ALIGN_CENTER;
                                cellProduct_childTable_colKopon11.Padding = 5;
                                cellProduct_childTable_colKopon11.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;
                                cellProduct_childTable_colKopon11.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);
                                childTableKopon.AddCell(cellProduct_childTable_colKopon11);



                                cellProduct.AddElement(childTableKopon);


                            }





                            table.AddCell(cellProduct);

                            PdfPCell cellProduct_childTable_condition = new PdfPCell(new Phrase("", tahomaFontDescript));
                            cellProduct_childTable_condition.Padding = 5;
                            cellProduct_childTable_condition.Colspan = 11;
                            cellProduct_childTable_condition.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.BOTTOM_BORDER;

                            PdfPTable tblFooter = new PdfPTable(11);
                            tblFooter.WidthPercentage = 100;
                            tblFooter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;


                            PdfPCell cellNewLinefooter = new PdfPCell();
                            cellNewLinefooter.Colspan = 3;
                            cellNewLinefooter.Border = PdfPCell.RIGHT_BORDER | PdfPCell.LEFT_BORDER;
                            cellNewLinefooter.AddElement(new Chunk("\n"));
                            table.AddCell(cellNewLinefooter);
                            table.AddCell(cellNewLinefooter);
                            table.AddCell(cellNewLinefooter);
                            table.AddCell(cellNewLinefooter);
                            table.AddCell(cellNewLinefooter);



                            PdfPCell cellProduct_footer1 = new PdfPCell(new Phrase("شرایط و نحوه ی فروش", tahomaFontDescript));
                            cellProduct_footer1.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer1.Padding = 5;
                            cellProduct_footer1.Colspan = 3;
                            tblFooter.AddCell(cellProduct_footer1);

                            PdfPCell cellProduct_footer1_2 = new PdfPCell(new Phrase("نقدی", tahomaFontDescript));
                            cellProduct_footer1_2.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer1_2.Padding = 5;
                            cellProduct_footer1_2.Colspan = 4;

                            tblFooter.AddCell(cellProduct_footer1_2);


                            PdfPCell cellProduct_footer1_3 = new PdfPCell(new Phrase("غیر نقدی", tahomaFontDescript));
                            cellProduct_footer1_3.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer1_3.Padding = 5;
                            cellProduct_footer1_3.Colspan = 4;
                            tblFooter.AddCell(cellProduct_footer1_3);


                            PdfPCell cellProduct_footer2 = new PdfPCell(new Phrase("توضیحات", tahomaFontDescript));
                            cellProduct_footer2.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer2.Padding = 5;
                            cellProduct_footer2.Colspan = 11;
                            tblFooter.AddCell(cellProduct_footer2);



                            PdfPCell cellProduct_footer3 = new PdfPCell(new Phrase("مهر و امضاء فروشنده", tahomaFontDescript));
                            cellProduct_footer3.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer3.Padding = 5;
                            cellProduct_footer3.Colspan = 6;
                            tblFooter.AddCell(cellProduct_footer3);
                            PdfPCell cellProduct_footer3_2 = new PdfPCell(new Phrase("مهر و امضاء خریدار", tahomaFontDescript));
                            cellProduct_footer3_2.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellProduct_footer3_2.Padding = 5;
                            cellProduct_footer3_2.Colspan = 5;
                            tblFooter.AddCell(cellProduct_footer3_2);

                            cellProduct_childTable_condition.AddElement(tblFooter);



                            table.AddCell(cellProduct_childTable_condition);


                            Maintable.AddCell(table);



                            doc.Add(table);
                            doc.NewPage();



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