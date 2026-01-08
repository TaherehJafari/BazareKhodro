using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Portal;
using System.Web.UI.HtmlControls; 
using System.Configuration;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

public partial class Admin_AdvertiseCheck : System.Web.UI.Page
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
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        if (divControls.Visible)
            btnHidden_Click(null, null);
        if (!IsPostBack)
        {
            if (!IsPostBack)
            {
                Session["Image"] = null;

                divControls.Visible = false;
                FillItems();
                BindProvince();
                lblRegProvince.Text = Resources.Resource.Province;
                lblRegCity.Text = Resources.Resource.City;

                drpType.DataSource = AdvType.SelectAll();
                drpType.DataTextField = "TypeName";
                drpType.DataValueField = "Id";
                drpType.DataBind();

                drpTimeSpan.DataSource = AdvTimeSpan.SelectAll();
                drpTimeSpan.DataTextField = "Title";
                drpTimeSpan.DataValueField = "Id";
                drpTimeSpan.DataBind();

                if (Request["Id"] != null && Request["Id"].ToString() != string.Empty)
                {
                    if (ViewState["PayStatus"] == "1")
                    {
                        for (int i = 0; i < grdAdvPayment.Rows.Count; i++)
                        {
                            DropDownList drpStatus = (DropDownList)grdAdvPayment.Rows[i].FindControl("drpStatus");
                            ImageButton btnEdit = (ImageButton)grdAdvPayment.Rows[i].FindControl("btnEdit");

                            drpStatus.Enabled = false;
                            btnEdit.Enabled = false;
                        }
                    }

                    hfCatId.Value = Request["IdParent"].ToString();
                    LoadEditMode();
                    divControls.Visible = true;
                    btnHidden_Click(null, null);

                    DataTable dtValues = AdvertiseFValues.SelectAll(new object[] { "AdvertiseId", Request["Id"] });
                    if (dtValues.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtValues.Rows)
                        {
                            switch (Convert.ToInt16(dr["Type"]))
                            {
                                case 1:
                                case 7:
                                    TextBox txt = divFields.FindControl("txt_" + dr["SpecialFieldId_fk"]) as TextBox;
                                    if (txt != null)
                                    {
                                        if (Convert.ToInt16(dr["TextType"]) == 1)
                                            txt.Text = SplitMoney(dr["Value"].ToString());
                                        else
                                            txt.Text = dr["Value"].ToString();
                                    }
                                    break;
                                case 2:
                                    CheckBox chk = divFields.FindControl("chk_" + dr["SpecialFieldId_fk"]) as CheckBox;
                                    if (chk != null)
                                        chk.Checked = Convert.ToBoolean(dr["Value"]);
                                    break;
                                case 3:
                                    CheckBoxList lstCheck = divFields.FindControl("lstCheck_" + dr["SpecialFieldId_fk"]) as CheckBoxList;
                                    if (lstCheck != null)
                                        lstCheck.SelectedValue = dr["SpecialValueId_fk"].ToString();
                                    LstCheck_SelectedIndexChanged(lstCheck, null);
                                    break;
                                case 4:
                                    System.Web.UI.WebControls.FileUpload fUpload = divFields.FindControl("fUpload_" + dr["SpecialFieldId_fk"]) as System.Web.UI.WebControls.FileUpload;
                                    break;
                                case 5:
                                    DropDownList ddl = divFields.FindControl("ddl_" + dr["SpecialFieldId_fk"]) as DropDownList;
                                    if (ddl != null)
                                        ddl.SelectedValue = dr["SpecialValueId_fk"].ToString();
                                    Ddl_SelectedIndexChanged(ddl, null);
                                    break;
                                case 6:
                                    TextBox txtP = divFields.FindControl("txtP_" + dr["SpecialFieldId_fk"]) as TextBox;
                                    if (txtP != null)
                                        txtP.Text = SplitMoney(dr["Value"].ToString());
                                    break;
                            }
                        }
                    }

                    DataTable dtPay = AdvPayment.SelectRowPayment(Convert.ToInt32(Request["Id"]));
                    if (dtPay != null && dtPay.Rows.Count > 0)
                    {
                        grdAdvPayment.DataSource = dtPay;
                        grdAdvPayment.DataBind();
                    }
                    else
                        pnlPay.Visible = false;
                }
                else
                    pnlPay.Visible = false;
                if ((Request["Id"] == null || Request["Id"].ToString() == string.Empty) && Request["IdParent"] != null && Request["IdParent"].ToString() != string.Empty)
                {
                    hfCatId.Value = Request["IdParent"].ToString();
                    divControls.Visible = true;
                    btnHidden_Click(null, null);
                }
            }
            else if (Session["Image"] != null && image_container.InnerHtml == string.Empty)
            {
                ReloadImages();
            }
        }
    }
    private void ReloadImages()
    {
        DataTable dtimage = (DataTable)Session["Image"];
        foreach (DataRow item in dtimage.Rows)
        {
            string sPath = "../Upload/Image/Small/" + item["Image"] + item["fileExtension"];
            image_container.InnerHtml += " <div   class='upload_thumbnail upload_thumbnail_temp first-image col-md-2 col-sm-3 col-xs-6' style='padding: 5px;'>   <a style='cursor:pointer;position: absolute;'  id='";
            image_container.InnerHtml += item["Image"];
            image_container.InnerHtml += "'  onclick='DeleteImage(this.id)'  ><img src='../Themes/Admintheme/Image/Grid/deletet.png' style='padding: 2px;' class='btn-delete' title='حذف'></a> <img width='100' height='100' src='" + sPath + "' alt='' style='max-width: 100%;border: 1px solid #bf1f1f;' ></div>";
        }
    }
    private void Ddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList cntDrp = (DropDownList)sender;
        bindDependence(cntDrp.ID, Convert.ToInt32(cntDrp.SelectedItem.Value), cntDrp.Attributes["Type"]);
    }
    private void LstCheck_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList cntChkList = (CheckBoxList)sender;
        bindDependence(cntChkList.ID, Convert.ToInt32(cntChkList.SelectedItem.Value), cntChkList.Attributes["Type"]);
    }
    protected void bindDependence(string SelectControl, int SelectedValue, string SelectedType)
    {
        int SpecialFieldId = Convert.ToInt32(SelectControl.Split('_')[1]);
        DataTable dtDependence = AdvSpecialField.SpecialField_SelectDependence(SpecialFieldId);
        foreach (DataRow dr in dtDependence.Rows)
        {
            if (dr["Type"].ToString() == "3" || dr["Type"].ToString() == "5")
            {
                DataTable dt = AdvSpecialField.SpecialValues_Dependence_Admin(SelectedValue, Convert.ToInt32(dr["Id"].ToString()), Convert.ToInt32(hfCatId.Value));
                switch (Convert.ToInt16(dr["Type"]))
                {
                    case 3:
                        CheckBoxList lstCheck = divFields.FindControl("lstCheck_" + dr["Id"]) as CheckBoxList;
                        lstCheck.DataSource = dt;
                        lstCheck.DataBind();
                        break;
                    case 5:
                        DropDownList ddl = divFields.FindControl("ddl_" + dr["Id"]) as DropDownList;
                        ddl.DataSource = dt;
                        ddl.DataBind();
                        break;
                }
            }
        }
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "FillZone", "FillZoneList(" + hfSelectedRegion.Value + ");", true);
    }
    protected void LoadEditMode()
    {
        DataTable dt = Advertisment.SelectAll(Convert.ToInt32(Session["Admin"]), null, null, new object[] { "Id", Request["Id"] });
        if (dt != null && dt.Rows.Count > 0)
        {
            drpType.SelectedValue = dt.Rows[0]["ATypeId"].ToString();
            drpTimeSpan.SelectedValue = dt.Rows[0]["TimeSpanId"].ToString();
            lblPrice.Text = SplitMoney(dt.Rows[0]["Price"].ToString());
            txtTitle.Text = dt.Rows[0]["Title"].ToString();
            txtNumber.Text = dt.Rows[0]["Mobile"].ToString();
            txtDescription.Text = dt.Rows[0]["Description"].ToString();
            txtAdminDesc.Text = dt.Rows[0]["AdminDescription"].ToString();
            rdbPrice.SelectedValue = (Convert.ToInt32(dt.Rows[0]["PriceType"])).ToString();
            if (dt.Rows[0]["IsActive"] != null && dt.Rows[0]["IsActive"].ToString() != string.Empty)
            {
                hfStatus.Value = dt.Rows[0]["IsActive"].ToString();
                rdbState.SelectedValue = (Convert.ToInt32(dt.Rows[0]["IsActive"])).ToString();
            }
            if (dt.Rows[0]["Urgent"] != null && dt.Rows[0]["Urgent"].ToString() != string.Empty)
                chbIsUrgent.Checked = Convert.ToBoolean(dt.Rows[0]["Urgent"].ToString());
            if (dt.Rows[0]["ProvinceId"].ToString() != string.Empty)
            {
                drpProvince.SelectedValue = dt.Rows[0]["ProvinceId"].ToString();
                drpProvince_SelectedIndexChanged(null, null);
                drpCity.SelectedValue = dt.Rows[0]["CityId"].ToString();
                hfSelectedRegion.Value = dt.Rows[0]["RegionId"].ToString();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "FillZone", "FillZoneList(" + hfSelectedRegion.Value + ");", true);
            }
            DataTable dtImage = Portal.Image.SelectAll(null, null, new object[] { "AvdertiseId", Request["Id"], "MasterPage", ConfigurationManager.AppSettings["Master"].ToString() });
            if (dtImage != null && dtImage.Rows.Count > 0)
            {
                DataTable dtSession = new DataTable();
                dtSession.Columns.Add("Image"); 
                dtSession.Columns.Add("fileExtension");
                dtSession.Columns.Add("IsDefualt");

                foreach (DataRow dr in dtImage.Rows)
                {
                    dtSession.Rows.Add(dr["Image"].ToString().Split('.')[0], "." + dr["Image"].ToString().Split('.')[1]);
                }
                Session["Image"] = dtSession;
                ReloadImages();
            }
        }
    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpProvince.SelectedItem.Value) > 0)
        {
            DataTable dtProvience = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedItem.Value));
            drpCity.DataSource = dtProvience;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
            drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
        }
    }
    //protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (drpProvince.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpProvince.SelectedItem.Value) > 0)
    //    {
    //        DataTable dtProvience = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedItem.Value));
    //        drpCity.DataSource = dtProvience;
    //        drpCity.DataTextField = "Name";
    //        drpCity.DataValueField = "Id";
    //        drpCity.DataBind();
    //        drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
    //    }
    //}
    private void FillItems()
    {
        DataTable dtCategory = new DataTable();
        dtCategory = AdvCategory.SelectAll(null, null, new object[] { "Client", false, "IdParent", 0 });
        if (dtCategory != null)
            foreach (DataRow dr in dtCategory.Rows)
            {
                LiteralItems.Text += @" <li><a href='#' onclick='ShowDetail(" + dr["Id"].ToString() + ")' onmouseout='RemoveStyle(this);' onmouseover='SetStyle(this);'  >" + dr["Title"].ToString() + @"<img style='display:none' alt='' src='../Themes/Public/img/GrayCheck.png' /> </a>";
                DataTable dtsubMenu = new DataTable();
                dtsubMenu = AdvCategory.SelectAll(null, null, new object[] { "Client", false, "IdParent", Int32.Parse(dr["Id"].ToString()) });
                if (dtsubMenu.Rows.Count > 0)
                {
                    CreateChild(dtsubMenu);
                }
                LiteralItems.Text += @"</li>";
            }
    }
    private void CreateChild(DataTable dtsubMenu)
    {
        LiteralItems.Text += @"<ul>";
        foreach (DataRow drsub in dtsubMenu.Rows)
        {
            DataTable dtsubM = AdvCategory.SelectAll(null, null, new object[] { "Client", false, "IdParent", Int32.Parse(drsub["Id"].ToString()) });
            LiteralItems.Text += @" <li ><a href='#' onclick='ShowDetail(" + drsub["Id"].ToString() + ")' onmouseout='RemoveStyle(this);' onmouseover='SetStyle(this);'  >" +
                drsub["Title"].ToString() + @"<img style='display:none' alt='' src='../Themes/Public/img/GrayCheck.png' /> </a>";
            if (dtsubM.Rows.Count > 0)
            {
                CreateChild(dtsubM);
            }
            LiteralItems.Text += @"</li>";
        }
        LiteralItems.Text += @" </ul>";
    }
    #region BindProvince
    public void BindProvince()
    {
        try
        {
            DataTable Dt_Province = Province.SelectParent(0);
            if (Dt_Province.Rows.Count > 0)
            {
                UpProvince.Visible = true;
                drpProvince.DataSource = Dt_Province;
                drpProvince.DataTextField = "Name";
                drpProvince.DataValueField = "Id";
                drpProvince.DataBind();
                drpProvince.Items.Insert(0, new ListItem(Resources.Resource.Selectone, ""));
            }
            else
            {
                UpProvince.Visible = false;
            }
        }
        catch { }
    }
    #endregion BindProvince
    protected void btnOK_Click(object sender, EventArgs e)
    {
        string xmlImage = null;
        if (Session["Image"] != null)
        {
            xmlImage = "<root>";
            DataTable dtimage = (DataTable)Session["Image"];
            foreach (DataRow item in dtimage.Rows)
            {
                xmlImage += "<it><name>" + item["Image"] + item["fileExtension"] + "</name></it>";
            }
            xmlImage += "</root>";

        }
        string xml = "<root>";
        DataTable dt = AdvCategory.GetCategoryFields(Convert.ToInt32(hfCatId.Value));
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                switch (Convert.ToInt16(dr["Type"]))
                {
                    case 1:
                        TextBox txt = (TextBox)divFields.FindControl("txt_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        if (Convert.ToInt16(dr["TextType"]) == 1)
                            xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text.Replace(",", "") + "</val><SV></SV></it>";
                        else
                            xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text + "</val><SV></SV></it>";
                        break;
                    case 2:
                        CheckBox chk = (CheckBox)divFields.FindControl("chk_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + chk.Checked + "</val><SV></SV></it>";
                        break;
                    case 3:
                        CheckBoxList lstCheck = (CheckBoxList)divFields.FindControl("lstCheck_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val></val><SV>" + lstCheck.SelectedItem.Value + "</SV></it>";
                        break;
                    case 4:
                        System.Web.UI.WebControls.FileUpload fUpload = (System.Web.UI.WebControls.FileUpload)divFields.FindControl("fUpload_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        //xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text + "</val></it>";
                        break;
                    case 5:
                        DropDownList ddl = (DropDownList)divFields.FindControl("ddl_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val></val><SV>" + ddl.SelectedItem.Value + "</SV></it>";
                        break;
                    case 6:
                        TextBox txtP = (TextBox)divFields.FindControl("txtP_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txtP.Text.Replace(",", "") + "</val><SV></SV></it>";
                        break;
                    case 7:
                        DataTable dtType = AdvType.ParamSelectAll(new object[] { "TypeId", Convert.ToInt32(drpType.SelectedItem.Value), "SpecialFieldId", dr["SpecialFieldId_fk"] });
                        if (dtType == null && dtType.Rows.Count == 0)
                            break;
                        else
                        {
                            TextBox txtLink = (TextBox)divFields.FindControl("txt_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                            if (txtLink != null)
                            {
                                xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txtLink.Text + "</val><SV></SV></it>";
                            }
                        }
                        break;
                }
            }
        }
        xml += "</root>";

        int? regionId = null;
        if (hfSelectedRegion.Value != string.Empty)
            regionId = Convert.ToInt32(hfSelectedRegion.Value);

        bool InsertByAdmin = (Request["Id"] == null || Request["Id"].ToString() == string.Empty) ? true : false;
        int? state = null;
        if (rdbState.SelectedItem != null)
            state = Convert.ToInt32(rdbState.SelectedItem.Value);

        string shortUrl = null;
        string urlString = null;
        if (Request["Id"] == null || Request["Id"].ToString() == string.Empty)
        {
            shortUrl = RandomURL.GetURL();
            urlString = Page.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(txtTitle.Text), AdvertiseId = -1 });
        }
        DataRow drRet = Advertisment.InsertRow(txtTitle.Text, Convert.ToBoolean(Convert.ToInt32(rdbPrice.SelectedItem.Value)), txtDescription.Text, Convert.ToInt32(hfCatId.Value),
            Convert.ToInt32(drpType.SelectedItem.Value), Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpTimeSpan.SelectedItem.Value), xml, xmlImage, txtNumber.Text, 
            chbIsUrgent.Checked, new object[] { "CreatBy", Session["Admin"], "InsertByAdmin", true, "IsActive", InsertByAdmin ? 1 : state, "AdminDescription", txtAdminDesc.Text, 
            "ShortUrl", shortUrl, "UrlString", urlString,  "Id", Request["Id"].ToString(), "RegionId", regionId, "MasterName", ConfigurationManager.AppSettings["Master"].ToString()});
        if (drRet != null)
        {
            if (Convert.ToBoolean(drRet[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                Session.Remove("Image");
                if(!InsertByAdmin && (hfStatus.Value == string.Empty || hfStatus.Value == "0") && state == 1)
                {
                    SendSms();
                    SendSmsToAdmin();
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        powermenu1.Visible = false;
        divControls.Visible = true;
        lblCatTree.Text = AdvCategory.SelectAllCategoryOfAdvertisment(null, null, new object[] { "Id", hfCatId.Value }).Rows[0]["CategoryTitle"].ToString();
        DataTable dt = AdvCategory.GetCategoryFields(Convert.ToInt32(hfCatId.Value));
        if (dt.Rows.Count > 0)
        {
            int i = 0;
            foreach (DataRow dr in dt.Rows)
            {
                int cntType = Convert.ToInt16(dr["Type"]);
                HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                dvContainer.ID = "dvContainer_" + i;
                i++;
                dvContainer.Attributes.Add("class", dr["AllCSSClasses"].ToString());

                switch (Convert.ToInt16(dr["Type"]))
                {
                    case 1:
                    case 7:
                        TextBox txt = new TextBox();
                        if (dr["Type"].ToString() == "7")
                        {
                            DataTable dtType = AdvType.ParamSelectAll(new object[] { "TypeId", Convert.ToInt32(drpType.SelectedItem.Value), "SpecialFieldId", dr["SpecialFieldId_fk"] });
                            ViewState["SpecialFieldId_fk"] = dr["SpecialFieldId_fk"].ToString();
                            if (dtType == null || dtType.Rows.Count == 0)
                            {
                                break;
                            }
                            txt.Attributes.Add("Type", "7");
                        }
                        else
                            txt.Attributes.Add("Type", "1");

                        Label lblTitle = new Label();
                        lblTitle.Text = dr["Title"].ToString();
                        dvContainer.Controls.Add(lblTitle);

                        txt.Attributes.Add("class", "form-control");
                        txt.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        txt.ID = "txt_" + dr["SpecialFieldId_fk"].ToString();
                        if (dr["TextType"].ToString() == "5")
                        {
                            txt.TextMode = TextBoxMode.MultiLine;
                            txt.Rows = 3;
                        }
                        dvContainer.Controls.Add(txt);

                        if (Convert.ToBoolean(dr["IsRequired"]))
                        {
                            RequiredFieldValidator rqtxtValue = new RequiredFieldValidator();
                            rqtxtValue.ID = "rfv_" + dr["SpecialFieldId_fk"].ToString();
                            rqtxtValue.ControlToValidate = txt.ID;
                            rqtxtValue.ErrorMessage = "*";
                            rqtxtValue.Display = ValidatorDisplay.Dynamic;
                            rqtxtValue.ForeColor = Color.Red;
                            rqtxtValue.ValidationGroup = "vgAdvertise";
                            dvContainer.Controls.Add(rqtxtValue);
                        }
                        if (dr["TextType"].ToString() == "3")
                        {
                            RegularExpressionValidator rqmob = new RegularExpressionValidator();
                            rqmob.ControlToValidate = txt.ID;
                            rqmob.ID = "rqmob_" + dr["SpecialFieldId_fk"].ToString();
                            rqmob.ErrorMessage = "تلفن همراه وارد شده صحیح نیست";
                            rqmob.Display = ValidatorDisplay.Dynamic;
                            rqmob.ForeColor = Color.Red;
                            rqmob.ValidationExpression = "^\\d{1,12}";
                            rqmob.ValidationGroup = "vgAdvertise";
                            dvContainer.Controls.Add(rqmob);
                        }
                        else if (dr["TextType"].ToString() == "4")
                        {
                            RegularExpressionValidator rqEmail = new RegularExpressionValidator();
                            rqEmail.ControlToValidate = txt.ID;
                            rqEmail.Display = ValidatorDisplay.Dynamic;
                            rqEmail.ID = "rqEmail_" + dr["SpecialFieldId_fk"].ToString();
                            rqEmail.ErrorMessage = "فرمت ایمیل صحیح وارد نشده است";
                            rqEmail.ValidationExpression = "^([a-zA-Z0-9_\\-\\.]+)@([a-zA-Z0-9_\\-\\.]+)\\.([a-zA-Z]{2,5})$";
                            rqEmail.ForeColor = Color.Red;
                            rqEmail.ValidationGroup = "vgAdvertise";
                            dvContainer.Controls.Add(rqEmail);
                        }
                        else if (dr["TextType"].ToString() == "1")
                        {
                            txt.Attributes.Add("onkeyup", "this.value=price(this.value);");
                        }

                        break;
                    case 2:
                        CheckBox chk = new CheckBox();
                        chk.Text = dr["Title"].ToString();
                        chk.ID = "chk_" + dr["SpecialFieldId_fk"].ToString();
                        chk.Attributes.Add("class", "checkbox");
                        chk.Attributes.Add("Type", "2");
                        chk.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        dvContainer.Controls.Add(chk);

                        break;
                    case 3:
                        CheckBoxList lstCheck = new CheckBoxList();
                        lstCheck.ID = "lstCheck_" + dr["SpecialFieldId_fk"].ToString();
                        lstCheck.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        lstCheck.RepeatDirection = RepeatDirection.Horizontal;
                        lstCheck.RepeatLayout = RepeatLayout.Table;
                        lstCheck.Attributes.Add("Type", "3");
                        lstCheck.AutoPostBack = true;
                        lstCheck.CellPadding = 5;
                        lstCheck.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                        lstCheck.DataValueField = "Id";
                        lstCheck.DataTextField = "ValueName";
                        lstCheck.DataBind();
                        lstCheck.SelectedIndexChanged += new System.EventHandler(LstCheck_SelectedIndexChanged);
                        dvContainer.Controls.Add(lstCheck);

                        break;
                    case 4:
                        Label lblTitleF = new Label();
                        lblTitleF.Text = dr["Title"].ToString();
                        dvContainer.Controls.Add(lblTitleF);

                        System.Web.UI.WebControls.FileUpload fUpload = new System.Web.UI.WebControls.FileUpload();
                        fUpload.ID = "fUpload_" + dr["SpecialFieldId_fk"].ToString();
                        fUpload.Attributes.Add("class", "form-control");
                        fUpload.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        fUpload.Attributes.Add("Type", "4");
                        dvContainer.Controls.Add(fUpload);

                        break;
                    case 5:
                        Label lblTitleD = new Label();
                        lblTitleD.Text = dr["Title"].ToString();
                        dvContainer.Controls.Add(lblTitleD);

                        DropDownList ddl = new DropDownList();
                        ddl.ID = "ddl_" + dr["SpecialFieldId_fk"].ToString();
                        ddl.Attributes.Add("class", "form-control");
                        ddl.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        ddl.Attributes.Add("Type", "5");
                        ddl.AutoPostBack = true;
                        ddl.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                        ddl.DataValueField = "Id";
                        ddl.DataTextField = "ValueName";
                        ddl.DataBind();
                        ddl.SelectedIndexChanged += new System.EventHandler(Ddl_SelectedIndexChanged);
                        dvContainer.Controls.Add(ddl);

                        if (Convert.ToBoolean(dr["IsRequired"]))
                        {
                            RequiredFieldValidator rqddlValue = new RequiredFieldValidator();
                            rqddlValue.ID = "rfv_" + dr["SpecialFieldId_fk"].ToString();
                            rqddlValue.ControlToValidate = ddl.ID;
                            rqddlValue.ErrorMessage = "*";
                            rqddlValue.Display = ValidatorDisplay.Dynamic;
                            rqddlValue.ForeColor = Color.Red;
                            rqddlValue.ValidationGroup = "vgAdvertise";
                            rqddlValue.InitialValue = "-1";
                            dvContainer.Controls.Add(rqddlValue);
                        }
                        break;
                    case 6:
                        Label lblTitleP = new Label();
                        lblTitleP.Text = dr["Title"].ToString();
                        dvContainer.Controls.Add(lblTitleP);

                        TextBox txtP = new TextBox();
                        txtP.Attributes.Add("class", "form-control");
                        txtP.Attributes.Add("Type", "6");
                        txtP.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        txtP.ID = "txtP_" + dr["SpecialFieldId_fk"].ToString();
                        txtP.Attributes.Add("onkeyup", "this.value=price(this.value);");
                        dvContainer.Controls.Add(txtP);
                        break;
                }

                if (cntType == 1 || cntType == 2 || cntType == 3 || cntType == 4 || cntType == 5 || cntType == 7)
                    divFields.Controls.Add(dvContainer);
                else if (cntType == 6)
                    divFPrices.Controls.Add(dvContainer);
            }
        }

        int TypeId = Convert.ToInt32(drpType.SelectedItem.Value);
        int TimeSpanId = Convert.ToInt32(drpTimeSpan.SelectedItem.Value);
        DataTable dtRet = advPriceType.SelectAll(new object[] { "ATypeId", TypeId, "TimeSpanId", TimeSpanId });
        if (dtRet != null && dtRet.Rows.Count > 0 && Convert.ToInt32(dtRet.Rows[0]["Price"]) > 0)
        {
            lblPrice.Text = SplitMoney(dtRet.Rows[0]["Price"].ToString()) + " " + dtRet.Rows[0]["PriceUnit"].ToString();
        }
        else
        {
            lblPrice.Text = "---";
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
    public void CreateImage()
    {
        if (Session["Image"] != null)
        {
            DataTable dtimage = (DataTable)Session["Image"];
            foreach (DataRow item in dtimage.Rows)
            {
                HtmlGenericControl div = new HtmlGenericControl("div");
                div.Attributes.Add("class", "upload_thumbnail upload_thumbnail_temp first-image");

                HtmlGenericControl a = new HtmlGenericControl("a");
                a.Attributes.Add("Id", item["Image"].ToString());
                a.Attributes.Add("onclick", "DeleteImage(this.id)");
                a.Style.Add("cursor", "pointer");
                a.Style.Add("position", "absolute");

                HtmlGenericControl imgdel = new HtmlGenericControl("img");
                imgdel.Attributes.Add("src", "Themes/Admin/Image/Grid/delete.png");
                imgdel.Attributes.Add("class", "btn-delete");
                imgdel.Style.Add("title", "حذف");
                imgdel.Style.Add("padding", "2px");

                a.Controls.Add(imgdel);
                div.Controls.Add(a);

                HtmlGenericControl img = new HtmlGenericControl("img");
                img.Style.Add("max-width", "100%");
                img.Attributes.Add("width", "100");
                img.Attributes.Add("height", "100");
                img.Attributes.Add("src", "../Upload/Image/Large/" + item["Image"] + item["fileExtension"]);

                div.Controls.Add(img);

                image_container.Controls.Add(div);
            }
        }
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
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
    #endregion splitMoney
    protected void rdbPrice_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbPrice.SelectedItem.Value == "0")
        {
            divFPrices.Visible = true;
        }
        else
        {
            divFPrices.Visible = false;
            foreach (Control cnt in divFPrices.Controls)
            {
                if (cnt.ID != null && cnt.ID.Contains("dvContainer_"))
                {
                    foreach (Control cntInner in cnt.Controls)
                    {
                        if (cntInner.ID != null && cntInner.ID.Contains("txtP_"))
                        {
                            TextBox txt = cntInner as TextBox;
                            txt.Text = string.Empty;
                        }
                    }
                }
            }
        }
    }    
    private void SendSms()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(39, false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{2}", txtNumber.Text).Replace("{9}", txtTitle.Text);
                
                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], txtNumber.Text);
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
    private void SendSmsToAdmin()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(38, false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{3}", dtAdminC.Rows[0]["FullName"].ToString()).Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{9}", txtTitle.Text).Replace("{2}", txtNumber.Text);
                
                DataTable dtAdminmob = Portal.User.SelectAll(null, null, new object[] { "IsSysAdmin", 1});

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
    protected void grdAdvPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            DropDownList drpStatus = (DropDownList)e.Row.FindControl("drpStatus");
            drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";

            drpStatus.DataBind();

            drpStatus.SelectedValue = DataBinder.Eval(e.Row.DataItem, "PStatus").ToString();
            if (drpStatus.SelectedValue == "1")//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
            {
                ViewState["PayStatus"] = "1";
            }
        }
    }
    protected void grdAdvPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DropDownList drpStatus = (DropDownList)row.FindControl("drpStatus");
            TextBox txtDesc = (TextBox)row.FindControl("txtDescription");

            DataRow Dr_Save = AdvPayment.Update(Convert.ToInt32(grdAdvPayment.DataKeys[row.RowIndex].Value), Convert.ToInt16(drpStatus.SelectedValue), txtDesc.Text);
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ثبت با موفقیت انجام شد"), true);
                    if (drpStatus.SelectedValue == "1")//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
                    {
                        for (int i = 0; i < grdAdvPayment.Rows.Count; i++)
                        {
                            DropDownList drpStatuses = (DropDownList)grdAdvPayment.Rows[i].FindControl("drpStatus");
                            ImageButton btnEdit = (ImageButton)grdAdvPayment.Rows[i].FindControl("btnEdit");
                            Label lblStatus = (Label)grdAdvPayment.Rows[i].FindControl("lblStatus");
                            TextBox txtDescription = (TextBox)grdAdvPayment.Rows[i].FindControl("txtDescription");

                            lblStatus.Text = drpStatuses.SelectedItem.Text;
                            drpStatuses.Visible = false;
                            btnEdit.Visible = false;
                            txtDescription.Enabled = false;
                        }
                    }
                }
            }
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
}