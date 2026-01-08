using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TicketStatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        { 
            UpdateCaptchaText();
            Img_Captcha.ImageUrl = "~/GenerateCaptcha.ashx";

        }
    }

    [WebMethod(EnableSession = true)]
    public static void UpdateCaptchaText()
    {
        var GuID = Guid.NewGuid().ToString().Substring(0, 6);

        while (GuID == Guid.Empty.ToString())
            GuID = Guid.NewGuid().ToString().Substring(0, 6);

        HttpContext.Current.Session["captcha"] = GuID;

    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCaptcha.Text.ToLower() != HttpContext.Current.Session["captcha"].ToString().ToLower())
                throw (new Exception(Resources.Resource.CaptchaError));

            string Message = null;
            LblMessage.Text = "";
            DataTable dt = Portal.ConcertTicket.Search(Convert.ToInt32(TxtTicketId.Text), TxtMobile.Text, ref Message);

            if (string.IsNullOrEmpty(Message))
            {
                if (dt.Rows.Count > 0)
                {
                    PlcSearch.Visible = false;
                    PlcMessage.Visible = true;
                    //btnDownload.NavigateUrl = "~/ShowTicketMini.ashx?i=" + dt.Rows[0]["TicketId"].ToString() + "&g=" + dt.Rows[0]["TrackingCode"].ToString();
                    int? AdminId = null;
                    if (Session["Admin"] != null)
                        AdminId = Int32.Parse(Session["Admin"].ToString());
                    DataTable dtinfo = null;
                    if (dt.Rows[0]["HallId"] != null && dt.Rows[0]["HallId"].ToString().Length>0)
                    {
                        if (dt.Rows[0]["HallType"].ToString() == "1")//سالن های ورزشی
                        {
                            if (Int16.Parse(dt.Rows[0]["ConfirmInstallPaymentStatus"].ToString()) == 1)//پرداخت به صورت اقساطی از سمت مدیریت تایید شده و یا اصلا پرداخت اقساطی ندارد
                                dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                            else
                            {
                                lblmsg.Text = " دانلود بلیت های اقساطی ،قبل از تایید چک های صادر شده فعال  نمی باشد.";
                                divmsg.Visible = true;
                            }
                        }
                        else if (dt.Rows[0]["HallType"].ToString() == "4")//مشاوره
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintCounselingCenter", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        else if (dt.Rows[0]["HallType"].ToString() == "3") //سالن اجتماعات
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintConferenceHall", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        else if (dt.Rows[0]["HallType"].ToString() == "5") //5 مراکز تفریحی
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintForPlace", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        else if (dt.Rows[0]["HallType"].ToString() == "6") //6 باغ های بانوان
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintForGarden", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        else if (dt.Rows[0]["HallType"].ToString() == "7") //7 میعاد شبانه
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintForMead", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        else if (dt.Rows[0]["HallType"].ToString() == "8") // خانه خلاقیت
                            dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintForCreativeHouse", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        RpPrint.DataSource = dtinfo;
                    }
                    else
                    {
                        dtinfo = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dt.Rows[0]["TicketId"].ToString()), dt.Rows[0]["TrackingCode"].ToString(), true);
                        RpPrint.DataSource = dtinfo;
                    }
                    RpPrint.DataBind();


                    //ShowConcertTicket.TicketId =Convert.ToInt32(  dt.Rows[0]["TicketId"]);
                    //ShowConcertTicket.refresh();

                }

            }
            else
            {
                LblMessage.Visible = true;
                LblMessage.Text = Message;
            }
               

        }
        catch (Exception ex)
        {
            LblMessage.Visible = true;
            LblMessage.Text = ex.Message;
        }

    }

}