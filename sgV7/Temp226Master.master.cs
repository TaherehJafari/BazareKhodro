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

public partial class Temp226Master : System.Web.UI.MasterPage
{
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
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


    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Response.Filter = new GZipStream(Response.Filter, CompressionMode.Compress);
            //Response.AddHeader("Content-Encoding", "gzip");
            Page.Header.DataBind();

            //if (Session["UserId"] != null)
            //{
            //    //---------------------------shop--tedad sabad kharid

            //    int? Count = TempOrder.GetCount(Convert.ToInt32(Session["UserId"]));
            //    if (Count > 0)
            //        lblCountAll.Text = Count.ToString();
            //}
            //else
            //{
            //    SateManagment stateManagement = new SateManagment();
            //    lblCountAll.Text = stateManagement.GetCount("Basket").ToString();
            //}
            if (!IsPostBack)
            {
                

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

                   
                }
                else
                {
                  

                }
            
                #endregion SetingPage

              
                //if (Session["UserId"] != null)
                //{
                //    //---------------------------shop--tedad sabad kharid

                //    Plcresponsepage.Visible = true;
                
                //    //---------------------------shop

                //    //---------------------------credit------------------
                //    DataTable dt = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"]));
                //    if (dt.Rows.Count > 0)
                //    {
                //        lblCredit.Text = "اعتبار مالی شما:" + SplitMoney(dt.Rows[0]["Credit"].ToString());
                //        lblName.Text = dt.Rows[0]["UserName"].ToString();
                //    }
                //    //-----------------------------ticket count---------------
                //    int countFavorite = 0;
                //    countFavorite = Portal.Ticket.GetCount(new object[] { "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "TickStatus", 0 });
                //    if (countFavorite > 0)
                //    { lblfavoritcount.Text = "(" + countFavorite.ToString() + ")"; }
                //    else
                //        lblfavoritcount.Visible = false;
                //    //---------------------------------------------------------

                 
                //    advertisingGuest.Visible = true;

                //    //معرف
                //    DataTable dtSiteSetting = SiteSetting.SelectRow();
                //    if (dtSiteSetting.Rows.Count > 0)
                //    {
                //        if (Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]))//اگر سیستم دارای معرف است
                //        {
                //            hfCreateLink.Visible = true;
                //            hfMyCredit.Visible = true;
                //        }
                //    }
                //}
               
            }

        }
    }

    public string getText(string html)
    {
        Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }

}