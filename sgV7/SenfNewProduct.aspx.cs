using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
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
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class SenfNewProduct : System.Web.UI.Page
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
    private int? ProducerProductId
    {
        get
        {
            if (ViewState["ProducerProductId"] != null && ViewState["ProducerProductId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProducerProductId"].ToString());
            else
                return null;
        }
        set { ViewState["ProducerProductId"] = value; }
    }
    private int index
    {
        get
        {
            if (ViewState["index"] != null && ViewState["index"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["index"].ToString());
            else
                return 0;
        }
        set { ViewState["index"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["RefererBackCookie"] != null)
                Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);
            Session["Image"] = null;
            
            //txtDescriptin.SettingsHtmlEditing.AllowFormElements = true;
            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);

            ucRegistration.SuccessRedirect = false;
            txtSelecedCategory.Attributes.Add("autocomplete", "off");

            if (Request["ProId"] != null && Request["ProId"].ToString() != string.Empty)
                ProductId = Convert.ToInt32(Request["ProId"]);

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
                PopulateCategoryNode(null, null);
                if (ProductId != null)
                {
                    DataTable Dt_Product = Product.SelectRow(Convert.ToInt32(ProductId));
                    if (Dt_Product.Rows.Count > 0)
                    {
                        txtProductTitle.Text = Function.GetNullString(Dt_Product.Rows[0]["Title"]);
                        txtProDesc.Text = Dt_Product.Rows[0]["Summery"].ToString().Replace("\r\n", Environment.NewLine);
                        txtProFullInfo.Text = Function.GetNullString(Dt_Product.Rows[0]["Descriptin"]);
                        txtSuggestion.Text = Function.GetNullString(Dt_Product.Rows[0]["EditFieldSuggestion"]);
                        for (int i = 0; i < tvCategory.Nodes.Count; i++)
                            SelectNodeByValueSplit(tvCategory.Nodes[i], Dt_Product.Rows[0]["CategoryId"].ToString());
                        tvCategory_SelectedNodeChanged(null, null);
                    }
                }
            }
            else if (Wizard1.ActiveStep == WizardStep5)
            {
                DataTable dtImage = Portal.Image.SelectAll(null, null, new object[] { "Product", ProductId, "MasterPage", ConfigurationManager.AppSettings["Master"].ToString() });
                if (dtImage != null && dtImage.Rows.Count > 0)
                {
                    DataTable dtSession = new DataTable();
                    dtSession.Columns.Add("Image");
                    dtSession.Columns.Add("fileExtension");
                    dtSession.Columns.Add("IsDefualt");

                    foreach (DataRow dr in dtImage.Rows)
                    {
                        dtSession.Rows.Add(dr["Image"].ToString().Split('.')[0], "." + dr["Image"].ToString().Split('.')[1], dr["IsShow"]);
                    }
                    Session["Image"] = dtSession;
                    ReloadImages();
                }
            }
            else if (Wizard1.ActiveStep == WizardStep6)
            {
                string ghg = "";
                PopulateNode(null, null);
                if (ProductId != null && tvCatPro.Nodes != null && tvCatPro.Nodes.Count > 0)
                {
                    for (int i = 0; i < tvCatPro.Nodes.Count; i++)
                        SelectNodeByValue(tvCatPro.Nodes[i], ProductId.ToString() + "-1");
                    tvCatPro_SelectedNodeChanged(null, null);
                }
                if (ProductId != null && tvCatPro.Nodes.Count > 0)
                {
                    DataTable dtSelect = SenfProducerProduct.SelectAll(null, null, new object[] { "ProductId", ProductId });
                    if (dtSelect != null && dtSelect.Rows.Count > 0)
                    {
                        ProducerProductId = Convert.ToInt32(dtSelect.Rows[0]["Id"]);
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
    private void ReloadImages()
    {
        image_container.InnerHtml = string.Empty;
        DataTable dtimage = (DataTable)Session["Image"];
        foreach (DataRow item in dtimage.Rows)
        {
            string sPath = "Upload/Image/Small/" + item["Image"] + item["fileExtension"];
            image_container.InnerHtml += " <div   class='upload_thumbnail upload_thumbnail_temp first-image'><input id='rbSetDefault' type='radio' ";
            if (Convert.ToBoolean(item["IsDefualt"]))
            {
                image_container.InnerHtml += " checked ";
                hfDefault.Value = item["Image"].ToString() + item["fileExtension"];
            }
            image_container.InnerHtml += " onclick='SetDefault(this)' name='grpDefault' />انتخاب بعنوان پیش فرض<a style='cursor:pointer'  id='";
            image_container.InnerHtml += item["Image"];
            image_container.InnerHtml += "'  onclick='DeleteImage(this.id)'  ><img src='Themes/Admintheme/Image/Grid/deletet.png' class='btn-delete' title='حذف'></a> <img width='100' height='100' src='" + sPath + "' alt='' ></div>";
        }
    }
    protected void SelectNodeByValueSplit(TreeNode Node, string ValueToSelect)
    {
        foreach (TreeNode n in Node.ChildNodes)
        {
            if (n.Value.Split('-')[0] == ValueToSelect)
            {
                n.Select();
            }
            else
            {
                SelectNodeByValueSplit(n, ValueToSelect);
            }
        }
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
        if (tvCatPro.SelectedNode != null && tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
        {
            lblError.Visible = false;
            txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
            txtMainDesc.Text = tvCatPro.SelectedNode.Text;
            hfPId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
            if (ProducerProductId == null || ProducerProductId == 0)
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
                            imgName = DateTime.Now.ToUniversalTime().Ticks.ToString() + System.IO.Path.GetExtension(AsyncFileUpload1.FileName);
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
                case 4:
                    StringBuilder DetailResualt = new StringBuilder("<root>");
                    foreach (RepeaterItem item in rpParent.Items)
                    {
                        Repeater rp = (Repeater)item.FindControl("rpChild");

                        foreach (RepeaterItem itch in rp.Items)
                        {
                            HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                            HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                            CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                            CheckBox chbEffect = (CheckBox)itch.FindControl("chbEffect");

                            switch (Convert.ToInt16(hfType.Value))
                            {
                                case 1:
                                    TextBox txtValue = (TextBox)itch.FindControl("txtValue");
                                    DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                                    DetailResualt.Append("<T>" + txtValue.Text + "</T></it>");
                                    break;
                                case 2:
                                    CheckBox chbValue = (CheckBox)itch.FindControl("chbValue");
                                    DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                                    DetailResualt.Append("<Chb>" + chbValue.Checked + "</Chb></it>");
                                    break;
                                case 5:
                                case 3:
                                    DetailResualt.Append("<it><PId>" + hfid.Value + "</PId></it>");
                                    HiddenField hidVal = itch.FindControl("hidVal") as HiddenField;
                                    if (hidVal.Value != string.Empty)
                                    {
                                        string[] detailVal = hidVal.Value.Split(',');
                                        foreach (string dVal in detailVal)
                                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + dVal + "</DId></it>");
                                    }
                                    break;
                            }
                        }
                    }
                    DetailResualt.Append("</root>");
                    int? ProductCount = null;
                    string LevelIds = string.Empty;
                    
                    DataRow Dr_Save = Product.InsertRow(false, true, txtProductTitle.Text, Convert.ToInt32(hfCatId.Text), txtProDesc.Text, string.Empty, 0, true, 1, -1, 
                            DateTime.Now, ProductCount, false, false, false, txtProFullInfo.Text, DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), 
                            false, 0, false, LevelIds, null, new object[] { "Id", ProductId, "InsertByUser", true, "Status", 2, "InsertedUserId", Session["UserId"], "EditFieldSuggestion",
                            txtSuggestion.Text });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            ProductId = Convert.ToInt32(Dr_Save["Id"]);
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                        }
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);                    
                    break;
                case 5:
                    string xmlImage = null;
                    string strDefault = hfDefault.Value;
                    if (Session["Image"] != null)//&& Session["Image"].ToString() != string.Empty
                    {
                        xmlImage = "<root>";
                        DataTable dtimage = (DataTable)Session["Image"];
                        if (dtimage.Rows.Count > 0)
                        {
                            foreach (DataRow item in dtimage.Rows)
                            {
                                if ((item["Image"].ToString() + item["fileExtension"].ToString()) == hfDefault.Value)
                                    xmlImage += "<it><name>" + item["Image"] + item["fileExtension"] + "</name><isDefualt>1</isDefualt></it>";
                                else
                                    xmlImage += "<it><name>" + item["Image"] + item["fileExtension"] + "</name><isDefualt>0</isDefualt></it>";
                            }
                            xmlImage += "</root>";
                            if (!xmlImage.Contains("<isDefualt>1</isDefualt>"))
                            {
                                xmlImage = xmlImage.Remove(xmlImage.IndexOf("<isDefualt>0</isDefualt>")) + "<isDefualt>1</isDefualt>" + xmlImage.Substring(xmlImage.IndexOf("<isDefualt>0</isDefualt>") + "<isDefualt>0</isDefualt>".Length);
                            }
                        }
                    }
                    DataRow dr = Portal.Image.XmlSave(xmlImage, 13, Convert.ToInt32(ProductId), txtProductTitle.Text, ConfigurationManager.AppSettings["Master"].ToString());
                    if(dr != null && Convert.ToBoolean(dr[0]))
                    {
                        Wizard1.ActiveStepIndex = 5;
                    }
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
                    if (mobNum == string.Empty)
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
               new object[] { "Id", (ProducerProductId == null || ProducerProductId == 0) ? hfPPId.Value : ProducerProductId.ToString() });
            if (Convert.ToBoolean(drRet["Valid"]))
            {
                Wizard1.Visible = false;
                lblError.Visible = false;
                pnlInfo.Visible = true;
            }
            else
            {
                lblError.Text = drRet["Msg"].ToString();
                lblError.Visible = true;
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
    protected void PopulateCategoryNode(Object sender, TreeNodeEventArgs e)
    {
        tvCategory.Nodes.Clear();
        System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedCategory.Text, "OnlyCategory", true });
        if (dtCategory.Rows.Count > 0)
        {
            BindCategoryTree(0, dtCategory, null);
            tvCategory.CollapseAll();
            tvCategory.ExpandAll();
        }
    }
    private void BindCategoryTree(int? catId, DataTable subCategory, TreeNode parentNode)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["HasChild"].ToString());
            if (parentNode == null)
            {
                tvCategory.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            BindCategoryTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void btnLoadCatHidden_Click(object sender, EventArgs e)
    {
        PopulateCategoryNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPopup", "function pageLoad(){$find('catPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "showThePopup()", true);
    }
    protected void tvCategory_SelectedNodeChanged(object sender, EventArgs e)
    {
        index = 0;
        if (tvCategory.SelectedNode != null && tvCategory.SelectedNode.Value.Split('-')[1].ToString() == "0")
        {
            lblCatError.Visible = false;
            txtSelecedCategory.Text = tvCategory.SelectedNode.Text;
            hfCatId.Text = tvCategory.SelectedNode.Value.Split('-')[0];
            DataTable dt = Portal.ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(hfCatId.Text));
            rpParent.DataSource = dt;
            rpParent.DataBind();
        }
        else
        {
            txtSelecedCategory.Text = string.Empty;
            hfCatId.Text = null;
            lblCatError.Visible = true;
        }
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = Portal.ProductDetail.SelectProductDetailResult(Convert.ToInt32(hfCatId.Text), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["ProId"]));
            Repeater rp = (Repeater)e.Item.FindControl("rpChild");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpChild_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        TextBox txtValue = (TextBox)e.Item.FindControl("txtValue");
                        if (DataBinder.Eval(e.Item.DataItem, "TextType").ToString() == "5")
                        {
                            txtValue.TextMode = TextBoxMode.MultiLine;
                            txtValue.Rows = 3;
                        }

                        RequiredFieldValidator rqtxtValue = (RequiredFieldValidator)e.Item.FindControl("rqtxtValue");
                        rqtxtValue.ControlToValidate = txtValue.ID;
                        rqtxtValue.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        RegularExpressionValidator rqmob = (RegularExpressionValidator)e.Item.FindControl("rqmob");
                        rqmob.ControlToValidate = txtValue.ID;
                        rqmob.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "3");

                        RegularExpressionValidator rqEmail = (RegularExpressionValidator)e.Item.FindControl("rqEmail");
                        rqEmail.ControlToValidate = txtValue.ID;
                        rqEmail.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "4");

                        RegularExpressionValidator rqNumber = (RegularExpressionValidator)e.Item.FindControl("rqNumber");
                        rqNumber.ControlToValidate = txtValue.ID;
                        rqNumber.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "1");
                        txtValue.Visible = true;
                        break;
                    case 2:
                        CheckBox chbValue = (CheckBox)e.Item.FindControl("chbValue");
                        chbValue.Visible = true;
                        break;
                    case 3:
                    case 5:
                        DataTable dt = Portal.ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), ProductId, null);
                        dt.Columns.Add("Dependece", typeof(System.String));
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Dependece"] = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString();
                        }

                        CheckBoxList chbSelect = (CheckBoxList)e.Item.FindControl("chbSelect");
                        HiddenField hidVal = (HiddenField)e.Item.FindControl("hidVal");
                        TextBox txtSelecedProperty = (TextBox)e.Item.FindControl("txtSelecedProperty");
                        Panel pnlChkValues = (Panel)e.Item.FindControl("pnlChkValues");
                        chbSelect.DataSource = dt;
                        chbSelect.Attributes.Add("RepeatIndex", index.ToString());
                        index++;
                        chbSelect.DataValueField = "Id";
                        chbSelect.DataTextField = "ValueName";
                        chbSelect.DataBind();
                        foreach(ListItem ch in chbSelect.Items)
                        {
                            foreach(DataRow dr in dt.Rows)
                            {
                                if (dr["Id"].ToString() == ch.Value && dr["PDId"] != null && dr["PDId"].ToString() != string.Empty)
                                {
                                    ch.Selected = true;
                                    txtSelecedProperty.Text += ch.Text + ",";
                                    hidVal.Value += ch.Value + ",";
                                }
                            }
                        }
                        if (txtSelecedProperty.Text != string.Empty)
                        {
                            txtSelecedProperty.Text = txtSelecedProperty.Text.Remove(txtSelecedProperty.Text.Length - 1, 1);
                            hidVal.Value = hidVal.Value.Remove(hidVal.Value.Length - 1, 1);
                        }
                        chbSelect.Visible = true;
                        txtSelecedProperty.Visible = true;
                        pnlChkValues.Visible = true;
                        break;
                }
                dvMain.Visible = true;
            }
        }
    }
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            HiddenField Dependence = (HiddenField)e.Item.FindControl("Dependence");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/";// + chbSelect.SelectedItem.Value;
            }
            if (Dependence.Value == "True")
            {
                chbSelect.AutoPostBack = true;
            }
        }
    }
    protected void rpChild_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Add")
        {
            ImageButton bt = (ImageButton)e.Item.FindControl("btnAdd");
            HiddenField hf = (HiddenField)e.Item.FindControl("hfTextType");
            hfProductDetailAddId.Value = e.CommandArgument.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}','{1}','{2}')", e.CommandArgument.ToString(), bt.ClientID, hf.Value), true);
        }
    }
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;
        string Id = (from i in drpSelectValue.Value.ToString().Split(';') where i.Split('/')[0].ToString() == control.UniqueID.ToString() select new { i }).SingleOrDefault().i;

        if (control.SelectedValue != "" && Function.GetIntegerValue(control.SelectedValue) != null)
        {
            bindDependence(drpSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), control.SelectedValue);
        }
        if (control.SelectedValue == "")
        {
            DataTable dt = Portal.ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(Id.Split('/')[1]), Function.GetIntegerValue(Request.QueryString["Id"]), null);
            control.DataSource = dt;
            control.DataTextField = "ValueName";
            control.DataValueField = "Id";
            control.DataBind();
        }
    }
    protected void bindDependence(string SelectControl, int productDetailId, string SelectedValue)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(productDetailId);
        foreach (RepeaterItem itemParent in rpParent.Items)
        {
            Repeater rp = (Repeater)itemParent.FindControl("rpChild");
            foreach (RepeaterItem item in rp.Items)
            {
                if (item.ItemType == ListItemType.AlternatingItem || item.ItemType == ListItemType.Item)
                {
                    foreach (DataRow dr in dtDependence.Rows)
                    {
                        var Id = (from i in SelectControl.ToString().Split(';') where i.Split('/')[1].ToString() == dr["Id"].ToString() select new { i }).ToList();
                        if (Id[0].ToString().Split('/')[0].Contains(item.UniqueID))
                        {
                            HiddenField hfType = (HiddenField)item.FindControl("hfType");
                            if (hfType.Value == "3" || hfType.Value == "5")
                            {
                                HiddenField Dependece = new HiddenField();

                                var selected = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[3].ToString() == "True" select new { i });
                                DataTable dtSelect = new DataTable();

                                DataColumn colPrKey = new DataColumn();
                                colPrKey.DataType = typeof(System.String);
                                colPrKey.ColumnName = "Id";
                                dtSelect.Columns.Add(colPrKey);

                                dtSelect.Columns.Add("valueName", typeof(System.String));
                                dtSelect.Columns.Add("PDId", typeof(System.String));
                                dtSelect.Columns.Add("Price", typeof(System.String));
                                dtSelect.Columns.Add("ChangeType", typeof(System.Int32));
                                dtSelect.Columns.Add("Count", typeof(System.String));
                                dtSelect.Columns.Add("Dependece", typeof(System.String));
                                CheckBox chbImactPrice = (CheckBox)item.FindControl("chbImactPrice");

                                DataColumn[] colKeys = new DataColumn[1];
                                colKeys[0] = colPrKey;
                                dtSelect.PrimaryKey = colKeys;

                                foreach (var select in selected)
                                {
                                    DataTable dt = Portal.ProductDetail.DetailValues_Dependence_Admin(Convert.ToInt32(select.ToString().Split('/')[2]), Convert.ToInt32(dr["Id"].ToString()), Function.GetIntegerValue(Request.QueryString["Id"]));
                                    dt.Columns.Add("Dependece", typeof(System.String));
                                    foreach (DataRow drDependence in dt.Rows)
                                    {
                                        //foreach (RepeaterItem rpValue in rep.Items)
                                        //{
                                        //    Dependece = (HiddenField)rpValue.FindControl("Dependence");
                                        //}
                                        drDependence["Dependece"] = Dependece.Value.ToString();
                                        try
                                        {
                                            dtSelect.Rows.Add(drDependence.ItemArray);
                                        }
                                        catch (Exception ex) { }
                                    }
                                }
                                //rep.DataSource = dtSelect;
                                //rep.DataBind();
                            }
                        }
                    }
                }
            }
        }
    }
    protected void chbSelect_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList control = (CheckBoxList)sender;

        var Value = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[0].ToString() == control.UniqueID.ToString() select new { i }).SingleOrDefault();
        if (Value != null)
        {
            string Id = Value.i;
            string newId = string.Empty;
            foreach(CheckBox ch in control.Items)
            if (ch.Checked)
            {
                newId = Id.Replace("False", "True");
            }
            else
            {
                newId = Id.Replace("True", "False");
            }
            chbSelectValue.Value = chbSelectValue.Value.ToString().Replace(Id, newId);
            bindDependence(chbSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), Id.Split('/')[2]);
        }
    }
    [WebMethod(EnableSession = true)]
    public static void DeleteImage(string Name)
    {
        if (HttpContext.Current.Session["Image"] != null)
        {
            DataTable dtsession = (DataTable)HttpContext.Current.Session["Image"];
            DataRow[] dt = dtsession.Select("Image='" + Name + "'");
            if (dt.Count() > 0)
            {
                System.IO.File.Delete(HttpContext.Current.Server.MapPath(@"~\Upload\Image\Large\\" + dt[0]["Image"].ToString()));
                System.IO.File.Delete(HttpContext.Current.Server.MapPath(@"~\Upload\Image\Small\\" + dt[0]["Image"].ToString()));

                foreach (var row in dt)
                    row.Delete();
                dtsession.AcceptChanges();

                HttpContext.Current.Session["Image"] = dtsession;
            }
        }
    }
}