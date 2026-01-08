using Portal;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Advertise : System.Web.UI.UserControl
{ 
    protected void Page_Load(object sender, EventArgs e)
    {
        BindData();

        if (Mode == 2)
        {
            string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
            myScript += "  $(document).ready(function () { $('#MultiSlide" + BoxId != null ? BoxId.ToString() : (Type == null ? "" : Type.ToString()) + "').carousel({   interval: 5000, cycle: false});});";
            myScript += "\n\n </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey" + BoxId != null ? BoxId.ToString() : Type.ToString(), myScript, false);
        }
    }
    public void BindData()
    {
        try
        { 
            int? UserID = null;
            if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
                UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
            DataTable dt = null;
            if (BoxId == null)
                dt = Advertisment.SelectListSortType(UserID, CategoryId == -1 ? null : CategoryId, Start, Type, Sort, Urgent, HasImage, Search, CountSearch, count, null, 
                    AdvertiseId,new object[] { "CityId", CityId, "ProvinceId", ProvinceId, "RegionId", RegionId, "MasterName", ConfigurationManager.AppSettings["Master"],
                    "USuggested", sUserId, "AdminMode", AdminMode, "AdvTypeId", AdvTypeId == -1 ? null : AdvTypeId, "TagTitle", Request["ST"]});
            else
            {
                Int16 PublicIdBox = 0;
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox, new object[] { "MasterName", ConfigurationManager.AppSettings["Master"],
                    "USuggested", sUserId, "AdminMode", AdminMode, "UrlParam", Request["ST"]});
            }

            if (dt.Rows.Count > 0)
            {
                count = dt.Rows.Count;
                repListAdvertise.DataSource = dt;
                repListAdvertise.DataBind();
            }
            else
            {
                Plc_Product_All.Visible = false;
                PlaceHolder plc = (PlaceHolder)Parent.FindControl("Plc_Product");
                if (plc != null)
                    plc.Visible = false;
            }
        }
        catch (Exception ex)
        { }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#\ ]", RegexOptions.IgnoreCase); return r.Replace(html, "-");
    }
    public bool AdminMode { get; set; }
    public int? CategoryId { get; set; }
    public int? AdvTypeId { get; set; }
    public int? count { get; set; }
    public int? BoxId { get; set; }
    public int? AdvertiseId { get; set; }
    public int? ProvinceId { get; set; }
    public int? RegionId { get; set; }
    public int? CityId { get; set; }
    public int? sUserId { get; set; }
    [DefaultValue(0)]
    public int Start { get; set; }
    private Int16 mode = 1;//حالت  اول کل محصولات بدون اسلاید حالت دوم به صورت اسلایدی
    public Int16 Mode
    {
        get
        {
            return mode;
        }
        set
        {
            mode = value;
        }
    }
    private Int16 type = 4;
    public Int16 Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
        }
    }
    private Int16 sort = 2;
    public Int16 Sort
    {
        get
        {
            return sort;
        }
        set
        {
            sort = value;
        }
    }
    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }
    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }
    private bool urgent = false;
    public bool Urgent
    {
        get
        {
            return urgent;
        }
        set
        {
            urgent = value;
        }
    }
    private bool hasImage = false;
    public bool HasImage
    {
        get
        {
            return hasImage;
        }
        set
        {
            hasImage = value;
        }
    }
    private bool showcompare = false;
    public bool ShowCompare
    {
        get
        {
            return showcompare;
        }
        set
        {
            showcompare = value;
        }
    }
    public string Search { get; set; }
    public int? CountSearch { get; set; }
    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        int AdvertismentId = Convert.ToInt32(checkbox.Attributes["data-Id"].ToString());
        DataRow dr = SugesstedAdv.UpdateUserAdv(AdvertismentId, Convert.ToInt32(sUserId), checkbox.Checked);
        if (dr != null && checkbox.Checked)
            SendSms(dr["Title"].ToString(), dr["ShortUrl"].ToString());
    }
    private void SendSms(string Title, string ShortUrl)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(46, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";
                if (ShortUrl == string.Empty)
                    ShortUrl = "";
                else
                    ShortUrl = Request.Url.GetLeftPart(UriPartial.Authority).Replace("http://", "").Replace("https://", "") + "/" + ShortUrl;

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(sUserId));
                string mobile = dtShopUser.Rows[0]["Mobile"].ToString();

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{4}", ShortUrl).Replace("{3}", Title).Replace("{2}", dtShopUser.Rows[0]["UserName"].ToString());
                
                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mobile);
                    _NameValueCollection.Add(Array[4], getSmsText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getSmsText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");
                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    public string getSmsText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    protected void repListAdvertise_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HyperLink hlImg = (HyperLink)e.Item.FindControl("hfImg");
            string Title = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
            string ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();

            string imgAdv = ((System.Data.DataRowView)(e.Item.DataItem)).Row["imgAdvertise"].ToString();
            if (imgAdv != string.Empty)
            {
                System.Web.UI.WebControls.Image imgAdvertise = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgAdvertise");
                imgAdvertise.ImageUrl = "~/Upload/Image/Small/" + imgAdv;
            }

            string NavigateUrl = Page.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(Title), AdvertiseId = ID });
            if (sUserId != null && sUserId > 0 && AdminMode)
            {
                CheckBox chkSelect = hlImg.FindControl("chkSelect") as CheckBox;
                chkSelect.Visible = true;
                hlImg.Target = "_blank";
                hlImg.NavigateUrl = NavigateUrl;
            }
            else
            {
                if (Convert.ToBoolean(hlImg.Attributes["data_Spec"]))
                {
                    if (Session["UserId"] != null)
                    {
                        hlImg.Attributes.Add("onclick", "return CheckMaxVisit(event, this, " + ID + ");");
                        hlImg.NavigateUrl = NavigateUrl;
                    }
                    else
                        hlImg.Attributes.Add("onclick", "AccessDeny();");
                }
                else
                {
                    hlImg.NavigateUrl = NavigateUrl;
                }
            }

            Label lblInsertTime = hlImg.FindControl("lblInsertTime") as Label;
            lblInsertTime.Text = SetInsertTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["RefreshDate"].ToString());
        }
    }
    public string SetInsertTime(string crDate)
    {
        var CDate = (DateTime.Now - DateTime.Parse(crDate)).ToString();
        try
        {
            var days = Convert.ToInt32(CDate.Split('.')[0]);
            if (days < 7)
                return days + " روز پیش";
            else if (days < 30)
            {
                var w = days / 7;
                return w + " هفته پیش";
            }
            else if (days < 365)
            {
                var m = days / 30;
                return m + " ماه پیش";
            }
            {
                var y = days / 365;
                return y + " سال پیش";
            }
        }
        catch
        {
            var time = CDate.Split('.')[0].ToString();
            if (Convert.ToInt32(time.Split(':')[0]) > 1)
                return time.Split(':')[0] + " ساعت پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) >= 5)
                return time.Split(':')[1] + " دقیقه پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) >= 1 && Convert.ToInt32(time.Split(':')[1]) < 5)
                return " دقایقی پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) < 1)
                return " لحظاتی پیش";
        }
        return "";
    }
}