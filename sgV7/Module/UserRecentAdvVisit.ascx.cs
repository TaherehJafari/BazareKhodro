using Portal;
using System;
using System.Collections.Generic;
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

public partial class Module_UserRecentAdvVisit : System.Web.UI.UserControl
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
                dt = Advertisment.GetUserAdvRecentVisit(UserID, count, new object[] { "MasterName", ConfigurationManager.AppSettings["Master"] });
            else
            {
                Int16 PublicIdBox = 0;
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox, new object[] { "MasterName", ConfigurationManager.AppSettings["Master"],
                    "USuggested", sUserId});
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
    public int? AdvTypeId { get; set; }
    public int? CategoryId { get; set; }
    public int? count { get; set; }
    public int? BoxId { get; set; }
    public int? AdvertiseId { get; set; }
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
    public string Search { get; set; }
    public int? CountSearch { get; set; }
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
            //if (sUserId != null && sUserId > 0 && AdminMode)
            //{
            //    CheckBox chkSelect = hlImg.FindControl("chkSelect") as CheckBox;
            //    chkSelect.Visible = true;
            //    hlImg.Target = "_blank";
            //    hlImg.NavigateUrl = NavigateUrl;
            //}
            //else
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