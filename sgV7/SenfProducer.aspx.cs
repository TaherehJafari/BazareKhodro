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
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SenfProducer : System.Web.UI.Page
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
    private int? ProductId
    {
        get
        {
            if (ViewState["ProductId"] != null && ViewState["ProductId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProductId"].ToString());
            else
                return null;
        }
        set { ViewState["ProductId"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["RefererBackCookie"] != null)
                Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);

            if (Request["ProId"] != null && Request["ProId"].ToString() != string.Empty)
                ProductId = Convert.ToInt32(Request["ProId"]);

            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);

            ucRegistration.SuccessRedirect = false;

            if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
            {
                if (Wizard1.ActiveStepIndex == Wizard1.WizardSteps.IndexOf(this.WizardStep1))
                    Wizard1.MoveTo(this.WizardStep2);
            }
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
    protected string GetClassForWizardStep(object wizardStep)
    {
        WizardStep step = wizardStep as WizardStep;
        if (step == null)
        {
            return "";
        }
        int stepIndex = Wizard1.WizardSteps.IndexOf(step);

        if (stepIndex < Wizard1.ActiveStepIndex)
        {
            return "prevStep";
        }
        else if (stepIndex > Wizard1.ActiveStepIndex)
        {
            return "nextStep";
        }
        else
        {
            return "currentStep";
        }
    }
    public static string SplitMoney(string Money)
    {
        string Value = "";
        string[] splitedMoney = Money.Split('.');
        while (splitedMoney[0].Length > 3)
        {
            Value = splitedMoney[0].Substring(splitedMoney[0].Length - 3, 3) + Value;
            Value = ',' + Value;

            splitedMoney[0] = splitedMoney[0].Substring(0, splitedMoney[0].Length - 3);
        }
        if (splitedMoney[0].Length != 0)
        {
            Value = splitedMoney[0] + Value;
            if (splitedMoney.Length > 1 && splitedMoney[1] != null && splitedMoney[1] != string.Empty)
                Value = Value + "." + splitedMoney[1];
        }
        return Value;
    }
    protected void Wizard1_ActiveStepChanged(object sender, EventArgs e)
    {
        if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
        {
            if (Wizard1.ActiveStep == WizardStep2)
            {
                DataTable dtInfo = senfProducer.SelectAll(0, 2, new object[] { "UserId", Session["UserId"].ToString() });
                if (dtInfo != null && dtInfo.Rows.Count > 0)
                {
                    ProducerId = Convert.ToInt32(dtInfo.Rows[0]["Id"].ToString());
                    if (dtInfo.Rows[0]["Status"].ToString() == "1")
                        Wizard1.MoveTo(this.WizardStep3);
                    else
                    {
                        BindDropDown();
                        if (dtInfo.Rows[0]["Status"].ToString() == "2" || dtInfo.Rows[0]["Status"].ToString() == "3")
                        {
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
                else
                    BindDropDown();
            }
            else if (Wizard1.ActiveStep == WizardStep4)
            {
                PopulateNode(null, null);
                if (ProductId != null && tvCatPro.Nodes != null && tvCatPro.Nodes.Count > 0)
                {
                    for (int i = 0; i < tvCatPro.Nodes.Count; i++)
                        SelectNodeByValue(tvCatPro.Nodes[i], ProductId.ToString() + "-1");
                    tvCatPro_SelectedNodeChanged(null, null);
                }
                if (Request["PPId"] != null && Request["PPId"].ToString() != string.Empty && tvCatPro.Nodes.Count > 0)
                {
                    DataTable dtSelect = SenfProducerProduct.SelectAll(null, null, new object[] { "Id", Request["PPId"].ToString() });
                    if (dtSelect != null && dtSelect.Rows.Count > 0)
                    {
                        for (int i = 0; i < tvCatPro.Nodes.Count; i++)
                            SelectNodeByValue(tvCatPro.Nodes[i], dtSelect.Rows[0]["ProductId"].ToString() + "-1");
                        tvCatPro_SelectedNodeChanged(null, null);
                        txtMainDesc.Text = dtSelect.Rows[0]["MainDesc"].ToString();
                        txtSecondDesc.Text = dtSelect.Rows[0]["SecondDesc"].ToString();
                        txtLink.Text = dtSelect.Rows[0]["ProductLink"].ToString();
                        rdbPrice.SelectedValue = Convert.ToInt32(Convert.ToBoolean(dtSelect.Rows[0]["PriceType"])).ToString();
                        rdbPrice_SelectedIndexChanged(null, null);
                        if (rdbPrice.SelectedItem.Value == "0")
                            txtPriceNum.Text = dtSelect.Rows[0]["Price"].ToString().Replace("ریال", "").Replace("تومان", "");
                        else
                            txtPriceText.Text = dtSelect.Rows[0]["Price"].ToString();
                    }
                }
            }
        }
        else
            Wizard1.MoveTo(this.WizardStep1);
    }
    protected void SelectNodeByValue(TreeNode Node, string ValueToSelect)
    {
        foreach (TreeNode n in Node.ChildNodes)
        {
            if (n.Value == ValueToSelect)
            {
                n.Select();
            }
            else
            {
                SelectNodeByValue(n, ValueToSelect);
            }
        }
    }
    protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    {
        if (tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
        {
            lblError.Visible = false;
            txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
            txtMainDesc.Text = tvCatPro.SelectedNode.Text;
            hfPId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
            if (Request["PPId"] == null || Request["PPId"].ToString() == string.Empty)
            {
                DataTable dtSelect = SenfProducerProduct.SelectAll(null, null, new object[] { "ProductId", hfPId.Value, "UserId", Session["UserId"].ToString() });
                if (dtSelect != null && dtSelect.Rows.Count > 0)
                {
                    txtMainDesc.Text = dtSelect.Rows[0]["MainDesc"].ToString();
                    txtSecondDesc.Text = dtSelect.Rows[0]["SecondDesc"].ToString();
                    txtLink.Text = dtSelect.Rows[0]["ProductLink"].ToString();
                    rdbPrice.SelectedValue = Convert.ToInt32(Convert.ToBoolean(dtSelect.Rows[0]["PriceType"])).ToString();
                    rdbPrice_SelectedIndexChanged(null, null);
                    if (rdbPrice.SelectedItem.Value == "0")
                        txtPriceNum.Text = dtSelect.Rows[0]["Price"].ToString().Replace("ریال", "").Replace("تومان", "");
                    else
                        txtPriceText.Text = dtSelect.Rows[0]["Price"].ToString();
                    hfPPId.Value = dtSelect.Rows[0]["Id"].ToString();
                }
                else
                    hfPPId.Value = string.Empty;
            }
        }
        else
        {
            hfPPId.Value = string.Empty;
            txtSelecedProduct.Text = string.Empty;
            hfPId.Value = null;
            lblError.Visible = true;
        }
    }
    protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    {
        tvCatPro.Nodes.Clear();
        System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedProduct.Text });
        if (dtCategory.Rows.Count > 0)
        {
            BindTree(0, dtCategory, null);
            tvCatPro.CollapseAll();
            tvCatPro.ExpandAll();
        }
    }
    private void BindTree(int? catId, DataTable subCategory, TreeNode parentNode)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["IsProduct"].ToString());
            if (parentNode == null)
            {
                tvCatPro.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            if (catId.ToString() != category["Id"].ToString() && category["IsProduct"].ToString() == "0")
                BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            lblError.Text = "";
            switch (e.NextStepIndex)
            {
                case 2:
                    if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
                    {
                        string imgName = null;
                        if (AsyncFileUpload1.HasFile)
                        {
                            imgName = DateTime.Now.ToUniversalTime().Ticks.ToString() + System.IO.Path.GetExtension(AsyncFileUpload1.FileName);//System.IO.Path.GetFileName(AsyncFileUpload1.FileName);
                            AsyncFileUpload1.SaveAs(Server.MapPath("Upload\\Image\\") + imgName);
                        }
                        string strContact = null;
                        foreach (ListItem chk in lstContactBy.Items)
                        {
                            if (chk.Selected)
                                strContact += chk.Value + "-";
                        }
                        if (!string.IsNullOrEmpty(strContact))
                            strContact = strContact.Remove(strContact.Length - 1, 1);
                        DataRow drRet = senfProducer.Save(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpCategory.SelectedItem.Value),
                            txtTitle.Text, txtManager.Text, txtDescription.Text, imgName, txtAddress.Text, txtWebsite.Text, txtEmail.Text, txtPhone.Text, txtMobile.Text,
                            txtInstagram.Text, txtWhatsApp.Text, txtTelegram.Text, strContact, Convert.ToInt32(ddlProvience.SelectedItem.Value), drpCity.SelectedItem.Text,
                            ddlProvience.SelectedItem.Text, new object[] { "Id", ProducerId, "Status", 3 });
                        if (drRet != null)
                        {
                            ProducerId = Convert.ToInt32(drRet["Id"]);

                            SendSms();
                            SendSmsToAdmin();
                        }
                    }
                    else
                        Wizard1.MoveTo(this.WizardStep1);
                    break;
            }
        }
        catch (Exception ex)
        { }
    }
    private void SendSms()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(56, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = Portal.SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }

                DataTable dt = Portal.SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{2}", txtMobile.Text).Replace("{9}", txtTitle.Text);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string mobNum = txtMobile.Text;
                    if(mobNum == string.Empty)
                    {
                        DataTable dtUser = Portal.ShopUser.SelectRow(Convert.ToInt32(Session["UserId"]));
                        if (dtUser != null)
                            mobNum = dtUser.Rows[0]["username"].ToString();
                    }

                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');
                    NameValueCollection _NameValueCollection = new NameValueCollection();
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mobNum);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Portal.Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Portal.Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    private void SendSmsToAdmin()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(55, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = Portal.SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }

                DataTable dt = Portal.SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{9}", txtTitle.Text).Replace("{2}", txtMobile.Text);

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
                        DataRow Dr_Save = Portal.Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                int sendId = Convert.ToInt32(Dr_Save[2]);
                                StringBuilder _Sb = new StringBuilder();
                                _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                Portal.Send.InsertUser(_Sb.ToString(), sendId, 5);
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

        newImage.Save(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(@"~\Upload\"), Name));
    }
    protected void Wizard1_FinishButtonClick(object sender, WizardNavigationEventArgs e)
    {
        if ((rdbPrice.SelectedItem.Value == "0" && txtPriceNum.Text.Replace(",", "") == string.Empty) || (rdbPrice.SelectedItem.Value == "1" && txtPriceText.Text == string.Empty))
        {
            lblError.Text = "قیمت محصول را وارد نمایید ";
            lblError.Visible = true;
        }
        else
        {
            DataRow drRet = SenfProducerProduct.Save(Convert.ToInt32(ProducerId), Convert.ToInt32(hfPId.Value), txtMainDesc.Text, txtSecondDesc.Text, txtLink.Text,
            Convert.ToBoolean(Convert.ToInt32(rdbPrice.SelectedItem.Value)), rdbPrice.SelectedItem.Value == "0" ? txtPriceNum.Text.Replace(",", "") : txtPriceText.Text,
            new object[] { "Id", (Request["PPId"] == null || Request["PPId"].ToString() == string.Empty) ? hfPPId.Value : Request["PPId"] });
            if (Convert.ToBoolean(drRet["Valid"]))
            {
                Wizard1.Visible = false;
                lblError.Visible = false;
                pnlInfo.Visible = true;
            }
            else
            {
                lblError.Visible = true;
                lblError.Text = drRet["Msg"].ToString();
            }
        }
    }
    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {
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
    protected void Wizard1_PreRender(object sender, EventArgs e)
    {
        Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
        SideBarList.DataSource = Wizard1.WizardSteps;
        SideBarList.DataBind();
    }
    protected void AsyncFileUpload1_UploadedComplete(object sender, AjaxControlToolkit.AsyncFileUploadEventArgs e)
    {
        Stream fs = AsyncFileUpload1.FileContent;
        BinaryReader br = new BinaryReader(fs);
        byte[] bytes = br.ReadBytes((Int32)fs.Length);
        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
        ImageLogo.ImageUrl = "data:image/png;base64," + base64String;
    }
    protected void rdbPrice_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtPriceText.Text = txtPriceNum.Text = string.Empty;
        if (rdbPrice.SelectedItem.Value == "0")
        {
            txtPriceNum.Enabled = true;
            txtPriceText.Enabled = false;
        }
        else if (rdbPrice.SelectedItem.Value == "1")
        {
            txtPriceNum.Enabled = false;
            txtPriceText.Enabled = true;
        }
    }
    [WebMethod]
    public static List<string> SearchName(string prefixText)
    {
        DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", prefixText });
        List<string> vcName = new List<string>();
        foreach (DataRow dr in dtCategory.Rows)
        {
            string str = dr["Title"].ToString() + "," + dr["Id"].ToString() + "-" + dr["IsProduct"];
            vcName.Add(str);
        }
        return vcName;
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        PopulateNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPop", "function pageLoad(){$find('ProdPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "bbb", "showProductPopup()", true);
    }
}