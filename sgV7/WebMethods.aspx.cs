using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Linq;
using System.Xml.Linq;

public partial class WebMethods : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    public class UserCategoryAccess
    {
        public int ButtonId { get; set; }
        public string Title { get; set; }
        public bool Checked { get; set; }
    }
    public class TResponseInfo
    {
        public int ID { get; set; }
        public String Name { get; set; }
    }
    [WebMethod]
    public static string test()
    {
        return string.Empty;
    }
    [WebMethod]
    public static TResponseInfo TicketResponse(int TicketId)
    {
        TResponseInfo res = new TResponseInfo();
        res.ID = 0;
        res.Name = "";
        if (TicketId > 0)
        {
            DataTable dt = Portal.Ticket.SelectAll(null, null, new object[] { "Id", TicketId });
            if (dt.Rows.Count > 0)
            {
                res.ID = Int32.Parse(dt.Rows[0]["Id"].ToString());
                res.Name = "پاسخ به : " + dt.Rows[0]["Name"].ToString();
            }
        }
        return res;
    }
    [WebMethod(EnableSession = true)]
    public static UserCategoryAccess[] LoadUserAccessLevel(string Url, string CatId, string UserId)
    {
        DataTable dtAcc = Category_User.GetCheckedButtonList(Convert.ToInt32(HttpContext.Current.Session["Admin"]), Convert.ToInt32(CatId), Url, Convert.ToInt32(UserId));
        List<UserCategoryAccess> lstAcc = new List<UserCategoryAccess>();
        if (dtAcc != null && dtAcc.Rows.Count > 0)
        {
            foreach (DataRow dr in dtAcc.Rows)
            {
                UserCategoryAccess UCAcc = new UserCategoryAccess();
                UCAcc.Checked = Convert.ToBoolean(dr["Checked"]);
                UCAcc.Title = dr["Title"].ToString();
                UCAcc.ButtonId = Convert.ToInt32(dr["ButtonId"]);
                lstAcc.Add(UCAcc);
            }
        }
        return lstAcc.ToArray();
    }
    [WebMethod(EnableSession = true)]
    public static string GetFilmInfo(int Id)
    {
        DataTable dt = Portal.Film.SelectRow(Id);
        string retVal = string.Empty;
        if (bool.Parse(dt.Rows[0]["UseVideoTag"].ToString()))//استفاده از تگ ویدئو برای نمایش فیلم
        {
            if (dt.Rows[0]["Type"].ToString() == "1")
                retVal = dt.Rows[0]["ValueType"].ToString();

            else if (dt.Rows[0]["Type"].ToString() == "2")
            {
                string playStatus = "controls";
                if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
                    playStatus = "autoplay";

                string Repeat = "";
                if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
                    Repeat = "loop";

                retVal = @"<video id='theVideo' width='100%' height='100%'  poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + @"  " + Repeat + @">
                                        <source src = '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
                                        </video>
                           ";
            }
            else
            {
                string playStatus = "controls";
                if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
                    playStatus = "autoplay";

                string Repeat = "";
                if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
                    Repeat = "loop";

                retVal = @"<video id='theVideo' width='100%' height='100%' poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + Repeat + @">
                                        <source src = '" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
                                        </video>";
            }
        }
        else
        {
            if (dt.Rows[0]["Type"].ToString() == "1")
                retVal = dt.Rows[0]["ValueType"].ToString();
            else if (dt.Rows[0]["Type"].ToString() == "2")
                retVal = @"<script type='text/javascript'>
                                jwplayer('mediaplayer').setup({

                        flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                    file: '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"',
                                    image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
                                    title: '" + dt.Rows[0]["Title"].ToString() + @"',
                                    autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
                                    repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
                                });
                            </script>
                            ";
            else
                retVal = @"<script type='text/javascript'>
                                jwplayer('mediaplayer').setup({
                        flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                    file: '" + dt.Rows[0]["ValueType"].ToString() + @"',
                                    image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
                                    title: '" + dt.Rows[0]["Title"].ToString() + @"',
                                    autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
                                    repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
                                });
                            </script>
                            ";

            retVal = "<div id='mediaplayer'>" + retVal + "</div>";
        }

        return retVal;
    }
    [WebMethod]
    public static string SaveMobileInfo(string MobileNum, string URL)
    {
        DataRow Dr_Save = FreeConsultation.InsertRow(MobileNum, URL);
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                try
                {
                    DataTable dtDescription = SmsInfo.SelectRowClient(31, false);

                    if (dtDescription.Rows.Count > 0)
                    {
                        Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                        string MySite = "http://" + url.Authority;
                        string SiteName = "";

                        if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                        {
                            DataTable dtsetting = SiteSetting.SelectRow();
                            SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                        }
                        string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{3}", MobileNum).Replace("{4}", URL).Replace("{0}", MySite).Replace("{1}", SiteName);

                        Helper.SendSMSToAdmin(desc);
                    }
                }
                catch (Exception ex)
                {
                }
                return "1";
            }
        }
        return "0";
    }
    public class ProducerProductInfo
    {
        public int Id { get; set; }
        public Int16? prepareTime { get; set; }
        public bool? OrderIsActive { get; set; }
        public long? Price { get; set; }
        public bool ComingSoon { get; set; }
        public Int16? MinOrder { get; set; }
        public int UserId { get; set; }
        public bool? IsMinOrder { get; set; }
        public int Count { get; set; }
        public string FullName { get; set; }
        public string PriceOrder { get; set; }
        public int Stock { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogo { get; set; }
    }
    [WebMethod]
    public static ProducerProductInfo[] GetProducerInfo(string DetailIds, int Count, int ProductId, int ShowedProducer)
    {
        DataTable dt = new DataTable();
        List<ProducerProductInfo> PPInf = new List<ProducerProductInfo>();

        DataTable dtProducers = Product.SelectAllProducers(ProductId, Count, DetailIds, ShowedProducer);
        foreach (DataRow dr in dtProducers.Rows)
        {
            ProducerProductInfo prod = new ProducerProductInfo();
            prod.Price = Function.GetLongValue(dr["Price"].ToString());
            prod.OrderIsActive = Function.GetBooleanValue(dr["OrderIsActive"]);
            prod.prepareTime = Function.GetInteger16Value(dr["prepareTime"].ToString());//زمان آماده شدن سفارش
            prod.PriceOrder = dr["PriceOrder"].ToString();//حداقل مبلغی که بعنوان پیش پرداخت باید واریز شود            
            prod.IsMinOrder = Function.GetBooleanValue(dr["IsMinOrder"]);
            prod.MinOrder = Function.GetInteger16Value(dr["MinOrder"].ToString());//حداقل تعداد سفارش
            prod.Count = Function.GetNotNullIntegerValue(dr["Count"].ToString());
            prod.FullName = dr["FullName"].ToString();
            prod.Stock = Function.GetNotNullIntegerValue(dr["Stock"].ToString());
            prod.Id = Function.GetNotNullIntegerValue(dr["Id"].ToString());
            prod.UserId = Function.GetNotNullIntegerValue(dr["UserId"].ToString());
            prod.CompanyLogo = dr["CompanyLogo"].ToString();
            prod.CompanyName = dr["CompanyName"].ToString();

            //if (Convert.ToBoolean(dr["CheckCount"].ToString()) == false)
            //{
            //    if (Function.GetBooleanValue(dr["OrderIsActive"]) == false)
            //        prod.ButtonAdd = Resources.Resource.NoProduct;
            //    else
            //    {
            //        prod.ButtonAdd = Resources.Resource.Order;
            //        prod.lblPriceOrder = string.Format(Resources.Resource.MinimomOrder, prod.PriceOrder, prod.prepareTime);
            //        if (prod.IsMinOrder == true)
            //        {
            //            prod.lblMinOrdermsg = string.Format(Resources.Resource.OrderMinProduct, prod.MinOrder);
            //        }
            //    }
            //}

            PPInf.Add(prod);
        }
        return PPInf.ToArray();
    }
    public class SaveBuyInfo
    {
        public bool showMsg { get; set; }
        public string lblCountAll { get; set; }
        public bool? VisibleError { get; set; }
        public string ErrorText { get; set; }
    }
    [WebMethod(EnableSession = true)]
    public static SaveBuyInfo SaveAndBuy(int ProducerId, string DetailData, int ProductId, int ProductCount, string OrderType)
    {
        SaveBuyInfo _objSave = new SaveBuyInfo();
        _objSave.VisibleError = false;

        DetailData = DetailData == null ? null : "<r>" + DetailData + "</r>";
        if (HttpContext.Current.Session["UserId"] != null)
        {
            DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString().Split('~')[0]), ProductId, ProductCount, DetailData == "<r></r>" ? null : DetailData, Convert.ToInt16(OrderType), ProducerId);

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    _objSave.lblCountAll = (Convert.ToInt32(_objSave.lblCountAll) + ProductCount).ToString();
                    _objSave.showMsg = Dr_Save[1].ToString() == string.Empty ? false : true;
                    HttpContext.Current.Session["ErorrMsg"] = Dr_Save[1].ToString();
                }
                else
                {
                    _objSave.VisibleError = true;
                    _objSave.ErrorText = Dr_Save[1].ToString();
                }
            }
            else
            {
                _objSave.VisibleError = true;
                _objSave.ErrorText = Dr_Save[1].ToString();
            }
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");

            int minOrder = 0;
            if (OrderType == "2")
            {
                minOrder = Product.GetMinOrder(ProductId);
            }

            if (Xml != null && Xml != string.Empty && Xml.Replace("\r\n", "").Replace(" ", "").Contains("<IdP>" + ProductId + "</IdP><ProId>" + ProducerId + "</ProId>" + DetailData) &&
                Xml.Replace("\r\n", "").Replace(" ", "").Contains("<oTy>" + OrderType + "</oTy>"))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(Xml);
                XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
                foreach (XmlNode nd in lstNodes)
                {
                    if (nd.InnerXml.Contains("<IdP>" + ProductId + "</IdP><ProId>" + ProducerId + "</ProId>" + DetailData) &&
                        nd.InnerXml.Contains("<oTy>" + OrderType + "</oTy>"))
                    {
                        string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
                        string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
                        int xmlCnt = Convert.ToInt32(splited2[0]) + ProductCount;
                        if (OrderType == "1")
                        {
                            int count = Product.GetCountProduct(ProductId, ProducerId);
                            if (xmlCnt > count)
                            {
                                xmlCnt = count;
                                _objSave.showMsg = true;
                                HttpContext.Current.Session["ErorrMsg"] = "تعداد بیشتر از موجودی است";
                            }
                        }
                        else
                        {
                            if (xmlCnt < minOrder)
                            {
                                xmlCnt = minOrder;
                                _objSave.showMsg = true;
                                HttpContext.Current.Session["ErorrMsg"] = "تعداد کمتر از حداقل تعداد تعریف شده برای سفارش است، سیستم بصورت اتوماتیک حداقل مقدار را اعمال کرد";
                            }
                        }
                        nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
                    }
                }
                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
            }
            else
            {
                int cnt = ProductCount;
                if (ProductCount < minOrder)
                {
                    cnt = minOrder;
                    _objSave.showMsg = true;
                    HttpContext.Current.Session["ErorrMsg"] = "تعداد کمتر از حداقل تعداد تعریف شده برای سفارش است، سیستم بصورت اتوماتیک حداقل مقدار را اعمال کرد";
                }
                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", ProductId, ProductCount.ToString(), OrderType, ProducerId, DetailData);
                _objSave.lblCountAll = (Convert.ToInt32(_objSave.lblCountAll) + ProductCount).ToString();
            }
        }

        return _objSave;
    }
    [WebMethod]
    public static string GenerateCode(int UserTypeId)
    {
        DataRow drCode = Marketer.GenerateCode(new object[] { "UserTypeId", UserTypeId });
        return drCode["RandCode"].ToString();
    }
    [WebMethod]
    public static string CheckDiscount(string discount)
    {
        //DataTable dtRet = DiscountCode.CheckForApply(discount);
        //if (dtRet != null && dtRet.Rows.Count > 0)
        //{
        //    return dtRet.Rows[0]["Valid"].ToString() + ";" + dtRet.Rows[0]["Msg"].ToString();
        //}
        //else
        return "-1";
    }
    [WebMethod(EnableSession = true)]
    public static string CheckMaxVisit(int AdvId)
    {
        return Advertisment.VisitSpecialAdv(Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString().Split('~')[0]), AdvId).ToString().ToLower();
    }
    public class VideoInfo
    {
        public int AType { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public string Video { get; set; }
        public Byte[] data { get; set; }
    }
    [WebMethod(EnableSession = true)]
    public static VideoInfo GetVideoFile(int FileId)
    {
        DataTable dtFileUpload = Portal.FileUpload.SelectRow(FileId);
        if (dtFileUpload != null && dtFileUpload.Rows.Count > 0)
        {
            VideoInfo vInf = new VideoInfo();
            vInf.AType = Convert.ToInt32(dtFileUpload.Rows[0]["AddressType"]);
            vInf.Name = dtFileUpload.Rows[0]["Title"].ToString();

            if (vInf.AType == 1)
            {
                vInf.FilePath = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/FileUpload/" + dtFileUpload.Rows[0]["FileName"].ToString();


                string strPath = System.Web.HttpContext.Current.Server.MapPath("~/Upload/FileUpload/") + dtFileUpload.Rows[0]["FileName"].ToString();
                ////Read the File as Byte Array.
                //byte[] bytes = File.ReadAllBytes(strPath);
                ////Convert File to Base64 string and send to Client.
                //vInf.Video = Convert.ToBase64String(bytes, 0, bytes.Length);
                //////Byte[] data1 = new Byte[1024 * 1024];// Int32.MaxValue - 500556];
                ////////List<Byte> list = new List<Byte>();
                //////FileStream fs = File.Open(strPath, FileMode.Open);
                //////BinaryWriter bw = new BinaryWriter(fs);
                //////bw.Write(data1);
                //////bw.Close();
                //////vInf.data = data1;
            }
            else
            {
                vInf.FilePath = dtFileUpload.Rows[0]["FileName"].ToString();
                vInf.Video = dtFileUpload.Rows[0]["FileName"].ToString();
            }
            return vInf;
        }
        else
            return null;
    }
    [WebMethod(EnableSession = true)]
    public static string SendVerificationSms(string Mobile, string VerificationCode, int TypeId)
    {
        string imageContainer = string.Empty;
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(TypeId, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{2}", VerificationCode).Replace("{1}", SiteName);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], Regex.Replace(desc, "<(.|\\n)*?>", string.Empty));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, Regex.Replace(desc, "<(.|\\n)*?>", string.Empty), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(HttpContext.Current.Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 4);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return imageContainer;
    }
    [WebMethod(EnableSession = true)]
    public static void DeleteFromBasket(int ProductId,string  RemoveRecord="0")
    {
        if (HttpContext.Current.Session["UserId"] != null && (RemoveRecord == "1"))
        {
            TempOrder.DeleteRowByProduct(Convert.ToInt32(HttpContext.Current.Session["UserId"]), ProductId);
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            stateManagement.DeleteRecord("Basket", ProductId);
            if (HttpContext.Current.Request.Cookies["Basket"] != null)
            {
                HttpCookie hc = HttpContext.Current.Request.Cookies["Basket"];
                XDocument xmldoc;
                using (StringReader s = new StringReader(Encrypt.DecryptString(hc["Value"].ToString(), true)))
                {
                    xmldoc = XDocument.Load(s);
                }
                xmldoc.Element("root").Elements("Info").Where(x => Convert.ToInt32((x.Element("IdP").Value)) == ProductId).Remove();
               // xmldoc.Element("root").Elements("Info").Remove((x => (Convert.ToInt32((x.Element("IdP").Value)) == ProductId)));
                if (xmldoc.Element("root").HasElements)
                {
                    hc["Value"] = Encrypt.EncryptString(xmldoc.Document.ToString(), true);
                    HttpContext.Current.Response.Cookies.Add(hc);
                }
                else
                {
                    hc["Value"] = null;
                    HttpContext.Current.Response.Cookies.Add(hc);
                    HttpCookie cookie;

                    cookie = HttpContext.Current.Response.Cookies.Get("Basket");
                    if (cookie != null)
                    {
                        cookie = new HttpCookie("Basket");
                        cookie.Expires = DateTime.Now.AddDays(-10);
                        HttpContext.Current.Response.Cookies.Add(cookie);
                    }
                }
            }
        }
    }
    [WebMethod(EnableSession = true)]
    public static string AddToBasket(int Count, int ProductId, int ProducerId, int cntValue)
    {
        string selectedValue = null;
        bool showMsg = false;
        string errMsg = string.Empty;
        int xmlCnt = 0;
        if (HttpContext.Current.Session["UserId"] != null)
        {
            DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(HttpContext.Current.Session["UserId"]), ProductId, Count, selectedValue == null ? null : "<r>" + selectedValue + "</r>", 1, ProducerId);
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    showMsg = Dr_Save[1].ToString() == string.Empty ? false : true;
                    errMsg = Dr_Save[1].ToString();
                }
            }
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            if (selectedValue != null)
                selectedValue = "<r>" + selectedValue + "</r>";
            string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            if (Xml != null && Xml != string.Empty && Xml.Replace("\r\n", "").Replace(" ", "").Contains("<IdP>" + ProductId + "</IdP><ProId>" + ProducerId + "</ProId>" + selectedValue) &&
                Xml.Replace("\r\n", "").Replace(" ", "").Contains("<oTy>1</oTy>"))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(Xml);
                XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
                foreach (XmlNode nd in lstNodes)
                {
                    if (nd.InnerXml.Contains("<IdP>" + ProductId + "</IdP><ProId>" + ProducerId + "</ProId>" + selectedValue) &&
                        nd.InnerXml.Contains("<oTy>1</oTy>"))
                    {
                        string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
                        string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
                        xmlCnt = cntValue;// Convert.ToInt32(splited2[0]) + Count;
                        //if (hfOrderType.Value == "1")
                        {
                            int count = Product.GetCountProduct(Convert.ToInt32(ProductId), Convert.ToInt32(ProducerId));
                            if (xmlCnt > count)
                            {
                                xmlCnt = count;
                                showMsg = true;
                                errMsg = "تعداد بیشتر از موجودی است";
                            }
                        }
                        nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
                    }
                }

                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
            }
            else
            {
                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", Convert.ToInt32(ProductId), Count.ToString(), "1", Convert.ToInt32(ProducerId), selectedValue);
                xmlCnt = 1;
            }
        }
        //SateManagment ss = new SateManagment();
        //string sa = ss.GetMultipleUsingSingleKeyCookies("Basket");
        return errMsg + "-" + xmlCnt;// + "-" + sa;
    }

    [WebMethod(EnableSession = true)]
    public static ProductItemList GetBasket()
    {
        string selectedValue = null;
        string CountResult = "0";
        bool showMsg = false;
        ProductItemList result = new ProductItemList();
        result.Count = "0";
        List<ProductItem> ProductItems = new List<ProductItem>();
        string errMsg = string.Empty;
        int xmlCnt = 0;
        if (HttpContext.Current.Session["UserId"] != null)
        {
            int? count = 0;
            count = TempOrder.GetCount(Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
                result.Count = count.ToString();
            DataTable dt = TempOrder.SelectRow(Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
            foreach (DataRow row in dt.Rows)
            {
                ProductItem item = new ProductItem();
                item.Id = row["ProductId"].ToString();
                item.Title = row["Title"].ToString();
                item.Count = row["Count"].ToString();
                item.Price = (Int64.Parse(row["Price"].ToString()) * Int32.Parse(row["Count"].ToString())).ToString(); //row["Price"].ToString();
                if (row["ProductImage"].ToString().Length > 0)
                    item.Image = "/Upload/Image/Small/" + row["ProductImage"].ToString();
                else
                    item.Image = "";
              
                ProductItems.Add(item);

            }
            result.ProductItems = ProductItems;
            //DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(HttpContext.Current.Session["UserId"]), ProductId, Count, selectedValue == null ? null : "<r>" + selectedValue + "</r>", 1, ProducerId);
            //if (Dr_Save != null)
            //{
            //    if (Convert.ToBoolean(Dr_Save[0]))
            //    {
            //        showMsg = Dr_Save[1].ToString() == string.Empty ? false : true;
            //        errMsg = Dr_Save[1].ToString();
            //    }
            //}
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            if (selectedValue != null)
                selectedValue = "<r>" + selectedValue + "</r>";
            DataTable dtOrder = new DataTable();
            //SateManagment stateManagement = new SateManagment();
            string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            if (Xml != null)
                dtOrder = TempOrder.SelectRowCooki(Xml);


            //string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            if (Xml != null && Xml != string.Empty)
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(Xml);
                XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
                CountResult = lstNodes.Count.ToString();
                DataTable basketdt = Product.GetBasketItemForCookie(new object[] { "xml", Xml });
                
                if (basketdt != null && basketdt.Rows.Count > 0)
                {
                    foreach (DataRow row in basketdt.Rows)
                    {
                        ProductItem item = new ProductItem();
                        item.Id = row["Id"].ToString();
                        item.Title = row["Title"].ToString();
                        
                        if (dtOrder != null && dtOrder.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtOrder.Rows.Count; i++)
                            {
                                if (dtOrder.Rows[i]["ProductId"].ToString() == item.Id)
                                {
                                    item.Price = (Int64.Parse(dtOrder.Rows[i]["Price"].ToString()) * Int32.Parse(dtOrder.Rows[i]["Count"].ToString())).ToString();
                                    item.Count = dtOrder.Rows[i]["Count"].ToString();
                                }
                            }

                        }
                        else
                        {
                            if (Int64.Parse(row["PriceOff"].ToString()) != 0)
                                item.Price = ((Int64.Parse(row["Price"].ToString()) - Int64.Parse(row["PriceOff"].ToString())) * Int32.Parse(row["Count"].ToString())).ToString(); //row["Price"].ToString();
                            else
                                item.Price = (Int64.Parse(row["Price"].ToString()) * Int32.Parse(row["Count"].ToString())).ToString(); //row["Price"].ToString();
                        }
                        if (row["HoverImages"] != null && row["HoverImages"].ToString().Length > 0)
                        {
                            XDocument xmlAPDP = new XDocument(XDocument.Parse(row["HoverImages"].ToString()));
                            var queryImage = (from i in xmlAPDP.Root.Elements("it")
                                              select new { image = i.Element("img").Value, IsShow = i.Element("IsShow").Value });

                            foreach (var itemq in queryImage)
                            {
                                if (itemq.IsShow.ToString() == "1")
                                {
                                    item.Image = "/Upload/Image/Small/" + itemq.image;

                                }

                            }
                        }
                        else
                            item.Image = "";
                        ProductItems.Add(item);
                        //basket += @"<div class='cart-item'>
                        //       <div class='cart-img'>
                        //        <a href = '#'>
                        //        <img src='${item.image}' alt='" + row["Title"].ToString() + @"'>
                        //         </a>
                        //        </div>
                        //        <div class='cart-content'>
                        //        <span class='ms-2' href='' class='pull-right cart-remove' data-id='" + row["Id"].ToString() + @"' onclick='handleRemoveFromCart(this)'> <i class='icofont icofont-close-circled'></i></span>
                        //        <a href = '#' >" + row["Title"].ToString() + @"</a>
                        //            <span>تعداد: ${item.count}</span>
                        //            <span>قیمت: " + row["Price"].ToString() + @"</span>
                        //        </div>
                        //    </div>";
                    }
                    result.ProductItems = ProductItems;
                }
                result.Count = CountResult;
                //foreach (XmlNode nd in lstNodes)
                // {
                //if (nd.InnerXml.Contains("<IdP>" + ProductId + "</IdP><ProId>" + ProducerId + "</ProId>" + selectedValue) &&
                //    nd.InnerXml.Contains("<oTy>1</oTy>"))
                //{
                // string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
                //  string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
                //    xmlCnt = cntValue;// Convert.ToInt32(splited2[0]) + Count;
                //    //if (hfOrderType.Value == "1")
                //    {
                //       int count = Product.GetCountProduct(Convert.ToInt32(ProductId), Convert.ToInt32(ProducerId));
                //        if (xmlCnt > count)
                //        {
                //            xmlCnt = count;
                //            showMsg = true;
                //            errMsg = "تعداد بیشتر از موجودی است";
                //        }
                //    }
                //    nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
                //}
                //}

                //  stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
            }
        }
        //SateManagment ss = new SateManagment();
        //string sa = ss.GetMultipleUsingSingleKeyCookies("Basket");
        return result;// + "-" + sa;
    }

    public class ProductItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string Count { get; set; }
        public string Price { get; set; }

    }
    public class ProductItemList
    {
        public List<ProductItem> ProductItems { get; set; }
        public string Count { get; set; }

    }
    [WebMethod()]
    public static bool SaveContact(string mceEMAIL, string mceFNAME, string mceLNAME,string mceMobile,string mceDescription)
    {
        DataRow Dr_Save = Portal.ContactUs.InsertRow(mceFNAME, mceLNAME, mceEMAIL, mceMobile, "", mceDescription, DateTime.Now, new object[] { });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                SendSms(mceMobile);
                return true;
            }
        }
        return false;
    }
    private static void SendSms(string mceMobile)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(19, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mceMobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    //DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    //if (Dr_Save != null)
                    //{
                    //    if (Convert.ToBoolean(Dr_Save[0]))
                    //    {
                    //        int sendId = Convert.ToInt32(Dr_Save[2]);
                    //        StringBuilder _Sb = new StringBuilder();
                    //        _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");//tamas ba ma session["userId"] nadarad

                    //        Send.InsertUser(_Sb.ToString(), sendId, 3);
                    //    }
                    //}
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    public static string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

}