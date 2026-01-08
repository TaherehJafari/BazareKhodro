<%@ WebHandler Language="C#" Class="ShowTicketMiniDirectPrint" %>

using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;



public class ShowTicketMiniDirectPrint : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
                dot evt = new dot();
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
                        //int Counter = 0;
                        //if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                        //    Counter = dtinfoTicket.Rows.Count;
                        //else
                        //    Counter = 1;
                        int Counter = 0;
                        if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")//باانتخاب صندلی
                            Counter = dtinfoTicket.Rows.Count;
                        else if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1"))//بدون انتخاب صندلی و چاپ به صورت گروهی
                            Counter = 1;
                        else
                            Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

                        float urx = iTextSharp.text.Utilities.MillimetersToPoints(80);
                        var pgSize = new iTextSharp.text.Rectangle(urx, 250f);
                        // Document doc = new Document(PageSize.A6);
                        //doc.SetMargins(0f, 0f, 0f, 0f);
                        FileStream stream = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/FileUpload/TicketFile.pdf"), FileMode.Create);
                        Document doc = new Document(new iTextSharp.text.Rectangle(200f, 800f), 0f, 0f, 0f, 15f);

                        string filePath = System.Web.HttpContext.Current.Server.MapPath("/Upload/FileUpload/");
                        RoundRectangle rr = new RoundRectangle();

                        rr.radious = 4;
                        using (MemoryStream output = new MemoryStream())
                        {
                            PdfWriter wri = PdfWriter.GetInstance(doc, output);
                            doc.Open();
                            var fontPath = GetDomain() + "/Themes/Public/Fonts/Tahoma.ttf";
                            var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                            var tahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var tahomaFontDescript = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                            var BoldtahomaFont = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                            var BoldtahomaFont2 = new iTextSharp.text.Font(baseFont, 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                            iTextSharp.text.Image jpgcalendar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/calendar.png");
                            iTextSharp.text.Image jpgTime = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/Time.png");
                            iTextSharp.text.Image jpggps = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/gps.png");




                            //create Row1 -----------------------------------------------------------------------------------------------------------
                            PdfPTable Row1 = new PdfPTable(2);
                            Row1.SetWidths(new float[] { 3, 1 });
                            PdfPTable ItemRow1 = new PdfPTable(1);
                            if (dtinfo.Rows[0]["PlaceName"].ToString() != dtinfo.Rows[0]["HallName"].ToString())
                            {
                                PdfPCell cellhall = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER };
                                cellhall.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                Paragraph pHallParent = new Paragraph();
                                pHallParent.Add(new Phrase(dtinfo.Rows[0]["PlaceName"].ToString(), BoldtahomaFont));
                                cellhall.AddElement(pHallParent);
                                ItemRow1.AddCell(cellhall);
                            }
                            PdfPCell cellEvent = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER };
                            cellEvent.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            Paragraph pEvent = new Paragraph();
                            //if ((dtinfo.Rows[0]["EventId"].ToString()=="3288")||(dtinfo.Rows[0]["EventId"].ToString()=="3287"))
                            if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1262") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
                                pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString() + "(" + dtinfo.Rows[0]["EventDayName"].ToString() + ")", BoldtahomaFont2));
                            else
                                pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString(), BoldtahomaFont));

                            // pEvent.Add(new Phrase( "عنوان برنامه :" +dtinfo.Rows[0]["EventName"].ToString()+"("+dtinfo.Rows[0]["EventDayName"].ToString()+")", BoldtahomaFont));
                            cellEvent.AddElement(pEvent);
                            ItemRow1.AddCell(cellEvent);

                            PdfPCell cellgps = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
                            cellgps.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpggps.ScaleAbsolute(12f, 12f);
                            jpggps.Alignment = 0;
                            Paragraph pgps = new Paragraph();
                            pgps.Add(new Chunk(jpggps, 0, 0, true));
                            pgps.Add(new Phrase(dtinfo.Rows[0]["HallName"].ToString(), tahomaFont));
                            cellgps.AddElement(pgps);
                            ItemRow1.AddCell(cellgps);

                            PdfPCell cellcalendar = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
                            cellcalendar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgcalendar.ScaleAbsolute(12f, 12f);
                            jpgcalendar.Alignment = 0;
                            Paragraph pdate = new Paragraph();
                            pdate.Add(new Chunk(jpgcalendar, 0, 0, true));
                            pdate.Add(new Phrase(Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false), tahomaFont));
                            cellcalendar.AddElement(pdate);
                            ItemRow1.AddCell(cellcalendar);

                            //add Time
                            PdfPCell cellTime = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
                            cellTime.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            jpgTime.ScaleAbsolute(12f, 12f);
                            jpgTime.Alignment = 0;
                            Paragraph pTime = new Paragraph();
                            pTime.Add(new Chunk(jpgTime, 0, 0, true));
                            pTime.Add(new Phrase(dtinfo.Rows[0]["EventDayStartTime"].ToString(), tahomaFont));
                            cellTime.AddElement(pTime);
                            ItemRow1.AddCell(cellTime);

                            //add gps



                            //PdfPCell celladdress = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0, PaddingBottom =2f };
                            //celladdress.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            //celladdress.HorizontalAlignment = 2;
                            //celladdress.AddElement(new Phrase(dtinfo.Rows[0]["Address"].ToString(), tahomaFont));
                            //ItemRow1.AddCell(celladdress);

                            //PdfPCell cellKharidar = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, PaddingBottom = 2f };
                            //cellKharidar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            //cellKharidar.AddElement(new Phrase(dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), BoldtahomaFont));
                            //cellKharidar.CellEvent = new MyEvent(dtinfo.Rows[0]["Mobile"].ToString(), BoldtahomaFont);
                            //cellKharidar.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                            //ItemRow1.AddCell(cellKharidar);

                            PdfPCell CellRow1 = new PdfPCell(ItemRow1);
                            CellRow1.Border = 0;
                            //CellRow1.Padding = 2f;
                            // if (dtinfo.Rows[0]["ConcertImage"].ToString().Length == 0)
                            //{
                            CellRow1.Colspan = 2;
                            Row1.AddCell(CellRow1);
                            //}
                            //else
                            //{

                            //    iTextSharp.text.Image imgNavazandeh = null;

                            //    if (dtinfo.Rows[0]["ConcertImage"].ToString().Length > 0)
                            //        try
                            //        {
                            //            using (FileStream fs = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/Image/small/" + dtinfo.Rows[0]["ConcertImage"].ToString()), FileMode.Open))
                            //            {

                            //                imgNavazandeh = iTextSharp.text.Image.GetInstance(System.Drawing.Image.FromStream(fs), Getextension(System.IO.Path.GetExtension(dtinfo.Rows[0]["ConcertImage"].ToString())));


                            //            }


                            //        }
                            //        catch
                            //        {
                            //            imgNavazandeh = null;
                            //        }
                            //    if (imgNavazandeh != null)
                            //    {
                            //        Row1.AddCell(CellRow1);
                            //        imgNavazandeh.ScaleAbsolute(134f, 134f);
                            //        PdfPCell imageCellNavazandeh = new PdfPCell(imgNavazandeh);
                            //        PdfPCell cellPicNavazandeh = new PdfPCell(imageCellNavazandeh);
                            //        cellPicNavazandeh.HorizontalAlignment = Element.ALIGN_RIGHT;
                            //        cellPicNavazandeh.VerticalAlignment = Element.ALIGN_MIDDLE;
                            //        cellPicNavazandeh.Border = 0;
                            //        Row1.AddCell(cellPicNavazandeh);
                            //    }
                            //    else
                            //    {
                            //        PdfPCell cellAlter = new PdfPCell();
                            //        cellAlter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            //        cellAlter.AddElement(new Paragraph(new Phrase("تصویر کنسرت ", tahomaFont)));
                            //        Row1.AddCell(CellRow1);
                            //        Row1.AddCell(cellAlter);


                            //    }
                            //}




                            //End Row1-----------------------------------------------------------------------------------------------------------------------------------------------


                            //Create Footer ---------------------------------------------------------------------------------------------------------------------------
                            //string footer = dtinfo.Rows[0]["TicketFooter"].ToString();
                            //PdfPTable tblfooter = new PdfPTable(2);
                            //tblfooter.WidthPercentage = 100;
                            //PdfPCell cellfooter = new PdfPCell();
                            //cellfooter.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            //cellfooter.Colspan = 2;
                            //cellfooter.Border = 0;
                            //Paragraph pFooter = new Paragraph();
                            //pFooter.Add(new Phrase(footer, tahomaFontDescript));
                            //cellfooter.AddElement(pFooter);
                            //tblfooter.AddCell(cellfooter);

                            //PdfPCell cellsfooter = new PdfPCell() { Border = PdfPCell.BOX, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                            //cellsfooter.Colspan = 4;
                            //cellfooter.BorderWidthBottom = PdfPCell.NO_BORDER;
                            //cellsfooter.AddElement(tblfooter);

                            //End Create Footer ---------------------------------------------------------------------------------------------------------------------------



                            for (int i = 0; i < Counter; i++)
                            {
                                PdfPCell cellEndRow1 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER | PdfPCell.BOTTOM_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2 };
                                cellEndRow1.Colspan = 4;
                                cellEndRow1.AddElement(Row1);



                                PdfPTable MainTable = new PdfPTable(4);
                                MainTable.WidthPercentage = 96;
                                MainTable.DefaultCell.VerticalAlignment = Element.ALIGN_TOP;

                                PdfPTable ItemRow11 = new PdfPTable(1);
                                PdfPCell cellTime2 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
                                cellTime2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

                                Paragraph pFactor = new Paragraph();
                                pFactor.Add(new Phrase(" شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString(), BoldtahomaFont));
                                cellTime2.AddElement(pFactor);

                                Paragraph pKharidar = new Paragraph(new Phrase("نام خریدار :" + dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), tahomaFont));
                                cellTime2.AddElement(pKharidar);


                                Paragraph pTime2 = new Paragraph();
                                pTime2.Add(new Phrase(" جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + " _ " + dtinfo.Rows[0]["BlockName"].ToString() + "                   ", tahomaFont));
                                cellTime2.AddElement(pTime2);

                                Paragraph pTime3 = new Paragraph();
                                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                {
                                    pTime3.Add(new Chunk(" ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "                                  ", tahomaFont));
                                    pTime3.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), tahomaFont));
                                    cellTime2.AddElement(pTime3);
                                }


                                ItemRow11.AddCell(cellTime2);
                                cellEndRow1.AddElement(ItemRow11);
                                MainTable.AddCell(cellEndRow1);

                                //row2.SetWidths(new float[] { 1, 3 });
                                //row2.WidthPercentage = 100;
                                //PdfPCell cellQRcode = new PdfPCell();
                                //cellQRcode.HorizontalAlignment = 0;
                                //cellQRcode.Border = 0;
                                //BarcodeQRCode barcodeQRCode = new BarcodeQRCode(dtinfoTicket.Rows[i]["TrackingCode"].ToString(), 1000, 1000, null);
                                //iTextSharp.text.Image codeQrImage = barcodeQRCode.GetImage();
                                //codeQrImage.ScaleAbsolute(100, 100);
                                //cellQRcode.AddElement(codeQrImage);
                                //row2.AddCell(cellQRcode);



                                //PdfPCell cellfactor = new PdfPCell() { Border = 0, Padding = 6f };
                                //cellfactor.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //cellfactor.Colspan = 4;
                                //Paragraph pfactor = new Paragraph();
                                //pfactor.Add(new Chunk(" شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString() + "                   ", tahomaFont));
                                //if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
                                //    pfactor.Add(new Phrase(" شماره بلیت : " + dtinfoTicket.Rows[i]["TicketChairId"].ToString() + "                 ", tahomaFont));
                                //pfactor.Add(new Phrase(" تعداد بلیت : " + dtinfo.Rows[0]["ChairCount"].ToString(), tahomaFont));
                                //cellfactor.AddElement(pfactor);
                                //detailTicket.AddCell(cellfactor);

                                //PdfPCell cellPrice = new PdfPCell() { CellEvent = rr, Border = PdfPCell.NO_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 1, Padding = 6f };
                                //cellPrice.Colspan = 4;
                                //cellPrice.BackgroundColor = new iTextSharp.text.BaseColor(204, 204, 204);
                                //cellPrice.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //Paragraph pPrice = new Paragraph();
                                //pPrice.Add(new Chunk(" قیمت بلیت : " + Int64.Parse(dtinfoTicket.Rows[i]["ChairTypePrice"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + "                                    ", tahomaFont));
                                //pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
                                //cellPrice.AddElement(pPrice);

                                //detailTicket.AddCell(cellPrice);

                                //PdfPCell cellManager = new PdfPCell() { Border = 0, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = PdfPCell.ALIGN_RIGHT, Padding = 6f };
                                //cellManager.Colspan = 4;
                                //cellManager.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                //Paragraph pmanager = new Paragraph(new Phrase("تهیه کننده :" + dtinfo.Rows[0]["Manager"].ToString(), tahomaFont));
                                //cellManager.AddElement(pmanager);
                                //detailTicket.AddCell(cellManager);




                                //PdfPCell TicketInfo = new PdfPCell(detailTicket);
                                //TicketInfo.Border = 0;
                                //row2.AddCell(TicketInfo);
                                //PdfPCell celltotal2 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Padding = 6f };
                                //celltotal2.Colspan = 4;
                                //celltotal2.AddElement(row2);
                                //MainTable.AddCell(celltotal2);


                                PdfPTable tblBarcode = new PdfPTable(1);
                                tblBarcode.WidthPercentage = 90;
                                PdfPCell cellBarcode = new PdfPCell();
                                cellBarcode.Border = 0;
                                PdfContentByte cb = wri.DirectContent;
                                Barcode128 bc39 = new Barcode128();
                                string tracking = "";
                                if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) //برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
                                    tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
                                else
                                    tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");


                                bc39.Code = ((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ? "1" : "0") + tracking + (
                               ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
                               (dtinfo.Rows[0]["TicketId"].ToString() + (((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false")) ? ("." + (i + 1).ToString()) : ""))
                               : dtinfoTicket.Rows[i]["TicketChairId"].ToString()));



                                bc39.Font = null;
                                iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
                                barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
                                barCodeImage.ScaleAbsolute(100, 100);
                                cellBarcode.AddElement(barCodeImage);
                                tblBarcode.AddCell(cellBarcode);

                                PdfPCell EndcellBarcode = new PdfPCell() { };
                                EndcellBarcode.CellEvent = evt;
                                EndcellBarcode.Colspan = 4;
                                EndcellBarcode.AddElement(tblBarcode);
                                MainTable.AddCell(EndcellBarcode);



                                //MainTable.AddCell(cellsfooter);




                                doc.Add(MainTable);
                                doc.NewPage();

                            }

                            doc.Close();

                            byte[] bytes = output.ToArray();
                            //output.Close();
                            //byte[] bytes = memoryStream.ToArray();
                            System.IO.File.WriteAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Upload/FileUpload/") + DateTime.Now.ToString("ddMMyyyyHHss") + ".pdf", bytes);
                            output.Close();
                            //context.Response.Clear();
                            //context.Response.ContentType = "application/pdf";
                            //context.Response.AppendHeader("Content-Disposition", "attachment; filename=foo.pdf");
                            //context.Response.TransmitFile(filePath);
                            context.Response.End();

                            // context.Response.Clear();
                            // context.Response.ContentType = "application/pdf";
                            // context.Response.AddHeader("Content-Disposition", "attachment; filename=Ticket.pdf");
                            // context.Response.Buffer = true;
                            // context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                            // context.Response.TransmitFile(filePath);
                            //// context.Response.BinaryWrite(bytes);
                            // context.Response.End();
                            // context.Response.Close();
                            //byte[] f = output.ToArray();
                            //context.Response.ClearContent();
                            //context.Response.ClearHeaders();
                            //context.Response.ContentType = "application/pdf";
                            //context.Response.AddHeader("content-disposition", "attachment;filename=file.pdf");
                            //context.Response.BinaryWrite(bytes);
                            //context.Response.End();
                            //context.Response.Flush();
                            //context.Response.Clear();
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