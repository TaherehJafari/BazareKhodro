<%@ WebHandler Language="C#" Class="ShowTicketCustom0" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;



public class ShowTicketCustom0 : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
                PngEncoder= ImageFormat.Gif;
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
            cell.Border = Rectangle.TOP_BORDER;
            PdfContentByte cb = canvases[PdfPTable.LINECANVAS];
            cb.SetLineDash(3f, 3f);
            cb.Rectangle(position.Left, position.Bottom, position.Width, position.Height);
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
                        int Counter = 0;
                        if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")//باانتخاب صندلی
                            Counter = dtinfoTicket.Rows.Count;
                        else if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1"))//بدون انتخاب صندلی و چاپ به صورت گروهی
                            Counter = 1;
                        else
                            Counter=Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());
                        Document doc = new Document();
                        RoundRectangle rr = new RoundRectangle();

                        rr.radious = 4;
                        using (MemoryStream output = new MemoryStream())
                        {
                            PdfWriter wri = PdfWriter.GetInstance(doc, output);
                            doc.Open();
                            var fontPath = GetDomain() + "/Themes/Public/Fonts/Tahoma.ttf";
                            var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                            var tahomaFont = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var tahomaFontDescript = new iTextSharp.text.Font(baseFont, 7, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var BoldtahomaFont = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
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
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString() , tahomaFont));

                                pheader.SpacingAfter = 5;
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

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())) );
                                    cellpic1.AddElement(img1Hall);

                                }
                                tblHeader.AddCell(cellpic1);



                                Paragraph pheader = new Paragraph();
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFont));
                                pheader.Alignment = Element.ALIGN_CENTER;
                                PdfPCell cellText = new PdfPCell();
                                cellText.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellText.Border = 0;
                                cellText.AddElement(pheader);
                                tblHeader.AddCell(cellText);

                                PdfPCell cellpic2 = new PdfPCell();
                                cellpic2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                                cellpic2.Border = 0;
                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[2].Rows[1]["Image"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[1]["Image"].ToString()).ToLower()));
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
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFont));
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
                            //Row1.SetWidths(new float[] { 3, 1 });
                            PdfPTable ItemRow1 = new PdfPTable(1);

                            PdfPCell cellEvent = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER, Padding = 6f };
                            cellEvent.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            Paragraph pEvent = new Paragraph();
                            pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString(), BoldtahomaFont));
                            cellEvent.AddElement(pEvent);
                            ItemRow1.AddCell(cellEvent);



                            PdfPCell cellcalendar = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                            cellcalendar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgcalendar.ScaleAbsolute(12f, 12f);
                            jpgcalendar.Alignment = 0;
                            Paragraph pdate = new Paragraph();
                            pdate.Add(new Chunk(jpgcalendar, 0, 0, true));
                            pdate.Add(new Phrase(Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false), tahomaFont));
                            cellcalendar.AddElement(pdate);
                            ItemRow1.AddCell(cellcalendar);

                            //add Time
                            PdfPCell cellTime = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                            cellTime.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgTime.ScaleAbsolute(12f, 12f);
                            jpgTime.Alignment = 0;
                            Paragraph pTime = new Paragraph();
                            pTime.Add(new Chunk(jpgTime, 0, 0, true));
                            pTime.Add(new Phrase(dtinfo.Rows[0]["EventDayStartTime"].ToString(), tahomaFont));
                            cellTime.AddElement(pTime);
                            ItemRow1.AddCell(cellTime);

                            //add gps
                            PdfPCell cellgps = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                            cellgps.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpggps.ScaleAbsolute(12f, 12f);
                            jpggps.Alignment = 0;
                            Paragraph pgps = new Paragraph();
                            pgps.Add(new Chunk(jpggps, 0, 0, true));
                            pgps.Add(new Phrase(dtinfo.Rows[0]["HallName"].ToString(), tahomaFont));
                            cellgps.AddElement(pgps);
                            ItemRow1.AddCell(cellgps);


                            PdfPCell celladdress = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, PaddingBottom = 6f };
                            celladdress.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            celladdress.HorizontalAlignment = 2;
                            celladdress.AddElement(new Phrase(dtinfo.Rows[0]["Address"].ToString(), tahomaFont));
                            ItemRow1.AddCell(celladdress);





                            //End Row1-----------------------------------------------------------------------------------------------------------------------------------------------

                            ////Cell Map----------------------------------------------------------------------------------------------------------------------------------------------          
                            PdfPCell EndcellMap = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                            EndcellMap.Colspan = 3;



                            if ((dtinfo.Rows[0]["MapImage"].ToString().Length > 0) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                            {

                                PdfPTable tblMap = new PdfPTable(2);
                                tblMap.WidthPercentage = 100;


                                DataTable dtInfoSocial = null;
                                if ((dtinfo.Rows[0]["ShowInfoSite"] != null) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                                    dtInfoSocial = datasetinfo.Tables[3];


                                PdfPCell cellMap = new PdfPCell();
                                PdfPCell cellMedia = new PdfPCell();
                                cellMap.Border = 0;
                                cellMedia.Border = 0;

                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["MapImage"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image jpgmap = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["MapImage"].ToString())));
                                    cellMap.AddElement(jpgmap);

                                }


                                double countRepeat = dtInfoSocial.Rows.Count;

                                PdfPTable tblmedia = new PdfPTable(1);
                                tblmedia.WidthPercentage = 100;



                                for (int j = 0; j < Math.Ceiling(countRepeat); j++)
                                {

                                    PdfPCell cell1 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                                    cell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                    Paragraph p1 = new Paragraph();
                                    using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[j]["Icon"].ToString()), FileMode.Open))
                                    {


                                        iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[j]["Icon"].ToString())));
                                        png.ScaleAbsolute(10, 10);
                                        p1.Add(new Chunk(png, 0, 0, true));
                                    }





                                    p1.Add(new Phrase(datasetinfo.Tables[3].Rows[j]["Name"].ToString() + " : " + datasetinfo.Tables[3].Rows[j]["Info"].ToString(), tahomaFont));
                                    cell1.AddElement(p1);
                                    tblmedia.AddCell(cell1);





                                }
                                cellMedia.AddElement(tblmedia);
                                tblMap.AddCell(cellMap);
                                tblMap.AddCell(cellMedia);
                                EndcellMap.AddElement(tblMap);

                            }
                            else if ((dtinfo.Rows[0]["MapImage"].ToString().Length > 0) && (!bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                            {
                                using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["MapImage"].ToString()), FileMode.Open))
                                {

                                    iTextSharp.text.Image jpgmap = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["MapImage"].ToString())));
                                    EndcellMap.AddElement(jpgmap);


                                }


                            }
                            else if ((dtinfo.Rows[0]["MapImage"].ToString().Length == 0) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                            {
                                DataTable dtInfoSocial = null;
                                if ((dtinfo.Rows[0]["ShowInfoSite"] != null) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                                    dtInfoSocial = datasetinfo.Tables[3];
                                double countRepeat = dtInfoSocial.Rows.Count;

                                PdfPTable tblmedia = new PdfPTable(2);
                                tblmedia.WidthPercentage = 100;

                                int k = 0;
                                int m = 1;
                                for (int j = 0; j < Math.Ceiling(countRepeat / 2); j++)
                                {
                                    if ((countRepeat % 2 == 0) || (m == (int)countRepeat / 2))
                                    {
                                        PdfPCell cell1 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                                        cell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                        string ff = System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[k]["Icon"].ToString());
                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[k]["Icon"].ToString()), FileMode.Open))
                                        {


                                            iTextSharp.text.Image Socialimg = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[k]["Icon"].ToString())));
                                            Socialimg.ScaleAbsolute(12, 12);

                                            Paragraph p1 = new Paragraph();
                                            p1.Add(new Chunk(Socialimg, 0, 0, true));
                                            p1.Add(new Phrase(datasetinfo.Tables[3].Rows[k]["Name"].ToString() + " : " + datasetinfo.Tables[3].Rows[k]["Info"].ToString(), tahomaFont));
                                            cell1.AddElement(p1);
                                        }


                                        tblmedia.AddCell(cell1);

                                        k++;
                                        PdfPCell cell2 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                                        cell2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                        using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[k]["Icon"].ToString()), FileMode.Open))
                                        {


                                            iTextSharp.text.Image Socialimg = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[k]["Icon"].ToString())));
                                            Socialimg.ScaleAbsolute(12, 12);
                                            Paragraph p2 = new Paragraph();
                                            p2.Add(new Chunk(Socialimg, 0, 0, true));
                                            p2.Add(new Phrase(datasetinfo.Tables[3].Rows[k]["Name"].ToString() + " : " + datasetinfo.Tables[3].Rows[k]["Info"].ToString(), tahomaFont));
                                            cell2.AddElement(p2);
                                        }



                                        tblmedia.AddCell(cell2);
                                        k++;
                                    }
                                    else
                                    {
                                        PdfPCell cell1 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, Padding = 6f };
                                        cell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                        cell1.Colspan = 2;

                                        using (FileStream fs = new FileStream( System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + datasetinfo.Tables[3].Rows[k]["Icon"].ToString()), FileMode.Open))
                                        {


                                            iTextSharp.text.Image Socialimg = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[3].Rows[k]["Icon"].ToString())));
                                            Socialimg.ScaleAbsolute(12, 12);
                                            Paragraph p1 = new Paragraph();
                                            p1.Add(new Chunk(Socialimg, 0, 0, true));
                                            p1.Add(new Phrase(datasetinfo.Tables[3].Rows[k]["Name"].ToString() + " : " + datasetinfo.Tables[3].Rows[k]["Info"].ToString(), tahomaFont));
                                            cell1.AddElement(p1);
                                        }

                                        tblmedia.AddCell(cell1);
                                        k++;


                                    }


                                    m++;

                                }
                                EndcellMap.AddElement(tblmedia);

                            }
                            //end CellMap--------------------------------------------------------------------------------------------------------------------------
                            //Create Footer ---------------------------------------------------------------------------------------------------------------------------
                            string footer = dtinfo.Rows[0]["TicketFooter"].ToString();
                            PdfPTable tblfooter = new PdfPTable(2);
                            tblfooter.WidthPercentage = 100;
                            PdfPCell cellfooter = new PdfPCell();
                            cellfooter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cellfooter.Colspan = 2;
                            cellfooter.Border = 0;
                            Paragraph pFooter = new Paragraph();
                            pFooter.Add(new Phrase(footer, tahomaFontDescript));
                            cellfooter.AddElement(pFooter);
                            tblfooter.AddCell(cellfooter);

                            PdfPCell cellsfooter = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                            cellsfooter.Colspan = 3;
                            cellfooter.BorderWidthBottom = PdfPCell.NO_BORDER;
                            cellsfooter.AddElement(tblfooter);

                            //End Create Footer ---------------------------------------------------------------------------------------------------------------------------


                            PdfPCell CellRow1 = new PdfPCell();
                            CellRow1.Border = 0;
                            CellRow1.Padding = 2f;
                            if (dtinfo.Rows[0]["ConcertImage"].ToString().Length == 0)
                            {
                                CellRow1.Colspan = 2;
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
                                   // Row1.AddCell(CellRow1);
                                    imgNavazandeh.ScaleAbsolute(134f, 134f);
                                    PdfPCell imageCellNavazandeh = new PdfPCell(imgNavazandeh);
                                    PdfPCell cellPicNavazandeh = new PdfPCell(imageCellNavazandeh);
                                    cellPicNavazandeh.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    cellPicNavazandeh.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    cellPicNavazandeh.Border = 0;
                                    Row1.AddCell(cellPicNavazandeh);
                                }
                                else
                                {
                                    PdfPCell cellAlter = new PdfPCell();
                                    cellAlter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    cellAlter.AddElement(new Paragraph(new Phrase("تصویر کنسرت ", tahomaFont)));
                                   // Row1.AddCell(CellRow1);
                                    Row1.AddCell(cellAlter);


                                }
                            }


                            //PdfPCell cellEndRow1 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                            //cellEndRow1.Colspan = 4;
                            //cellEndRow1.AddElement(Row1);


                            for (int i = 0; i < Counter; i++)
                            {

                                
                                PdfPTable MainTable = new PdfPTable(4);
                                MainTable.DefaultCell.Border= Rectangle.NO_BORDER;
                                MainTable.WidthPercentage = 96;
                                MainTable.SpacingBefore = 10f;
                                MainTable.AddCell(header);
                                //new
                                PdfPTable leftcol = new PdfPTable(1);

                                leftcol.DefaultCell.Border = Rectangle.NO_BORDER;

                                PdfPCell leftcolInfo = new PdfPCell(leftcol) {Border=Rectangle.NO_BORDER };


                                   
                                leftcol.AddCell(Row1);

                               leftcol.AddCell("");

                                leftcol.AddCell("");



                                leftcolInfo.Padding = 0f;

                                MainTable.AddCell(leftcolInfo);
                                dot evt = new dot();
                                PdfPCell rightcol = new PdfPCell();
                                rightcol.Colspan = 3;

                                // PdfPCell cc = new PdfPCell();
                                //cc.Colspan = 3;
                                //cc.AddElement(ItemRow1);
                                rightcol.AddElement(ItemRow1);

                                //ItemRow1.DefaultCell.Border = Rectangle.NO_BORDER;

                                // rightcol.AddElement(ItemRow1);

                                //rightcol.CellEvent = evt;
                                rightcol.Border = Rectangle.NO_BORDER;


                                PdfPTable Tahiyekonande = new PdfPTable(1);
                                PdfPCell cellManager = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                cellManager.Colspan = 4;
                                cellManager.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Tahiyekonande.DefaultCell.Border = Rectangle.NO_BORDER;


                                cellManager.CellEvent = evt;
                                Paragraph pmanager = new Paragraph(new Phrase("تهیه کننده \n" + dtinfo.Rows[0]["Manager"].ToString(), tahomaFont));
                                cellManager.AddElement(pmanager);
                                Tahiyekonande.AddCell(cellManager);
                                PdfPCell cellBlankRow = new PdfPCell(new Phrase(" "));

                                cellBlankRow.HorizontalAlignment = 1;
                                cellBlankRow.Border = Rectangle.NO_BORDER;
                                Tahiyekonande.AddCell(cellBlankRow);


                                rightcol.AddElement(Tahiyekonande);




                                //new



                                //PdfPTable row2 = new PdfPTable(2);

                                //row2.SetWidths(new float[] { 1, 3 });
                                //row2.WidthPercentage = 100;
                                //PdfPCell cellQRcode = new PdfPCell();
                                //cellQRcode.HorizontalAlignment = 0;
                                //cellQRcode.Border = 0;
                                //string tracking = "";
                                //if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (!bool.Parse(dtinfo.Rows[0]["IsGroupingPrint"].ToString())))//برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                //    tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                //else
                                //    tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");



                                //BarcodeQRCode barcodeQRCode = new BarcodeQRCode( ((Convert.ToBoolean(dtinfo.Rows[0]["IsForLessChair"])?"1":"0")+tracking +(
                                //    (dtinfo.Rows[0]["IsForLessChair"].ToString() == "1")?
                                //    (dtinfo.Rows[0]["TicketId"].ToString()+(!bool.Parse(dtinfo.Rows[0]["IsGroupingPrint"].ToString())?("."+(i+1).ToString()):"" ))
                                //    : dtinfoTicket.Rows[i]["TicketChairId"].ToString())), 1000, 1000, null);



                                //iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                //codeQrImage.ScaleAbsolute(100, 100);
                                //cellQRcode.AddElement(codeQrImage);
                                //row2.AddCell(cellQRcode);

                                PdfPTable detailTicket = new PdfPTable(4);

                                PdfPCell cellChair2 = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                cellChair2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellChair2.Colspan = 4;
                                cellChair2.Border = Rectangle.NO_BORDER;
                                Paragraph pchair = new Paragraph();
                                pchair.Alignment = Element.ALIGN_TOP;
                                //cellChair2.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                pchair.Add(new Phrase(" جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + " _ " + dtinfo.Rows[0]["BlockName"].ToString() + "                   ", BoldtahomaFont));
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                {
                                    pchair.Add(new Phrase(" ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "            ", BoldtahomaFont));
                                    pchair.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), BoldtahomaFont));
                                }
                                cellChair2.AddElement(pchair);


                                Paragraph pKharidar = new Paragraph();
                                pKharidar.Alignment = Element.ALIGN_TOP;

                                pKharidar.Add(new Phrase(dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString() + "                   "+dtinfo.Rows[0]["Mobile"].ToString(), BoldtahomaFont));
                                // PdfPCell cellKharidar = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, PaddingBottom = 6f };
                                // cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //cellKharidar.AddElement(new Phrase(dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), BoldtahomaFont));
                                //cellKharidar.CellEvent = new MyEvent(dtinfo.Rows[0]["Mobile"].ToString(), BoldtahomaFont);
                                //cellKharidar.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                cellChair2.AddElement(pKharidar);






                                // detailTicket.AddCell(cellChair2);

                                // PdfPCell cellfactor = new PdfPCell() { Border = 0, Padding = 6f };
                                //  cellfactor.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                // cellfactor.Colspan = 4;
                                Paragraph pfactor = new Paragraph();
                                pfactor.Add(new Chunk(" شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "         ", tahomaFont));
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                    pfactor.Add(new Phrase(" شماره بلیت : " + ((dtinfoTicket.Rows.Count==1&&(Counter>1))?dtinfoTicket.Rows[0]["TicketChairId"].ToString():dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "                 ", tahomaFont));
                                pfactor.Add(new Phrase(" تعداد بلیت : " + dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFont));
                                //cellfactor.AddElement(pfactor);
                                cellChair2.AddElement(pfactor);
                                // detailTicket.AddCell(cellfactor);

                                //  detailTicket.AddCell(cellChair2);

                                //PdfPCell cellPrice = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                //cellPrice.Colspan = 4;
                                //cellPrice.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                //cellPrice.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pPrice = new Paragraph();
                                string ChairTypePrice = (dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["ChairTypePrice"].ToString() : dtinfoTicket.Rows[i]["ChairTypePrice"].ToString();
                                pPrice.Add(new Chunk(" قیمت بلیت : " + Int64.Parse(ChairTypePrice).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "                                    ", tahomaFont));
                                pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                // cellPrice.AddElement(pPrice);

                                cellChair2.AddElement(pPrice);

                                detailTicket.AddCell(cellChair2);

                                rightcol.AddElement(detailTicket);
                                //rightcol.AddElement(cellfooter);

                                MainTable.AddCell(rightcol);


                                //PdfPCell TicketInfo = new PdfPCell(detailTicket);
                                // TicketInfo.Border = 0;
                                // row2.AddCell(TicketInfo);
                                //PdfPCell celltotal2 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                //celltotal2.Colspan = 4;
                                //celltotal2.AddElement(row2);
                                //MainTable.AddCell(celltotal2);


                                // PdfPTable tblBarcode = new PdfPTable(2);
                                // tblBarcode.WidthPercentage = 100;
                                // PdfPCell cellBarcode = new PdfPCell();
                                // cellBarcode.Colspan = 2;
                                // cellBarcode.Border = 0;
                                // PdfContentByte cb = wri.DirectContent;
                                // Barcode128 bc39 = new Barcode128();



                                // bc39.Code = ((Convert.ToBoolean(dtinfo.Rows[0]["IsForLessChair"]) ? "1" : "0") + tracking + (
                                //(dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") ?
                                //(dtinfo.Rows[0]["TicketId"].ToString() + (!bool.Parse(dtinfo.Rows[0]["IsGroupingPrint"].ToString()) ? ("." + (i + 1).ToString()) : ""))
                                //: dtinfoTicket.Rows[i]["TicketChairId"].ToString()));



                                // bc39.Font = null;
                                // iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                // barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
                                // barCodeImage.ScaleAbsolute(300, 300);
                                // cellBarcode.AddElement(barCodeImage);
                                // tblBarcode.AddCell(cellBarcode);
                                // PdfPCell EndcellBarcode = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                // EndcellBarcode.Colspan = 4;
                                // EndcellBarcode.AddElement(tblBarcode);
                                // MainTable.AddCell(EndcellBarcode);


                                MainTable.AddCell("");
                                MainTable.AddCell(cellsfooter);

                                PdfPCell cellBlankRow2 = new PdfPCell(new Phrase(" "));
                                cellBlankRow2.Colspan = 3;
                                cellBlankRow2.HorizontalAlignment = 1;
                                cellBlankRow2.Border = Rectangle.NO_BORDER;
                                MainTable.AddCell("");
                                MainTable.AddCell(cellBlankRow2);

                                MainTable.AddCell("");
                                MainTable.AddCell(EndcellMap);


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