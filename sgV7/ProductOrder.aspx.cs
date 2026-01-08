using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Text.RegularExpressions;
using System.Linq;

public partial class ProductOrder : System.Web.UI.Page
{
    protected int TransferId
    {
        set { ViewState["TransferId"] = value; }
        get {
            if (ViewState["TransferId"] != null)
                return Convert.ToInt32(ViewState["TransferId"]);
            else return 0;
        }
    }
       
    protected void Page_Init(object sender, EventArgs e)
    {
        if (Convert.ToBoolean(Request.Form["ctl00$ContentPlaceHolder2$HfService"]) == true)
            Wizard1.WizardSteps.Remove(this.WizardStep3);

        ucRegEditProfile.reloadModalBox += new Module_Registration.UserParentLoadEvent(ShowEditModal);
        ucRegEditProfile.CloseModal += new Module_Registration.UserParentLoadEvent(CloseEditModal);
        ucloginUser.CloseLogin += new Module_Login.CloseModalBoxEvent(CloseLoginModal);
    } 
    public void CloseEditModal()
    {
        ViewState["AllPrice"] = null;
        ViewState["PriceAllRed"] = null;
        bindProduct();
        ScriptManager.RegisterStartupScript(this, typeof(Page), "closeEdit", "CloseEdit();", true);
    }
    public void CloseLoginModal()
    {
        ViewState["AllPrice"] = null;
        ViewState["PriceAllRed"] = null;
        bindProduct();
        ScriptManager.RegisterStartupScript(this, typeof(Page), "closeModal", "CloseLogin();", true);
    }
    public void ShowEditModal()
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "loadModal", "LoadEditModal();", true);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["RefererBackCookie"] != null)
                Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);

            DataTable dtSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "RegisterType" });
            if (dtSetting.Rows[0]["Value"].ToString() == "2")//ورود با رمز عبور یکبار مصرف
            {
                divlogin.Visible = false;
                divRegister.Visible = true;
            }
            else
            {
                divlogin.Visible = true;
                divRegister.Visible = true;
            }

            //TODO: check and change
            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);

            btnApplyDiscount.Text = Resources.Resource.ApplyDiscount;
            ucloginUser.IsPopup = true;
            ucRegistration.SuccessRedirect = false;
            ucRegEditProfile.IsModal = true;
            BindProvince();
            HfService.Value = true.ToString();
            bindProduct();
            if (Wizard1.Visible)
            {
                if (Convert.ToBoolean(HfService.Value) == true)
                    Wizard1.WizardSteps.Remove(this.WizardStep3);

                if (Request["sh"] != null)
                {
                    string strScript = "ShowError('" + Session["ErorrMsg"].ToString() + "');";
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "showSh", strScript, true);
                }
            }

            if (Session["UserId"] != null)
            {
                SetUserInfo();
                SetControls();
            }
            else
            {
                divNotLogedIn.Visible = true;
                divLogedIn.Visible = false;
                divNoAddress.Visible = false;
                ucRegEditProfile.Enabled = false;
            }
        }
        Wizard1.PreRender += new EventHandler(Wizard1_PreRender);
    }
    private bool SetUserInfo()
    {
        divNotLogedIn.Visible = false;
        DataTable user = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
        if (user.Rows.Count > 0)
        {
            bool NoAddress = false;
            bool NoPostalCode = false;
            bool NoProvinceName = false;
            DataTable dtRegister = RegistrationSetting.SelectAll(null, null);
            if (dtRegister != null && dtRegister.Rows.Count > 0)
            {
                Int16 AddrID = Convert.ToInt16(EnumHelper.EnumRegisterField.Address);
                var rowAddr = dtRegister.Select("FieldId=" + AddrID).FirstOrDefault();
                if (rowAddr == null)
                    NoAddress = true;

                Int16 PoID = Convert.ToInt16(EnumHelper.EnumRegisterField.Postalcode);
                var rowPCode = dtRegister.Select("FieldId=" + PoID).FirstOrDefault();
                if (rowPCode == null)
                    NoPostalCode = true;

                Int16 ProID = Convert.ToInt16(EnumHelper.EnumRegisterField.Province);
                var rowProvince = dtRegister.Select("FieldId=" + ProID).FirstOrDefault();
                if (rowProvince == null)
                    NoProvinceName = true;
            }

            if ((NoAddress || user.Rows[0]["Adress"].ToString() != string.Empty) && 
                (NoProvinceName || user.Rows[0]["ProvinceName"].ToString() != string.Empty && user.Rows[0]["CityName"].ToString() != string.Empty) && 
                (NoPostalCode || user.Rows[0]["PostalCode"].ToString() != string.Empty))
            {
                divLogedIn.Visible = true;
                divNoAddress.Visible = false;
                ucRegEditProfile.Enabled = false;
                ucRegistration.Enabled = true;
                lblAddress.Text = user.Rows[0]["Adress"].ToString();
                lblName.Text = user.Rows[0]["Name"].ToString() + " " + user.Rows[0]["LastName"].ToString();
                lblMobile.Text = user.Rows[0]["Mobile"].ToString();
                lblProvince.Text = user.Rows[0]["ProvinceName"].ToString();
                lblCity.Text = user.Rows[0]["CityName"].ToString();
                lblPhone.Text = user.Rows[0]["Tell"].ToString();
                lblPostalCode.Text = user.Rows[0]["PostalCode"].ToString();
            }
            else
            {
                divLogedIn.Visible = false;
                divNoAddress.Visible = true;
                ucRegistration.Enabled = false;
                ucRegEditProfile.Enabled = true;
                ucRegEditProfile.EditMode = "1";
                ucRegEditProfile.LoadPageInfo();
                return false;
            }
        }
        btnHidden_Click(null, null);
        return true;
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

    #region  bindProduct
    /// <summary>
    /// بایند سبد خرید از جدول temp
    /// </summary>

    public void bindProduct()
    {
        try
        {
            DataTable dtOrder = new DataTable();

            if (Session["UserId"] != null)
            {
                dtOrder = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
                object sumObject;
                sumObject = dtOrder.Compute("Sum(Count)", string.Empty);
                ((Label)Page.Master.FindControl("lblCountAll")).Text = sumObject.ToString();
                //foreach(DataRow dr in dtOrder)
            }
            else
            {
                SateManagment stateManagement = new SateManagment();
                string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
                if (Xml != null)
                    dtOrder = TempOrder.SelectRowCooki(Xml);
            }
            if (dtOrder.Rows.Count > 0)
            {
                GridViewBasket.DataSource = dtOrder;
                GridViewBasket.DataBind();
                Button b = (Button)Wizard1.FindControl("FinishNavigationTemplateContainerID").FindControl("FinishButton");
                b.OnClientClick = "this.disabled = true; this.value = 'ثبت';";
                b.UseSubmitBehavior = false;
            }
            else
            {
                lblError.Text = " محصولی در سبد خرید موجود نمی باشد";
                Wizard1.Visible = false;
            }
        }
        catch (Exception ex) { }
    }
    #endregion

    #region DeleteBasket
    /// <summary>
    /// حذف از سبد خرید
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void GridViewBasket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteOrder")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
           // GridViewRow row = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            if (Session["UserId"] != null)
            {
                TempOrder.DeleteRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(GridViewBasket.DataKeys[row.RowIndex].Values[0]));
            }
            else
            {
                SateManagment stateManagement = new SateManagment();
                stateManagement.DeleteRecord("Basket", Convert.ToInt32(GridViewBasket.DataKeys[row.RowIndex].Values[0]));
                ((Label)Page.Master.FindControl("lblCountAll")).Text = stateManagement.GetCount("Basket").ToString();
            }
            ViewState.Remove("PriceAllRed");
            ViewState.Remove("AllPrice");

            bindProduct();
            //Response.Redirect("~/ProductOrder.aspx");
        }
    }
    #endregion DeleteBasket
    
    #region ShowHeaderWizar
    /// <summary>
    /// جهت نمایش منو های عمودی ویزارد به افقی
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void Wizard1_PreRender(object sender, EventArgs e)
    {
        Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
        SideBarList.DataSource = Wizard1.WizardSteps;
        SideBarList.DataBind();
        if (Session["UserId"] != null)
        {
            bool HasAddress = SetUserInfo();
            if (HasAddress)
            {
                Button nextButton = ((Button)Wizard1.FindControl("StepNavigationTemplateContainerID").FindControl("btnWizardNext1"));
                nextButton.Visible = true;
            }
        }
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
    #endregion ShowHeaderWizar
    #region  BindFooter
    /// <summary>
    /// پر کردن قیمت جمع کل خرید محصولات در فوتر  گرید
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void GridViewBasket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //چک کردن  محصول از نوع خدماتی
            if (!Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsServices")))
                HfService.Value = false.ToString();
            
            HiddenField hfCount = e.Row.FindControl("hfCount") as HiddenField;
            TextBox txtCountProduct = e.Row.FindControl("txtCountProduct") as TextBox;
            txtCountProduct.Text = hfCount.Value;

            if (ViewState["PriceAllRed"] == null)
            {
                ViewState["PriceAllRed"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Count"));
                ViewState["priceType"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "priceType"));
            }
            else
                ViewState["PriceAllRed"] = Convert.ToInt64(ViewState["PriceAllRed"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));

            if (ViewState["AllPrice"] == null)
            {
                ViewState["AllPrice"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count"));
            }
            else 
                ViewState["AllPrice"] = Convert.ToInt64(ViewState["AllPrice"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));
        

        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label LblAllPriceRed = (Label)e.Row.FindControl("LblAllPriceRed");
            LblAllPriceRed.Text = SplitMoney(ViewState["PriceAllRed"].ToString()) + " " + ViewState["priceType"].ToString();

            Label LblAllPrice = (Label)e.Row.FindControl("LblAllPrice");
            LblAllPrice.Text = SplitMoney(ViewState["AllPrice"].ToString()) + " " + ViewState["priceType"].ToString();
        }
    }
    #endregion BindFooter
    public void BindFooter()
    {
        Label LblAllPriceRed = (Label)GridViewBasket.FooterRow.FindControl("LblAllPriceRed");
        LblAllPriceRed.Text = SplitMoney(ViewState["PriceAllRed"].ToString()) + " " + ViewState["priceType"].ToString();

        Label LblAllPrice = (Label)GridViewBasket.FooterRow.FindControl("LblAllPrice");
        LblAllPrice.Text = SplitMoney(ViewState["AllPrice"].ToString()) + " " + ViewState["priceType"].ToString();
    }

    #region NextButtonClick
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            lblError.Text = "";
            switch (e.NextStepIndex)
            {
                #region BindInfoCustomer
                //مشخص کردن اطلاعات خریدار
                case 1:
                    Button nextButton = ((Button)Wizard1.FindControl("StepNavigationTemplateContainerID").FindControl("btnWizardNext1"));
                  
                    if (Session["UserId"] != null)
                    {
                        foreach (GridViewRow gDr in GridViewBasket.Rows)
                        {
                            TextBox txtCountProduct= gDr.FindControl("txtCountProduct") as TextBox;
                            TextBox txtCountProduct0 = gDr.FindControl("txtCountProduct0") as TextBox;
                            Label  lblCountPtoduct = gDr.FindControl("lblCountPtoduct") as Label;
                            HiddenField hdCount = gDr.FindControl("hdCount") as HiddenField;
                            HiddenField hfOrderType = gDr.FindControl("hfOrderType") as HiddenField;
                            TempOrder.UpdateItemCount(Convert.ToInt32(GridViewBasket.DataKeys[gDr.RowIndex].Values[0]),
                                Convert.ToInt32(txtCountProduct.Text), Convert.ToInt16(hfOrderType.Value));
                        }

                        bool HasAddress = SetUserInfo();
                        if (!HasAddress)
                        {
                            nextButton.Visible = false;
                        }
                    }
                    else
                    {
                        foreach (GridViewRow gDr in GridViewBasket.Rows)
                        {
                            SateManagment stateManagement = new SateManagment();
                            TextBox txtCountProduct = gDr.FindControl("txtCountProduct") as TextBox;
                            HiddenField hfOrderType = gDr.FindControl("hfOrderType") as HiddenField;
                            hfOrderType.Value = "1";
                            stateManagement.EditCookieItemCount("Basket", Convert.ToInt32(GridViewBasket.DataKeys[gDr.RowIndex].Values[0]),
                                Convert.ToInt32(txtCountProduct.Text), Convert.ToInt32(hfOrderType.Value));//txtCountProduct.Attributes["OrderType"]));
                        }
                        nextButton.Visible = false;
                    }
                    break;
                #endregion

                #region BindInfoTransfer
                //بایند اطلاعات مشخصات روش ارسال
                case 2:
                    //ViewState["Pass"] = txtPassword.Text;
                

                    if (Convert.ToBoolean(HfService.Value) == false)
                    {
                        grdTransfer.DataSource = Transfer.SelectAll();
                        grdTransfer.DataBind();
                    }
                    if (Session["UserId"] == null)
                    {
                        //DataRow dr = ShopUser.CheckUserNam(TxtUserName.Text);
                        //if (dr != null)
                        //    throw (new Exception("شناسه کاربر تکراری می باشد"));
                    }
                    break; 
                #endregion BindInfoTransfer

                #region BindAllBuy
                //بایند کردن اطلاعات هزینه کل خرید همرا با سبد کالا و روش پرداخت
                case 3:

                    if (Convert.ToBoolean(HfService.Value) == false)
                    {
                        bool Check = false;
                        for (int i = 0; i < grdTransfer.Rows.Count; i++)
                        {
                            RadioButton rb = (RadioButton)grdTransfer.Rows[i].Cells[0].FindControl("RadioButton1");

                            if (rb != null)
                            {
                                if (rb.Checked)
                                {
                                    Check = true;
                                    ViewState["TransferId"] = grdTransfer.DataKeys[grdTransfer.Rows[i].RowIndex].Values[0].ToString();
                                    hfTransferId.Value = ViewState["TransferId"].ToString();
                                }
                            }
                        }

                        if (Check == false)
                        {
                            throw (new Exception("روش ارسال کالا را انتخاب کنید"));
                        }
                    }

                    BindInfoPayment();
                    break;
                    #endregion BindAllBuy
            }
            ///تکمیل اطلاعات
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            e.Cancel = true;
        }
    }
    #endregion NextButtonClick    

    #region ChangePayment
    protected void rblPayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindInfoDetailPayment();
    }
    #endregion ChangePayment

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
        txtPrice.Text = SplitMoney(ViewState["Price"].ToString());
        lblTypePrice.Text = TypePrice();
        txtNumber.Text = "";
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

    public void BindInfoPayment()
    {
        ViewState["PriceAllRed"] = null;
        ViewState["AllPrice"] = null;
        if (Session["UserId"] != null)
        {
            grdPrice.DataSource = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
            grdPrice.DataBind();
            if (txtDiscount.Text != string.Empty)
                btnApplyDiscount_Click(null, null);
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            grdPrice.DataSource = TempOrder.SelectRowCooki(Xml);
            grdPrice.DataBind();
        }
        DataTable dtPaymentType = Portal.TbPublic.SelectAll(null, null, null, null, "Payment", true);
        if (dtPaymentType.Rows.Count > 0)
        {
            rblPayment.DataSource = dtPaymentType;
            rblPayment.DataBind();
            rblPayment.SelectedIndex = 0;
            BindInfoDetailPayment();
        }
    }
    #region grdPrice
    protected void grdPrice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfDiscountId = e.Row.FindControl("hfDiscountId") as HiddenField;
            Label lblWithDiscount = e.Row.FindControl("lblWithDiscount") as Label;

            Label lblPrice = e.Row.FindControl("lblPrice") as Label;
            Label LabelPayPriceRed = e.Row.FindControl("LabelPayPriceRed") as Label;

            if (hfDiscountId.Value != string.Empty && hfDiscountId.Value != "-1")
            {
                ViewState["discountId"] = hfDiscountId.Value;
                HiddenField hfDiscountValue = e.Row.FindControl("hfDiscountValue") as HiddenField;
                HiddenField hfDiscountType = e.Row.FindControl("hfDiscountType") as HiddenField;
                grdPrice.Columns[6].Visible = true;
                if (hfDiscountType.Value == "1")
                {
                    lblWithDiscount.Text = SplitMoney((Convert.ToInt64(lblWithDiscount.Text.Replace(",", "")) * (100 - Convert.ToInt64(hfDiscountValue.Value)) / 100).ToString());
                }
                else if (hfDiscountType.Value == "2")
                {
                    if (ViewState["DiscountPrice"] == null)
                        ViewState["DiscountPrice"] = hfDiscountValue.Value;
                    if (Convert.ToInt64(lblWithDiscount.Text.Replace(",", "")) >= Convert.ToInt64(ViewState["DiscountPrice"]))
                    {
                        lblWithDiscount.Text = SplitMoney((Convert.ToInt64(lblWithDiscount.Text.Replace(",", "")) - Convert.ToInt64(ViewState["DiscountPrice"])).ToString());
                        ViewState["DiscountPrice"] = 0;
                    }
                    else
                    {
                        ViewState["DiscountPrice"] = Convert.ToInt64(ViewState["DiscountPrice"]) - Convert.ToInt64(lblWithDiscount.Text.Replace(",", ""));
                        lblWithDiscount.Text = "0";
                    }                    
                }
            }
            if (ViewState["PriceAllRed"] == null)
            {
                ViewState["PriceAllRed"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Count"));
            }
            else
                ViewState["PriceAllRed"] = Convert.ToInt64(ViewState["PriceAllRed"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));
            
            if (ViewState["AllPrice"] == null)
            {
                if (hfDiscountId.Value != string.Empty && hfDiscountId.Value != "-1")
                    ViewState["AllPrice"] = lblWithDiscount.Text.Replace(",", "");
                else
                    ViewState["AllPrice"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count"));
                ViewState["RealPrice"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count"));
            }
            else
            {
                if (hfDiscountId.Value != string.Empty && hfDiscountId.Value != "-1")
                    ViewState["AllPrice"] = Convert.ToDecimal(ViewState["AllPrice"]) + Convert.ToDecimal(lblWithDiscount.Text.Replace(",", ""));
                else
                    ViewState["AllPrice"] = Convert.ToInt64(ViewState["AllPrice"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));
                ViewState["RealPrice"] = Convert.ToInt64(ViewState["RealPrice"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));
            }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label LblAllPriceRed = (Label)e.Row.FindControl("LblAllPriceRed");
            Label LblAllPrice = (Label)e.Row.FindControl("LblAllPrice");

            string Price = "0";
            if (Function.GetBooleanValue(HfService.Value) == false)
            {
                PlaceHolder plc = (PlaceHolder)e.Row.FindControl("plcTrasfer");
                plc.Visible = true;

                Label lblTransfer = (Label)e.Row.FindControl("lblTransfer");

                DataTable dt = Transfer.SelectRow(TransferId);

                if (dt.Rows.Count > 0)
                    Price = dt.Rows[0]["Price"].ToString();

                lblTransfer.Text = SplitMoney(Price);
            }

            Label lblSumPrice = (Label)e.Row.FindControl("lblSumPrice");
            LblAllPriceRed.Text = SplitMoney(ViewState["PriceAllRed"].ToString());
            LblAllPrice.Text = SplitMoney((Convert.ToInt64(ViewState["AllPrice"].ToString())).ToString());
            lblSumPrice.Text = SplitMoney((Convert.ToInt64(ViewState["AllPrice"].ToString()) + Convert.ToInt64(Price)).ToString());
            ViewState["RealPrice"] = (Convert.ToInt64(ViewState["RealPrice"].ToString()) + Convert.ToInt64(Price)).ToString();
            ViewState["Price"] = (Convert.ToInt64(ViewState["AllPrice"].ToString()) + Convert.ToInt64(Price)).ToString();
            ViewState["SumPrice"] = Convert.ToInt64(ViewState["AllPrice"].ToString()) + Convert.ToInt64(Price);
        }
    }
    #endregion grdPrice

    #region  RbInfo
    protected void RbInfo_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    #endregion RbInfo
    
    #region FinishButtonClick
    /// <summary>
    /// ثبت اطلاعات کلی در دیتابیس
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void Wizard1_FinishButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            switch (rblPayment.SelectedValue)
            {
                case "2"://پرداخت با فیش
                    if (txtNumber.Text == "")
                        throw (new Exception("شماره فیش را وارد کنید"));
                    break;
                case "3"://پرداخت با چک
                    if (txtNumber.Text == "")
                        throw (new Exception("شماره چک  را وارد کنید"));
                    break;
                case "5"://پرداخت کارت به کارت
                    if (txtNumber.Text == "")
                        throw (new Exception("شماره کارت  را وارد کنید"));
                    break;
            }

            long Price = Convert.ToInt64(ViewState["Price"]);

            if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "5")
            {
                if (txtDate.Text == "")
                    throw (new Exception("تاریخ را مشخص کنید"));
                if (txtPrice.Text == "")
                    throw (new Exception("مبلغ را مشخص کنید"));
                Price = Convert.ToInt64(txtPrice.Text.Replace(",", ""));
            }

            bool ChekUser = true;
            if (ChekUser == true)
            {
                //SateManagment stateManagement1 = new SateManagment();
                //string Xml = stateManagement1.GetMultipleUsingSingleKeyCookies("Basket");
                //System.IO.File.AppendAllText(Server.MapPath("~/buyCheck.txt"), DateTime.Now + Environment.NewLine);
                //System.IO.File.AppendAllText(Server.MapPath("~/buyCheck.txt"), "UserId :" + Session["UserId"].ToString() + Environment.NewLine);
                //System.IO.File.AppendAllText(Server.MapPath("~/buyCheck.txt"), "SumPrice :" + ViewState["SumPrice"].ToString() + Environment.NewLine);
                //System.IO.File.AppendAllText(Server.MapPath("~/buyCheck.txt"), "CookiBasket : " + Xml + Environment.NewLine);

                DataRow Dr_Save = ShopUser.InsertCustomOrder(txtOName.Text, txtLastName.Text, Function.GetIntegerValue(drpCity.SelectedValue), txtMobile.Text,
                    txtTell.Text, txtAddress.Text, txtpostalcode.Text, Function.GetIntegerValue(Session["UserId"]), rbProfileInfo.Checked, 
                    Function.GetIntegerValue(drpPayment.SelectedValue), Convert.ToInt32(rblPayment.SelectedValue),
                    TransferId, txtDate.Text == "" ? DateTime.Now : (DateTime)PublicMethod.ConvertToMiladi(txtDate.Text),
                    txtNumber.Text, Price, Convert.ToInt64(ViewState["SumPrice"]), Convert.ToInt64(ViewState["RealPrice"]), 
                    Function.GetIntegerValue(ViewState["discountId"]), txtOrderDesc.Text);

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        Session["UserId"] = Dr_Save["UserId"].ToString();
                        if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "4" || rblPayment.SelectedValue == "5" || rblPayment.SelectedValue == "6")
                        {
                            if (Session["UserId"] == null)
                            {
                                SateManagment stateManagement = new SateManagment();
                                stateManagement.DeleteCooki("Basket");
                            }
                            Response.Redirect("Bank.aspx?Id=" + Dr_Save["IdOrderPayment"].ToString() + "&ui=" + Session["UserId"].ToString().Split('~')[0], false);
                        }

                        if (rblPayment.SelectedValue == "1")
                            OnlinePayment(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(Dr_Save["IdOrderPayment"].ToString()), Price);
                    }
                    else
                    {
                        BindInfoPayment();
                        UpdatePanel2.Update();
                        throw (new Exception(Dr_Save["MessageError"].ToString()));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            e.Cancel = true;
        }
    }
    #endregion FinishButtonClick

    public  string TypePrice()
    {
        return ViewState["priceType"].ToString();    
    }

    #region OnlinePayment
    public void OnlinePayment(int PaymentId, int IdOrderPayment, long Price)
    {
        string domain = "Bank.aspx";

        string callbackPage = "";
        DataTable dt = Portal.OrderPayment.SelectRow(IdOrderPayment, Convert.ToInt32(Session["UserId"].ToString()));

        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString() + "&ui=" + Session["UserId"].ToString().Split('~')[0];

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
                    requestData.OrderId = IdOrderPayment;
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
                               IdOrderPayment,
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
                            lblError.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            lblError.Visible = true;
                        }

                    }
                    catch (Exception err)
                    {


                        lblError.Visible = true;
                        lblError.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;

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

                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

                        if (Status == 100)
                        {
                            Response.Redirect("https://www.zarinpal.com/pg/StartPay/" + Authority);
                        }
                        else
                        {
                            lblError.Text = " خطا در اتصال کد خطا " + Status;
                            lblError.Visible = true;
                        }

                    }

                    catch (Exception err)
                    {

                        lblError.Text = " خطا در اتصال کد خطا " + err.Message;
                        lblError.Visible = true;
                    }

                    break;
                #endregion ZarinPal

                #region JahanPay
                case 10:
                    Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                    string statusjaha = servicejahan.requestpayment(dt.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");

                    if (Convert.ToInt64(statusjaha) >= 0)
                        Response.Redirect("http://www.jahanpay.com/pay_invoice/" + statusjaha);
                    else
                    {

                        lblError.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        lblError.Visible = true;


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
                        pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dt.Rows[0]["PinCode"].ToString()
                                    + "&RedirectURL=" + callbackPage;

                        Response.Redirect(pgwPage, true);
                    }
                    catch (Exception err)
                    {
                        lblError.Text = "خطا در برقراری ارتباط با بانک";
                        lblError.Visible = true;

                    }


                    break;
                    #endregion IranZamin
            }
        }
    }
    #endregion OnlinePayment

    public string getText(string html)
    {
        //Regex r = new Regex(@"/<[^>]*>/g", RegexOptions.IgnoreCase); return r.Replace(html, " ");
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
        //[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]
    }

    protected void Wizard1_Init(object sender, EventArgs e)
    {
    }

    protected void Wizard1_ActiveStepChanged(object sender, EventArgs e)
    {
        if (this.Wizard1.ActiveStep == WizardStep4)
        {
            BindInfoPayment();
        }
    }

    protected void btnHidden_Click(object sender, EventArgs e)
    {
        string ggg = "";
    }
    protected void btn1_Click(object sender, EventArgs e)
    {
      string dddd="";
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
                drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, ""));
            }
            else
            {
                UpProvince.Visible = false;
            }
        }
        catch { }
    }
    #endregion BindProvince

    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedValue != "")
        {
            var ProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
            drpCity.DataSource = ProvinceVar;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
        }
        else
        {
            drpCity.Items.Clear();
        }
    }

    protected void btnApplyDiscount_Click(object sender, EventArgs e)
    {
        DataTable dtRet = DiscountCode.CheckForApply(txtDiscount.Text, Convert.ToInt32(Session["UserId"].ToString()), Convert.ToInt64(ViewState["RealPrice"]));
        if (dtRet != null && dtRet.Rows.Count > 0)
        {
            ViewState["PriceAllRed"] = null;
            ViewState["AllPrice"] = null;
            ViewState["DiscountPrice"] = null;
            ViewState["SumDPrice"] = null;
            grdPrice.Columns[6].Visible = false;
            if (Convert.ToBoolean(dtRet.Rows[0]["Valid"]))
            {
                divDesc.InnerText = string.Empty;
                grdPrice.DataSource = dtRet;
            }
            else
            {
                divDesc.InnerText = dtRet.Rows[0]["Msg"].ToString();
                grdPrice.DataSource = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
            }
            grdPrice.DataBind();
        }
    }

    protected void btnNewCDetail_Click(object sender, EventArgs e)
    {
        divNewInf.Style.Add(HtmlTextWriterStyle.Display, "inline");
        rbNewInfo.Checked = true;
        lblNewAddress.Text = txtAddress.Text;
        lblNewMobile.Text = txtMobile.Text;
        lblNewPhone.Text = txtTell.Text;
        lblNewPostalCode.Text = txtpostalcode.Text;
        lblNewName.Text = txtOName.Text + " " + txtLastName.Text;
        if (drpProvince.SelectedItem != null)
            lblNewProvince.Text = drpProvince.SelectedItem.Text;
        if (drpCity.SelectedItem != null)
            lblNewCity.Text = drpCity.SelectedItem.Text;
        ScriptManager.RegisterStartupScript(this, typeof(Page), "CloseReg", "CloseRegistration();", true);
    }

    protected void txtCountProduct_TextChanged(object sender, EventArgs e)
    {
        TextBox txt = (TextBox)sender;
    }

    protected void SetControls()
    {
        DataTable dtCustomRegister = RegistrationSetting.SelectAll(null, null, new object[] { "FieldLevel", Convert.ToInt16(EnumHelper.EnumRegistrationLevel.Secondary) });   
        
        Int16 AddrID = Convert.ToInt16(EnumHelper.EnumRegisterField.Address);
        var rowAddr = dtCustomRegister.Select("FieldId=" + AddrID).FirstOrDefault();
        if (rowAddr != null)
        {
            lblOAddress.Text = rowAddr["UserShownText"].ToString();
            divAdress.Visible = true;
            if (Convert.ToBoolean(rowAddr["IsMandatory"].ToString()))
                rfvAddress.Enabled = true;
            else
                rfvAddress.Enabled = false;
        }
        else
        {
            rfvAddress.Enabled = false;
            divAdress.Visible = false;
            rfvAddress.Enabled = false;
        }

        Int16 FNID = Convert.ToInt16(EnumHelper.EnumRegisterField.FirstName);
        var rowFName = dtCustomRegister.Select("FieldId=" + FNID).FirstOrDefault();
        if (rowFName != null)
        {
            lblOName.Text = rowFName["UserShownText"].ToString();
            divOName.Visible = true;
            if (Convert.ToBoolean(rowFName["IsMandatory"].ToString()))
                rfvOName.Enabled = true;
            else
                rfvOName.Enabled = false;
        }
        else
        {
            rfvOName.Enabled = false;
            divOName.Visible = false;
            rfvOName.Enabled = false;
        }

        Int16 LNID = Convert.ToInt16(EnumHelper.EnumRegisterField.LastName);
        var rowLName = dtCustomRegister.Select("FieldId=" + LNID).FirstOrDefault();
        if (rowLName != null)
        {
            lblLastName.Text = rowLName["UserShownText"].ToString();
            divLastName.Visible = true;
            if (Convert.ToBoolean(rowLName["IsMandatory"].ToString()))
                rfvLastName.Enabled = true;
            else
                rfvLastName.Enabled = false;
        }
        else
        {
            rfvLastName.Enabled = false;
            divLastName.Visible = false;
            rfvLastName.Enabled = false;
        }

        Int16 MobID = Convert.ToInt16(EnumHelper.EnumRegisterField.MobileNumber);
        var rowMob = dtCustomRegister.Select("FieldId=" + MobID).FirstOrDefault();
        if (rowMob != null)
        {
            lblOMobilePhone.Text = rowMob["UserShownText"].ToString();
            divMobile.Visible = true;
            if (Convert.ToBoolean(rowMob["IsMandatory"].ToString()))
                rfvMobile.Enabled = true;
            else
                rfvMobile.Enabled = false;
        }
        else
        {
            rfvMobile.Enabled = false;
            divMobile.Visible = false;
            rfvMobile.Enabled = false;
        }

        Int16 PoID = Convert.ToInt16(EnumHelper.EnumRegisterField.Postalcode);
        var rowPCode = dtCustomRegister.Select("FieldId=" + PoID).FirstOrDefault();
        if (rowPCode != null)
        {
            lblOPostalcode.Text = rowPCode["UserShownText"].ToString();
            divPostalcode.Visible = true;
            if (Convert.ToBoolean(rowPCode["IsMandatory"].ToString()))
                rfvPostalCode.Enabled = true;
            else
                rfvPostalCode.Enabled = false;
        }
        else
        {
            rfvPostalCode.Enabled = false;
            divPostalcode.Visible = false;
            rfvPostalCode.Enabled = false;
        }
        
        Int16 ProID = Convert.ToInt16(EnumHelper.EnumRegisterField.Province);
        var rowProvince = dtCustomRegister.Select("FieldId=" + ProID).FirstOrDefault();
        if (rowProvince != null)
        {
            lblOProvince.Text = rowProvince["UserShownText"].ToString();
            divProvince.Visible = true;
            divCity.Visible = true;
            if (Convert.ToBoolean(rowProvince["IsMandatory"].ToString()))
                rfvProvince.Enabled = true;
            else
                rfvProvince.Enabled = false;
        }
        else
        {
            rfvProvince.Enabled = false;
            divProvince.Visible = false;
            divCity.Visible = false;
            rfvProvince.Enabled = false;
        }

        Int16 PhID = Convert.ToInt16(EnumHelper.EnumRegisterField.Phonenumber);
        var rowPhonenumber = dtCustomRegister.Select("FieldId=" + PhID).FirstOrDefault();
        if (rowPhonenumber != null)
        {
            lblOPhonenumber.Text = rowPhonenumber["UserShownText"].ToString();
            divPhonenumber.Visible = true;
            if (Convert.ToBoolean(rowPhonenumber["IsMandatory"].ToString()))
                rfvPhoneNum.Enabled = true;
            else
                rfvPhoneNum.Enabled = false;
        }
        else
        {
            rfvPhoneNum.Enabled = false;
            divPhonenumber.Visible = false;
            rfvPhoneNum.Enabled = false;
        }
    }

    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            lblError.Text = "";
            switch (e.CurrentStepIndex)
            {
                case 1:
                    ViewState["PriceAllRed"] = 0;
                    ViewState["AllPrice"] = 0;
                    bindProduct();
                    break;
                case 3:
                    txtDiscount.Text = string.Empty;
                    grdPrice.Columns[6].Visible = false;
                    ViewState["DiscountPrice"] = null;
                    ViewState["SumDPrice"] = null;
                    break;
            }
        }
        catch (Exception ex)
        { }
    }
}