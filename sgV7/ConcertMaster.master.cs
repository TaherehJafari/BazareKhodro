using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Globalization;
using System.Threading;

public partial class ConcertMaster : System.Web.UI.MasterPage
{
    public string Ico = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();
        //page icon 
        DataTable dtimg = Portal.Image.SelectAll(null, null, new object[] { "PositionId", "15", "Client", true, "MasterPage", ConfigurationManager.AppSettings["Master"].ToString() });
        
        if (dtimg.Rows.Count > 0)
        {
            try
            {
                if (!string.IsNullOrEmpty(dtimg.Rows[dtimg.Rows.Count - 1]["Image"].ToString()))
                    Ico = "../Upload/Image/Large/" + dtimg.Rows[dtimg.Rows.Count - 1]["Image"].ToString();
            }
            catch { }
        }
        //-------------------

        if (Request.Url.OriginalString.Contains("Index.aspx"))
        {
            DataTable Dt_Info =Portal.Info.SelectRow(1, true);
            if (Dt_Info.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Dt_Info.Rows[0]["Descroption"].ToString()))
                    Page.Title = getText(Function.GetNullString(Dt_Info.Rows[0]["Descroption"].ToString()));
            }
           
        }
       


        int? Count = 0;
        if (Session["UserId"] != null)
        {
            Count = TempOrder.GetCount(Convert.ToInt32(Session["UserId"]));
            //Plcresponsepage.Visible = true;
            //-----------------------------ticket count---------------
            // "SenderUserId", Convert.ToInt32(Session["UserId"])
            int countFavorite = 0;
            DataTable dtTicket = Portal.Ticket.SelectAll(null, null, new object[] { "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "TickStatus", 0 });
            for (int i = 0; i < dtTicket.Rows.Count; i++)
            {
                // if (dtTicket.Rows[i]["SenderUserId"].ToString() != Session["UserId"].ToString())
                {
                    //  if (dtTicket.Rows[i]["TickStatus"].ToString() == "0")
                    {
                        countFavorite += 1;
                    }
                }
            }
           
            //---------------------------------------------------------
            DataTable dt = ShopUser.SelectName(Convert.ToInt32(Session["UserId"].ToString()));
          
        }
        if (Count == 0 || Session["UserId"] == null)
        {
           

            //SateManagment stateManagement = new SateManagment();
            //Dictionary<string, string> keyValOld = (Dictionary<string, string>)stateManagement.GetMultipleUsingSingleKeyCookies("Data");
            //Count = keyValOld.Sum(x => Convert.ToInt32(x.Value));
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
    protected void lblFollowCode_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/get_followcode.aspx");
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        //SBResponse.Redirect("~/Search.aspx?se=" + txtsearch.Value);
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
