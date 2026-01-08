using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.IO.Compression;
using System.Globalization;
using System.Threading;

public partial class Temp186Master : System.Web.UI.MasterPage
{
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money, string Spiliter = ",")
    {
        if (Money.IndexOf("-") != -1)
        {
            Money = Money.Substring(Money.IndexOf("-") + 1, Money.Length - 1);
        }
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
        Value += dtPrice.Rows[0]["Name"].ToString();
        return Value;

    }
    #endregion splitMoney
    protected void Page_Init(object sender, EventArgs e)
    {
        Module_FavoriteList FavoriteList = (Module_FavoriteList)Page.LoadControl("~/Module/FavoriteList.ascx");
        FavoriteList.DataBind();
        plcFavoriteList.Controls.Add(FavoriteList);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //ltScripts.Text = "<script src='/Themes/Public/scripts-main/jquery-1.11.1.js' type='text/javascript'></script>";

        //if (GetLanguage() == true)
        //    ltScripts.Text += "<script src='/Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js' type='text/javascript'></script>";
        //else
        //    ltScripts.Text += "<script src='/Themes/Public/bootstrap/scripts/bootstrap.min.js' type='text/javascript'></script>";

        ScriptManager.RegisterClientScriptInclude(this, this.GetType(), "jquery", ResolveUrl("~/Themes/Public/scripts-main/jquery-1.11.1.js"));
        ScriptManager.RegisterClientScriptInclude(this, this.GetType(), "jquery-ui", ResolveUrl("~/Themes/Admin/Module/jquery-ui_1.9.1.js"));

        if (GetLanguage() == true)
        {
            ScriptManager.RegisterClientScriptInclude(this, this.GetType(), "bootstrap-rtl", ResolveUrl("~/Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js"));
        }
        else
        {
            ScriptManager.RegisterClientScriptInclude(this, this.GetType(), "bootstrap", ResolveUrl("~/Themes/Public/bootstrap/scripts/bootstrap.min.js"));
        }
        Statistics.InsertRow(Convert.ToInt16(Portal.EnumHelper.EnumTableType.AllVisitOfSite), new object[] { "Ip", GetUser_IP() });
        if (!IsPostBack)
        {
           // Response.Filter = new GZipStream(Response.Filter, CompressionMode.Compress);
           // Response.AddHeader("Content-Encoding", "gzip");

            Page.Header.DataBind();

            //*******************************************************
            #region SetingPage
            //page icon 
            DataTable dtimg = Portal.Image.SelectAllClient(15, null, null);
            if (dtimg.Rows.Count > 0)
            {
                try
                {
                    if (!string.IsNullOrEmpty(dtimg.Rows[dtimg.Rows.Count - 1]["Image"].ToString()))
                    {
                        HtmlLink seoTag = new HtmlLink();
                        seoTag.Attributes.Add("rel", "shortcut icon");
                        seoTag.Href = Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/Image/Large/" + dtimg.Rows[dtimg.Rows.Count - 1]["Image"].ToString();
                        Page.Header.Controls.Add(seoTag);
                    }

                }
                catch { }
            }

            if (Request.Url.OriginalString.Contains("Index.aspx"))
            {
                //Plctopmenu.Visible = false;
                //header.Visible = true;

                DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
                if (dtSiteSetting != null)
                {
                    if (dtSiteSetting.Rows.Count > 0)
                    {
                        Page.MetaKeywords = dtSiteSetting.Rows[0]["KeyWord"].ToString();
                        Page.MetaDescription = dtSiteSetting.Rows[0]["MetaDescription"].ToString();
                    }
                }
                DataTable Dt_Info = Portal.Info.SelectRow(1, true);
                if (Dt_Info.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Dt_Info.Rows[0]["Descroption"].ToString()))
                        Page.Title = getText(Function.GetNullString(Dt_Info.Rows[0]["Descroption"].ToString()));
                }

                //*********************************************************

                //Master.Visible = false;

            }
            else
            {
                //Plctopmenu.Visible = true;

            }
            //else
            //{
            //    Master.Visible = true;

            //}
            #endregion SetingPage

            int? Count = 0;
            if (Session["UserId"] != null)
            {
                //---------------------------shop--tedad sabad kharid

               // Count = TempOrder.GetCount(Convert.ToInt32(Session["UserId"]));
               // Plcresponsepage.Visible = true;
               // if (Count > 0)
                //    lblCountAll.Text = Count.ToString();

                //---------------------------shop

                //---------------------------credit------------------
                //DataTable dt = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"]));
                //if (dt.Rows.Count > 0)
                //{
                //    lblCredit.Text = "اعتبار مالی شما:" + SplitMoney(dt.Rows[0]["Credit"].ToString());
                //    lblName.Text = dt.Rows[0]["UserName"].ToString();
                //}
                ////-----------------------------ticket count---------------
                //int countFavorite = 0;
                //countFavorite = Portal.Ticket.GetCount(new object[] { "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "TickStatus", 0 });
                //if (countFavorite > 0)
                //{ lblfavoritcount.Text = "(" + countFavorite.ToString() + ")"; }
                //else
                //    lblfavoritcount.Visible = false;
                //---------------------------------------------------------

                //DataTable dtShopUser = ShopUser.SelectName(Convert.ToInt32(Session["UserId"].ToString()));
                //if (dt.Rows.Count > 0)
                //{
                  
                //}
               // divRegister.Visible = true;
                advertisingGuest.Visible = true;
                divRegister.Visible = false;
                //plcAdminPanel.Visible = false;
                //معرف
                //DataTable dtSiteSetting = SiteSetting.SelectRow();
                //if (dtSiteSetting.Rows.Count > 0)
                //{
                //    if (Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]))//اگر سیستم دارای معرف است
                //    {
                //        hfCreateLink.Visible = true;
                //        hfMyCredit.Visible = true;
                //    }
                //}
            }


            try
            {
                DataTable dt = new DataTable();
                dt = Portal.Image.SelectAllClient(3, null, 5,null,null, "Temp186Master");

                if (dt.Rows.Count > 0)
                {
                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }
            }
            catch
            {

            }
        }
    }
    protected void lbExit_Click(object sender, EventArgs e)
    {
        Session.Remove("UserId");
        Response.Redirect("~/Default.aspx");
    }
    protected void bascket_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ProductOrder.aspx");
    }
    //protected void lblFollowCode_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect("~/get_followcode.aspx");
    //}

    public string getText(string html)
    {
        Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }
    public bool GetLanguage()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        if (currentCulture.Name == "fa-IR")
            return true;
        else
            return false;
    }
    protected string GetUser_IP()
    {
        string VisitorsIPAddr = string.Empty;
        if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        {
            VisitorsIPAddr = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
        }
        else if (HttpContext.Current.Request.UserHostAddress.Length != 0)
        {
            VisitorsIPAddr = HttpContext.Current.Request.UserHostAddress;
        }
        return VisitorsIPAddr;
    }
    protected void lblExitAdmin_Click(object sender, EventArgs e)
    {

        Session.Remove("Admin");
        Response.Redirect("~/Default.aspx");
    }
}