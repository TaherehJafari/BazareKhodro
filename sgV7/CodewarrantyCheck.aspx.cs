using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using Portal;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Net;
using System.Text;

public partial class News : System.Web.UI.Page
{
    public static DataTable dtCode = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
          



        }
    }



    protected void BtnSave_Click(object sender, EventArgs e)
    {
        dtCode = Barcode.SelectAll(null, null, new object[] { "Barcode", txtBarcode.Text });
        if (dtCode.Rows.Count > 0)
        {
            divDetail.Visible = true;
            dvCodewarranty.DataSource = dtCode;
            dvCodewarranty.DataBind();
            int result = DateTime.Compare(DateTime.Parse(dtCode.Rows[0]["ExpireDate"].ToString()), DateTime.Now.Date);
            if ((result < 0) || (Function.GetIntegerValue(dtCode.Rows[0]["CustomerId"]) != null))//expire date
            {
                divshowInfo.Visible = true;
                DetailsViewInfo.DataSource = dtCode;
                DetailsViewInfo.DataBind();
                btnActiceCode.Visible = false;

            }
            else
            {
                divshowInfo.Visible = false;
                btnActiceCode.Visible = true;
            }
        }
        else
        {
            divDetail.Visible = false;
            MessageBox.Message = "کد گارانتی وارد شده معتبر نمی باشد";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;
        
        
        }
    }
    protected void btnActiceCode_Click(object sender, EventArgs e)
    {
        if (Function.GetIntegerValue(dtCode.Rows[0]["CustomerId"].ToString()) == null)
        {
            //اولین بار است که برای ثبت کد گارانتی اقدام می کند
            divInsertInfo.Visible = true;
            divshowInfo.Visible = false;
        }
        else
        {
            divInsertInfo.Visible = false;
            divshowInfo.Visible = true;

        }
    }
    protected void btnsaveInfo_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = CustomerDetail.InsertRow(txtName.Text, txtFamily.Text, null, "", txtMobile.Text, "", "", "", true, DateTime.Now, "", (DateTime)Function.ConvertToMiladi(txtBrithDayDate.Text), txtCodeMeli.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Weight", Function.GetIntegerValue(txtWeight.Text) });
         int customerId = Int32.Parse(Dr_Save[2].ToString());
         Barcode.updateCustomerId(customerId, Int32.Parse(dtCode.Rows[0]["Id"].ToString()));
         DataTable dtinfo= Info.SelectAll(null, null, new object[] { "PublicId", "38"}); //38 for message
         MessageBox.Message = dtinfo.Rows[0]["Descroption"].ToString();
        MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
        MessageBox.Visible = true;
        divInsertInfo.Visible = false;
        btnActiceCode.Visible = false;
        SendSms(txtBarcode.Text, txtName.Text + " " + txtFamily.Text, txtMobile.Text);

    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void SendSms(string Code, string Name,string Mobile)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(30, false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Name).Replace("{3}", Code).Replace("{4}", Function.ConvertToShamsi(DateTime.Now));
                


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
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
                            _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }
   
}