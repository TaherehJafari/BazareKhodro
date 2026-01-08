using iTextSharp.text;
using iTextSharp.text.pdf;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.WinForms;
using System;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Web;

public partial class Default7 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
       // Document doc = new Document(PageSize.A4);
       // // Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
       // Response.ContentType = "application/pdf";
       // Response.AddHeader("content-disposition", "attachment;filename=hello.pdf");
       // Response.Cache.SetCacheability(HttpCacheability.NoCache);

       // PdfWriter.GetInstance(doc, Response.OutputStream);
       // string imagepath = Server.MapPath("IMG");
       // doc.Open();

       // doc.Add(new Paragraph());
       //// Image gif = Image.GetInstance(imagepath + "/asd.jpg");
       // //doc.Add(gif);

       // PdfPTable table1 = new PdfPTable(2);

       // table1.WidthPercentage = 90;

       // PdfPCell cell11 = new PdfPCell();

       // cell11.AddElement(new Paragraph("Receipt ID : " + 124325));

       // cell11.AddElement(new Paragraph("Date : " + "25-Feb-2013"));

       // cell11.AddElement(new Paragraph("Photo Status : " + "No"));

       // cell11.VerticalAlignment = Element.ALIGN_LEFT;

       // PdfPCell cell12 = new PdfPCell();

       // cell12.AddElement(new Paragraph("Transaction ID : " + 4544));

       // cell12.AddElement(new Paragraph("Expected Date Of Delivery : " + "25-Feb-2013"));

       // cell12.VerticalAlignment = Element.ALIGN_RIGHT;

       // table1.AddCell(cell11);

       // table1.AddCell(cell12);

       // PdfPTable table2 = new PdfPTable(3);



       // //One row added

       // PdfPCell cell21 = new PdfPCell();

       // cell21.AddElement(new Paragraph("Photo Type"));

       // PdfPCell cell22 = new PdfPCell();

       // cell22.AddElement(new Paragraph("No. of Copies"));

       // PdfPCell cell23 = new PdfPCell();

       // cell23.AddElement(new Paragraph("Amount"));

       // table2.AddCell(cell21);

       // table2.AddCell(cell22);

       // table2.AddCell(cell23);



       // //New Row Added

       // PdfPCell cell31 = new PdfPCell();

       // cell31.AddElement(new Paragraph("type"));

       // cell31.FixedHeight = 300.0f;

       // PdfPCell cell32 = new PdfPCell();

       // cell32.AddElement(new Paragraph(5));

       // cell32.FixedHeight = 300.0f;

       // PdfPCell cell33 = new PdfPCell();

       // cell33.AddElement(new Paragraph("20.00 *   noOfCopy  = " + (20 * Convert.ToInt32(5)) + ".00"));

       // cell33.FixedHeight = 300.0f;



       // table2.AddCell(cell31);

       // table2.AddCell(cell32);

       // table2.AddCell(cell33);



       // PdfPCell cell2A = new PdfPCell(table2);

       // cell2A.Colspan = 2;

       // table1.AddCell(cell2A);

       // PdfPCell cell41 = new PdfPCell();

       // cell41.AddElement(new Paragraph("Name : " + "fdfgdg"));

       // cell41.AddElement(new Paragraph("Advance : " + "245"));

       // cell11.VerticalAlignment = Element.ALIGN_LEFT;

       // PdfPCell cell42 = new PdfPCell();

       // cell42.AddElement(new Paragraph("Customer ID : " + 34345));

       // cell42.AddElement(new Paragraph("Balance : " + 20545));

       // cell42.VerticalAlignment = Element.ALIGN_RIGHT;

       // table1.AddCell(cell41);

       // table1.AddCell(cell42);
       // doc.Add(table1);

       // doc.Close();


       // //pdfDoc.Open();
       // //htmlparser.Parse(sr);
       // //pdfDoc.Close();
       // Response.Write(doc);
       // Response.End();
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        
    }
    public static string GetDomain()
    {
        return (HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority));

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
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            int Id = 176; //Convert.ToInt32(context.Request.QueryString["i"]);
            string g = "aacefc41-f416-49e5-b94c-4ceb4e9d81b7";// context.Request.QueryString["g"];
            string EventId = null; //context.Request.QueryString["EventId"];
            DataSet datasetinfo = null;
            dot evt = new dot();
            if ((g != null) || (EventId != null))
            {

                if (EventId != null)
                    datasetinfo = Portal.ConcertTicket.SelectforDownloadDemo(Int32.Parse(EventId));
                else
                    datasetinfo = Portal.ConcertTicket.SelectforDownload(Id, Function.GetIntegerValue(HttpContext.Current.Session["Admin"]), g);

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
                        Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

                    float urx = iTextSharp.text.Utilities.MillimetersToPoints(80);
                    var pgSize = new iTextSharp.text.Rectangle(urx, 250f);
                   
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


                        PdfPCell CellRow1 = new PdfPCell(ItemRow1);
                        CellRow1.Border = 0;
                        CellRow1.Colspan = 2;
                        Row1.AddCell(CellRow1);
                       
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
                        //context.Response.End();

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




        var doc2 = Patagames.Pdf.Net.PdfDocument.Load(System.Web.HttpContext.Current.Server.MapPath("/Upload/FileUpload/Employee-4.pdf"));
        var printDoc = new PdfPrintDocument(doc2);
        PrintController printController = new StandardPrintController();
        printDoc.PrintController = printController;
        printDoc.Print();
    }
}