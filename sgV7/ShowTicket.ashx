<%@ WebHandler Language="C#" Class="ShowTicket" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;
using System.Threading;
using System.Security.Permissions;

public class ShowTicket : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
                        DataTable dtReservationSettings = datasetinfo.Tables[5];
                        DataTable dtCustomers = null;
                        //if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "true" && EventId == null)
                        dtCustomers = datasetinfo.Tables[4];
                        int Counter = 0;
                        if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")//باانتخاب صندلی
                            Counter = dtinfoTicket.Rows.Count;
                        else if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1"))//بدون انتخاب صندلی و چاپ به صورت گروهی
                            Counter = 1;
                        else
                            Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());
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
                            if (datasetinfo.Tables[2].Rows.Count == 0)
                            {
                                header.Colspan = 4;
                                Paragraph pheader = new Paragraph();
                                pheader.Add(new Phrase(dtinfo.Rows[0]["TicketHeader"].ToString(), tahomaFont));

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

                                    iTextSharp.text.Image img1Hall = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(datasetinfo.Tables[2].Rows[0]["Image"].ToString())));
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
                            ////Cell Map----------------------------------------------------------------------------------------------------------------------------------------------          
                            PdfPCell EndcellMap = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                            EndcellMap.Colspan = 4;
                            if ((dtinfo.Rows[0]["MapImage"].ToString().Length > 0) && (bool.Parse(dtinfo.Rows[0]["ShowInfoSite"].ToString())))
                            {
                                PdfPTable tblMap = new PdfPTable(2);
                                tblMap.WidthPercentage = 100;
                                // tblMap.SetWidths(new float[] { 1, 2 });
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
                            cellsfooter.Colspan = 4;
                            cellfooter.BorderWidthBottom = PdfPCell.NO_BORDER;
                            cellsfooter.AddElement(tblfooter);

                            //End Create Footer ---------------------------------------------------------------------------------------------------------------------------


                            int b = 0;
                            for (int i = 0; i < Counter; i++)
                            {


                                PdfPTable MainTable = new PdfPTable(4);
                                MainTable.WidthPercentage = 96;
                                MainTable.SpacingBefore = 10f;
                                MainTable.AddCell(header);
                                //MainTable.AddCell(cellEndRow1);
                                ////create Row1 -----------------------------------------------------------------------------------------------------------
                                PdfPTable Row1 = new PdfPTable(2);
                                Row1.SetWidths(new float[] { 3, 1 });
                                PdfPTable ItemRow1 = new PdfPTable(1);

                                PdfPCell cellEvent = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER, Padding = 6f };
                                cellEvent.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pEvent = new Paragraph();
                                if ((dtinfo.Rows[0]["EventId"].ToString() == "3288") || (dtinfo.Rows[0]["EventId"].ToString() == "3287"))
                                    pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString() + "(" + dtinfo.Rows[0]["EventDayName"].ToString() + ")", BoldtahomaFont));
                                else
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
                                if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false" || EventId != null)
                                {
                                    PdfPCell cellKharidar = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, PaddingBottom = 6f };
                                    cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    cellKharidar.AddElement(new Phrase(dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), BoldtahomaFont));
                                    cellKharidar.CellEvent = new MyEvent(dtinfo.Rows[0]["Mobile"].ToString(), BoldtahomaFont);
                                    cellKharidar.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                    ItemRow1.AddCell(cellKharidar);
                                }
                                else
                                {
                                    PdfPCell cellKharidar = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, PaddingBottom = 6f };
                                    cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    cellKharidar.AddElement(new Phrase(dtCustomers.Rows[i]["Name"].ToString() + " " + dtCustomers.Rows[i]["LastName"].ToString(), BoldtahomaFont));
                                    cellKharidar.CellEvent = new MyEvent(dtCustomers.Rows[i]["Mobile"].ToString(), BoldtahomaFont);
                                    cellKharidar.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                    ItemRow1.AddCell(cellKharidar);

                                }
                                PdfPCell CellRow1 = new PdfPCell(ItemRow1);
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
                                        Row1.AddCell(CellRow1);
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
                                        cellAlter.AddElement(new Paragraph(new Phrase("تصویر  ", tahomaFont)));
                                        Row1.AddCell(CellRow1);
                                        Row1.AddCell(cellAlter);


                                    }
                                }


                                PdfPCell cellEndRow1 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                cellEndRow1.Colspan = 4;
                                cellEndRow1.AddElement(Row1);
                                MainTable.AddCell(cellEndRow1);
                                //End Row1-----------------------------------------------------------------------------------------------------------------------------------------------







                                PdfPTable row2 = new PdfPTable(2);

                                row2.SetWidths(new float[] { 1, 3 });
                                row2.WidthPercentage = 100;
                                PdfPCell cellQRcode = new PdfPCell();
                                cellQRcode.HorizontalAlignment = 0;
                                cellQRcode.Border = 0;
                                string tracking = "";
                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true"))//برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                    tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                else
                                    tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");


                                /// old by jafari(dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (!bool.Parse(dtinfo.Rows[0]["IsGroupingPrint"].ToString()))  برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                //BarcodeQRCode barcodeQRCode = new BarcodeQRCode(((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (!bool.Parse(dtinfo.Rows[0]["IsGroupingPrint"].ToString())))?(i+1).ToString()+"_"+ dtinfoTicket.Rows[0]["TrackingCode"].ToString():dtinfoTicket.Rows[i]["TrackingCode"].ToString(), 1000, 1000, null);
                                //by abasaltiyan
                                //BarcodeQRCode barcodeQRCode = new BarcodeQRCode( ((Convert.ToBoolean(dtinfo.Rows[0]["IsForLessChair"])?"1":"0")+ dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-","") +((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1")? (dtinfo.Rows[0]["TicketId"].ToString()+(dtinfo.Rows[0]["IsGroupingPrint"].ToString()=="0"?("."+(i+1).ToString()):"" )):dtinfoTicket.Rows[i]["TicketChairId"].ToString())), 1000, 1000, null);

                                //


                                BarcodeQRCode barcodeQRCode = new BarcodeQRCode((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true") ? "1" : "0") + tracking + (
                                    ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
                                    (dtinfo.Rows[0]["TicketId"].ToString() + ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false") ? ("." + (i + 1).ToString()) : ""))
                                    : dtinfoTicket.Rows[i]["TicketChairId"].ToString())), 1000, 1000, null);



                                iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                codeQrImage.ScaleAbsolute(100, 100);
                                cellQRcode.AddElement(codeQrImage);
                                row2.AddCell(cellQRcode);

                                PdfPTable detailTicket = new PdfPTable(4);

                                // PdfPCell cellChair2 = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                //cellChair2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //cellChair2.Colspan = 4;
                                //Paragraph pchair = new Paragraph();
                                //pchair.Alignment = Element.ALIGN_TOP;
                                //cellChair2.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                //pchair.Add(new Phrase(" جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + " _ " + dtinfo.Rows[0]["BlockName"].ToString() + "                   ", BoldtahomaFont));
                                //if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "0") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))
                                //{
                                //    pchair.Add(new Phrase(" ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "                                  ", BoldtahomaFont));
                                //    pchair.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), BoldtahomaFont));
                                //}
                                //cellChair2.AddElement(pchair);
                                //detailTicket.AddCell(cellChair2);

                                PdfPCell cellfactor = new PdfPCell() { Border = 0, Padding = 6f };
                                cellfactor.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellfactor.Colspan = 4;
                                Paragraph pfactor = new Paragraph();
                                pfactor.Add(new Chunk(" شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "                   ", tahomaFont));
                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "0") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))
                                    pfactor.Add(new Phrase(" شماره  : " + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfoTicket.Rows[i]["TicketChairId"].ToString()) + "                 ", tahomaFont));

                                int countTicket = 0;

                                if ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false"))//چاپ تکی
                                    countTicket = 1;
                                else
                                    countTicket = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

                                pfactor.Add(new Phrase(" تعداد رزرو : " + countTicket, tahomaFont));

                                cellfactor.AddElement(pfactor);
                                detailTicket.AddCell(cellfactor);

                                PdfPCell cellPrice = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                cellPrice.Colspan = 4;
                                cellPrice.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                cellPrice.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pPrice = new Paragraph();
                                string ChairTypePrice = (dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ? dtinfoTicket.Rows[0]["ChairTypePrice"].ToString() : dtinfoTicket.Rows[i]["ChairTypePrice"].ToString();
                                pPrice.Add(new Chunk(" قیمت  : " + Int64.Parse(ChairTypePrice).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "      ", tahomaFont));
                                if (!bool.Parse(dtinfo.Rows[0]["HasTax"].ToString()))
                                    pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                else
                                    pPrice.Add(new Phrase(" قیمت کل با احتساب مالیات: " + Int64.Parse(dtinfo.Rows[0]["PriceWithTax"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                pPrice.Add(new Chunk("\n"));
                                pPrice.Add(new Chunk("\n"));
                                if (Int64.Parse(dtinfo.Rows[0]["Price"].ToString()) - Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()) != 0 && bool.Parse(dtinfo.Rows[0]["HasDiscont"].ToString()))//دارای تخفیف
                                {
                                    //Int64 discount = Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()) - Int64.Parse(dtinfo.Rows[0]["Price"].ToString());
                                    if (!bool.Parse(dtinfo.Rows[0]["HasTax"].ToString()))
                                        pPrice.Add(new Phrase(" " + "قیمت کل با تخفیف : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                    else
                                        pPrice.Add(new Phrase(" " + "قیمت کل با تخفیف و مالیات : " + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                }

                                cellPrice.AddElement(pPrice);

                                detailTicket.AddCell(cellPrice);

                                PdfPCell cellManager = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                cellManager.Colspan = 4;
                                cellManager.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                if (bool.Parse(dtinfo.Rows[0]["ShowManager"].ToString()))
                                {
                                    Paragraph pmanager = new Paragraph(new Phrase("تهیه کننده :" + dtinfo.Rows[0]["Manager"].ToString(), tahomaFont));
                                    cellManager.AddElement(pmanager);
                                }
                                else
                                {
                                    Paragraph pmanager = new Paragraph("", tahomaFont);
                                    cellManager.AddElement(pmanager);
                                }
                                detailTicket.AddCell(cellManager);


                                PdfPCell TicketInfo = new PdfPCell(detailTicket);
                                TicketInfo.Border = 0;
                                row2.AddCell(TicketInfo);
                                PdfPCell celltotal2 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                celltotal2.Colspan = 4;
                                celltotal2.AddElement(row2);
                                MainTable.AddCell(celltotal2);


                                PdfPTable tblBarcode = new PdfPTable(2);
                                tblBarcode.WidthPercentage = 100;
                                PdfPCell cellBarcode = new PdfPCell();
                                cellBarcode.Colspan = 2;
                                cellBarcode.Border = 0;
                                PdfContentByte cb = wri.DirectContent;
                                Barcode128 bc39 = new Barcode128();
                                bc39.Code = (((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true") ? "1" : "0") + tracking + (
                                  (dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") ?
                                  (dtinfo.Rows[0]["TicketId"].ToString() + ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false") ? ("." + (i + 1).ToString()) : ""))
                                  : dtinfoTicket.Rows[i]["TicketChairId"].ToString()));
                                bc39.Font = null;
                                iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;

                                barCodeImage.ScaleAbsolute(300, 300);
                                cellBarcode.AddElement(barCodeImage);
                                tblBarcode.AddCell(cellBarcode);
                                PdfPCell EndcellBarcode = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                EndcellBarcode.Colspan = 4;
                                EndcellBarcode.AddElement(tblBarcode);
                                MainTable.AddCell(EndcellBarcode);
                                ////----------------- Start Vehicle Info Table -----------------

                                //PdfPTable vehicleTable = new PdfPTable(1);
                                //vehicleTable.WidthPercentage = 100;

                                //PdfPCell cellVehicle = new PdfPCell();
                                //cellVehicle.Border = PdfPCell.NO_BORDER;
                                //cellVehicle.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //cellVehicle.BackgroundColor = new iTextSharp.text.BaseColor(230, 230, 230); // رنگ خاکستری روشن
                                //cellVehicle.Padding = 6f;

                                //Paragraph pVehicle = new Paragraph();
                                //pVehicle.Add(new Phrase("مشخصات خودرو: ", BoldtahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("نام خودرو: " + dtCustomers.Rows[i]["NameOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("شماره پلاک خودرو: " + dtCustomers.Rows[i]["NumberOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //object companyValue = dtCustomers.Rows[i]["CompanyOfCar"];
                                //string companyName = "";

                                //if (companyValue != DBNull.Value && !string.IsNullOrEmpty(companyValue.ToString()))
                                //{
                                //    companyName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.CompanyOfCar>(
                                //                    Convert.ToInt32(companyValue));
                                //}
                                //pVehicle.Add(new Phrase("شرکت ساخت: " + companyName, tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //object TypeOfCarValue = dtCustomers.Rows[i]["TypeOfCar"];
                                //string TypeOfCarName = "";

                                //if (TypeOfCarValue != DBNull.Value && !string.IsNullOrEmpty(TypeOfCarValue.ToString()))
                                //{
                                //    TypeOfCarName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.EnumTypeOfCar>(
                                //                    Convert.ToInt32(TypeOfCarValue));
                                //}
                                //pVehicle.Add(new Phrase("نوع خودرو: " + TypeOfCarName, tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("تیپ: " + dtCustomers.Rows[i]["TipOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("مدل ساخت: " + dtCustomers.Rows[i]["ModelOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //object TypeOfSokhtValue = dtCustomers.Rows[i]["TypeOfSokht"];
                                //string TypeOfSokhtName = "";

                                //if (TypeOfSokhtValue != DBNull.Value && !string.IsNullOrEmpty(TypeOfSokhtValue.ToString()))
                                //{
                                //    TypeOfSokhtName = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.TypeOfSokht>(
                                //                    Convert.ToInt32(TypeOfSokhtValue));
                                //}
                                //pVehicle.Add(new Phrase("نوع سوخت: " + TypeOfSokhtName, tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("رنگ: " + dtCustomers.Rows[i]["ColorOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //pVehicle.Add(new Phrase("قیمت پیشنهادی: " + dtCustomers.Rows[i]["PriceOfCar"].ToString(), tahomaFont));
                                //pVehicle.Add(new Chunk("\n"));
                                //cellVehicle.AddElement(pVehicle);
                                //vehicleTable.AddCell(cellVehicle);

                                //PdfPCell cellVehicleWrapper = new PdfPCell(vehicleTable);
                                //cellVehicleWrapper.Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER;
                                //cellVehicleWrapper.VerticalAlignment = Element.ALIGN_TOP;
                                //cellVehicleWrapper.HorizontalAlignment = Element.ALIGN_RIGHT;
                                //cellVehicleWrapper.Padding = 6f;
                                //cellVehicleWrapper.Colspan = 4;

                                //MainTable.AddCell(cellVehicleWrapper);
                                ////}
                                ////}
                                ////----------------- End Vehicle Info Table -----------------
                                //----------------- Start Vehicle Info Table -----------------

                                PdfPTable vehicleTable = new PdfPTable(1);
                                vehicleTable.WidthPercentage = 100;

                                PdfPCell cellVehicle = new PdfPCell();
                                cellVehicle.Border = PdfPCell.NO_BORDER;
                                cellVehicle.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                cellVehicle.BackgroundColor = new BaseColor(230, 230, 230);
                                cellVehicle.Padding = 6f;

                                Paragraph pVehicle = new Paragraph();
                                pVehicle.Add(new Phrase("مشخصات خودرو: ", BoldtahomaFont));
                                pVehicle.Add(new Chunk("\n"));

                                // حلقه داینامیک براساس ReservationSetting
                                foreach (DataRow settingRow in dtReservationSettings.Rows)
                                {
                                    string fieldName = settingRow["FieldName"].ToString();      // نام ستون دیتابیس
                                    string label = settingRow["UserShownText"].ToString();      // عنوان قابل نمایش

                                    object val = dtCustomers.Rows[i][fieldName];

                                    if (val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()))
                                        continue;

                                    string displayValue = val.ToString();

                                    // تبدیل مقادیر Enum
                                    if (fieldName == "CompanyOfCar")
                                    {
                                        displayValue = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.CompanyOfCar>(
                                            Convert.ToInt32(val));
                                    }
                                    else if (fieldName == "TypeOfCar")
                                    {
                                        displayValue = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.EnumTypeOfCar>(
                                            Convert.ToInt32(val));
                                    }
                                    else if (fieldName == "TypeOfSokht")
                                    {
                                        displayValue = Portal.EnumHelper.GetEnumDisplayName<Portal.EnumHelper.TypeOfSokht>(
                                            Convert.ToInt32(val));
                                    }

                                    // افزودن متن
                                    pVehicle.Add(new Phrase(label + ": " + displayValue, tahomaFont));
                                    pVehicle.Add(new Chunk("\n"));
                                }

                                cellVehicle.AddElement(pVehicle);
                                vehicleTable.AddCell(cellVehicle);

                                PdfPCell cellVehicleWrapper = new PdfPCell(vehicleTable);
                                cellVehicleWrapper.Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER;
                                cellVehicleWrapper.VerticalAlignment = Element.ALIGN_TOP;
                                cellVehicleWrapper.HorizontalAlignment = Element.ALIGN_RIGHT;
                                cellVehicleWrapper.Padding = 6f;
                                cellVehicleWrapper.Colspan = 4;

                                MainTable.AddCell(cellVehicleWrapper);

                                //----------------- End Vehicle Info Table -----------------


                                MainTable.AddCell(cellsfooter);

                                MainTable.AddCell(EndcellMap);


                                doc.Add(MainTable);
                                doc.NewPage();

                            }

                            doc.Close();
                            byte[] f = output.ToArray();
                            HttpContext.Current.Response.ClearContent();
                            HttpContext.Current.Response.ClearHeaders();
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=file.pdf");
                            HttpContext.Current.Response.BinaryWrite(f);
                            // HttpContext.Current.Response.End();
                            // HttpContext.Current.ApplicationInstance.CompleteRequest();
                            HttpContext.Current.Response.Flush();
                            HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                            //  HttpContext.Current.Response.Clear();
                        }
                    }


                }
            }
            //            {
            //    ...
            //    context.Response.End(); //always throws an exception

            //}
            catch (ThreadAbortException e)
            {
                //this is special for the Response.end exception
            }
            catch (Exception e)
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write(e.Message);
            }
            //catch (Exception ex)
            //{
            //}

        }

    }


}