using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfProducerAdd : System.Web.UI.Page
{
    private int? ProducerId
    {
        get
        {
            if (ViewState["ProducerId"] != null && ViewState["ProducerId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProducerId"].ToString());
            else
                return null;
        }
        set { ViewState["ProducerId"] = value; }
    }
    private int Id
    {
        get
        {
            if (ViewState["Id"] != null && ViewState["Id"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["Id"].ToString());
            else
                return -1;
        }
        set { ViewState["Id"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Id = Convert.ToInt32(Request["Id"].ToString());
            DataTable dtInfo = senfProducer.SelectAll(0, 2, new object[] { "Id", Id });
            if (dtInfo != null && dtInfo.Rows.Count > 0)
            {
                BindDropDown();
                ProducerId = Convert.ToInt32(dtInfo.Rows[0]["UserId"].ToString());
                txtAddress.Text = dtInfo.Rows[0]["Address"].ToString();
                txtDescription.Text = dtInfo.Rows[0]["Description"].ToString();
                txtEmail.Text = dtInfo.Rows[0]["Email"].ToString();
                txtInstagram.Text = dtInfo.Rows[0]["Instagram"].ToString();
                txtManager.Text = dtInfo.Rows[0]["Manager"].ToString();
                txtMobile.Text = dtInfo.Rows[0]["Mobile"].ToString();
                txtPhone.Text = dtInfo.Rows[0]["PhoneNumber"].ToString();
                txtTelegram.Text = dtInfo.Rows[0]["Telegram"].ToString();
                txtTitle.Text = dtInfo.Rows[0]["Title"].ToString();
                txtWebsite.Text = dtInfo.Rows[0]["Website"].ToString();
                txtWhatsApp.Text = dtInfo.Rows[0]["WhatsApp"].ToString();
                ddlProvience.SelectedValue = dtInfo.Rows[0]["ProvienceId"].ToString();
                drpProvience_SelectedIndexChanged(null, null);
                drpCity.SelectedValue = dtInfo.Rows[0]["CityId"].ToString();
                drpCategory.SelectedValue = dtInfo.Rows[0]["SenfCategoryId"].ToString();
                rdbStatus.SelectedValue = dtInfo.Rows[0]["Status"].ToString();
                if (!string.IsNullOrEmpty(dtInfo.Rows[0]["Logo"].ToString()))
                {
                    ImageLogo.ImageUrl = "..\\Upload\\Image\\" + dtInfo.Rows[0]["Logo"].ToString();
                }
                if (!string.IsNullOrEmpty(dtInfo.Rows[0]["ContactBy"].ToString()))
                {
                    string[] strLinks = dtInfo.Rows[0]["ContactBy"].ToString().Split('-');
                    foreach (string str in strLinks)
                        foreach (ListItem chk in lstContactBy.Items)
                        {
                            if (chk.Value == str)
                                chk.Selected = true;
                        }
                }
            }
        }
    }
    protected void drpProvience_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpCity.Items.Clear();
        if (ddlProvience.SelectedItem.Value != null && ddlProvience.SelectedItem.Value != string.Empty)
        {
            DataTable dtOstan = SenfProcedures.SelectAllParent(Convert.ToInt32(ddlProvience.SelectedItem.Value), 1);
            drpCity.DataSource = dtOstan;
            drpCity.DataTextField = "Title";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
            drpCity.Items.Insert(0, new ListItem("انتخاب شهرستان", "-1"));
        }
        else
        {
            drpCity.Items.Insert(0, new ListItem("انتخاب شهرستان", "-1"));
        }
    }
    public void BindDropDown()
    {
        DataTable dtOstan = SenfProcedures.SelectAllParent(0, 1);
        ddlProvience.DataSource = dtOstan;
        ddlProvience.DataTextField = "Title";
        ddlProvience.DataValueField = "Id";
        ddlProvience.DataBind();
        ddlProvience.Items.Insert(0, new ListItem("انتخاب استان", "-1"));
        drpCity.Items.Insert(0, new ListItem("انتخاب شهرستان", "-1"));

        drpCategory.DataSource = SenfCategory.SelectAll(null, null, new object[] { "Visible", true });
        drpCategory.DataTextField = "Title";
        drpCategory.DataValueField = "Id";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListItem("انتخاب گروه", "-1"));
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        string imgName = null;
        if (FileUploadLogo.HasFile)
        {
            if (hfImagename.Value != "")
                imgName = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);

            int Save = 0;
            #region SmallImage
            string directory = Server.MapPath(@"..\Upload\Image\");
            Save = ImgeFixSize.SaveImage(ref imgName, FileUploadLogo, directory, null, null, null, false);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            System.Drawing.Image upImage = System.Drawing.Image.FromStream(FileUploadLogo.PostedFile.InputStream);
            ScaleImage(upImage, 70, imgName);
            #endregion SmallImage
        }
        else if(!string.IsNullOrEmpty(ImageLogo.ImageUrl) && !ImageLogo.ImageUrl.Contains("NoImageIcon"))
        {
            imgName = ImageLogo.ImageUrl.Split('\\')[ImageLogo.ImageUrl.Split('\\').Length - 1];
        }
        string strContact = null;
        foreach (ListItem chk in lstContactBy.Items)
        {
            if (chk.Selected)
                strContact += chk.Value + "-";
        }
        if (!string.IsNullOrEmpty(strContact))
            strContact = strContact.Remove(strContact.Length - 1, 1);
        DataRow DrSave = senfProducer.Save(Convert.ToInt32(ProducerId), Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpCategory.SelectedItem.Value),
                            txtTitle.Text, txtManager.Text, txtDescription.Text, imgName, txtAddress.Text, txtWebsite.Text, txtEmail.Text, txtPhone.Text, txtMobile.Text,
                            txtInstagram.Text, txtWhatsApp.Text, txtTelegram.Text, strContact, Convert.ToInt32(ddlProvience.SelectedItem.Value), drpCity.SelectedItem.Text,
                            ddlProvience.SelectedItem.Text, new object[] { "Id", Id, "Status", rdbStatus.SelectedItem.Value });

        if (DrSave != null)
        {
            if (Convert.ToBoolean(DrSave["Valid"]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                SendSms();
                SendSmsToAdmin();
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    private void SendSms()
    {
        try
        {
            DataTable dtDescription = new DataTable();

            if (rdbStatus.SelectedItem.Value == "1")
                dtDescription = SmsInfo.SelectRowClient(58, false);
            else if (rdbStatus.SelectedItem.Value == "0")
                dtDescription = SmsInfo.SelectRowClient(60, false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{2}", txtMobile.Text).Replace("{9}", txtTitle.Text);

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
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void SendSmsToAdmin()
    {
        try
        {
            DataTable dtDescription = new DataTable();

            if (rdbStatus.SelectedItem.Value == "1")
                dtDescription = SmsInfo.SelectRowClient(57, false);
            else if (rdbStatus.SelectedItem.Value == "0")
                dtDescription = SmsInfo.SelectRowClient(59, false);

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

                DataTable dtAdminC = Portal.User.SelectAll(null, null, new object[] { "Id", Session["Admin"] });

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{3}", dtAdminC.Rows[0]["FullName"].ToString()).Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{9}", txtTitle.Text).Replace("{2}", txtMobile.Text);

                DataTable dtAdminmob = Portal.User.SelectAll(null, null, new object[] { "IsSysAdmin", 1 });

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
                                _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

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
    public static void ScaleImage(System.Drawing.Image image, int maxHeight, string Name)
    {
        var ratio = (double)maxHeight / image.Height;
        var newWidth = (int)(image.Width * ratio);
        var newHeight = (int)(image.Height * ratio);
        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }

        newImage.Save(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(@"..\Upload\Image\"), Name));
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}