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
public partial class Temp110Master_en : System.Web.UI.MasterPage
{
    protected void Page_Init(object sender, EventArgs e)
    {
       // Module_FavoriteList FavoriteList = (Module_FavoriteList)Page.LoadControl("~/Module/FavoriteList.ascx");
       // FavoriteList.DataBind();
       // plcFavoriteList.Controls.Add(FavoriteList);

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
           // Response.Filter = new GZipStream(Response.Filter,
           // CompressionMode.Compress);
            //Response.AddHeader("Content-Encoding", "gzip");
            Page.Header.DataBind();

            //*******************************************************
            #region SetingPage
            //page icon 
            DataTable dtimg = Portal.Image.SelectAllClient(15, null, null);
            if (dtimg!=null && dtimg.Rows.Count > 0)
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
            //else
            //{
            //    Master.Visible = true;

            //}
            #endregion SetingPage


            int? Count = 0;
            if (Session["UserId"] != null)
            {
                //---------------------------shop--tedad sabad kharid

                Count = TempOrder.GetCount(Convert.ToInt32(Session["UserId"]));
                Plcresponsepage.Visible = true;
                if (Count > 0)
                    lblCountAll.Text = Count.ToString();

                //---------------------------shop


                //-----------------------------ticket count---------------
                int countFavorite = 0;
                countFavorite = Portal.Ticket.GetCount(new object[] { "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "TickStatus", 0 });
                if (countFavorite > 0)
                { lblfavoritcount.Text = "(" + countFavorite.ToString() + ")"; }
                else
                    lblfavoritcount.Visible = false;
                //---------------------------------------------------------

                DataTable dt = ShopUser.SelectName(Convert.ToInt32(Session["UserId"].ToString()));
                if (dt.Rows.Count > 0)
                {
                    lblName.Text = dt.Rows[0]["UserName"].ToString();
                }
                divRegister.Visible = false;
                advertisingGuest.Visible = true;

                //معرف
                DataTable dtSiteSetting = SiteSetting.SelectRow();
                if (dtSiteSetting.Rows.Count > 0)
                {
                    if (Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]))//اگر سیستم دارای معرف است
                    {
                        hfCreateLink.Visible = true;
                        hfMyCredit.Visible = true;
                    }
                }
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
}
