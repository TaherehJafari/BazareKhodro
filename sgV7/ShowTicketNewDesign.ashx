<%@ WebHandler Language="C#" Class="ShowTicketNewDesign" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Globalization;
using System.Drawing.Imaging;



public class ShowTicketNewDesign : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
            // cb.SetLineWidth(2);
            cb.SetColorFill(BaseColor.WHITE);
            //cb.Rectangle(200, 200, 100, 100);
            cb.Stroke();
            // cb.SetLineDash(5f,5f);
            //cb.SetRGBColorFill(255, 255, 255);
            //cb.SetColorFill(BaseColor.WHITE);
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
                string EventId = context.Request.QueryString["EventId"];

                dot evt = new dot();
                DataSet datasetinfo = null;
                if ((g != null) || (EventId != null))
                {

                    if (EventId != null)
                        datasetinfo = Portal.ConcertTicket.SelectforDownloadDemo(Int32.Parse(EventId));
                    else
                        datasetinfo = Portal.ConcertTicket.SelectforDownload(Id, Function.GetIntegerValue(context.Session["Admin"]), g);

                    if (datasetinfo.Tables.Count != 0)
                    {
                        DataTable dtinfo = datasetinfo.Tables[0];
                        DataTable dtinfoTicket = datasetinfo.Tables[1];
                        DataTable dtCustomers = null;
                        if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "true" && EventId == null)
                            dtCustomers = datasetinfo.Tables[4];
                        int Counter = 0;
                        if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "0") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))//باانتخاب صندلی
                            Counter = dtinfoTicket.Rows.Count;
                        else if (((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) && ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "true")))//بدون انتخاب صندلی و چاپ به صورت گروهی
                            Counter = 1;
                        else
                            Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());
                        Document doc = new Document(PageSize.A4, 7, 7, 7, 7);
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
                            iTextSharp.text.Image jpgcalendar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/calendar.png");
                            iTextSharp.text.Image jpgTime = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/Time.png");
                            iTextSharp.text.Image jpggps = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/gps.png");
                            iTextSharp.text.Image jpgmusic = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/music-icon-min.png");
                            iTextSharp.text.Image jpgKharidar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/person-icon-min.png");
                            iTextSharp.text.Image jpgMobile = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/mobile-icon-min.png");





                            //create Header--------------------------------------------------------------------------------------------------------
                            PdfPCell header = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER };
                            header.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            header.Border = Rectangle.NO_BORDER;

                            if (datasetinfo.Tables[2].Rows.Count == 0)
                            {
                                header.Colspan = 4;
                                Paragraph pheader = new Paragraph();
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFontsize9));


                                header.AddElement(pheader);
                            }
                            else if (datasetinfo.Tables[2].Rows.Count == 2)
                            {

                                header.Colspan = 4;
                                PdfPTable tblHeader = new PdfPTable(3);
                                tblHeader.SetWidths(new float[] { 1, 3, 1 });
                                tblHeader.WidthPercentage = 100;

                                PdfPCell cellpic1 = new PdfPCell();
                                cellpic1.HorizontalAlignment = Element.ALIGN_RIGHT;
                                cellpic1.Border = 0;
                                iTextSharp.text.Image img1Hall = null;
                                if (datasetinfo.Tables[2].Rows[0]["Image"].ToString().Length > 0)
                                {
                                    try
                                    {
                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                        {
                                            img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));

                                            // imgNavazandeh = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ConcertImage"].ToString())));


                                        }


                                    }
                                    catch
                                    {
                                        img1Hall = null;
                                    }
                                    cellpic1.AddElement(img1Hall);
                                }
                                //using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                //{

                                //    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));
                                //    cellpic1.AddElement(img1Hall);

                                //}
                                tblHeader.AddCell(cellpic1);



                                Paragraph pheader = new Paragraph();
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFontsize9));
                                pheader.Alignment = Element.ALIGN_CENTER;
                                PdfPCell cellText = new PdfPCell();
                                cellText.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellText.Border = 0;
                                cellText.AddElement(pheader);
                                tblHeader.AddCell(cellText);

                                PdfPCell cellpic2 = new PdfPCell();
                                cellpic2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                                cellpic2.Border = 0;
                                iTextSharp.text.Image img1Hall2 = null;
                                if (datasetinfo.Tables[2].Rows[1]["Image"].ToString().Length > 0)
                                {
                                    try
                                    {
                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[1]["Image"].ToString()), FileMode.Open))
                                        {
                                            img1Hall2 = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[1]["Image"].ToString())));

                                            // imgNavazandeh = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ConcertImage"].ToString())));


                                        }


                                    }
                                    catch
                                    {
                                        img1Hall2 = null;
                                    }
                                    cellpic2.AddElement(img1Hall2);
                                }
                                //using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[1]["Image"].ToString()), FileMode.Open))
                                //{

                                //    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[1]["Image"].ToString()).ToLower()));
                                //    cellpic2.AddElement(img1Hall);

                                //}
                                tblHeader.AddCell(cellpic2);

                                header.AddElement(tblHeader);

                            }
                            else
                            {
                                header.Colspan = 4;
                                PdfPTable tblHeader = new PdfPTable(2);
                                tblHeader.SetWidths(new float[] { 1, 3 });
                                tblHeader.WidthPercentage = 100;

                                PdfPCell cellpic1 = new PdfPCell();
                                cellpic1.HorizontalAlignment = Element.ALIGN_LEFT;
                                cellpic1.Border = 0;
                                iTextSharp.text.Image img1Hall2 = null;
                                if (datasetinfo.Tables[2].Rows[0]["Image"].ToString().Length > 0)
                                {
                                    try
                                    {
                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                        {
                                            img1Hall2 = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));

                                            // imgNavazandeh = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ConcertImage"].ToString())));


                                        }


                                    }
                                    catch
                                    {
                                        img1Hall2 = null;
                                    }
                                   cellpic1.AddElement(img1Hall2);
                                }
                                //using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                //{

                                //    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));
                                //    cellpic1.AddElement(img1Hall);

                                //}
                                tblHeader.AddCell(cellpic1);



                                Paragraph pheader = new Paragraph();
                                pheader.Alignment = Element.ALIGN_LEFT;
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFontsize9));
                                PdfPCell cellText = new PdfPCell() { HorizontalAlignment = PdfPCell.ALIGN_LEFT };
                                cellText.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellText.Border = 0;
                                cellText.HorizontalAlignment = Element.ALIGN_LEFT;
                                cellText.AddElement(pheader);
                                tblHeader.AddCell(cellText);

                                header.AddElement(tblHeader);


                            }
                            //End create Header--------------------------------------------------------------------------------------------------------

                            //create Row1 -----------------------------------------------------------------------------------------------------------
                            PdfPTable Row1 = new PdfPTable(1);
                            Row1.WidthPercentage = 100;
                            PdfPTable ItemRow1 = new PdfPTable(1);
                            ItemRow1.WidthPercentage = 100;
                            //ItemRow1.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                            PdfPCell cellEvent = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, Border = PdfPCell.NO_BORDER, Padding = 0f };
                            cellEvent.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellEvent.Right = 0;
                            cellEvent.Colspan = 2;
                            Paragraph pEvent = new Paragraph();
                            if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1262") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString() + "(" + dtinfo.Rows[0]["EventDayName"].ToString() + ")", BoldtahomaFont));
                            else
                                pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString(), BoldtahomaFont));

                            //pEvent.Add(new Phrase("  "+dtinfo.Rows[0]["EventName"].ToString(), tahomaFontTitle));
                            cellEvent.AddElement(pEvent);
                            ItemRow1.AddCell(cellEvent);


                            PdfPCell cellcalendar = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellcalendar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgcalendar.ScaleAbsolute(12f, 12f);
                            jpgcalendar.Alignment = 0;
                            Paragraph pdate = new Paragraph();
                            pdate.Add(new Chunk(jpgcalendar, 0, 0, true));
                            DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
                            DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
                            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
                                pdate.Add(new Phrase(" تاریخ برگزاری : " + Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false), tahomaFont));
                            else
                            {
                                DateTime date = DateTime.Parse(dtinfo.Rows[0]["EventDayDate"].ToString().Substring(0, 10));

                                string result = date.ToString("MMM", CultureInfo.InvariantCulture) + "  " + date.ToString("dd", CultureInfo.InvariantCulture);


                                //string dayOfWeek, iMonth, year;
                                //dayOfWeek = iMonth = year = "0";
                                //string Month = "";
                                //string date = dtinfo.Rows[0]["EventDayDate"].ToString().Substring(0, 10);
                                //dayOfWeek =  dtinfo.Rows[0]["EventDayDate"].ToString().Substring(3, 2);
                                //Month = ((DateTime) dtinfo.Rows[0]["EventDayDate"]).ToString("MMM", CultureInfo.InvariantCulture);
                                //iMonth = dtinfo.Rows[0]["EventDayDate"].ToString().Substring(0, 2);
                                //year = dtinfo.Rows[0]["EventDayDate"].ToString().Substring(6,4);
                                ////  string   str = string.Format("{2}/{1}/{0}", Month,year.ToString(),dayOfWeek.ToString().Length >= 2 ? dayOfWeek.ToString() : "0" + dayOfWeek.ToString());
                                //string    str2 = string.Format("{0}/{1}/{2}",  dayOfWeek.ToString().Length >= 2 ? dayOfWeek.ToString() : "0" + dayOfWeek.ToString(), (iMonth.ToString().Length >= 2) ? iMonth.ToString() : "0" + iMonth.ToString(),year.ToString());

                                pdate.Add(new Phrase(" تاریخ برگزاری : " + result, tahomaFont));
                            }

                            cellcalendar.AddElement(pdate);
                            ItemRow1.AddCell(cellcalendar);

                            //add Time
                            PdfPCell cellTime = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellTime.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgTime.ScaleAbsolute(12f, 12f);
                            jpgTime.Alignment = 0;
                            Paragraph pTime = new Paragraph();
                            pTime.Add(new Chunk(jpgTime, 0, 0, true));
                            pTime.Add(new Phrase(" ساعت : " + dtinfo.Rows[0]["EventDayStartTime"].ToString(), tahomaFont));
                            cellTime.AddElement(pTime);
                            ItemRow1.AddCell(cellTime);

                            //add gps
                            PdfPCell cellgps = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellgps.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpggps.ScaleAbsolute(12f, 12f);
                            jpggps.Alignment = 0;
                            Paragraph pgps = new Paragraph();
                            pgps.Add(new Chunk(jpggps, 0, 0, true));
                            pgps.Add(new Phrase(" محل برگزاری : " + dtinfo.Rows[0]["HallName"].ToString(), tahomaFont));
                            cellgps.AddElement(pgps);
                            ItemRow1.AddCell(cellgps);


                            PdfPCell celladdress = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, PaddingBottom = 4f };
                            celladdress.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            celladdress.HorizontalAlignment = 2;
                            celladdress.AddElement(new Phrase(" نشانی : " + dtinfo.Rows[0]["Address"].ToString(), tahomaFont));
                            ItemRow1.AddCell(celladdress);





                            //End Row1-----------------------------------------------------------------------------------------------------------------------------------------------

                            ////Cell Map----------------------------------------------------------------------------------------------------------------------------------------------          

                            PdfPCell cellMedia = new PdfPCell();
                            cellMedia.Border = Rectangle.NO_BORDER;
                            cellMedia.CellEvent = evt;
                            PdfPCell cellMap = new PdfPCell();
                            cellMap.Border = Rectangle.NO_BORDER;
                            //cellMap.CellEvent = evt;
                            cellMedia.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                            cellMap.PaddingLeft = -5;
                            if (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString()))
                            {
                                if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1262"))
                                {

                                    PdfPTable tblmedia2 = new PdfPTable(1);
                                    tblmedia2.WidthPercentage = 100;
                                    tblmedia2.RunDirection = PdfWriter.RUN_DIRECTION_LTR;
                                    PdfPCell cell11 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_LEFT, Border = Rectangle.NO_BORDER };
                                    Paragraph p11 = new Paragraph();
                                    p11.Alignment = PdfPCell.ALIGN_LEFT;
                                    iTextSharp.text.Image NotSell = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/jashnvareh/NotSell.jpg");

                                    //cell1.PaddingRight =6;
                                    cell11.AddElement(NotSell);
                                    tblmedia2.AddCell(cell11);
                                    cellMedia.AddElement(tblmedia2);

                                }
                                else
                                {
                                    DataTable dtInfoSocial = null;
                                    if ((dtinfo.Rows[0]["ShowInfoSite"] != null) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                                        dtInfoSocial = datasetinfo.Tables[3];



                                    double countRepeat = dtInfoSocial.Rows.Count;

                                    PdfPTable tblmedia = new PdfPTable(1);
                                    tblmedia.WidthPercentage = 100;
                                    tblmedia.RunDirection = PdfWriter.RUN_DIRECTION_LTR;



                                    for (int j = 0; j < Math.Ceiling(countRepeat); j++)
                                    {

                                        PdfPCell cell1 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_LEFT, Border = Rectangle.NO_BORDER };
                                        // cell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                        Paragraph p1 = new Paragraph();
                                        p1.Alignment = PdfPCell.ALIGN_LEFT;

                                        if (datasetinfo.Tables[3].Rows[j]["Icon"].ToString().Length > 0)
                                            using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[j]["Icon"].ToString()), FileMode.Open))
                                            {


                                                iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[j]["Icon"].ToString())));
                                                png.ScaleAbsolute(10, 10);
                                                p1.Add(new Chunk(png, 0, 0, true));
                                            }

                                        p1.Add(new Phrase(" " + datasetinfo.Tables[3].Rows[j]["Info"].ToString(), IranSansFont));



                                        //cell1.PaddingRight =6;
                                        cell1.AddElement(p1);
                                        tblmedia.AddCell(cell1);
                                        //if(j!=countRepeat-1)
                                        //    tblmedia.AddCell(cellLine);




                                    }
                                    cellMedia.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                                    //cellMedia.PaddingRight =70;
                                    cellMedia.AddElement(tblmedia);
                                }

                            }
                            else if (!bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString()))
                            {
                                if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1262"))
                                {

                                    PdfPTable tblmedia2 = new PdfPTable(1);
                                    tblmedia2.WidthPercentage = 100;
                                    tblmedia2.RunDirection = PdfWriter.RUN_DIRECTION_LTR;
                                    PdfPCell cell11 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_LEFT, Border = Rectangle.NO_BORDER };
                                    Paragraph p11 = new Paragraph();
                                    p11.Alignment = PdfPCell.ALIGN_LEFT;
                                    iTextSharp.text.Image NotSell = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/jashnvareh/NotSell.jpg");

                                    //cell1.PaddingRight =6;
                                    cell11.AddElement(NotSell);
                                    tblmedia2.AddCell(cell11);
                                    cellMedia.AddElement(tblmedia2);

                                }

                            }
                            if (dtinfo.Rows[0]["MapImage"].ToString().Length > 0)
                            {


                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["MapImage"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image jpgmap = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["MapImage"].ToString())));

                                    //jpgmap.ScaleAbsolute(220f,220f);
                                    cellMap.AddElement(jpgmap);



                                }
                            }





                            //end CellMap--------------------------------------------------------------------------------------------------------------------------
                            //Create Footer ---------------------------------------------------------------------------------------------------------------------------


                            string footer = dtinfo.Rows[0]["TicketFooter"].ToString();
                            PdfPTable tblfooter = new PdfPTable(1);
                            tblfooter.WidthPercentage = 100;
                            PdfPCell cellfooter = new PdfPCell();
                            cellfooter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellfooter.Border = PdfPCell.NO_BORDER;
                            cellfooter.CellEvent = evt;
                            Paragraph pFooter = new Paragraph();
                            pFooter.Add(new Phrase(footer, tahomaFontDescript));
                            cellfooter.AddElement(pFooter);
                            cellfooter.AddElement(new Phrase("\n", BoldtahomaFont));
                            tblfooter.AddCell(cellfooter);
                            PdfPCell cellsfooter = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 4f };
                            cellfooter.BorderWidthBottom = PdfPCell.NO_BORDER;
                            cellsfooter.AddElement(tblfooter);

                            //End Create Footer ---------------------------------------------------------------------------------------------------------------------------


                            PdfPCell CellRow1 = new PdfPCell();
                            CellRow1.Border = 0;
                            CellRow1.Padding = 2f;

                            if (dtinfo.Rows[0]["ConcertImage"].ToString().Length == 0)
                            {

                                Row1.AddCell(CellRow1);
                            }
                            else
                            {

                                iTextSharp.text.Image imgNavazandeh = null;

                                if (dtinfo.Rows[0]["ConcertImage"].ToString().Length > 0)
                                    try
                                    {
                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["ConcertImage"].ToString()), FileMode.Open))
                                        {

                                            imgNavazandeh = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ConcertImage"].ToString())));


                                        }


                                    }
                                    catch
                                    {
                                        imgNavazandeh = null;
                                    }
                                if (imgNavazandeh != null)
                                {

                                    imgNavazandeh.ScaleAbsolute(220f, 240f);
                                    PdfPCell imageCellNavazandeh = new PdfPCell(imgNavazandeh);
                                    PdfPCell cellPicNavazandeh = new PdfPCell(imageCellNavazandeh);
                                    cellPicNavazandeh.HorizontalAlignment = Element.ALIGN_LEFT;
                                    cellPicNavazandeh.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    cellPicNavazandeh.Border = 0;
                                    Row1.AddCell(cellPicNavazandeh);
                                }
                                else
                                {
                                    PdfPCell cellAlter = new PdfPCell();
                                    cellAlter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    cellAlter.AddElement(new Paragraph(new Phrase("تصویر کنسرت ", tahomaFont)));
                                    Row1.AddCell(cellAlter);


                                }
                            }

                            for (int i = 0; i < Counter; i++)
                            {

                                PdfPCell EndcellMap = new PdfPCell() { Border = Rectangle.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 4f };


                                PdfPTable tblMap = new PdfPTable(2);
                                tblMap.WidthPercentage = 100;
                                PdfPCell cellQRcode = new PdfPCell();
                                cellQRcode.Border = Rectangle.NO_BORDER;
                                cellQRcode.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                                cellQRcode.PaddingLeft = 40;

                                PdfPTable MainTable = new PdfPTable(2);
                                MainTable.SetWidths(new float[] { 3, 2 });
                                MainTable.DefaultCell.Border = Rectangle.NO_BORDER;
                                MainTable.WidthPercentage = 96;
                                MainTable.AddCell(header);

                                PdfPTable leftcol = new PdfPTable(1);
                                leftcol.DefaultCell.Border = Rectangle.NO_BORDER;
                                PdfPTable EventInfo = new PdfPTable(1);
                                PdfPCell cellEventInfo = new PdfPCell() { Border = Rectangle.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 4f };

                                cellEventInfo.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                cellEventInfo.CellEvent = evt;
                                cellEventInfo.Border = Rectangle.NO_BORDER;


                                cellEventInfo.AddElement(ItemRow1);

                                EventInfo.AddCell(cellEventInfo);
                                EventInfo.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;

                                leftcol.AddCell(EventInfo);


                                if (bool.Parse(dtinfo.Rows[0]["ShowManager"].ToString()))
                                {

                                    PdfPTable Tahiyekonande = new PdfPTable(1);
                                    PdfPCell cellManager = new PdfPCell() { Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 4f };
                                    cellManager.Border = Rectangle.NO_BORDER;
                                    cellManager.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    Tahiyekonande.DefaultCell.Border = Rectangle.NO_BORDER;
                                    cellManager.CellEvent = evt;

                                    PdfPTable Tahiyekonandeinner = new PdfPTable(2);
                                    Tahiyekonandeinner.WidthPercentage = 100;
                                    Tahiyekonandeinner.DefaultCell.Border = Rectangle.NO_BORDER;

                                    PdfPCell LeftCell = new PdfPCell() { Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 0, Padding = 4f };
                                    LeftCell.Border = Rectangle.NO_BORDER;
                                    LeftCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                    iTextSharp.text.Image ImgManager = null;

                                    if (dtinfo.Rows[0]["ImgManager"].ToString().Length > 0)
                                        try
                                        {
                                            using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["ImgManager"].ToString()), FileMode.Open))
                                            {

                                                ImgManager = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ImgManager"].ToString())));


                                            }


                                        }
                                        catch
                                        {
                                            ImgManager = null;
                                        }
                                    if (ImgManager != null)
                                    {

                                        ImgManager.ScaleAbsolute(40f, 40f);
                                        PdfPCell imageCellManager = new PdfPCell(ImgManager);
                                        PdfPCell cellPicManager = new PdfPCell(imageCellManager);
                                        cellPicManager.HorizontalAlignment = Element.ALIGN_LEFT;
                                        cellPicManager.VerticalAlignment = Element.ALIGN_MIDDLE;
                                        cellPicManager.Border = 0;
                                        Tahiyekonandeinner.AddCell(cellPicManager);

                                    }

                                    PdfPCell RightCell = new PdfPCell() { Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 4f };
                                    RightCell.Border = Rectangle.NO_BORDER;
                                    RightCell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    if (ImgManager == null)
                                        RightCell.Colspan = 2;
                                    Paragraph pmanager = new Paragraph(new Phrase(" تهیه کننده  " + " : " + dtinfo.Rows[0]["Manager"].ToString(), BoldtahomaFont));
                                    RightCell.AddElement(pmanager);
                                    Tahiyekonandeinner.AddCell(RightCell);

                                    cellManager.AddElement(Tahiyekonandeinner);
                                    Tahiyekonande.AddCell(cellManager);
                                    leftcol.AddCell(Tahiyekonande);

                                }


                                string tracking = "";
                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true"))//برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                    tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                else
                                    tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");


                                PdfPTable tblBarcode = new PdfPTable(1);
                                tblBarcode.WidthPercentage = 80;
                                PdfPCell cellBarcode = new PdfPCell() { Border = PdfPCell.NO_BORDER, Padding = 4f }; ;
                                cellBarcode.Border = Rectangle.NO_BORDER;
                                cellBarcode.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellBarcode.CellEvent = evt;
                                cellBarcode.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;

                                PdfContentByte cb = wri.DirectContent;
                                Barcode128 bc39 = new Barcode128();



                                bc39.Code = ((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ? "1" : "0") + tracking + (
                               ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
                               (dtinfo.Rows[0]["TicketId"].ToString() + (((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false")) ? ("." + (i + 1).ToString()) : ""))
                               : dtinfoTicket.Rows[i]["TicketChairId"].ToString()));



                                bc39.Font = null;
                                iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
                                barCodeImage.ScaleAbsolute(250f, 250f);
                                cellBarcode.AddElement(barCodeImage);
                                tblBarcode.AddCell(cellBarcode);
                                leftcol.AddCell(tblBarcode);

                                MainTable.AddCell(leftcol);



                                PdfPTable rightcol = new PdfPTable(1);
                                rightcol.DefaultCell.Border = Rectangle.NO_BORDER;
                                rightcol.HorizontalAlignment = 2;

                                PdfPCell rightcolInfo = new PdfPCell(rightcol) { Border = Rectangle.NO_BORDER };
                                rightcolInfo.HorizontalAlignment = 2;
                                rightcolInfo.Padding = 0f;

                                rightcol.AddCell(Row1);
                                MainTable.AddCell(rightcol);


                                PdfPTable TableRow2 = new PdfPTable(2);

                                TableRow2.SetWidths(new float[] { 3, 2 });
                                TableRow2.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                                TableRow2.DefaultCell.Border = PdfPCell.NO_BORDER;
                                TableRow2.WidthPercentage = 96;

                                Paragraph pSpase = new Paragraph();
                                pSpase.Add(new Chunk("                                           ", tahomaFont));

                                PdfPCell cellKharidar = new PdfPCell() { Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                dot2 evt2 = new dot2();
                                cellKharidar.CellEvent = evt2;


                                if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false" || EventId != null)
                                {
                                    Paragraph pKharidar = new Paragraph();
                                    jpgKharidar.ScaleAbsolute(12f, 12f);
                                    pKharidar.Add(new Chunk(jpgKharidar, 0, 0, true));
                                    pKharidar.Add(new Phrase(" نام خریدار : " + dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), tahomaFont));
                                    cellKharidar.AddElement(pKharidar);
                                    cellKharidar.AddElement(pSpase);

                                    Paragraph pline = new Paragraph();
                                    pline.Add(new Chunk("  . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .", tahomaFont));

                                    Paragraph pKharidarcodemeli = new Paragraph();
                                    jpgKharidar.ScaleAbsolute(12f, 12f);
                                    pKharidarcodemeli.Add(new Chunk(jpgKharidar, 0, 0, true));
                                    pKharidarcodemeli.Add(new Phrase(" کد ملی خریدار : " + dtinfo.Rows[0]["NationalCode"].ToString(), tahomaFont));
                                    cellKharidar.AddElement(pline);
                                    cellKharidar.AddElement(pKharidarcodemeli);
                                    cellKharidar.AddElement(pSpase);


                                    Paragraph pMobile = new Paragraph();
                                    jpgMobile.ScaleAbsolute(12f, 12f);
                                    pMobile.Add(new Chunk(jpgMobile, 0, 0, true));
                                    if ((dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                        pMobile.Add(new Phrase(" تلفن   : " + "0315001", tahomaFont));
                                    else if ((dtinfo.Rows[0]["EventId"].ToString() == "1262"))
                                        pMobile.Add(new Phrase(" تلفن   : " + "03132223108", tahomaFont));
                                    else
                                        pMobile.Add(new Phrase(" تلفن همراه  : " + dtinfo.Rows[0]["Mobile"].ToString(), tahomaFont));

                                    cellKharidar.AddElement(pline);
                                    cellKharidar.AddElement(pSpase);
                                    cellKharidar.AddElement(pMobile);

                                    cellKharidar.AddElement(pSpase);
                                }
                                else
                                {
                                    Paragraph pKharidar = new Paragraph();
                                    jpgKharidar.ScaleAbsolute(12f, 12f);
                                    pKharidar.Add(new Chunk(jpgKharidar, 0, 0, true));
                                    pKharidar.Add(new Phrase(" نام خریدار : " + dtCustomers.Rows[i]["Name"].ToString() + " " + dtCustomers.Rows[i]["LastName"].ToString(), tahomaFont));
                                    cellKharidar.AddElement(pKharidar);
                                    cellKharidar.AddElement(pSpase);
                                    Paragraph pline = new Paragraph();
                                    pline.Add(new Chunk("  . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .", tahomaFont));

                                    Paragraph pKharidarcodemeli = new Paragraph();
                                    jpgKharidar.ScaleAbsolute(12f, 12f);
                                    pKharidarcodemeli.Add(new Chunk(jpgKharidar, 0, 0, true));
                                    pKharidarcodemeli.Add(new Phrase(" کد ملی خریدار : " + dtCustomers.Rows[i]["NationalCode"].ToString(), tahomaFont));
                                    cellKharidar.AddElement(pline);
                                    cellKharidar.AddElement(pKharidarcodemeli);
                                    cellKharidar.AddElement(pSpase);

                                    Paragraph pMobile = new Paragraph();
                                    jpgMobile.ScaleAbsolute(12f, 12f);
                                    pMobile.Add(new Chunk(jpgMobile, 0, 0, true));
                                    if ((dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                        pMobile.Add(new Phrase(" تلفن   : " + "0315001", tahomaFont));
                                    else if ((dtinfo.Rows[0]["EventId"].ToString() == "1262"))
                                        pMobile.Add(new Phrase(" تلفن   : " + "03132223108", tahomaFont));
                                    else
                                        pMobile.Add(new Phrase(" تلفن همراه  : " + dtCustomers.Rows[i]["Mobile"].ToString(), tahomaFont));

                                    cellKharidar.AddElement(pline);
                                    cellKharidar.AddElement(pSpase);
                                    cellKharidar.AddElement(pMobile);

                                    cellKharidar.AddElement(pSpase);

                                }
                                cellKharidar.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);

                                PdfPCell cellChair2 = new PdfPCell() { Border = PdfPCell.NO_BORDER, BorderColor = iTextSharp.text.BaseColor.WHITE, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                cellChair2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellChair2.CellEvent = evt2;
                                cellChair2.BackgroundColor = new iTextSharp.text.BaseColor(220, 220, 220);

                                Paragraph pfactor = new Paragraph();
                                pfactor.Alignment = Element.ALIGN_TOP;
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0" || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))
                                {
                                    if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1262") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                    {

                                        pfactor.Add(new Chunk("  شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "          شماره بلیت  : " + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "         تعداد بلیت :  " + "1", tahomaFont));

                                    }
                                    else
                                        pfactor.Add(new Chunk("  شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "               شماره بلیت  : " + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "            تعداد بلیت :  " + dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFont));
                                }

                                else
                                {
                                    int CountTicket = 0;
                                    if ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false"))//چاپ تکی
                                        CountTicket = 1;
                                    else
                                        CountTicket = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());
                                    pfactor.Add(new Chunk("   شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "                                        تعداد بلیت :  " + CountTicket.ToString(), tahomaFont));

                                }


                                cellChair2.AddElement(pfactor);

                                Paragraph pline2 = new Paragraph();
                                pline2.Add(new Chunk("  . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .", tahomaFont));
                                cellChair2.AddElement(pline2);



                                Paragraph pchair = new Paragraph();
                                pchair.Alignment = Element.ALIGN_TOP;


                                pchair.Add(new Phrase("      جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + "                                         پلان : " + dtinfo.Rows[0]["BlockName"].ToString(), tahomaFont));
                                cellChair2.AddElement(pchair);

                                cellChair2.AddElement(pline2);
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                {
                                    Paragraph pdetailchair = new Paragraph();
                                    pdetailchair.Add(new Phrase("      ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "                                                ", tahomaFont));
                                    pdetailchair.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), tahomaFont));
                                    cellChair2.AddElement(pdetailchair);
                                    Paragraph pline3 = new Paragraph();
                                    pline3.Add(new Chunk("  . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .", tahomaFont));
                                    cellChair2.AddElement(pline3);
                                }





                                Paragraph pPrice = new Paragraph();

                                string ChairTypePrice = (dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["ChairTypePrice"].ToString() : dtinfoTicket.Rows[i]["ChairTypePrice"].ToString();
                                pPrice.Alignment = PdfPCell.ALIGN_TOP;
                                pPrice.Add(new Chunk("     قیمت بلیت : " + Int64.Parse(ChairTypePrice).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "               ", tahomaFont));

                                if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1262") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                {
                                    pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(ChairTypePrice).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                }
                                else
                                {
                                    if (!bool.Parse(dtinfo.Rows[0]["HasTax"].ToString()))
                                        pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                    else
                                        pPrice.Add(new Phrase(" قیمت کل با احتساب مالیات: " + Int64.Parse(dtinfo.Rows[0]["PriceWithTax"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));

                                }




                                cellChair2.AddElement(pPrice);





                                if (Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()) - Int64.Parse(dtinfo.Rows[0]["Price"].ToString()) != 0 && bool.Parse(dtinfo.Rows[0]["HasDiscont"].ToString()))//دارای تخفیف
                                {
                                    PdfPTable tbldiscount = new PdfPTable(1);
                                    tbldiscount.WidthPercentage = 100;
                                    PdfPCell celldiscount = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_CENTER, Padding = 4f };
                                    celldiscount.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    tbldiscount.DefaultCell.Border = Rectangle.NO_BORDER;
                                    Paragraph pdiscount = new Paragraph();
                                    pdiscount.Alignment = PdfPCell.ALIGN_CENTER;

                                    if (!bool.Parse(dtinfo.Rows[0]["HasTax"].ToString()))
                                        pdiscount.Add(new Phrase(" " + "قیمت کل با تخفیف : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                    else
                                        pdiscount.Add(new Phrase(" " + "قیمت کل با تخفیف و مالیات : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));


                                    celldiscount.AddElement(pdiscount);
                                    tbldiscount.AddCell(celldiscount);

                                    cellChair2.AddElement(tbldiscount);
                                }






                                TableRow2.AddCell(cellChair2);
                                TableRow2.AddCell(cellKharidar);

                                TableRow2.SpacingBefore = 10f;

                                doc.Add(MainTable);

                                doc.Add(TableRow2);

                                PdfPTable TableDes = new PdfPTable(1);
                                TableDes.DefaultCell.Border = PdfPCell.NO_BORDER;
                                TableDes.DefaultCell.CellEvent = evt;
                                TableDes.SpacingBefore = 10f;
                                TableDes.WidthPercentage = 96;
                                TableDes.AddCell(cellfooter);
                                doc.Add(TableDes);

                                PdfPTable Tablefooter = new PdfPTable(3);
                                Tablefooter.SetWidths(new float[] { 2, 1, 2 });
                                Tablefooter.DefaultCell.Border = PdfPCell.NO_BORDER;
                                Tablefooter.SpacingBefore = 10f;
                                Tablefooter.WidthPercentage = 96;

                                Tablefooter.AddCell(cellMedia);

                                BarcodeQRCode barcodeQRCode = new BarcodeQRCode((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true") ? "1" : "0") + tracking + (
                                                                   (dtinfo.Rows[0]["IsForLessChair"].ToString() == "1" || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
                                                                   (dtinfo.Rows[0]["TicketId"].ToString() + ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false") ? ("." + (i + 1).ToString()) : ""))
                                                                   : dtinfoTicket.Rows[i]["TicketChairId"].ToString())), 1000, 1000, null);



                                iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                codeQrImage.ScaleAbsolute(108, 108);

                                //cellQRcode.VerticalAlignment = PdfPCell.ALIGN_TOP;
                                cellQRcode.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                                cellQRcode.PaddingLeft = 1;
                                cellQRcode.PaddingTop = -5;
                                cellQRcode.AddElement(codeQrImage);
                                // cellQRcode.CellEvent = evt;


                                Tablefooter.AddCell(cellQRcode);

                                Tablefooter.AddCell(cellMap);

                                doc.Add(Tablefooter);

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