using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Portal;
using System.Collections.Specialized;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

public partial class Admin_FormBuilderQuestion : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            txtDescriprion.SettingsHtmlEditing.AllowFormElements = true;
            if (Request.QueryString["Id"] != null)
            {
                Module_FBRender Module_FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
                Module_FBRender.IdForm = Int32.Parse(Request.QueryString["FBId"]);
                Module_FBRender.IdInfo = Int32.Parse(Request.QueryString["Id"]);
                Module_FBRender.EditableTextbox = false;
                Module_FBRender.CheckShowInBrief = true;
                Module_FBRender.IsAdmin = true;
                Module_FBRender.DataBind();
                plcinfo.Controls.Add(Module_FBRender);
            }
            DataTable dt= FormBuilderQuestion.SelectAll(null, null, Int32.Parse(Request.QueryString["Id"]));
            rpQuestion.DataSource = dt;
            rpQuestion.DataBind();
            drpTypeSend.DataSource = Form_TypeSend.SelectAll(Convert.ToInt32(Request.QueryString["FBId"]));
            drpTypeSend.DataTextField = "Title";
            drpTypeSend.DataValueField = "Id";
            drpTypeSend.DataBind();
            drpTypeSend.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            if(dt.Rows.Count>0)
            drpTypeSend.SelectedValue = dt.Rows[0]["Form_TypeSendId"].ToString();
        }
    }
    protected void txtDescriprion_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        //e.Handled = false;
    }
    protected void Confirm_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = FormBuilderQuestion.InsertRow(Int32.Parse(Request.QueryString["Id"]), txtDescriprion.Html, Int32.Parse(Session["Admin"].ToString()), 0,Int32.Parse(drpTypeSend.SelectedValue));
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {

                FireOutPut();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    private void FireOutPut()
    {
        if (drpTypeSend.SelectedValue != "")
        {
            DataTable dt = FormBuilderOutput.SelectAllInfo(Convert.ToInt32(Request.QueryString["FBId"]), Convert.ToInt32(Request.QueryString["Id"]));

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {

                    DataTable dtTypeSend = Form_TypeSend.SelectRow(Convert.ToInt32(drpTypeSend.SelectedValue));
                    if (dtTypeSend.Rows[0]["SmsText"].ToString().Length > 0)
                    {
                        string userMob = dt.Rows[0]["userMob"].ToString();
                        if (userMob != string.Empty)
                        {
                            string Text = dtTypeSend.Rows[0]["SmsText"].ToString();
                            if (Text != string.Empty)
                                SendSMS(Text, userMob);
                        }
                    }
                    else if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsStepStatusSendSms"]))
                    {

                        string userMob = dt.Rows[0]["userMob"].ToString();
                        if (userMob != string.Empty)
                        {
                            string Text = dt.Rows[0]["StepStatusSendSmsText"].ToString();
                            if (Text != string.Empty)
                                SendSMS(Text, userMob);
                        }





                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsStepStatusSendEmail"]))
                    {
                        string userEmail = dt.Rows[0]["userEmail"].ToString();
                        if (userEmail != string.Empty)
                        {
                            string Subject = dtTypeSend.Rows[0]["SubjectEmail"].ToString();
                            string Text = dtTypeSend.Rows[0]["BodyEmail"].ToString();
                            if (Text != string.Empty)
                                SendEmail(Subject, Text, userEmail);
                        }
                    }
                }
            }
        }
    }
    private void SendSMS(string Text, string userMob)
    {
        try
        {
            DataTable dt = SettingsPost.SelectRow(1);
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

            if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
            {
                string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                NameValueCollection _NameValueCollection = new NameValueCollection();
                for (int i = 0; i < userMob.Split(',').Length; i++)
                {
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], userMob.Split(',')[i]);
                    _NameValueCollection.Add(Array[4], getText(Text));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                }
            }

        }
        catch (Exception ex)
        {
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendEmail(string Subject, string Text, string userEmail)
    {
        try
        {

            DataTable dt = SettingsPost.SelectRow(2);
            for (int i = 0; i < userEmail.Split(',').Length; i++)
                SendMail(Subject, userEmail.Split(',')[i], Text, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());

        }

        catch (Exception ex)
        {

        }
    }

    private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    {
        string Subj = MailSubject;
        SmtpClient smtp = new SmtpClient();
        MailMessage mal = new MailMessage();

        mal.To.Add(ToMailAddress);
        mal.Subject = MailSubject;
        mal.SubjectEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;
        mal.From = new MailAddress(MailAddressName, MailSubject);
        mal.BodyEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;

        mal.Body = Body;
        mal.Headers.Add("X-Subscribe-Email", MailAddressName);
        mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
        mal.Headers.Add("Errors-To", MailAddressName);
        mal.Headers.Add("List-Owner", MailAddressName);
        // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
        //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
        mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

        mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
        mal.Priority = MailPriority.High;

        smtp.UseDefaultCredentials = false;
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
        smtp.Credentials = net;
        smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

        if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
        {
            smtp.Port = 587;
            smtp.EnableSsl = true;
        }
        else
        {
            if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
            {
                try
                {
                    smtp.EnableSsl = true;
                    smtp.Port = 587;
                }
                catch { }
            }
            else
            {
                try
                {
                    smtp.EnableSsl = false;
                    smtp.Port = 25;

                }
                catch { }
            }
        }

        try
        {
            smtp.Send(mal);
            return true;
        }
        catch (SmtpException ex)
        {
            return false;
        }
    }

    protected void rpQuestion_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Session["Admin"] != null)
            {
                Label lblUser = (Label)e.Item.FindControl("lblUserId");

                if (lblUser.Text == Session["Admin"].ToString())
                    ((HtmlGenericControl)(e.Item.FindControl("divRoot"))).Attributes["class"] = "panel panel-info col-md-12 noPad";
                else
                    ((HtmlGenericControl)(e.Item.FindControl("divRoot"))).Attributes["class"] = "panel panel-success col-md-12 noPad";
            }

        }
    }
}