<%@ WebHandler Language="C#" Class="ShowTicketCustom" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;



public class ShowTicketCustom : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
            cb.SetLineDash(1f, 1f);
            cb.RoundRectangle(position.Left, position.Bottom, position.Width, position.Height, 5);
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
                      //  DataTable dtCustomers = datasetinfo.Tables[4];
                        int Counter = 0;
                        if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")//باانتخاب صندلی
                            Counter = dtinfoTicket.Rows.Count;
                        else if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1"))//بدون انتخاب صندلی و چاپ به صورت گروهی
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
                            var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                            var tahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                            var tahomaFontwhite = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.WHITE);
                            var tahomaFontsize9 = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var tahomaFontDescript = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                            var tahomaFontTitle = new iTextSharp.text.Font(baseFont, 13, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                            var BoldtahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                            iTextSharp.text.Image jpgcalendar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/calendar.png");
                            iTextSharp.text.Image jpgTime = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/Time.png");
                            iTextSharp.text.Image jpggps = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/gps.png");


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

                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));
                                    //img1Hall.ScaleAbsolute(50f, 50f);
                                    cellpic1.AddElement(img1Hall);

                                }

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
                                cellpic2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellpic2.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                                cellpic2.Border = 0;

                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[1]["Image"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[1]["Image"].ToString()).ToLower()));
                                    //img1Hall.ScaleAbsolute(50f, 50f);
                                    img1Hall.Alignment = Element.ALIGN_RIGHT;
                                    cellpic2.AddElement(img1Hall);

                                }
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
                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[0]["Image"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));
                                    cellpic1.AddElement(img1Hall);

                                }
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

                            pEvent.Add(new Phrase("  " + dtinfo.Rows[0]["EventName"].ToString(), tahomaFontTitle));
                            cellEvent.AddElement(pEvent);
                            ItemRow1.AddCell(cellEvent);


                            PdfPCell cellcalendar = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellcalendar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgcalendar.ScaleAbsolute(12f, 12f);
                            jpgcalendar.Alignment = 0;
                            Paragraph pdate = new Paragraph();
                            pdate.Add(new Chunk(jpgcalendar, 0, 0, true));
                            pdate.Add(new Phrase(" " + Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false), tahomaFont));
                            cellcalendar.AddElement(pdate);
                            ItemRow1.AddCell(cellcalendar);

                            //add Time
                            PdfPCell cellTime = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellTime.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgTime.ScaleAbsolute(12f, 12f);
                            jpgTime.Alignment = 0;
                            Paragraph pTime = new Paragraph();
                            pTime.Add(new Chunk(jpgTime, 0, 0, true));
                            pTime.Add(new Phrase(" " + dtinfo.Rows[0]["EventDayStartTime"].ToString(), tahomaFont));
                            cellTime.AddElement(pTime);
                            ItemRow1.AddCell(cellTime);

                            //add gps
                            PdfPCell cellgps = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 4f };
                            cellgps.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpggps.ScaleAbsolute(12f, 12f);
                            jpggps.Alignment = 0;
                            Paragraph pgps = new Paragraph();
                            pgps.Add(new Chunk(jpggps, 0, 0, true));
                            pgps.Add(new Phrase(" " + dtinfo.Rows[0]["HallName"].ToString(), tahomaFont));
                            cellgps.AddElement(pgps);
                            ItemRow1.AddCell(cellgps);


                            PdfPCell celladdress = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, PaddingBottom = 4f };
                            celladdress.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            celladdress.HorizontalAlignment = 2;
                            celladdress.AddElement(new Phrase(dtinfo.Rows[0]["Address"].ToString(), tahomaFont));
                            ItemRow1.AddCell(celladdress);





                            //End Row1-----------------------------------------------------------------------------------------------------------------------------------------------

                            ////Cell Map----------------------------------------------------------------------------------------------------------------------------------------------          

                            PdfPCell cellMedia = new PdfPCell();
                            cellMedia.Border = Rectangle.NO_BORDER;
                            PdfPCell cellMap = new PdfPCell();
                            cellMap.Border = Rectangle.NO_BORDER;
                            cellMap.HorizontalAlignment = Rectangle.ALIGN_RIGHT;

                            if (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString()))
                            {
                                DataTable dtInfoSocial = null;
                                if ((dtinfo.Rows[0]["ShowInfoSite"] != null) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                                    dtInfoSocial = datasetinfo.Tables[3];



                                double countRepeat = dtInfoSocial.Rows.Count;

                                PdfPTable tblmedia = new PdfPTable(1);
                                tblmedia.WidthPercentage = 100;

                                PdfPCell cellinfo = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = Rectangle.NO_BORDER, Padding = 2f };
                                cellinfo.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pinfo = new Paragraph();
                                pinfo.Alignment = Element.ALIGN_CENTER;
                                pinfo.Add(new Phrase(" اطلاعات تماس ", BoldtahomaFont));
                                cellinfo.AddElement(pinfo);
                                tblmedia.AddCell(cellinfo);

                                PdfPCell cellLine = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = Rectangle.NO_BORDER, Padding = 2f };
                                cellLine.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pline = new Paragraph();
                                pline.Alignment = Element.ALIGN_CENTER;
                                pline.Add(new Phrase("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ", BoldtahomaFont));
                                cellLine.AddElement(pline);
                                //tblmedia.AddCell(cellLine);    

                                for (int j = 0; j < Math.Ceiling(countRepeat); j++)
                                {

                                    PdfPCell cell1 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = Rectangle.NO_BORDER, Padding = 2f };
                                    cell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                    Paragraph p1 = new Paragraph();
                                    using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[j]["Icon"].ToString()), FileMode.Open))
                                    {


                                        iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[j]["Icon"].ToString())));
                                        png.ScaleAbsolute(10, 10);
                                        p1.Add(new Chunk(png, 0, 0, true));
                                    }





                                    p1.Add(new Phrase("  " + datasetinfo.Tables[3].Rows[j]["Name"].ToString() + " : " + datasetinfo.Tables[3].Rows[j]["Info"].ToString(), tahomaFont));
                                    cell1.AddElement(p1);
                                    tblmedia.AddCell(cell1);
                                    if (j != countRepeat - 1)
                                        tblmedia.AddCell(cellLine);




                                }
                                //Paragraph pheader = new Paragraph();
                                //pheader.Alignment = Element.ALIGN_CENTER;
                                //cellMedia.RunDirection=PdfWriter.RUN_DIRECTION_RTL;
                                //pheader.Add(new Phrase("اطلاعات تماس", BoldtahomaFont));
                                //pheader.Add(new Phrase(" - - - - - - - - - - - -  - - - - --", BoldtahomaFont));
                                //cellMedia.AddElement(pheader);
                                cellMedia.AddElement(tblmedia);


                            }
                            if (dtinfo.Rows[0]["MapImage"].ToString().Length > 0)
                            {
                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["MapImage"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image jpgmap = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["MapImage"].ToString())));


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

                                    imgNavazandeh.ScaleAbsolute(220f, 270f);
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
                                //  EndcellMap.CellEvent = evt;

                                PdfPTable tblMap = new PdfPTable(2);
                                tblMap.WidthPercentage = 100;
                                PdfPCell cellQRcode = new PdfPCell();
                                cellQRcode.Border = Rectangle.NO_BORDER;
                                cellQRcode.PaddingLeft = 40;

                                PdfPTable MainTable = new PdfPTable(2);
                                MainTable.SetWidths(new float[] { 2, 3 });
                                MainTable.DefaultCell.Border = Rectangle.NO_BORDER;
                                MainTable.WidthPercentage = 96;
                                MainTable.AddCell(header);

                                PdfPTable leftcol = new PdfPTable(1);
                                leftcol.DefaultCell.Border = Rectangle.NO_BORDER;
                                leftcol.HorizontalAlignment = 2;
                                PdfPCell leftcolInfo = new PdfPCell(leftcol) { Border = Rectangle.NO_BORDER };
                                leftcolInfo.HorizontalAlignment = 2;
                                leftcolInfo.Padding = 0f;

                                leftcol.AddCell(Row1);

                                // leftcol.AddCell("\n\r");


                                leftcol.AddCell(cellMedia);
                                if (dtinfo.Rows[0]["MapImage"].ToString().Length > 0)
                                {
                                    PdfPCell cellkoroki = new PdfPCell(leftcol) { Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 4f };
                                    cellkoroki.Border = Rectangle.NO_BORDER;
                                    cellkoroki.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    Paragraph pkoroki = new Paragraph(new Phrase("نقشه سالن ", BoldtahomaFont));
                                    pkoroki.Alignment = PdfPCell.ALIGN_CENTER;
                                    cellkoroki.AddElement(pkoroki);
                                    leftcol.AddCell(cellkoroki);
                                }
                                leftcol.AddCell(cellMap);






                                PdfPTable rightcol = new PdfPTable(1);
                                rightcol.DefaultCell.Border = Rectangle.NO_BORDER;


                                PdfPTable EventInfo = new PdfPTable(1);
                                PdfPCell cellEventInfo = new PdfPCell() { Border = Rectangle.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 4f };

                                cellEventInfo.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                cellEventInfo.CellEvent = evt;
                                cellEventInfo.Border = Rectangle.NO_BORDER;


                                cellEventInfo.AddElement(ItemRow1);

                                EventInfo.AddCell(cellEventInfo);
                                EventInfo.DefaultCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                                rightcol.AddCell(EventInfo);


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
                                    rightcol.AddCell(Tahiyekonande);
                                }

                                string tracking = "";
                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) //برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                    tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                else
                                    tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                //BarcodeQRCode barcodeQRCode = new BarcodeQRCode((((dtinfo.Rows[0]["IsForLessChair"].ToString()=="1")||(dtinfo.Rows[0]["IsForLessChair"].ToString()=="True") ? "1" : "0") + tracking + (

                                BarcodeQRCode barcodeQRCode = new BarcodeQRCode((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true") ? "1" : "0") + tracking + (
                                    (dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") ?
                                    (dtinfo.Rows[0]["TicketId"].ToString() + (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0" || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false") ? ("." + (i + 1).ToString()) : ""))
                                    : dtinfoTicket.Rows[i]["TicketChairId"].ToString())), 1000, 1000, null);



                                iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                codeQrImage.ScaleAbsolute(150, 150);
                                cellQRcode.Colspan = 2;
                                cellQRcode.AddElement(codeQrImage);

                                //if (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString()))
                                //{
                                //    tblMap.AddCell(cellQRcode);
                                //    tblMap.AddCell(cellMedia);
                                //}
                                //else
                                //{

                                //cellQRcode.HorizontalAlignment = 2;
                                // cellQRcode.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                                tblMap.AddCell(cellQRcode);
                                // }

                                EndcellMap.AddElement(tblMap);

                                leftcol.AddCell(EndcellMap);
                                MainTable.AddCell(leftcolInfo);
                                PdfPTable detailTicket = new PdfPTable(4);

                                PdfPCell cellChair2 = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                cellChair2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellChair2.Colspan = 4;
                                cellChair2.Border = Rectangle.NO_BORDER;
                                Paragraph pchair = new Paragraph();
                                pchair.Alignment = Element.ALIGN_TOP;

                                pchair.Add(new Phrase(" جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + " _ " + dtinfo.Rows[0]["BlockName"].ToString() + "              ", BoldtahomaFont));
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                {
                                    pchair.Add(new Phrase(" ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "                 ", BoldtahomaFont));
                                    pchair.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), BoldtahomaFont));
                                }
                                pchair.Add(new Phrase("\n\r"));
                                cellChair2.AddElement(pchair);
                                if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false" || EventId!=null)
                                {
                                    PdfPTable tblKharidar = new PdfPTable(1);
                                    tblKharidar.WidthPercentage = 100;
                                    PdfPCell cellKharidar = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                    cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    tblKharidar.DefaultCell.Border = Rectangle.NO_BORDER;
                                    cellKharidar.CellEvent = evt;
                                    Paragraph pKharidar = new Paragraph(new Phrase(dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString() + "                                                " + dtinfo.Rows[0]["Mobile"].ToString(), BoldtahomaFont));
                                    cellKharidar.AddElement(pKharidar);
                                    Paragraph pKharidarfree = new Paragraph();
                                    pKharidarfree.Add(new Chunk("                             ", tahomaFont));
                                    cellKharidar.AddElement(pKharidarfree);
                                    tblKharidar.AddCell(cellKharidar);
                                    cellChair2.AddElement(tblKharidar);
                                }
                                else
                                {
                                    PdfPTable tblKharidar = new PdfPTable(1);
                                    tblKharidar.WidthPercentage = 100;
                                    PdfPCell cellKharidar = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                    cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    tblKharidar.DefaultCell.Border = Rectangle.NO_BORDER;
                                    cellKharidar.CellEvent = evt;
                                    Paragraph pKharidar = new Paragraph(new Phrase(dtCustomers.Rows[i]["Name"].ToString() + " " + dtCustomers.Rows[i]["LastName"].ToString() + "                                                " + dtCustomers.Rows[i]["Mobile"].ToString(), BoldtahomaFont));
                                    cellKharidar.AddElement(pKharidar);
                                    Paragraph pKharidarfree = new Paragraph();
                                    pKharidarfree.Add(new Chunk("                             ", tahomaFont));
                                    cellKharidar.AddElement(pKharidarfree);
                                    tblKharidar.AddCell(cellKharidar);
                                    cellChair2.AddElement(tblKharidar);

                                }


                                //Paragraph pfactor = new Paragraph();
                                //pfactor.Add(new Chunk("\n شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "             ", tahomaFont));
                                //if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                //    pfactor.Add(new Phrase(" شماره بلیت : " + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "                 ", tahomaFont));
                                //pfactor.Add(new Phrase(" تعداد بلیت : " + dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFont));
                                //pfactor.Add(new Phrase("\n\r"));
                                //cellChair2.AddElement(pfactor);

                                Paragraph pfactor = new Paragraph();
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                    pfactor.Add(new Chunk("\n   شماره فاکتور  " + "                 شماره بلیت   " + "                     تعداد بلیت   ", tahomaFont));
                                else
                                    pfactor.Add(new Chunk("\n   شماره فاکتور  " + "                                        تعداد بلیت   ", tahomaFont));
                                //pfactor.Add(new Phrase("\n\r"));
                                cellChair2.AddElement(pfactor);
                                Paragraph pline = new Paragraph();
                                pline.Add(new Chunk("  . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .", tahomaFont));
                                cellChair2.AddElement(pline);

                                Paragraph pfactorinfo = new Paragraph();
                                int CountTicket = 0;


                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "0") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))//با انتخاب صندلی
                                {
                                    //if ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false"))//چاپ تکی
                                    //    CountTicket = 1;
                                    //else
                                    //    CountTicket = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

                                    pfactorinfo.Add(new Chunk("         " + dtinfo.Rows[0]["TicketId"].ToString() + "                         " + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "                                 " + dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFont));
                                }
                                else
                                {
                                    if ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false"))//چاپ تکی
                                        CountTicket = 1;
                                    else
                                        CountTicket = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

                                    pfactorinfo.Add(new Chunk("         " + dtinfo.Rows[0]["TicketId"].ToString() + "                                                    " + CountTicket.ToString(), tahomaFont));
                                }
                                cellChair2.AddElement(pfactorinfo);

                                PdfPTable tblPrice = new PdfPTable(1);
                                tblPrice.WidthPercentage = 100;
                                PdfPCell cellPrice = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 4f };
                                cellPrice.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                tblPrice.DefaultCell.Border = Rectangle.NO_BORDER;
                                tblPrice.DefaultCell.VerticalAlignment = PdfPCell.ALIGN_TOP;

                                //tblPrice.DefaultCell.CellEvent = evt;
                                Paragraph pPrice = new Paragraph();

                                string ChairTypePrice = (dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["ChairTypePrice"].ToString() : dtinfoTicket.Rows[i]["ChairTypePrice"].ToString();
                                pPrice.Alignment = PdfPCell.ALIGN_TOP;
                               
                                pPrice.Add(new Chunk(" قیمت بلیت : " + Int64.Parse(ChairTypePrice).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "         ", tahomaFontwhite));
                                if(!bool.Parse (dtinfo.Rows[0]["HasTax"].ToString()))
                                    pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFontwhite));
                                else
                                pPrice.Add(new Phrase(" قیمت کل با احتساب مالیات: " + Int64.Parse(dtinfo.Rows[0]["PriceWithTax"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFontwhite));


                                            
                                cellPrice.BackgroundColor = new iTextSharp.text.BaseColor(97, 100, 101);
                                cellPrice.CellEvent = evt;
                                cellPrice.VerticalAlignment = PdfPCell.ALIGN_TOP;
                                cellPrice.AddElement(pPrice);
                                Paragraph pPricefree = new Paragraph();
                                pPricefree.Add(new Chunk("                             ", tahomaFont));
                                cellPrice.AddElement(pPricefree);
                                tblPrice.AddCell(cellPrice);

                                if (Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()) - Int64.Parse(dtinfo.Rows[0]["Price"].ToString()) == 0)//تخفیف ندارد
                                { tblPrice.AddCell("\n"); }


                                cellChair2.AddElement(tblPrice);


                                if (Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()) - Int64.Parse(dtinfo.Rows[0]["Price"].ToString()) != 0 &&  bool.Parse (dtinfo.Rows[0]["HasDiscont"].ToString()) )//دارای تخفیف
                                {
                                    PdfPTable tbldiscount = new PdfPTable(1);
                                    tbldiscount.WidthPercentage = 100;
                                    PdfPCell celldiscount = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_CENTER, Padding = 4f };
                                    celldiscount.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    tbldiscount.DefaultCell.Border = Rectangle.NO_BORDER;
                                    Paragraph pdiscount = new Paragraph();
                                    pdiscount.Alignment = PdfPCell.ALIGN_CENTER;


                                    //pdiscount.Add(new Chunk("قیمت کل با تخفیف   : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "                             ", tahomaFont));
                                    if(!bool.Parse (dtinfo.Rows[0]["HasTax"].ToString()))
                                        pdiscount.Add(new Phrase(" " + "قیمت کل با تخفیف : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                    else 
                                        pdiscount.Add(new Phrase(" " + "قیمت کل با تخفیف و مالیات : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));

                                    celldiscount.AddElement(pdiscount);
                                    tbldiscount.AddCell(celldiscount);

                                    cellChair2.AddElement(tbldiscount);
                                }




                                PdfPTable tblBarcode = new PdfPTable(1);
                                tblBarcode.WidthPercentage = 90;
                                PdfPCell cellBarcode = new PdfPCell();
                                cellBarcode.Border = 0;
                                PdfContentByte cb = wri.DirectContent;
                                Barcode128 bc39 = new Barcode128();



                                bc39.Code = ((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ? "1" : "0") + tracking + (
                               ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
                               (dtinfo.Rows[0]["TicketId"].ToString() + (((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false")) ? ("." + (i + 1).ToString()) : ""))
                               : dtinfoTicket.Rows[i]["TicketChairId"].ToString()));



                                bc39.Font = null;
                                iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
                                cellBarcode.AddElement(barCodeImage);
                                tblBarcode.AddCell(cellBarcode);
                                cellChair2.AddElement(tblBarcode);
                                detailTicket.AddCell(cellChair2);






                                rightcol.AddCell(detailTicket);

                                rightcol.AddCell(cellfooter);


                                //rightcol.AddCell(EndcellMap);


                                MainTable.AddCell(rightcol);



                                doc.Add(MainTable);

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