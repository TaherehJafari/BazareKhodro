using EvoPdf;
using farhaniPersianDate;
using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;


public class Helper
{
    public static bool SendSMSToAdmin(string Text1)
    {
        try
        {
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
            DataTable dt = SettingsPost.SelectRow(1);
            DataTable dtAdminmob = Portal.User.SelectAll(null, null, new object[] { "IsSysAdmin", 1 });//store user_list dar db taqyeer karde

            DataView view = new DataView(dtAdminmob);
            DataTable dtAdmin = view.ToTable(true, "Mobile");
            if (dtAdmin.Rows.Count>0)
            {
                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();


                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], dtAdmin.Rows[0]["Mobile"].ToString());
                    _NameValueCollection.Add(Array[4], getText(Text1));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    if (result != string.Empty)
                        return true;
                    else
                        return false;
                    //------ثبت ارسال در دیتابیس
                    //DataRow Dr_Save = Send.InsertRow(null, getText(Text1), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1);
                    //if (Dr_Save != null)
                    //{
                    //    if (Convert.ToBoolean(Dr_Save[0]))
                    //    {
                    //        //int sendId = Convert.ToInt32(Dr_Save[2]);
                    //        //StringBuilder _Sb = new StringBuilder();
                    //        //_Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                    //        //Send.InsertUser(_Sb.ToString(), sendId, 5);
                    //    }
                    //}
                }
                else
                    return false;
            }
            else
                return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public static bool SendSMS(string Text1, string userMob)
    {
        try
        {
            DataTable dt = SettingsPost.SelectRow(1);
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

            if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
            {
                string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                NameValueCollection _NameValueCollection = new NameValueCollection();
                for (int i = 0; i < userMob.Split(',').Length; i++)
                {
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], userMob.Split(',')[i]);
                    _NameValueCollection.Add(Array[4], getText(Text1));

                    System.Net.WebClient _CLIENT = new System.Net.WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    if (result.StartsWith("-"))
                        return false;
                }
                return true;
            }
            else
                return false;

        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public static string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    public static string getText2(string html)
    {
        Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }

    public static int CheckTime(DateTime date, string time)//به زودی
    {
        int result = 0;
        DateTime dt11AM = new DateTime(date.Year, date.Month, date.Day, Int32.Parse(time.Substring(0, 2)), Int32.Parse(time.Substring(3, 2)), 0);
        string currentTime = DateTime.Now.ToString("HH:mm:ss");

        result = DateTime.Compare(dt11AM, DateTime.Now);
        return result;
    }

    public static bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    {
        string Subj = MailSubject;
        SmtpClient smtp = new SmtpClient();
        MailMessage mal = new MailMessage();

        mal.To.Add(ToMailAddress);
        mal.Subject = MailSubject;
        mal.SubjectEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;
        mal.From = new MailAddress(MailAddressName, MailSubject);
        mal.BodyEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;

        mal.Body = Body;
        mal.Headers.Add("X-Subscribe-Email", MailAddressName);
        mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
        mal.Headers.Add("Errors-To", MailAddressName);
        mal.Headers.Add("List-Owner", MailAddressName);
        // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
        //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
        mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

        mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
        mal.Priority = MailPriority.High;

        smtp.UseDefaultCredentials = false;
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        System.Net.NetworkCredential net = new System.Net.NetworkCredential(MailAddressName, MailPassword);
        smtp.Credentials = net;
        smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

        if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
        {
            smtp.Port = 587;
            smtp.EnableSsl = true;
        }
        else
        {
            if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
            {
                try
                {
                    smtp.EnableSsl = true;
                    smtp.Port = 587;
                }
                catch { }
            }
            else
            {
                try
                {
                    smtp.EnableSsl = false;
                    smtp.Port = 25;

                }
                catch { }
            }
        }

        try
        {
            smtp.Send(mal);
            return true;
        }
        catch (SmtpException ex)
        {
            return false;
        }
    }

    public static String GetFarsiDate(string d, Boolean shortdate, Boolean dayAndMonth, Boolean Month = false, Boolean Day = false, Boolean Year = false, Boolean iMonth = false)
    {
        try
        {
            DateTime date = DateTime.Parse(d);
            cDate farsi = new cDate();
            if (dayAndMonth)
                farsi.displyFormat = "dd;MM";
            else
                farsi.displyFormat = "dn;dd;MM;yy";
            if (Month)
                farsi.displyFormat = "MM";
            if (Day)
                farsi.displyFormat = "dd";
            if (Year)
                farsi.displyFormat = "yy";
            if (iMonth)
                farsi.displyFormat = "mm";
            string ddd = farsi.getPersianDate(date);
            return farsi.getPersianDate(date);
        }
        catch
        {
            return "";
        }
    }

    //public static String GetFarsiDateItem(string d, Boolean shortdate, Boolean dayAndMonth, Boolean Month = false, Boolean Day = false, Boolean Year = false)
    //{
    //    try
    //    {
    //        DateTime date = DateTime.Parse(d);
    //        cDate farsi = new cDate();
    //        if (dayAndMonth)
    //            farsi.displyFormat = "dd;MM";
    //        else
    //            farsi.displyFormat = "dn;dd;MM;yy";
    //        if (Month)
    //            farsi.displyFormat = "MM";
    //        if (Day)
    //            farsi.displyFormat = "dd";
    //        if (Year)
    //            farsi.displyFormat = "yy";
    //        return farsi.fulDate();
    //    }
    //    catch
    //    {
    //        return "";
    //    }
    //}


    /// <summary>
    /// متدی برای تبدیل تاریخ میلادی به شمسی با ورودی آبجکت وخروجی رشته 
    /// </summary>
    public static String GetFarsiDate(object _date, Boolean shortdate)
    {

        if (_date == null || _date == string.Empty) throw new ArgumentNullException("_date");
        DateTime date = DateTime.Parse(_date.ToString());
        if (date == DateTime.MinValue) return null;
        if (shortdate)
        {
            cDate farsi = new cDate();
            farsi.displyFormat = "YY;/;mm;/;dd";
            return farsi.fulDate(farsi.getPersianDate(date));
        }
        else
        {
            cDate farsi = new cDate();
            farsi.displyFormat = "dn;dd;MM;yy";
            return farsi.getPersianDate(date);
        }
    }

   
    public static string GetDomain()
    {
        return (HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority));
    }

    public static void ConvertToPdf(Control controlToPdf, string[] cssAddress, string StyleBody =null)
    {
        StringBuilder sb = new StringBuilder();
        StringWriter tw = new StringWriter(sb);
        HtmlTextWriter hw = new HtmlTextWriter(tw);
        controlToPdf.RenderControl(hw);
        var htmlString = sb.ToString();
        string htmlString0 = "<html><head><meta charset='utf-8'>";

        foreach (var item in cssAddress)
        {
            htmlString0 += string.Format("<link rel='stylesheet'  href='{0}'>", item);
        }

        htmlString0 += "</head><body >" + htmlString + "</body></html>";


        // Create a HTML to PDF converter object with default settings
        HtmlToPdfConverter htmlToPdfConverter = new HtmlToPdfConverter();

        // Set license key received after purchase to use the converter in licensed mode
        // Leave it not set to use the converter in demo mode
        htmlToPdfConverter.LicenseKey = "gA4eDxofD2YCeE5dSlVwHR8eGA8YARsPHB4BHh0BFhYWFg8e";

        // Set HTML Viewer width in pixels which is the equivalent in converter of the browser window width
      //  htmlToPdfConverter.HtmlViewerWidth = 1024;
        htmlToPdfConverter.MediaType = "print";

        htmlToPdfConverter.PdfDocumentOptions.JpegCompressionLevel = 50;
        htmlToPdfConverter.TriggeringMode = TriggeringMode.ConversionDelay;
        htmlToPdfConverter.ConversionDelay =0;

        // Set images scaling before rendering to PDF
        // This option enables the converter to scale the images used in HTML down to their display size in HTML before rendering them in PDF. 
        // This can lead to smaller memory consumption during conversion and to a smaller PDF document size but the images quality in PDF can be lower
        htmlToPdfConverter.PdfDocumentOptions.ImagesScalingEnabled = true;


        //htmlToPdfConverter.ConversionDelay = 0;
        htmlToPdfConverter.PdfDocumentOptions.EmbedFonts = false;
        //htmlToPdfConverter.PdfDocumentOptions.CompressCrossReference = true;
        //htmlToPdfConverter.PdfDocumentOptions.PdfCompressionLevel = PdfCompressionLevel.Normal;
        // Set HTML viewer height in pixels to convert the top part of a HTML page 
        // Leave it not set to convert the entire HTML


        // Set PDF page size which can be a predefined size like A4 or a custom size in points 
        // Leave it not set to have a default A4 PDF page
        htmlToPdfConverter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;

        // Set PDF page orientation to Portrait or Landscape
        // Leave it not set to have a default Portrait orientation for PDF page
        //htmlToPdfConverter.PdfDocumentOptions.PdfPageOrientation = SelectedPdfPageOrientation();

        // Set the maximum time in seconds to wait for HTML page to be loaded 
        // Leave it not set for a default 60 seconds maximum wait time
        htmlToPdfConverter.NavigationTimeout = 60;
       
        // Set an adddional delay in seconds to wait for JavaScript or AJAX calls after page load completed
        // Set this property to 0 if you don't need to wait for such asynchcronous operations to finish
        //if (conversionDelayTextBox.Text.Length > 0)
        //    htmlToPdfConverter.ConversionDelay = int.Parse(conversionDelayTextBox.Text);

        // The buffer to receive the generated PDF document
        byte[] outPdfBuffer = null;

        //if (convertUrlRadioButton.Checked)
        //{
        //    string url = urlTextBox.Text;

        //    // Convert the HTML page given by an URL to a PDF document in a memory buffer
        //    outPdfBuffer = htmlToPdfConverter.ConvertUrl(url);
        //}
        //else
        //{

        string baseUrl = GetDomain();

        // Convert a HTML string with a base URL to a PDF document in a memory buffer
        outPdfBuffer = htmlToPdfConverter.ConvertHtml(htmlString0, GetDomain());
        // }

        // Send the PDF as response to browser

        // Set response content type
        var response = HttpContext.Current.Response;

      


        response.AddHeader("Content-Type", "application/pdf");

        // Instruct the browser to open the PDF file as an attachment or inline
        response.AddHeader("Content-Disposition", String.Format("{0}; filename=={1}; size={2}",
           "attachment", (DateTime.Now.Ticks + ".pdf"), outPdfBuffer.Length.ToString()));

        //response.BufferOutput = true;
        // Write the PDF document buffer to HTTP response
        response.BinaryWrite(outPdfBuffer);
        
        // End the HTTP response and stop the current page processing
        response.End();



        //using (FileStream os = new FileStream(HttpContext.Current.Server.MapPath("~/Upload"), FileMode.Create))
        //{

        //    os.Write(outPdfBuffer, 0, outPdfBuffer.Length);
        //    os.Close();
        //}

    }

    public static DataTable LINQToDataTable<T>(IEnumerable<T> varlist)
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
    public static DataTable ToDataTable<T>(List<T> items)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        //Get all the properties
        PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (PropertyInfo prop in Props)
        {
            //Setting column names as Property names
            dataTable.Columns.Add(prop.Name);
        }

        foreach (T item in items)
        {
            var values = new object[Props.Length];

            for (int i = 0; i < Props.Length; i++)
            {
                //inserting property values to datatable rows
                values[i] = Props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }

        //put a breakpoint here and check datatable

        return dataTable;

    }
    public static void ExportGridToExcel(GridView grvReport)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ClearContent();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Charset = "";
        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
        HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
        grvReport.GridLines = GridLines.Both;
        grvReport.HeaderStyle.Font.Bold = true;
        grvReport.RenderControl(htmltextwrtter);
        HttpContext.Current.Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
               "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

        HttpContext.Current.Response.Write(strwritter.ToString());
        HttpContext.Current.Response.End();
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    public static string Encode(string encodeMe)
    {
        byte[] encoded = System.Text.Encoding.UTF8.GetBytes(encodeMe);
        return Convert.ToBase64String(encoded);
    }
    public static string Decode(string decodeMe)
    {
        byte[] encoded = Convert.FromBase64String(decodeMe);
        return System.Text.Encoding.UTF8.GetString(encoded);
    }
    public static string getCountryCode(string CountryName)
    {
        var dictionary = new Dictionary<string, string>();

        dictionary.Add("AC", "+247");
        dictionary.Add("AD", "+376");
        dictionary.Add("AE", "+971");
        dictionary.Add("AF", "+93");
        dictionary.Add("AG", "+1-268");
        dictionary.Add("AI", "+1-264");
        dictionary.Add("AL", "+355");
        dictionary.Add("AM", "+374");
        dictionary.Add("AN", "+599");
        dictionary.Add("AO", "+244");
        dictionary.Add("AR", "+54");
        dictionary.Add("AS", "+1-684");
        dictionary.Add("AT", "+43");
        dictionary.Add("AU", "+61");
        dictionary.Add("AW", "+297");
        dictionary.Add("AX", "+358-18");
        dictionary.Add("AZ", "+994"); // or +374-97
        dictionary.Add("BA", "+387");
        dictionary.Add("BB", "+1-246");
        dictionary.Add("BD", "+880");
        dictionary.Add("BE", "+32");
        dictionary.Add("BF", "+226");
        dictionary.Add("BG", "+359");
        dictionary.Add("BH", "+973");
        dictionary.Add("BI", "+257");
        dictionary.Add("BJ", "+229");
        dictionary.Add("BM", "+1-441");
        dictionary.Add("BN", "+673");
        dictionary.Add("BO", "+591");
        dictionary.Add("BR", "+55");
        dictionary.Add("BS", "+1-242");
        dictionary.Add("BT", "+975");
        dictionary.Add("BW", "+267");
        dictionary.Add("BY", "+375");
        dictionary.Add("BZ", "+501");
        dictionary.Add("CA", "+1");
        dictionary.Add("CC", "+61");
        dictionary.Add("CD", "+243");
        dictionary.Add("CF", "+236");
        dictionary.Add("CG", "+242");
        dictionary.Add("CH", "+41");
        dictionary.Add("CI", "+225");
        dictionary.Add("CK", "+682");
        dictionary.Add("CL", "+56");
        dictionary.Add("CM", "+237");
        dictionary.Add("CN", "+86");
        dictionary.Add("CO", "+57");
        dictionary.Add("CR", "+506");
        dictionary.Add("CS", "+381");
        dictionary.Add("CU", "+53");
        dictionary.Add("CV", "+238");
        dictionary.Add("CX", "+61");
        dictionary.Add("CY", "+357"); // or +90-392
        dictionary.Add("CZ", "+420");
        dictionary.Add("DE", "+49");
        dictionary.Add("DJ", "+253");
        dictionary.Add("DK", "+45");
        dictionary.Add("DM", "+1-767");
        dictionary.Add("DO", "+1-809"); // and 1-829?
        dictionary.Add("DZ", "+213");
        dictionary.Add("EC", "+593");
        dictionary.Add("EE", "+372");
        dictionary.Add("EG", "+20");
        dictionary.Add("EH", "+212");
        dictionary.Add("ER", "+291");
        dictionary.Add("ES", "+34");
        dictionary.Add("ET", "+251");
        dictionary.Add("FI", "+358");
        dictionary.Add("FJ", "+679");
        dictionary.Add("FK", "+500");
        dictionary.Add("FM", "+691");
        dictionary.Add("FO", "+298");
        dictionary.Add("FR", "+33");
        dictionary.Add("GA", "+241");
        dictionary.Add("GB", "+44");
        dictionary.Add("GD", "+1-473");
        dictionary.Add("GE", "+995");
        dictionary.Add("GF", "+594");
        dictionary.Add("GG", "+44");
        dictionary.Add("GH", "+233");
        dictionary.Add("GI", "+350");
        dictionary.Add("GL", "+299");
        dictionary.Add("GM", "+220");
        dictionary.Add("GN", "+224");
        dictionary.Add("GP", "+590");
        dictionary.Add("GQ", "+240");
        dictionary.Add("GR", "+30");
        dictionary.Add("GT", "+502");
        dictionary.Add("GU", "+1-671");
        dictionary.Add("GW", "+245");
        dictionary.Add("GY", "+592");
        dictionary.Add("HK", "+852");
        dictionary.Add("HN", "+504");
        dictionary.Add("HR", "+385");
        dictionary.Add("HT", "+509");
        dictionary.Add("HU", "+36");
        dictionary.Add("ID", "+62");
        dictionary.Add("IE", "+353");
        dictionary.Add("IL", "+972");
        dictionary.Add("IM", "+44");
        dictionary.Add("IN", "+91");
        dictionary.Add("IO", "+246");
        dictionary.Add("IQ", "+964");
        dictionary.Add("IR", "+98");
        dictionary.Add("IS", "+354");
        dictionary.Add("IT", "+39");
        dictionary.Add("JE", "+44");
        dictionary.Add("JM", "+1-876");
        dictionary.Add("JO", "+962");
        dictionary.Add("JP", "+81");
        dictionary.Add("KE", "+254");
        dictionary.Add("KG", "+996");
        dictionary.Add("KH", "+855");
        dictionary.Add("KI", "+686");
        dictionary.Add("KM", "+269");
        dictionary.Add("KN", "+1-869");
        dictionary.Add("KP", "+850");
        dictionary.Add("KR", "+82");
        dictionary.Add("KW", "+965");
        dictionary.Add("KY", "+1-345");
        dictionary.Add("KZ", "+7");
        dictionary.Add("LA", "+856");
        dictionary.Add("LB", "+961");
        dictionary.Add("LC", "+1-758");
        dictionary.Add("LI", "+423");
        dictionary.Add("LK", "+94");
        dictionary.Add("LR", "+231");
        dictionary.Add("LS", "+266");
        dictionary.Add("LT", "+370");
        dictionary.Add("LU", "+352");
        dictionary.Add("LV", "+371");
        dictionary.Add("LY", "+218");
        dictionary.Add("MA", "+212");
        dictionary.Add("MC", "+377");
        dictionary.Add("MD", "+373"); // or +373-533
        dictionary.Add("ME", "+382");
        dictionary.Add("MG", "+261");
        dictionary.Add("MH", "+692");
        dictionary.Add("MK", "+389");
        dictionary.Add("ML", "+223");
        dictionary.Add("MM", "+95");
        dictionary.Add("MN", "+976");
        dictionary.Add("MO", "+853");
        dictionary.Add("MP", "+1-670");
        dictionary.Add("MQ", "+596");
        dictionary.Add("MR", "+222");
        dictionary.Add("MS", "+1-664");
        dictionary.Add("MT", "+356");
        dictionary.Add("MU", "+230");
        dictionary.Add("MV", "+960");
        dictionary.Add("MW", "+265");
        dictionary.Add("MX", "+52");
        dictionary.Add("MY", "+60");
        dictionary.Add("MZ", "+258");
        dictionary.Add("NA", "+264");
        dictionary.Add("NC", "+687");
        dictionary.Add("NE", "+227");
        dictionary.Add("NF", "+672");
        dictionary.Add("NG", "+234");
        dictionary.Add("NI", "+505");
        dictionary.Add("NL", "+31");
        dictionary.Add("NO", "+47");
        dictionary.Add("NP", "+977");
        dictionary.Add("NR", "+674");
        dictionary.Add("NU", "+683");
        dictionary.Add("NZ", "+64");
        dictionary.Add("OM", "+968");
        dictionary.Add("PA", "+507");
        dictionary.Add("PE", "+51");
        dictionary.Add("PF", "+689");
        dictionary.Add("PG", "+675");
        dictionary.Add("PH", "+63");
        dictionary.Add("PK", "+92");
        dictionary.Add("PL", "+48");
        dictionary.Add("PM", "+508");
        dictionary.Add("PR", "+1-787"); // and 1-939 ?
        dictionary.Add("PS", "+970");
        dictionary.Add("PT", "+351");
        dictionary.Add("PW", "+680");
        dictionary.Add("PY", "+595");
        dictionary.Add("QA", "+974");
        dictionary.Add("RE", "+262");
        dictionary.Add("RO", "+40");
        dictionary.Add("RS", "+381");
        dictionary.Add("RU", "+7");
        dictionary.Add("RW", "+250");
        dictionary.Add("SA", "+966");
        dictionary.Add("SB", "+677");
        dictionary.Add("SC", "+248");
        dictionary.Add("SD", "+249");
        dictionary.Add("SE", "+46");
        dictionary.Add("SG", "+65");
        dictionary.Add("SH", "+290");
        dictionary.Add("SI", "+386");
        dictionary.Add("SJ", "+47");
        dictionary.Add("SK", "+421");
        dictionary.Add("SL", "+232");
        dictionary.Add("SM", "+378");
        dictionary.Add("SN", "+221");
        dictionary.Add("SO", "+252");
        dictionary.Add("SR", "+597");
        dictionary.Add("ST", "+239");
        dictionary.Add("SV", "+503");
        dictionary.Add("SY", "+963");
        dictionary.Add("SZ", "+268");
        dictionary.Add("TA", "+290");
        dictionary.Add("TC", "+1-649");
        dictionary.Add("TD", "+235");
        dictionary.Add("TG", "+228");
        dictionary.Add("TH", "+66");
        dictionary.Add("TJ", "+992");
        dictionary.Add("TK", "+690");
        dictionary.Add("TL", "+670");
        dictionary.Add("TM", "+993");
        dictionary.Add("TN", "+216");
        dictionary.Add("TO", "+676");
        dictionary.Add("TR", "+90");
        dictionary.Add("TT", "+1-868");
        dictionary.Add("TV", "+688");
        dictionary.Add("TW", "+886");
        dictionary.Add("TZ", "+255");
        dictionary.Add("UA", "+380");
        dictionary.Add("UG", "+256");
        dictionary.Add("US", "+1");
        dictionary.Add("UY", "+598");
        dictionary.Add("UZ", "+998");
        dictionary.Add("VA", "+379");
        dictionary.Add("VC", "+1-784");
        dictionary.Add("VE", "+58");
        dictionary.Add("VG", "+1-284");
        dictionary.Add("VI", "+1-340");
        dictionary.Add("VN", "+84");
        dictionary.Add("VU", "+678");
        dictionary.Add("WF", "+681");
        dictionary.Add("WS", "+685");
        dictionary.Add("YE", "+967");
        dictionary.Add("YT", "+262");
        dictionary.Add("ZA", "+27");
        dictionary.Add("ZM", "+260");
        dictionary.Add("ZW", "+263");

        var countyCode = dictionary.Where(d => d.Key == CountryName).Select(d => d.Value).FirstOrDefault();

        return countyCode;
    }
    public static string RemoveWhitespace(string input)
    {
        return new string(input.ToCharArray()
            .Where(c => !Char.IsWhiteSpace(c))
            .ToArray());
    }
    private static readonly Random Random = new Random();
    public static int ReserveNumber(int min, int max)
    {
        return Random.Next(min, max);
    }

    public  class ConvertArabicNumberToEnglish
    {
        public static string toEnglishNumber(string input)
        {
            string EnglishNumbers = "";
            for (int i = 0; i < input.Length; i++)
            {
                if (Char.IsDigit(input[i]))
                {
                    EnglishNumbers += char.GetNumericValue(input, i);
                }
                else
                {
                    EnglishNumbers += input[i].ToString();
                }
            }
            return EnglishNumbers;
        }
    }
    
}