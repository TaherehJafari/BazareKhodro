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

public partial class ContactUs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        //if (!IsPostBack)
        //    BindDrp();
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        string fileUploadname = null;
        string uploadId = null;

        if (FileUpload.HasFile)
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

            if ((extension != ".jpg") && (extension != ".gif") && (extension != ".png") && (extension != ".jpeg") && (extension != ".ico") && (extension != ".bmp") &&
                (extension != ".pdf") && (extension != ".xls") && (extension != ".DOC") && (extension != ".DOCx") && (extension != ".XLSX") && (extension != ".svg") &&
                (extension != ".MP3") && (extension != ".wav") && (extension != ".wmv"))
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('پسوند فایل انتخابی جزو پسوندهای مجاز نمی باشد');", true);
                return;
            }

            if (FileUpload.FileName != "")
                fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
            //if (FileUpload.FileName != "" && hfImagename.Value != "")
            //    name = hfImagename.Value.Split('.')[0] + extension;

            string directory = Server.MapPath(@"~\Upload\FileUpload\ContactUs\\");
            // hfImagename.Value = name;

            FileUpload.SaveAs(directory + fileUploadname);
        }
        DataRow Dr_Save = Portal.ContactUs.InsertRow(txtName.Text, txtFamily.Text, txtEmail.Text, txtMobile.Text, txtTitle.Text, txtContact.Text, DateTime.Now, new object[] {  "FileNam", fileUploadname });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Resources.Resource.RegistrationWasSuccessful), true);

                SendSms();
                txtContact.Text = "";
                txtEmail.Text = "";
                txtFamily.Text = "";
                txtMobile.Text = "";
                txtName.Text = "";
                txtTitle.Text = "";            
            }
        }
    }

    private void SendSms()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(19,false);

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
                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], txtMobile.Text);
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
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");//tamas ba ma session["userId"] nadarad

                            Send.InsertUser(_Sb.ToString(), sendId,3);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    //public void BindDrp()
    //{
       
    //    DataTable dtTitle = ContactUsSection.SelectActive();
    //    if (dtTitle.Rows.Count > 0)
    //    {
    //        drpTitle.DataSource = dtTitle;
    //        drpTitle.DataTextField = "Title";
    //        drpTitle.DataValueField = "Id";
    //        drpTitle.DataBind();
    //    }
    //    else
    //        dvSection.Visible = false;
    //    // drpTitle.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
       
    //}
   
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
   
}