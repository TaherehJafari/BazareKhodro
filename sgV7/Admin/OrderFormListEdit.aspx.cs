using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_OrderFormListEdit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDrP();
        }

            DataSet ds = OrderFormResualt.SelectRowAdmin(new object[] { "Id", Convert.ToInt32(Request["Id"]) });
            if (ds != null)
            {
                DataTable dt = ds.Tables[0];
                DataTable dtFields = ds.Tables[1];

                if (dtFields.Rows.Count > 0)
                {
                    // ViewState["Id"] = dt.Rows[0]["Id"].ToString();
                    if (!IsPostBack)
                    {
                        if (Request["Id"] != null)
                        {
                            txtDate.Text = dt.Rows[0]["CreateDate"].ToString();
                            txtDescription.Text = dt.Rows[0]["Description"].ToString().Replace("\r\n", Environment.NewLine);
                            txtPrice.Text = dt.Rows[0]["Price"].ToString();
                            lblPriceDesc.Text = dt.Rows[0]["PriceDesc"].ToString();
                            txtprepareTime.Text = dt.Rows[0]["prepareTime"].ToString();
                        }
                        drpStatus.SelectedValue = dt.Rows[0]["Status"].ToString();

                        if (drpStatus.SelectedValue == "2")
                            ViewState["IsEdit"] = "1";
                    }

                    lblFactor.Text = dt.Rows[0]["FactorNumber"].ToString();
                    lblPaymnt.Text = dt.Rows[0]["PaymntNumber"].ToString();

                    if (drpStatus.SelectedValue == "3" || drpStatus.SelectedValue == "4") //اگر پرداخت شده یا ارسال شده بود
                    {
                        pnlPaymnt.Visible = true;
                        lblPaymntPrice.Text = dt.Rows[0]["Price"].ToString();
                        lblTransfer.Text = dt.Rows[0]["TransferTitle"].ToString();
                        LblAllPrice.Text = dt.Rows[0]["ALLPrice"].ToString();
                        lblbank.Text = dt.Rows[0]["paydesc"].ToString();
                        //lblTrackingcod.Text = dt.Rows[0]["TrackingBank"].ToString();
                        lblPayDate.Text = dt.Rows[0]["PayDate"].ToString();
                    }

                    if (dtFields.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtFields.Rows.Count; i++)
                        {
                            switch (dtFields.Rows[i]["Type"].ToString())
                            {
                                case ("4"):
                                    HtmlGenericControl div = new HtmlGenericControl();
                                    div.Attributes.Add("class", "divFields");

                                    Label lblTitlefile = new Label();
                                    lblTitlefile.Text = dtFields.Rows[i]["FieldTitle"].ToString() + " : ";
                                    Button btnFile = new Button();
                                    if (!string.IsNullOrEmpty(dtFields.Rows[i]["FieldValue"].ToString()))
                                    {
                                        btnFile.CommandArgument = dtFields.Rows[i]["FieldValue"].ToString();
                                        btnFile.Text = dtFields.Rows[i]["FieldValue"].ToString().Split('_')[1].Split('.')[0];
                                        btnFile.Click += new EventHandler(btnDownload_Click);
                                    }
                                    else
                                    {
                                        btnFile.Text = "فایلی وجود ندارد";
                                        btnFile.Enabled = false;
                                    }
                                    //Label lblFieldValue = new Label();
                                    //lblFieldValue.Text = dtFields.Rows[i]["FieldValue"].ToString();
                                    div.Controls.Add(lblTitlefile);
                                    div.Controls.Add(btnFile);
                                    dvFields.Controls.Add(div);
                                    break;

                                case ("2"):
                                    HtmlGenericControl divch = new HtmlGenericControl();
                                    divch.Attributes.Add("class", "divFields");

                                    //Label lblTitle = new Label();
                                    //lblTitle.Text = dtFields.Rows[i]["FieldTitle"].ToString() + " : ";
                                    CheckBox chvalue = new CheckBox();
                                    chvalue.Text = dtFields.Rows[i]["FieldTitle"].ToString();
                                    chvalue.Enabled = false;
                                    chvalue.Checked = Convert.ToBoolean(Convert.ToInt32(dtFields.Rows[i]["FieldValue"]));
                                    // lblFieldValue.Text = dtFields.Rows[i]["FieldValue"].ToString();
                                    divch.Controls.Add(chvalue);
                                    dvFields.Controls.Add(divch);
                                    break;

                                default:
                                    HtmlGenericControl divlbl = new HtmlGenericControl();
                                    divlbl.Attributes.Add("class", "divFields");

                                    Label lblTitle = new Label();
                                    lblTitle.Text = dtFields.Rows[i]["FieldTitle"].ToString() + " : ";
                                    Label lblFieldValue = new Label();
                                    lblFieldValue.Text = dtFields.Rows[i]["FieldValue"].ToString();
                                    divlbl.Controls.Add(lblTitle);
                                    divlbl.Controls.Add(lblFieldValue);
                                    dvFields.Controls.Add(divlbl);
                                    break;
                            }

                        }
                    }
                }
            }
        
    }
    private void BindDrP()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "OrderFormStatus" });
        drpStatus.DataSource = dt;
        drpStatus.DataTextField = "Name";
        drpStatus.DataValueField = "Value";
        drpStatus.DataBind();
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;
          
            Response.ContentType = "application/octet-stream";

            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\OrderFiles\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
            Response.BufferOutput = true; 
            Response.OutputStream.Write(Content, 0, Content.Length);
            Response.End();
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
          DataRow Dr_Save = OrderFormResualt.UpdateOrderStatus(Convert.ToInt32(Request["Id"]), Convert.ToInt16(drpStatus.SelectedValue),txtDescription.Text, Function.GetLongValue(txtPrice.Text), Function.GetIntegerValue(txtprepareTime.Text), Function.GetIntegerValue(Session["Admin"]));
       
          if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    if (drpStatus.SelectedValue == "2" && (ViewState["IsEdit"] == null ||ViewState["IsEdit"].ToString() != "2"))//اگر قبلا تائید شده و صرفا جهت ویرایش فرم باز شده است
                    {
                        SendSms(Request["Id"].ToString());
                        SendEmail(Request["Id"].ToString());
                    }
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);      
    
    }
        
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSms(string id)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(27,false);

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

                DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 3, "id", id });
                string mobile = dtSend.Rows[0]["TextValue"].ToString();

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{6}", dtSend.Rows[0]["prepareTime"].ToString());
                
                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            //int sendId = Convert.ToInt32(Dr_Save[2]);
                            //StringBuilder _Sb = new StringBuilder();
                            //_Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            //Send.InsertUser(_Sb.ToString(), sendId, 7);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }

    private void SendEmail(string id)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(4, true);

            DataTable dt = SettingsPost.SelectRow(2);
            
            Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
            string MySite = "http://" + url.Authority;
            string SiteName = "";

            if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
            {
                DataTable dtsetting = SiteSetting.SelectRow();
                SiteName = dtsetting.Rows[0]["SiteName"].ToString();
            }
            DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 4, "id", id });
            string Email = dtSend.Rows[0]["TextValue"].ToString();

            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
            string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{5}", dtSend.Rows[0]["prepareTime"].ToString());


            bool statues = SendMail(dtDescription.Rows[0]["Title"].ToString(), Email, desc, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());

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


}