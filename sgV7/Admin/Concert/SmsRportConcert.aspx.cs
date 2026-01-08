using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_SmsRportConcert : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if ((Request.QueryString["KeyWord"] != null) && (Request.QueryString["SenderNumber"] != null) && (Request.QueryString["Mobile"] != null))
        {

            string smsMessage = SmsReport.GetSmsMessage(Request.QueryString["KeyWord"], Request.QueryString["Mobile"]);
            if (smsMessage.Length > 0)
            {
                SendSms(smsMessage, Request.QueryString["Mobile"]);  
            
            }
        
        
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void SendSms(string smsRemport,string Mobile)
    {
        try
        {
            


                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], getText(smsRemport));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(smsRemport), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                   

        }
        catch (Exception ex)
        {
        }
    }
}