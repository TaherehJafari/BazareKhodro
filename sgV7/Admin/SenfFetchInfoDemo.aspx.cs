using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_SenfFetchInfoDemo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            try
            {
                DataTable dtRes = SenfResourceInfo.SelectAll(null, null, new object[] { "FetchActive", true, "Id", Request["Id"] });
                if (dtRes != null && dtRes.Rows.Count > 0)
                {
                    lblSiteName.Text = dtRes.Rows[0]["Title"].ToString();
                    if (Request["fId"] != null && Request["fId"].ToString() != string.Empty)
                    {
                        DataSet dsFetch = SenfFetchInfo.SelectById(Convert.ToInt32(Request["fId"].ToString()));
                        if (dsFetch != null)
                        {
                            if (dsFetch.Tables[0] != null && dsFetch.Tables[0].Rows.Count > 0)
                            {
                                lblUrl.Text = lblUrl.NavigateUrl = dsFetch.Tables[0].Rows[0]["Url"].ToString();
                                lblTitle.Text = dsFetch.Tables[0].Rows[0]["Title"].ToString();
                                lblDate.Text = dsFetch.Tables[0].Rows[0]["SiteDate"].ToString();
                                lblPrice.Text = dsFetch.Tables[0].Rows[0]["Price"].ToString();
                                lblHasProduct.Text = dsFetch.Tables[0].Rows[0]["HasProduct"].ToString();

                                if (dsFetch.Tables[0].Rows[0]["PictureName"].ToString() != string.Empty && dtRes.Rows[0]["PathImage"].ToString() != string.Empty)
                                {
                                    try
                                    {
                                        string filePath = dtRes.Rows[0]["PathImage"].ToString();
                                        string filename = dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                                        string contenttype = "image/" + Path.GetExtension(dsFetch.Tables[0].Rows[0]["PictureName"].ToString()).Replace(".", "");

                                        WebClient wc = new WebClient();
                                        wc.DownloadFile(filePath + "\\" + filename, Server.MapPath("~/Upload/") + filename);
                                        wc.Dispose();

                                        Image1.ImageUrl = "../Upload/" + dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                                    }
                                    catch (Exception ex) { }
                                }
                            }
                            if (dsFetch.Tables[1] != null && dsFetch.Tables[1].Rows.Count > 0)
                            {
                                foreach(DataRow dr in dsFetch.Tables[1].Rows)
                                {
                                    HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                    dvContainer.InnerText = dr["Title"].ToString() + " : ";
                                    dvContainer.InnerText += dr["ExtValue"] + "\n\r";
                                    pnlExtera.Controls.Add(dvContainer);
                                }
                            }
                            if (dsFetch.Tables[2] != null && dsFetch.Tables[2].Rows.Count > 0)
                            {
                                foreach(DataRow dr in dsFetch.Tables[2].Rows)
                                {
                                    HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                    dvContainer.InnerText = dr["DyTitle"].ToString() + " : ";
                                    dvContainer.InnerText += dr["DyValue"] + "\n\r";
                                    pnlDynamic.Controls.Add(dvContainer);
                                }
                            }
                        }
                    }
                    else
                    {
                        HtmlDocument document = new HtmlDocument();
                        LoadUrl(dtRes.Rows[0]["SiteUrl"].ToString(), ref document);
                        HtmlDocument documentDesc = new HtmlDocument();
                        HtmlNodeCollection node = document.DocumentNode.SelectNodes(dtRes.Rows[0]["MainNode"].ToString());
                        DateTime dt = DateTime.Now;
                        DataTable dtExtera = SenfResourceExteraFields.SelectAll(null, null, new object[] { "ResourceId", Convert.ToInt32(dtRes.Rows[0]["Id"].ToString()) });
                        DataTable dtDynamic = SenfResDynamicFields.SelectAll(null, null, new object[] { "ResourceId", Convert.ToInt32(dtRes.Rows[0]["Id"].ToString()) });

                        if (node != null)
                        {
                            Uri ui = new Uri(dtRes.Rows[0]["SiteUrl"].ToString());

                            var item = node[0];
                            try
                            {
                                #region Link
                                if (dtRes.Rows[0]["InnerLink"].ToString() != string.Empty)
                                {
                                    var dataLink = item.SelectSingleNode(dtRes.Rows[0]["InnerLink"].ToString());
                                    if (dtRes.Rows[0]["InnerLinkProp"] == null)
                                    {
                                        lblUrl.NavigateUrl = dataLink.InnerText;
                                        lblUrl.Text = lblUrl.NavigateUrl;
                                    }
                                    else
                                    {
                                        lblUrl.NavigateUrl = dataLink.Attributes[dtRes.Rows[0]["InnerLinkProp"].ToString()].Value;
                                        lblUrl.NavigateUrl = lblUrl.NavigateUrl.Contains(ui.Host) ? (lblUrl.NavigateUrl) : ((ui.Host.StartsWith("http") ? ui.Host : "http://" + ui.Host) + lblUrl.NavigateUrl);
                                        lblUrl.Text = lblUrl.NavigateUrl;
                                        LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                    }
                                }
                                #endregion Link

                                #region HasProduct
                                if (dtRes.Rows[0]["HasProductNode"].ToString() != string.Empty)
                                {
                                    var dataExists = (HtmlNode)null;
                                    if (dtRes.Rows[0]["HasProductType"].ToString() != string.Empty)
                                    {
                                        if (dtRes.Rows[0]["HasProductType"].ToString().ToLower() == "url")
                                            dataExists = item.SelectSingleNode(dtRes.Rows[0]["HasProductNode"].ToString());
                                        else if (dtRes.Rows[0]["HasProductType"].ToString().ToLower() == "thisurl")
                                        {
                                            documentDesc = new HtmlDocument();
                                            LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                            dataExists = documentDesc.DocumentNode.SelectSingleNode(dtRes.Rows[0]["HasProductNode"].ToString());
                                        }
                                    }
                                    if (dataExists != null)
                                        if (dtRes.Rows[0]["HasProductProp"].ToString() == string.Empty)
                                            lblHasProduct.Text = dataExists.InnerText;
                                        else
                                            lblHasProduct.Text = dataExists.Attributes[dtRes.Rows[0]["HasProductProp"].ToString()].Value;
                                }
                                #endregion HasProduct

                                #region title
                                var datatitle = (HtmlNode)null;
                                if (dtRes.Rows[0]["TitleNode"].ToString() != string.Empty)
                                {
                                    if (dtRes.Rows[0]["TitleLinkType"].ToString().ToLower() == "url")
                                        datatitle = item.SelectSingleNode(dtRes.Rows[0]["TitleNode"].ToString());
                                    else if (dtRes.Rows[0]["TitleLinkType"].ToString().ToLower() == "thisurl")
                                    {
                                        documentDesc = new HtmlDocument();
                                        LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                        datatitle = documentDesc.DocumentNode.SelectSingleNode(dtRes.Rows[0]["TitleNode"].ToString());
                                    }
                                }
                                if (datatitle != null)
                                    if (dtRes.Rows[0]["TitleProp"].ToString() == string.Empty)
                                        lblTitle.Text = datatitle.InnerText;
                                    else
                                        lblTitle.Text = datatitle.Attributes[dtRes.Rows[0]["TitleProp"].ToString()].Value;
                                #endregion title

                                #region Price
                                HtmlNode Pr = null;
                                if (dtRes.Rows[0]["PriceNode"].ToString() != string.Empty)
                                {
                                    if (dtRes.Rows[0]["PriceType"].ToString().ToLower() == "url")
                                        Pr = item.SelectSingleNode(dtRes.Rows[0]["PriceNode"].ToString());
                                    else if (dtRes.Rows[0]["PriceType"].ToString().ToLower() == "thisurl")
                                    {
                                        documentDesc = new HtmlDocument();
                                        LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                        Pr = documentDesc.DocumentNode.SelectSingleNode(dtRes.Rows[0]["PriceNode"].ToString());
                                    }
                                }
                                if (Pr != null)
                                    if (dtRes.Rows[0]["PriceProp"].ToString() == string.Empty)
                                        lblPrice.Text = Pr.InnerText;
                                    else
                                        lblPrice.Text = Pr.Attributes[dtRes.Rows[0]["PriceProp"].ToString()].Value;
                                #endregion Price

                                #region ImageName
                                var dataImageName = (HtmlNode)null;
                                if (dtRes.Rows[0]["PictureNode"].ToString() != string.Empty)
                                {
                                    if (dtRes.Rows[0]["PicLinkType"].ToString() != string.Empty)
                                    {
                                        if (dtRes.Rows[0]["PicLinkType"].ToString().ToLower() == "url")
                                        {
                                            dataImageName = item.SelectSingleNode(dtRes.Rows[0]["PictureNode"].ToString());
                                        }
                                        else if (dtRes.Rows[0]["PicLinkType"].ToString().ToLower() == "thisurl")
                                        {
                                            documentDesc = new HtmlDocument();
                                            LoadUrl(dtRes.Rows[0]["PicLinkType"].ToString(), ref documentDesc);
                                            dataImageName = documentDesc.DocumentNode.SelectSingleNode(dtRes.Rows[0]["PictureNode"].ToString());
                                        }
                                    }
                                    if (dataImageName != null)
                                    {
                                        string ImageUrl = string.Empty;
                                        if (dtRes.Rows[0]["PictureProp"].ToString() == string.Empty)
                                            ImageUrl = dataImageName.InnerText;
                                        else
                                            ImageUrl = dataImageName.Attributes[dtRes.Rows[0]["PictureProp"].ToString()].Value;

                                        if (!ImageUrl.Contains(ui.Host.Replace("www.", "")))
                                            ImageUrl = (ui.Host.StartsWith("http") ? ui.Host : "http://" + ui.Host) + ImageUrl;

                                        string fileName = "Img_" + dtRes.Rows[0]["Id"].ToString() + DateTime.Now.ToString("yyyyMMddHHmmssmmff") + ".JPG";

                                        if (dtRes.Rows[0]["PathImage"].ToString() != "")
                                        {
                                            WebClient wc = new WebClient();
                                            wc.DownloadFile(ImageUrl, Server.MapPath("~/Upload/") + fileName);
                                            wc.Dispose();
                                        }
                                        Image1.ImageUrl = "../Upload/" + fileName;
                                    }
                                }
                                #endregion ImageName

                                #region Date
                                if (dtRes.Rows[0]["DateNode"].ToString() != string.Empty)
                                {
                                    var datatDate = (HtmlNode)null;
                                    if (dtRes.Rows[0]["DateType"].ToString() != string.Empty)
                                    {
                                        if (dtRes.Rows[0]["DateType"].ToString().ToLower() == "url")
                                            datatDate = item.SelectSingleNode(dtRes.Rows[0]["DateNode"].ToString());
                                        else if (dtRes.Rows[0]["DateType"].ToString().ToLower() == "thisurl")
                                        {
                                            documentDesc = new HtmlDocument();
                                            LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                            datatDate = documentDesc.DocumentNode.SelectSingleNode(dtRes.Rows[0]["DateNode"].ToString());
                                        }
                                    }

                                    if (datatDate != null)
                                        if (dtRes.Rows[0]["DateProp"].ToString() == string.Empty)
                                            lblDate.Text = datatDate.InnerText;
                                        else
                                            lblDate.Text = datatDate.Attributes[dtRes.Rows[0]["DateProp"].ToString()].Value;

                                    //lblDate.Text = CheckFormatDate(lblDate.Text, dtRes.Rows[0]["DateFormat"].ToString());
                                }
                                #endregion Date

                                if (dtExtera != null && dtExtera.Rows.Count > 0)
                                {
                                    string extValue = string.Empty;
                                    foreach (DataRow drEx in dtExtera.Rows)
                                    {
                                        HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                        dvContainer.InnerText = drEx["Title"].ToString() + " : ";
                                        #region ExteraFields
                                        var exteraData = (HtmlNode)null;
                                        if (drEx["FieldType"].ToString() != string.Empty)
                                        {
                                            if (drEx["FieldType"].ToString().ToLower() == "url")
                                                exteraData = item.SelectSingleNode(drEx["FieldNode"].ToString());
                                            else if (drEx["FieldType"].ToString().ToLower() == "thisurl")
                                            {
                                                documentDesc = new HtmlDocument();
                                                LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                                exteraData = documentDesc.DocumentNode.SelectSingleNode(drEx["FieldNode"].ToString());
                                            }
                                        }
                                        if (exteraData != null)
                                            if (drEx["FieldProp"].ToString() == string.Empty)
                                                extValue = exteraData.InnerText;
                                            else
                                                extValue = exteraData.Attributes[drEx["FieldProp"].ToString()].Value;
                                        dvContainer.InnerText += extValue + "\n\r";
                                        pnlExtera.Controls.Add(dvContainer);
                                        #endregion ExteraFields
                                    }
                                }


                                #region ExteraFields
                                if (dtDynamic != null && dtDynamic.Rows.Count > 0)
                                {
                                    foreach (DataRow drDy in dtDynamic.Rows)
                                    {
                                        if (drDy["MainNode"].ToString() != string.Empty)
                                        {
                                            HtmlNodeCollection dyNodes;
                                            if (drDy["FieldType"].ToString().ToLower() == "url")
                                            {
                                                dyNodes = item.SelectNodes(drDy["MainNode"].ToString());
                                            }
                                            else// if (drDy["FieldType"].ToString().ToLower() == "thisurl")
                                            {
                                                documentDesc = new HtmlDocument();
                                                LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                                dyNodes = documentDesc.DocumentNode.SelectNodes(drDy["MainNode"].ToString());
                                            }
                                            if (dyNodes != null)
                                                foreach (var chDyNode in dyNodes)
                                                {
                                                    string dyValue = string.Empty;
                                                    string dyTtile = string.Empty;
                                                    var dyData = chDyNode.SelectSingleNode(drDy["FieldNode"].ToString());
                                                    var dyTData = chDyNode.SelectSingleNode(drDy["TitleNode"].ToString());
                                                    if (dyData != null)
                                                        if (drDy["FieldProp"].ToString() == string.Empty)
                                                            dyValue = dyData.InnerText;
                                                        else
                                                            dyValue = dyData.Attributes[drDy["FieldProp"].ToString()].Value;
                                                    if (dyTData != null)
                                                        if (drDy["TitleProp"].ToString() == string.Empty)
                                                            dyTtile = dyTData.InnerText;
                                                        else
                                                            dyTtile = dyTData.Attributes[drDy["TitleProp"].ToString()].Value;
                                                    HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                                    dvContainer.InnerText = dyTtile + " : " + dyValue;
                                                    pnlDynamic.Controls.Add(dvContainer);
                                                }
                                        }
                                        else
                                        {
                                            string dyValue = string.Empty;
                                            string dyTtile = string.Empty;
                                            var dyData = (HtmlNode)null;
                                            var dyTData = (HtmlNode)null;
                                            if (drDy["FieldType"].ToString() != string.Empty)
                                            {
                                                if (drDy["FieldType"].ToString().ToLower() == "url")
                                                {
                                                    dyData = item.SelectSingleNode(drDy["FieldNode"].ToString());
                                                    dyTData = item.SelectSingleNode(drDy["TitleNode"].ToString());
                                                }
                                                else if (drDy["FieldType"].ToString().ToLower() == "thisurl")
                                                {
                                                    documentDesc = new HtmlDocument();
                                                    LoadUrl(lblUrl.NavigateUrl, ref documentDesc);
                                                    dyData = documentDesc.DocumentNode.SelectSingleNode(drDy["FieldNode"].ToString());
                                                    dyTData = documentDesc.DocumentNode.SelectSingleNode(drDy["TitleNode"].ToString());
                                                }
                                            }
                                            if (dyData != null)
                                                if (drDy["FieldProp"].ToString() == string.Empty)
                                                    dyValue = dyData.InnerText;
                                                else
                                                    dyValue = dyData.Attributes[drDy["FieldProp"].ToString()].Value;
                                            if (dyTData != null)
                                                if (drDy["TitleProp"].ToString() == string.Empty)
                                                    dyTtile = dyTData.InnerText;
                                                else
                                                    dyTtile = dyTData.Attributes[drDy["TitleProp"].ToString()].Value;
                                            HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                            dvContainer.InnerText = dyTtile + " : " + dyValue;
                                            pnlDynamic.Controls.Add(dvContainer);
                                        }
                                    }
                                }
                                #endregion ExteraFields
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
            }
        }
    }
    public static void LoadUrl(string Url, ref HtmlDocument document)
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls |
                           SecurityProtocolType.Tls11 |
                           SecurityProtocolType.Tls12;
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
        request.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip,deflate");
        request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        HttpWebResponse response = (HttpWebResponse)request.GetResponse();

        if (response.StatusCode == HttpStatusCode.OK)
        {
            Stream receiveStream = response.GetResponseStream();
            StreamReader readStream = null;

            if (response.CharacterSet == null)
            {
                readStream = new StreamReader(receiveStream);
            }
            else
            {
                readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
            }
            string data = readStream.ReadToEnd();
            response.Close();
            readStream.Close();
            document.LoadHtml(data);
        }
    }
    //public static string getText(string html)
    //{
    //    Regex r = new Regex(@"[\&lt;\&gt;\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]|(تاریخ انتشار:|به‌روز شده در|دوشنبه|شنبه|یکشنبه|سه شنبه|چهارشنبه|پنج شنبه)", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    //}
    //public static string GetInt(string Numbr)
    //{
    //    Numbr = Numbr.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2").Replace("۳", "3").Replace("۴", "4").Replace("۵", "5").Replace("۶", "6").Replace("۷", "7").Replace("۸", "8").Replace("۹", "9");
    //    return Numbr;
    //}
    //public static string ReplaceLastOccurrence(string Source, string Find, string Replace)
    //{
    //    int Place = Source.LastIndexOf(Find);
    //    string result = Source.Remove(Place, Find.Length).Insert(Place, Replace);
    //    return result;
    //}
    //public static string ChangenameMouth(string Name)
    //{
    //    Name = Name.Replace("فروردین", "01").Replace("اردیبهشت", "02").Replace("خرداد", "03").Replace("تیر", "04").Replace("مرداد", "05").Replace("شهریور", "06").Replace("مهر", "07").Replace("آبان", "08").Replace("آذر", "09").Replace("دی", "10").Replace("بهمن", "11").Replace("اسفند", "12");
    //    return Name;
    //}
    //public static DateTime CheckFormatDate(string DateText, string FormatType)
    //{
    //    DateTime georgianDateTime;
    //    DateText = DateText.Replace("  ", " ").Replace("ي", "ی");
    //    DateText = getText(DateText);
    //    DateText = Regex.Replace(DateText, @"\s+", " ");
    //    DateText = DateText.TrimStart();
    //    DateText = DateText.TrimEnd();
    //    DateText = DateText.Replace(" ", "-"); ;
    //    string[] patternword = { "تاریخ انتشار:", "به‌روز شده در:", "دوشنبه", "شنبه", "یکشنبه", "سه شنبه", "چهارشنبه", "پنج شنبه" };

    //    string[] DateTextsplit = DateText.Split(new Char[] { '-' });
    //    // Check each test string against the regular expression.
    //    foreach (string test in patternword)
    //    {
    //        DateText = DateText.Replace(test, "");
    //    }

    //    DateText = ReplaceLastOccurrence(DateText, "-", " ");
    //    DateText = ChangenameMouth(DateText);
    //    DateText = GetInt(DateText);
    //    DateText = DateText.Replace(" : ", ":");
    //    DateText = DateText.Replace(" - ", "-");
    //    DateText = DateText.Replace(":", "-").Replace("/", "-").Replace(" ", "-");
    //    DateTime date = DateTime.Now;
    //    System.Globalization.PersianCalendar persianCalendar = new System.Globalization.PersianCalendar();

    //    int year = Convert.ToInt32(persianCalendar.GetYear(date).ToString());
    //    int mount = Convert.ToInt32(persianCalendar.GetMonth(date).ToString().PadLeft(2, '0'));
    //    int day = Convert.ToInt32(persianCalendar.GetDayOfMonth(date).ToString().PadLeft(2, '0'));
    //    int hour = date.Hour;
    //    int min = date.Minute;
    //    int second = date.Second;
    //    int value = 0;

    //    for (int i = 0; i < FormatType.Split('-').Length; i++)
    //    {
    //        value = Convert.ToInt32(DateText.Split('-')[i]);
    //        switch (FormatType.Split('-')[i])
    //        {
    //            case "y":
    //                year = value.ToString().Length <= 2 ? year : value;
    //                break;
    //            case "m":
    //                mount = value;
    //                break;
    //            case "d":
    //                day = value;
    //                break;

    //            case "h":
    //                hour = value;
    //                break;

    //            case "mi":
    //                min = value;
    //                break;

    //            case "s":
    //                second = value;
    //                break;
    //        }
    //    }
    //    georgianDateTime = new DateTime(year, mount, day, hour, min, second, new System.Globalization.PersianCalendar());

    //    return georgianDateTime;
    //}
}