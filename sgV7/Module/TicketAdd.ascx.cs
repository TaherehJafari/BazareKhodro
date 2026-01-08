using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_TicketAdd : System.Web.UI.UserControl
{
    public int ParentId { get; set; }
    public int? TId { get; set; }
    public int? TitleId { get; set; }
    protected void Page_Init(object sender, EventArgs e)
    {
        ucLogin.CloseLogin += new Module_Login.CloseModalBoxEvent(CloseLoginModal);
    }
    public void CloseLoginModal()
    {
        divLogin.Style.Add(HtmlTextWriterStyle.Display, "none");
        divAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dtS = Portal.TbPublic.SelectAll(null, null, null, null, "TicketSetting", true);
        if (dtS != null && dtS.Rows.Count > 0)
        {
            if (dtS.Rows[0]["Value1"].ToString().ToLower() == "WithRegister".ToLower())
            {
                if (Session["UserId"] == null || Session["UserId"].ToString().Split('~')[0] == string.Empty)
                {
                    divAdd.Style.Add(HtmlTextWriterStyle.Display, "none");
                    divLogin.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    ucLogin.IsPopup = true;
                }
                else
                {
                    divLogin.Style.Add(HtmlTextWriterStyle.Display, "none");
                    divAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
                }
            }
            else
            {
                divLogin.Style.Add(HtmlTextWriterStyle.Display, "none");
                divAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
            }
        }
        else
        {
            divLogin.Style.Add(HtmlTextWriterStyle.Display, "none");
            divAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
        }

        if (!IsPostBack)
        {

            if (Session["UserId"] != null)
            {
                DataTable dt = CMSUser.SelectName(Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));
                if (dt != null && dt.Rows.Count > 0)

                {
                    txtName.Text = dt.Rows[0]["UserName"].ToString();
                    trIsPrivate.Visible = true;
                }
            }
            else
                txtName.Enabled = true;

            BindDrp();
            if (ParentId > 0)
                if (TId != null && TId > 0)
                {
                    trFile.Visible = false;
                    DataTable dtTicket = Portal.Ticket.SelectRow(Convert.ToInt32(TId));
                    txtsubject.Text = dtTicket.Rows[0]["Subject"].ToString();
                    txtContent.Text = dtTicket.Rows[0]["TickContent"].ToString();
                    drpPriority.SelectedValue = dtTicket.Rows[0]["PriorityId"].ToString();
                    drpTitle.SelectedValue = dtTicket.Rows[0]["TitleId"].ToString();
                    chIsPrivate.Checked = Convert.ToBoolean(dtTicket.Rows[0]["IsPrivate"].ToString());
                    DataRow dr_Status = Portal.Ticket.UpdateStatus(Convert.ToInt32(TId), 1);
                }
        }
    }
    public void ReloadModule()
    {
        hfPId.Value = ParentId.ToString();
        Page_Load(null, null);
    }
    public void HideControls()
    {
        divPriority.Visible = false;
    }

    public void BindDrp()
    {
        DataTable dtTitle = Section.SelectActive();
        if (dtTitle.Rows.Count > 0)
        {
            drpTitle.DataSource = dtTitle;
            drpTitle.DataTextField = "Title";
            drpTitle.DataValueField = "Id";
            drpTitle.DataBind();
            if (ParentId == 0)
                Subject.Visible = true;
            if (TitleId != null && TitleId > 0)
                drpTitle.SelectedValue = TitleId.ToString();
        }
        else
            Subject.Visible = false;

        //-----------------
        DataTable ds = Portal.PublicTable.SelectTickList();
        drpPriority.DataSource = ds;
        drpPriority.DataTextField = "Name";
        drpPriority.DataValueField = "Value";
        drpPriority.DataBind();
    }
    protected void btnSubmit2_Click(object sender, EventArgs e)
    {
        int userId = 0;
        string fileUploadname = null;
        string uploadId = null;

        if (ddd.Value.Trim() != string.Empty)
        {
            byte[] byteAry = Convert.FromBase64String(ddd.Value.Replace("data:audio/ogg;base64,", ""));
            MemoryStream stream = new MemoryStream(byteAry);

            FileStream file = new FileStream((HttpContext.Current.Server.MapPath(@"~\Upload\FileUpload\Ticket\" + hfFileName.Value)), FileMode.Create, FileAccess.Write);
            stream.WriteTo(file);
            file.Close();
            stream.Close();
        }

        if (FileUpload.HasFile)
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

            if ((extension != ".jpg") && (extension != ".gif") && (extension != ".png") && (extension != ".jpeg") && (extension != ".ico") && (extension != ".bmp") &&
                (extension != ".pdf") && (extension != ".xls") && (extension != ".DOC") && (extension != ".DOCx") && (extension != ".XLSX") && (extension != ".svg"))
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('پسوند فایل انتخابی جزو پسوندهای مجاز نمی باشد');", true);
                return;
            }

            if (FileUpload.FileName != "")
                fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;

            string directory = Server.MapPath(@"~\Upload\FileUpload\Ticket\\");
            FileUpload.SaveAs(directory + fileUploadname);
        }

        if (hfPId.Value != string.Empty)
            ParentId = Convert.ToInt32(hfPId.Value);

        DataRow Dr_Save = Portal.Ticket.InsertRow((Session["UserId"] == null ? null : Function.GetIntegerValue(Session["UserId"].ToString().Split('~')[0])), 0, ParentId, txtName.Text,
            txtsubject.Text.Replace("ی", "ی").Replace("ک", "ک"), Function.GetIntegerValue(drpTitle.SelectedValue),
            Convert.ToInt32(drpPriority.SelectedValue), txtContent.Text.Replace("ی", "ی").Replace("ک", "ک"), DateTime.Now, 0,
            new object[] { "FileUpload", fileUploadname, "IsPrivate",
                        chIsPrivate.Checked, "Id", Function.GetIntegerValue(TId), "AudioName", hfFileName.Value });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                SendSmsToAdmin();
                string strMsg = string.Empty;
                if (string.IsNullOrEmpty(Dr_Save[2].ToString()))
                {
                    strMsg = string.Format("alert('{0}');", Resources.Resource.RegistrationWasSuccessful);
                    if (Session["UserId"] != null)
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", strMsg, true);
                }
                else
                {
                    strMsg = "alert('" + string.Format(Resources.Resource.SuccessfullyTracking, Dr_Save[2].ToString()) + "');";
                    if (Session["UserId"] != null)
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", strMsg, true);
                    else
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", strMsg, true);
                }
                hfPId.Value = string.Empty;
                ddd.Value = string.Empty;
                txtContent.Text = txtName.Text = txtsubject.Text = string.Empty;
                drpTitle.SelectedIndex = 0;
                drpPriority.SelectedIndex = 0;

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('" + Resources.Resource.ErrorRegistration + "');", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('" + Resources.Resource.ErrorRegistration + "');", true);
        }
    }
    private void SendSmsToAdmin()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(43, false);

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
                string userName = "ناشناس";
                if (Session["UserId"] != null)
                {
                    DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));
                    userName = dtShopUser.Rows[0]["UserName"].ToString();
                }
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", userName);

                DataTable dtAdminmob = Portal.User.SelectAll(null, null, new object[] { "IsSysAdmin", true });

                DataView view = new DataView(dtAdminmob);
                DataTable dtAdmin = view.ToTable(true, "Mobile");
                for (int i = 0; i < dtAdmin.Rows.Count; i++)
                {

                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();


                        _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                        _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                        _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                        _NameValueCollection.Add(Array[3], dtAdmin.Rows[0]["Mobile"].ToString());
                        _NameValueCollection.Add(Array[4], getText(desc));

                        WebClient _CLIENT = new WebClient();
                        byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                        string result = System.Text.Encoding.UTF8.GetString(response);

                        //------ثبت ارسال در دیتابیس
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(TId) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                int sendId = Convert.ToInt32(Dr_Save[2]);
                                StringBuilder _Sb = new StringBuilder();
                                _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString().Split('~')[0] + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                Send.InsertUser(_Sb.ToString(), sendId, 5);
                            }
                        }
                    }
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

    [WebMethod]
    public static string CopyVoice(string vFile, string destName)
    {
        try
        {
            byte[] byteAry = Convert.FromBase64String(vFile.Replace("data:audio/ogg;base64,", ""));
            MemoryStream stream = new MemoryStream(byteAry);

            FileStream file = new FileStream((HttpContext.Current.Server.MapPath(@"~\Upload\FileUpload\Ticket\" + destName)), FileMode.Create, FileAccess.Write);
            stream.WriteTo(file);
            file.Close();
            stream.Close();

            return "1";
        }
        catch (Exception ex)
        { return "0"; }
    }
}