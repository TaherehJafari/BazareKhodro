

using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SenfBuy : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        ucloginUser.CloseModal += new Module_Registration.UserParentLoadEvent(CloseLoginModal);
    }
    private int? ProvId
    {
        get
        {
            if (ViewState["ProvId"] != null && ViewState["ProvId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProvId"].ToString());
            else
                return null;
        }
        set { ViewState["ProvId"] = value; }
    }
    private int? CityId
    {
        get
        {
            if (ViewState["CityId"] != null && ViewState["CityId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["CityId"].ToString());
            else
                return null;
        }
        set { ViewState["CityId"] = value; }
    }
    private int? ChildId
    {
        get
        {
            if (ViewState["ChildId"] != null && ViewState["ChildId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ChildId"].ToString());
            else
                return null;
        }
        set { ViewState["ChildId"] = value; }
    }
    private int? CatId
    {
        get
        {
            if (ViewState["CatId"] != null && ViewState["CatId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["CatId"].ToString());
            else
                return null;
        }
        set { ViewState["CatId"] = value; }
    }
    public void CloseLoginModal()
    {
        ViewState["AllPrice"] = null;
        ViewState["PriceAllRed"] = null;
        ScriptManager.RegisterStartupScript(this, typeof(Page), "closeModal", "CloseLogin();", true);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            ucloginUser.IsModal = true;
            drpPayment.DataSource = Payment.SelectBank(1);
            drpPayment.DataBind();
            btnHidden_Click(null, null);
            if ((Request["SId"] != null && Convert.ToInt32(Request["SId"]) > 0) ||
                (RouteData.Values["SId"] != null && Convert.ToInt32(RouteData.Values["SId"]) > 0))
            {
                int SId = (Request["SId"] != null) ? Convert.ToInt32(Request["SId"]) : Convert.ToInt32(RouteData.Values["SId"]);
                hlMainImage.NavigateUrl = "~/SenfGroupInfo.aspx?SId=" + SId;
                
                string baoundry = "کشور";
                if ((Request["PId"] != null) || RouteData.Values["PId"] != null)
                {
                    ProvId = (Request["PId"] != null) ? Convert.ToInt32(Request["PId"]) : Convert.ToInt32(RouteData.Values["PId"]);
                    DataTable dt = SenfProcedures.GetParent(Convert.ToInt32(ProvId));
                    hfPTitle.Value = baoundry = dt.Rows[0]["Title"].ToString();
                }
                lblBoundry.Text = lblBoundry2.Text = lblBoundry3.Text = baoundry;
                DataTable dtInfo = SenfCategory.SelectAll(null, null, new object[] { "Id", SId });
                if (dtInfo != null && dtInfo.Rows.Count > 0)
                {
                    DataTable dtSetting = BuySenfManagment.SelectAll();
                    if (dtSetting.Rows.Count > 0)
                    {
                        Page.MetaKeywords = dtSetting.Rows[0]["DynamicKeyword"].ToString().ToLower().Replace("aaaa", baoundry).Replace("bbbb", dtInfo.Rows[0]["Title"].ToString());
                        Page.MetaDescription = dtSetting.Rows[0]["DynamicDesc"].ToString().ToLower().Replace("aaaa", baoundry).Replace("bbbb", dtInfo.Rows[0]["Title"].ToString());
                        LblHtml.Text = dtSetting.Rows[0]["Description"].ToString().ToLower().Replace("aaaa", baoundry).Replace("bbbb", dtInfo.Rows[0]["Title"].ToString());
                    }
                    ChildId = Convert.ToInt32(dtInfo.Rows[0]["SubGroupId"].ToString());
                    CatId = Convert.ToInt32(dtInfo.Rows[0]["CategoryId"].ToString());
                    lblMainTitle.Text = lblTitle4.Text= lblTitle3.Text= lblTitle2.Text = lblTitle.Text = dtInfo.Rows[0]["Title"].ToString() + " ";
                    Page.Title = "دانلود بانک اطلاعات " + dtInfo.Rows[0]["Title"].ToString() + " " + lblBoundry.Text + "، خرید شماره موبایل اتحادیه " + dtInfo.Rows[0]["Title"].ToString() + " " + lblBoundry2.Text ;

                    BindInfo(ProvId, CityId, CatId, ChildId);
                    DataTable dtc1 = SenfProcedures.GetCountListCompanyTemp(CatId, ChildId, ProvId, CityId, null, true);

                    DataTable dtExc = SenfCategory.SelectAll(null, null);
                    if (dtExc != null && dtExc.Rows.Count > 0)
                    {
                        rptRelated.DataSource = dtExc;
                        rptRelated.DataBind();
                    }
                    else
                        pnlRelatedSenf.Visible = false;
                }
            }
        }
    }
    protected void rptRelated_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (hfPTitle.Value != string.Empty)
            {
                Label lblWhere = e.Item.FindControl("lblWhere") as Label;
                lblWhere.Text = " " + hfPTitle.Value;
            }
        }
    }
    public void BindInfo(int? Province, int? City, int? Category, int? Subcategory)
    {
        DataTable totalPages = SenfProcedures.GetListCompanyCount(Category, Subcategory, Province, City, null, true, true, null, true);
        if (totalPages != null)
        {
            if (totalPages.Rows.Count > 0)
            {
                grdProductPrice.DataSource = totalPages;
                grdProductPrice.DataBind();

                string xmlString = "<i>" + (string.IsNullOrEmpty(Province.ToString()) ? "" : "<P>" + Province + "</P>") +
                    (string.IsNullOrEmpty(City.ToString()) ? "" : "<Ci>" + City + "</Ci>") + (string.IsNullOrEmpty(Category.ToString()) ? "" : "<Cat>" + Category + "</Cat>") +
                    (string.IsNullOrEmpty(Subcategory.ToString()) ? "" : "<Sub>" + Subcategory + "</Sub>") + "</i>";

                if (xmlString != null)
                {
                    DataTable dtPrice = SenfProcedures.ProductOrderPrice("<r>" + xmlString + "</r>");

                    if (dtPrice != null && dtPrice.Rows.Count > 0)
                    {
                        lblTCount.Text = SplitMoney(dtPrice.Rows[0]["Count"].ToString());
                        lblPrice.Text = SplitMoney(dtPrice.Rows[0]["Price"].ToString());
                        lblMobCount.Text = SplitMoney(dtPrice.Rows[0]["HasMobile"].ToString());
                        Int64 PriceWith = 0;
                        if (dtPrice.Rows[0]["Persent"].ToString() != "" || dtPrice.Rows[0]["PriceDisCount"].ToString() != "")
                        {
                            Int64 PriceDiscount = (Int64)(dtPrice.Rows[0]["Persent"].ToString() != "" ? ((Convert.ToInt32(dtPrice.Rows[0]["Persent"].ToString()) * 0.01) * Convert.ToInt64(dtPrice.Rows[0]["Price"])) : Convert.ToInt64(dtPrice.Rows[0]["PriceDisCount"].ToString()));
                            lblDiscount.Text = SplitMoney(PriceDiscount.ToString());
                            PriceWith = Convert.ToInt64(dtPrice.Rows[0]["Price"].ToString()) - PriceDiscount;
                        }
                        else
                        {
                            lblDiscount.Text = "------";
                            PriceWith = Convert.ToInt64(dtPrice.Rows[0]["Price"].ToString());
                        }
                        if (PriceWith < 100000 && PriceWith >= 50000)
                            PriceWith = 100000;
                        if (PriceWith < 50000)
                        {
                            divModal.Visible = false;
                            divPay.Visible = false;
                            divInfo.Visible = true;
                            int SId = (Request["SId"] != null) ? Convert.ToInt32(Request["SId"]) : Convert.ToInt32(RouteData.Values["SId"]);
                            hlBuyAll.NavigateUrl = "~/SenfBuy.aspx?SId=" + SId;
                        }
                        string newPrice = PriceWith.ToString().Length > 3 ? PriceWith.ToString().Remove(PriceWith.ToString().Length - 4, 4) + "0000" : "0";
                        LblPriceAll.Text = SplitMoney(newPrice);
                        lblType.Text = lblType1.Text = lblType2.Text = "ریال";
                        lblPrice.Text = SplitMoney(dtPrice.Rows[0]["Price"].ToString());
                        //LblCount.Text = dtPrice.Rows[0]["Count"].ToString();

                    }
                }
            }
            else
                grdProductPrice.DataSource = null;
        }
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name='Money'></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;
    }
    #endregion splitMoney

    protected void btnBuy_Click(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
        {
            btnHidden_Click(null, null);
        }
        else
        {
            DataRow dr = SenfOrder.InsertCustomOrder(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(drpPayment.SelectedValue), 1, null, -1, ProvId, CatId, ChildId);
            if (dr != null)
            {
                if (Convert.ToBoolean(dr["valid"]))
                {
                    OnlinePayment(Convert.ToInt32(dr["IdOrder"]), Convert.ToInt32(dr["IdOrderPayment"]), Convert.ToInt32(dr["Price"]));
                }
                else
                    throw (new Exception("خطا دوباره تلاش کنید"));
            }
            else
                throw (new Exception("خطا دوباره تلاش کنید"));
        }
    }
    #region OnlinePayment
    public void OnlinePayment(int PaymentId, int IdOrderPayment, long Price)
    {
        string domain = "SenfBank.aspx";
        string callbackPage = "";
        DataTable dt = SenfOrder.SelectRow(IdOrderPayment, Convert.ToInt32(Session["UserId"].ToString()));
        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString() + "&ui=" + Session["UserId"].ToString();
        if (dt.Rows.Count > 0)
        {
            long PriceRial = 0;
            long PriceToman = 0;

            //if (Convert.ToInt32(dt.Rows[0]["PriceType"].ToString()) == 1)//واحد پولی سایت به ریال
            //{
            //چون قیمت از سایت صنف میاد همیشه ریاله پس کاری به واحد پول سایت نداریم
            PriceRial = Price;
            PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));
            //}
            //if (Convert.ToInt32(dt.Rows[0]["PriceType"].ToString()) == 2)//واحد پولی سایت به تومان
            //{
            //    PriceToman = Price;
            //    PriceRial = Convert.ToInt64(Price.ToString() + "0");
            //}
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

                        String[] resultArray = result.Split(','); ;// "0,D7EB5793AA376632".Split(',')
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
                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString(), "", "", callbackPage, out Authority);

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

    protected void btnHidden_Click(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
        {
            divModal.Visible = true;
            divPay.Visible = false;
        }
        else
        {
            //Page_Load(null, null);
            divModal.Visible = false;
            divPay.Visible = true;
        }
    }
}