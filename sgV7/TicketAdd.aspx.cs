using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.Services;
using System.IO;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

public partial class TicketAdd : System.Web.UI.Page
{
    //----------------------------صفحه ارسال تیکت------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtS = Portal.TbPublic.SelectAll(null, null, null, null, "TicketSetting", true);
            if (dtS != null && dtS.Rows.Count > 0)
            {
                if (dtS.Rows[0]["Value1"].ToString().ToLower() == "WithRegister".ToLower())
                    if (Session["UserId"] == null)
                        Response.Redirect("Login.aspx");
            }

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
            //else 
            //    Response.Redirect(Page.GetRouteUrl("Login", null), false);

            if (Request.QueryString["Id"] != null)
            {
                trFile.Visible = false;
                // divDetail.Visible = true;
                DataTable dtTicket = Portal.Ticket.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
                txtsubject.Text = dtTicket.Rows[0]["Subject"].ToString();
                txtContent.Text = dtTicket.Rows[0]["TickContent"].ToString();
                drpPriority.SelectedValue = dtTicket.Rows[0]["PriorityId"].ToString();
                drpTitle.SelectedValue = dtTicket.Rows[0]["TitleId"].ToString();
                chIsPrivate.Checked = Convert.ToBoolean(dtTicket.Rows[0]["IsPrivate"].ToString());
                //lblUserName.Text = dtTicket.Rows[0]["CreatBy"].ToString();
                DataRow dr_Status = Portal.Ticket.UpdateStatus(Convert.ToInt32(Request["Id"]), 1);
            }
            BindDrp();
        }
    }
    public void BindDrp()
    {
        DataTable ds = Portal.PublicTable.SelectTickList();
        //----------------
        DataTable dtTitle = Section.SelectActive();
        if (dtTitle.Rows.Count > 0)
        {
            drpTitle.DataSource = dtTitle;
            drpTitle.DataTextField = "Title";
            drpTitle.DataValueField = "Id";
            drpTitle.DataBind();
            Subject.Visible = true;
        }
        else
        {
            Subject.Visible = false;
        }
        // drpTitle.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpPriority.DataSource = ds;
        drpPriority.DataTextField = "Name";
        drpPriority.DataValueField = "Value";
        drpPriority.DataBind();
        //drpPriority.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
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

        DataRow Dr_Save = Portal.Ticket.InsertRow((Session["UserId"] == null ? null : Function.GetIntegerValue(Session["UserId"].ToString().Split('~')[0])), 0, 0, txtName.Text,
            txtsubject.Text.Replace("ی", "ی").Replace("ک", "ک"), Function.GetIntegerValue(drpTitle.SelectedValue),
            Convert.ToInt32(drpPriority.SelectedValue), txtContent.Text.Replace("ی", "ی").Replace("ک", "ک"), DateTime.Now, 0,
            new object[] { "FileUpload", fileUploadname, "IsPrivate",
                        chIsPrivate.Checked, "Id", Function.GetIntegerValue(Request["Id"]), "AudioName", hfFileName.Value });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                SendSmsToAdmin();
                if (string.IsNullOrEmpty(Dr_Save[2].ToString()))
                {
                    if (Session["UserId"] != null)
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", string.Format("alert('{0}');location.href='TicketList.aspx?UId=" + Session["UserId"].ToString().Split('~')[0] + "'", Resources.Resource.RegistrationWasSuccessful), true);
                    else
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", string.Format("alert('{0}');location.href='Default.aspx'", Resources.Resource.RegistrationWasSuccessful), true);
                }
                else
                {
                    if (Session["UserId"] != null)
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", " alert('" + string.Format(Resources.Resource.SuccessfullyTracking, Dr_Save[2].ToString()) + "');location.href='TicketList.aspx?UId=" + Session["UserId"].ToString().Split('~')[0] + "'", true);
                    else
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", " alert('" + string.Format(Resources.Resource.SuccessfullyTracking, Dr_Save[2].ToString()) + "');location.href='Default.aspx';", true);
                }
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
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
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
    public static string CopyVoice(string vFile, string destName)//string Path, string FileName, string FileNameDes)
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