using Portal;
using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.UI.HtmlControls;

public partial class Temp225Master : System.Web.UI.MasterPage
{
  
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
           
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
            int? Count = 0;
            if (Session["UserId"] != null)
            {
                //---------------------------shop--tedad sabad kharid

                Count = TempOrder.GetCount(Convert.ToInt32(Session["UserId"]));
                if (Count > 0)
                    lblCountAll.Text = Count.ToString();
                // Plcresponsepage.Visible = true;
                //---------------------------shop

                //---------------------------credit------------------
                DataTable dt = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"]));
                if (dt.Rows.Count > 0)
                {
                    // lblCredit.Text = "اعتبار مالی شما:" + SplitMoney(dt.Rows[0]["Credit"].ToString());
                    //lblName.Text = dt.Rows[0]["UserName"].ToString();
                }
                //-----------------------------ticket count---------------
                int countFavorite = 0;
                countFavorite = Portal.Ticket.GetCount(new object[] { "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "TickStatus", 0 });
                // if (countFavorite > 0)
                //{ 
                //lblfavoritcount.Text = "(" + countFavorite.ToString() + ")"; }
                //else
                //lblfavoritcount.Visible = false;
                //---------------------------------------------------------

                //DataTable dtShopUser = ShopUser.SelectName(Convert.ToInt32(Session["UserId"].ToString()));
                //if (dt.Rows.Count > 0)
                //{

                //}
                //divRegister.Visible = false;
                // advertisingGuest.Visible = true;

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
        }
    }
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