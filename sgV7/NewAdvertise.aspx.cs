using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Text;
using System.Collections.Specialized;
using System.Net;
using System.Text.RegularExpressions;
using System.Configuration;

public partial class NewAdvertise : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (divControls.Visible)
            btnHidden_Click(null, null);
        if (!IsPostBack)
        {
            if (Request.UrlReferrer != null)
                ViewState["refUrl"] = Request.UrlReferrer;
            else
                ViewState["refUrl"] = "AdvertiseList.aspx";
            btnChange.Visible = false;
            Session["Image"] = null;
            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "SiteAdvertising", true);
            if (dt != null && dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Value1"].ToString().ToLower() == "WithRegister".ToLower())
                    if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
                        Response.Redirect("Login.aspx");
                    else
                        hfOpenModal.Value = "0";
                else if (dt.Rows[0]["Value1"].ToString().ToLower() == "WithOutRegister".ToLower())
                    hfOpenModal.Value = "1";
            }

            hfVerificationCode.Value = GeneratePassword();

            //powermenu1.Visible = true;
            divControls.Visible = false;
            FillItems();
            BindProvince();
            lblRegProvince.Text = Resources.Resource.Province;
            lblRegCity.Text = Resources.Resource.City;

            DataTable dtPaymentType = Portal.TbPublic.SelectAll(null, null, null, null, "Payment", true);
            if (dtPaymentType.Rows.Count > 0)
            {
                rblPayment.DataSource = dtPaymentType;
                rblPayment.DataBind();
                rblPayment.SelectedIndex = 0;
                BindInfoDetailPayment();
            }

            drpType.DataSource = AdvType.SelectAll(new object[] { "HasPrice", true });
            drpType.DataTextField = "TypeName";
            drpType.DataValueField = "Id";
            drpType.DataBind();
            drpType_SelectedIndexChanged(null, null);

            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty)
            {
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
                                    txt.Text = dr["Value"].ToString();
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
            }
        }
        else if (Session["Image"] != null && image_container.InnerHtml == string.Empty)
        {
            ReloadImages();
        }
    }
    private void ReloadImages()
    {
        DataTable dtimage = (DataTable)Session["Image"];
        foreach (DataRow item in dtimage.Rows)
        {
            string sPath = "Upload/Image/Small/" + item["Image"] + item["fileExtension"];
            image_container.InnerHtml += " <div   class='upload_thumbnail upload_thumbnail_temp first-image'>   <a style='cursor:pointer'  id='";
            image_container.InnerHtml += item["Image"];
            image_container.InnerHtml += "'  onclick='DeleteImage(this.id)'  ><img src='Themes/Admintheme/Image/Grid/deletet.png' class='btn-delete' title='حذف'></a> <img width='100' height='100' src='" + sPath + "' alt='' ></div>";
        }
    }
    protected void LoadEditMode()
    {
        DataTable dt = Advertisment.SelectAll(Convert.ToInt32(Session["UserId"]), null, null, new object[] { "Id", Request["Id"] });
        if (dt != null && dt.Rows.Count > 0)
        {
            divPayment.Visible = false;
            drpType.SelectedValue = dt.Rows[0]["ATypeId"].ToString();
            drpType_SelectedIndexChanged(null, null);
            drpTimeSpan.SelectedValue = dt.Rows[0]["TimeSpanId"].ToString();
            lblPrice.Text = SplitMoney(dt.Rows[0]["Price"].ToString());
            txtTitle.Text = dt.Rows[0]["Title"].ToString();
            txtNumber.Text = dt.Rows[0]["Mobile"].ToString();
            txtDescription.Text = dt.Rows[0]["Description"].ToString();
            rdbPrice.SelectedValue = (Convert.ToInt32(dt.Rows[0]["PriceType"])).ToString();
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
            if (Convert.ToBoolean(dt.Rows[0]["HasTime"]))
            {
                drpType.Visible = drpTimeSpan.Visible = false;
                txtType.Visible = txtTimeSpan.Visible = true;
                txtType.Text = drpType.SelectedItem.Text;
                txtType.CssClass = "form-control alert-info";
                txtTimeSpan.Text = drpTimeSpan.SelectedItem.Text;
                txtTimeSpan.CssClass = "form-control alert-info";
                btnChange.Visible = true;
            }
            else
            {
                btnChange.Visible = false;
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
    protected string GeneratePassword()
    {
        Random rand = new Random();
        return rand.Next(100000, 999999).ToString();
    }
    private void FillItems()
    {
        DataTable dtCategory = new DataTable();
        dtCategory = AdvCategory.SelectAll(null, null, new object[] { "Client", false, "IdParent", 0 });
        if (dtCategory != null)
            foreach (DataRow dr in dtCategory.Rows)
            {
                LiteralItems.Text += @" <li><a href='#' onclick='ShowDetail(" + dr["Id"].ToString() + ")' onmouseout='RemoveStyle(this);' onmouseover='SetStyle(this);'  >" + dr["Title"].ToString() + @"<img style='display:none' alt='' src='Themes/Public/img/GrayCheck.png' /> </a>";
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
                drsub["Title"].ToString() + @"<img style='display:none' alt='' src='Themes/Public/img/GrayCheck.png' /> </a>";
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
                //drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, ""));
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
        try
        {
            if (drpPayment.SelectedItem == null && lblPrice.Text != "---")
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "درگاهی برای پرداخت یافت نشد. لطفا با مدیریت تماس بگیرید"), true);
            }
            else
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
                                if (txt != null)
                                {
                                    if (Convert.ToInt16(dr["TextType"]) == 1)
                                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text.Replace(",", "") + "</val><SV></SV></it>";
                                    else
                                        xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text + "</val><SV></SV></it>";
                                }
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

                if (lblPrice.Text != "---" && divPayment.Style["display"] == "inline")
                    switch (rblPayment.SelectedValue)
                    {
                        case "2"://پرداخت با فیش
                            if (txtPayNumber.Text == "")
                                throw (new Exception("شماره فیش را وارد کنید"));
                            break;
                        case "3"://پرداخت با چک
                            if (txtPayNumber.Text == "")
                                throw (new Exception("شماره چک  را وارد کنید"));
                            break;
                        case "5"://پرداخت کارت به کارت
                            if (txtPayNumber.Text == "")
                                throw (new Exception("شماره کارت  را وارد کنید"));
                            break;
                    }

                long Price = Convert.ToInt64(ViewState["Price"]);

                if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "5")
                {
                    if (txtDate.Text == "")
                        throw (new Exception("تاریخ را مشخص کنید"));
                }

                string shortUrl = null;
                string urlString = null;
                if (Request["Id"] == null || Request["Id"].ToString() == string.Empty)
                {
                    shortUrl = RandomURL.GetURL();
                    urlString = Page.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(txtTitle.Text), AdvertiseId = -1 });
                }
                DataRow drRet = Advertisment.InsertRow(txtTitle.Text, Convert.ToBoolean(Convert.ToInt32(rdbPrice.SelectedItem.Value)), txtDescription.Text, Convert.ToInt32(hfCatId.Value),
                    Convert.ToInt32(drpType.SelectedItem.Value), Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpTimeSpan.SelectedItem.Value), xml, xmlImage, txtNumber.Text,
                    chbIsUrgent.Checked, new object[] { "RegionId", hfSelectedRegion.Value, "CreatBy", Session["UserId"], "PaymentMethod", rblPayment.SelectedValue, "MasterName",
                ConfigurationManager.AppSettings["Master"].ToString(), "PaymentMethodId", drpPayment.SelectedItem != null ? drpPayment.SelectedItem.Value : null,
                "Id", Request["Id"], "ShortUrl", shortUrl, "UrlString", urlString, "PayNumber", txtPayNumber.Text});
                if (drRet != null)
                {
                    if (Convert.ToBoolean(drRet[0]))
                    {
                        if (drRet["PaymentId"] != null && drRet["PaymentId"].ToString() != string.Empty && Convert.ToInt32(drRet["PaymentId"]) > 0)
                        {
                            if (rblPayment.SelectedValue == "1")
                                OnlinePayment(Convert.ToInt32(drpPayment.SelectedItem.Value), Convert.ToInt32(drRet["PaymentId"]), Convert.ToInt64(drRet["Price"]));
                            else
                                Response.Redirect("BankAdv.aspx?Id=" + drRet["PaymentId"].ToString(), false);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "Inserted", "SuccessSubmit('" + ViewState["refUrl"] + "');", true);
                        }
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')",  ex.Message), true);
        }
    }
    #region OnlinePayment
    public void OnlinePayment(int BankId, int AdvPaymentId, long Price)
    {
        string domain = "BankAdv.aspx";

        string callbackPage = "";
        DataTable dt = AdvPayment.SelectRow(AdvPaymentId);

        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + AdvPaymentId.ToString();

        if (dt.Rows.Count > 0)
        {
            long PriceRial = 0;
            long PriceToman = 0;

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
            {
                PriceRial = Price;
                PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));
            }

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
            {
                PriceToman = Price;
                PriceRial = Convert.ToInt64(Price.ToString() + "0");
            }

            switch (Convert.ToInt32(dt.Rows[0]["BankId"].ToString()))
            {
                #region bank Parsian
                case 2://بانک پارسیان
                       ///گرفتن اطلاعات بانک پارسیان
                    BankParisan.SaleService bParsian = new BankParisan.SaleService();
                    BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                    requestData.Amount = Convert.ToInt32(PriceRial);
                    requestData.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                    requestData.OrderId = AdvPaymentId;
                    requestData.CallBackUrl = callbackPage;
                    BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                    if (service.Status == 0 && service.Token > 0)
                    {
                        Response.Redirect("https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString());
                    }
                    else
                        throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));

                    ///ثبت فیش جهت شارژ پنل

                    break;
                #endregion bank Parsian

                #region Mellat
                case 1:

                    try
                    {
                        string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                        string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                        BankMelat.PaymentGatewayImplService service1 = new BankMelat.PaymentGatewayImplService();
                        string result = "";
                        try
                        {

                            result = service1.bpPayRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()),
                               dt.Rows[0]["PinCode"].ToString(),
                              dt.Rows[0]["Password"].ToString(),
                               AdvPaymentId,
                               PriceRial,
                               date,
                               time,
                               "Data",
                               callbackPage,
                               0);
                        }
                        catch (Exception ex)
                        {
                            lblError.Text = " خطا در اتصال کد   ";
                            lblError.Visible = true;
                        }


                        String[] resultArray = result.Split(',');

                        if (resultArray[0] == "0")
                        {

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " خطا در اتصال کد  خطا " + resultArray[0]), true);
                            //lblError.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            //lblError.Visible = true;
                        }
                    }
                    catch (Exception err)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ملت خطا در برقراری ارتباط با بانک" + err.Message), true);
                        //lblError.Visible = true;
                        //lblError.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;
                    }
                    break;
                #endregion Mellat

                #region ZarinPal
                case 9:
                    try
                    {
                        System.Net.ServicePointManager.Expect100Continue = false;

                        Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                        string Authority;

                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString(), "", "", callbackPage, out Authority);

                        if (Status == 100)
                        {
                            Response.Redirect("https://www.zarinpal.com/pg/StartPay/" + Authority);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " خطا در اتصال کد خطا " + Status), true);
                            //lblError.Text = " خطا در اتصال کد خطا " + Status;
                            //lblError.Visible = true;
                        }
                    }

                    catch (Exception err)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " خطا در اتصال کد خطا " + err.Message), true);
                        //lblError.Text = " خطا در اتصال کد خطا " + err.Message;
                        //lblError.Visible = true;
                    }
                    break;
                #endregion ZarinPal

                #region JahanPay
                case 10:
                    Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                    string statusjaha = servicejahan.requestpayment(dt.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, AdvPaymentId.ToString(), "", "");

                    if (Convert.ToInt64(statusjaha) >= 0)
                        Response.Redirect("http://www.jahanpay.com/pay_invoice/" + statusjaha);
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " خطا در اتصال کد خطا " + statusjaha.ToString()), true);
                        //lblError.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        //lblError.Visible = true;
                    }
                    break;
                #endregion JahanPay

                //تست نشده است
                #region IranZamin
                case 11:
                    string pgwPage = "https://sep.shaparak.ir/Payment.aspx";
                    try
                    {
                        // Session["ResNum"] = fish.ToString();
                        pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + AdvPaymentId + "&MID=" + dt.Rows[0]["PinCode"].ToString()
                                    + "&RedirectURL=" + callbackPage;

                        Response.Redirect(pgwPage, true);
                    }
                    catch (Exception err)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "خطا در برقراری ارتباط با بانک"), true);
                        //lblError.Text = "خطا در برقراری ارتباط با بانک";
                        //lblError.Visible = true;
                    }
                    break;
                    #endregion IranZamin
            }
        }
    }
    #endregion OnlinePayment#region ChangePayment
    protected void rblPayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindInfoDetailPayment();
    }
    public void BindInfoDetailPayment()
    {
        DataTable dt = TbPublic.SelectAll(Convert.ToInt32(rblPayment.SelectedValue), "Payment");
        lblDescPayment.Text = dt.Rows[0]["Description"].ToString();
        if (rblPayment.SelectedValue != "6")
        {
            drpPayment.DataSource = Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
            drpPayment.DataBind();
        }
        txtDate.Text = PublicMethod.getDate();
        txtPayNumber.Text = "";
        drpPayment.ClearSelection();
        plcPayment.Visible = false;
        drpPayment.Visible = false;
        switch (rblPayment.SelectedValue)
        {
            case "1"://پرداخت با انلاین
                plcPayment.Visible = false;
                drpPayment.Visible = true;
                break;
            case "2"://پرداخت با فیش
                lblTextNumber.Text = "شماره فیش";
                lblDate.Text = "تاریخ پرداخت";
                plcPayment.Visible = true;
                drpPayment.Visible = true;
                break;
            case "3"://پرداخت با چک
                lblTextNumber.Text = "شماره چک";
                lblDate.Text = "تاریخ وصول چک";
                plcPayment.Visible = true;
                break;
            case "4"://پرداخت در مکان
                drpPayment.Visible = false;
                plcPayment.Visible = false;
                break;
            case "5"://پرداخت کارت به کارت
                lblTextNumber.Text = "شماره کارت";
                lblDate.Text = "تاریخ پرداخت";
                plcPayment.Visible = true;
                drpPayment.Visible = true;
                break;
        }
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
                        chk.Attributes.Add("Type", "2");
                        chk.Attributes.Add("class", "checkbox");
                        chk.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        chk.AutoPostBack = true;
                        dvContainer.Controls.Add(chk);
                        break;
                    case 3:
                        CheckBoxList lstCheck = new CheckBoxList();
                        lstCheck.ID = "lstCheck_" + dr["SpecialFieldId_fk"].ToString();
                        lstCheck.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        lstCheck.Attributes.Add("Type", "3");
                        lstCheck.RepeatDirection = RepeatDirection.Horizontal;
                        lstCheck.RepeatLayout = RepeatLayout.Table;
                        lstCheck.CellPadding = 5;
                        lstCheck.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                        lstCheck.DataValueField = "Id";
                        lstCheck.DataTextField = "ValueName";
                        lstCheck.DataBind();
                        lstCheck.AutoPostBack = true;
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
                        ddl.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                        ddl.DataValueField = "Id";
                        ddl.DataTextField = "ValueName";
                        ddl.DataBind();
                        ddl.Items.Insert(0, new ListItem("انتخاب کنید", "-1"));
                        ddl.AutoPostBack = true;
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
            lblPrice.Text = dtRet.Rows[0]["Price"].ToString() + " " + dtRet.Rows[0]["PriceUnit"].ToString();
            divPayment.Style["display"] = "inline";
        }
        else
        {
            lblPrice.Text = "---";
            divPayment.Style["display"] = "none";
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
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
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
    [WebMethod]
    public static string GetZoneList(string CityID)
    {
        DataTable dtProvience = Province.SelectParent(Convert.ToInt32(CityID));
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dtProvience.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtProvience.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }
    [WebMethod]
    public static string GetAdvPrice(int TypeId, int TimeSpanId)
    {
        DataTable dtRet = advPriceType.SelectAll(new object[] { "ATypeId", TypeId, "TimeSpanId", TimeSpanId });
        if (dtRet != null && dtRet.Rows.Count > 0 && Convert.ToInt32(dtRet.Rows[0]["Price"]) > 0)
            return SplitMoney(dtRet.Rows[0]["Price"].ToString()) + " " + dtRet.Rows[0]["PriceUnit"].ToString();
        else
            return "-1";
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
    [WebMethod(EnableSession = true)]
    public static string SendSms(string Mobile, string VerificationCode)
    {
        string imageContainer = string.Empty;
        try
        {
            if (HttpContext.Current.Session["Image"] != null)
            {
                DataTable dtimage = (DataTable)HttpContext.Current.Session["Image"];
                foreach (DataRow item in dtimage.Rows)
                {
                    string sPath = "Upload/Image/Small/" + item["Image"] + item["fileExtension"];
                    imageContainer += " <div class='upload_thumbnail upload_thumbnail_temp first-image'><a style='cursor:pointer'  id='";
                    imageContainer += item["Image"];
                    imageContainer += "'  onclick='DeleteImage(this.id)'  ><img src='Themes/Admin/Image/Grid/delete.png' class='btn-delete' title='حذف'></a> <img width='100' height='100' src='" + sPath + "' alt='' ></div>";
                }
            }

            DataTable dtDescription = SmsInfo.SelectRowClient(35, false);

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

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{2}", VerificationCode).Replace("{1}", SiteName);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], Regex.Replace(desc, "<(.|\\n)*?>", string.Empty));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, Regex.Replace(desc, "<(.|\\n)*?>", string.Empty), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(HttpContext.Current.Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 4);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return imageContainer;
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

                HtmlGenericControl imgdel = new HtmlGenericControl("img");
                imgdel.Attributes.Add("src", "Themes/Admin/Image/Grid/delete.png");
                imgdel.Attributes.Add("class", "btn-delete");
                imgdel.Style.Add("title", "حذف");

                a.Controls.Add(imgdel);
                div.Controls.Add(a);

                HtmlGenericControl img = new HtmlGenericControl("img");
                img.Attributes.Add("width", "100");
                img.Attributes.Add("height", "100");
                img.Attributes.Add("src", "Upload/Image/Large/" + item["Image"] + item["fileExtension"]);

                div.Controls.Add(img);

                image_container.Controls.Add(div);
            }
        }
    }
    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpType.SelectedItem != null)
        {
            drpTimeSpan.DataSource = AdvTimeSpan.SelectAll(new object[] { "TypeId", drpType.SelectedItem.Value });
            drpTimeSpan.DataTextField = "Title";
            drpTimeSpan.DataValueField = "Id";
            drpTimeSpan.DataBind();

            int TypeId = Convert.ToInt32(drpType.SelectedItem.Value);
            int TimeSpanId = Convert.ToInt32(drpTimeSpan.SelectedItem.Value);
            DataTable dtRet = advPriceType.SelectAll(new object[] { "ATypeId", TypeId, "TimeSpanId", TimeSpanId });
            if (dtRet != null && dtRet.Rows.Count > 0 && Convert.ToInt32(dtRet.Rows[0]["Price"]) > 0)
            {
                lblPrice.Text = dtRet.Rows[0]["Price"].ToString() + " " + dtRet.Rows[0]["PriceUnit"].ToString();
                divPayment.Style["display"] = "inline";
            }
            else
            {
                lblPrice.Text = "---";
                divPayment.Style["display"] = "none";
            }

            TextBox txtLink = divFields.FindControl("txt_" + ViewState["SpecialFieldId_fk"]) as TextBox;
            if (txtLink != null)
            {
                DataTable dtType = AdvType.ParamSelectAll(new object[] { "TypeId", Convert.ToInt32(drpType.SelectedItem.Value), "SpecialFieldId", ViewState["SpecialFieldId_fk"] });
                if (dtType == null || dtType.Rows.Count == 0)
                    txtLink.Parent.Visible = false;
                else
                    txtLink.Parent.Visible = true;
            }
        }
    }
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
    protected void btnChange_Click(object sender, EventArgs e)
    {
        drpType.Visible = !drpType.Visible;
        drpTimeSpan.Visible = !drpTimeSpan.Visible;
        txtType.Visible = !txtType.Visible;
        txtTimeSpan.Visible = !txtTimeSpan.Visible;
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "FillZone", "FillZoneList(" + hfSelectedRegion.Value + ");", true);
    }
    protected void btnGeneratePass_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "check", "getMobiles();", true);
    }
}