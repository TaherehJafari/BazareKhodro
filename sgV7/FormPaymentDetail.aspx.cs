using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

public partial class FormPaymentDetail : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            DataTable dtForm = FormBuilder.SelectRow(Convert.ToInt32(Request.QueryString["FormId"]));
            if (dtForm.Rows.Count > 0)
            {
                lblTitleForm.Text = dtForm.Rows[0]["Title"].ToString();

            }
            DataTable dtdesc = TbPublic.SelectAll(1, "Payment");
            lblDescPayment.Text = dtdesc.Rows[0]["Description"].ToString();


            #region Bindbank

            DataTable dtbank = Payment.SelectBank(1);
            if (dtbank.Rows.Count > 0)
            {
                for (int i = 0; i < dtbank.Rows.Count; i++)
                {
                    rdBank.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

                }

                rdBank.Items[0].Selected = true;
                //RbBank.DataSource = dtbank;
                //RbBank.DataTextField = "Text";
                //RbBank.DataValueField = "bankId";

                //RbBank.DataBind();
                //RbBank.Items[0].Selected = true;
            }
            #endregion

            if (Request.QueryString["PaymentId"] == "")
            {
                DataTable dtPrice = FormPrice.SelectAll(Convert.ToInt32(Request.QueryString["FormId"]), null, null, Function.GetIntegerValue(Request.QueryString["FormBuilderinfoId"]));
                if (dtPrice.Rows.Count > 0)
                {
                    rdbOrderFormPrice.DataSource = dtPrice;
                    rdbOrderFormPrice.DataTextField = "Description";
                    rdbOrderFormPrice.DataValueField = "Id";
                    rdbOrderFormPrice.DataBind();
                    rdbOrderFormPrice.SelectedIndex = 0;
                }
                else
                {
                    ErrorBox.Visible = true;
                    lblmsg.Text = "سفارش شما قیمت گذاری نشده است";
                    plcsave.Visible = false;
                }
            }
            else
            {
                DataRow dr = Form_Payment.SelectRowOutput(Convert.ToInt32(Request.QueryString["PaymentId"]));

                rdbOrderFormPrice.Items.Add(new ListItem(dr["DescriptionPayment"].ToString(), dr["Id"].ToString()));
                rdbOrderFormPrice.SelectedIndex = 0;
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Int64 Price = 0;
        if (Request.QueryString["PaymentId"] == "")
        {
            DataTable dtPrice = FormPrice.SelectAll(Convert.ToInt32(Request.QueryString["FormId"]), null, null, Function.GetIntegerValue(Request.QueryString["FormBuilderinfoId"]));
            if (dtPrice.Rows.Count > 0)
            {

                DataRow[] drprice = dtPrice.Select("Id=" + rdbOrderFormPrice.SelectedValue);
                if (drprice.Count() > 0)
                {
                    Price = Convert.ToInt64(drprice[0]["PriceValue"].ToString());
                }
            }
            string Des = " پرداخت مبلغ بابت " + lblTitleForm.Text + ":" + rdbOrderFormPrice.SelectedItem.Text;
            DataRow Dr_Save = Form_Payment.InsertRow(Convert.ToInt32(Request.QueryString["FormBuilderinfoId"]), 2, Convert.ToInt32(rdBank.SelectedValue), 1, Price, null, null, null, 1, Des, Convert.ToInt32(rdbOrderFormPrice.SelectedItem.Value));

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save["Valid"]))
                {
                    OnlinePayment(Convert.ToInt32(Dr_Save["Id"]));
                }
            }
        }
        else
            OnlinePayment(Convert.ToInt32(Request.QueryString["PaymentId"]));
    }

    //public DataRow drPayment;
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    if (!IsPostBack)
    //    {

    //        if (Request.QueryString["Id"].ToString() != "")
    //        {
    //            DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
    //          //  lblPriceType.Text = dtPrice.Rows[0]["Name"].ToString();
    //            ViewState["priceType"] = dtPrice.Rows[0]["Value"].ToString();
            // drPayment = Form_Payment.SelectRowOutput(Convert.ToInt32(Request.QueryString["Id"].ToString()));

    //            //txtPrice.Text = drPayment["Price"].ToString();
    //            //txtPrice.Enabled = false;

    //            txtDescriptionPayment.Text = drPayment["DescriptionPayment"].ToString();
    //            txtDescriptionPayment.Enabled = false;

    //            if (Convert.ToInt32(drPayment["TypeForm"]) == 3)
    //            {



    //                DataTable dt = FormPrice.SelectAll(Convert.ToInt32(drPayment["fbId"]), null, Convert.ToInt32(drPayment["fkId"]));
    //                Payment.Visible = true;

    //                // FormPrice.SelectAll(Convert.ToInt32(drPayment["fbId"]), Convert.ToInt32(drPayment["fkId"]));
    //                rdbOrderFormPrice.DataSource = dt;
    //                rdbOrderFormPrice.DataBind();
    //                //for (int i = 0; i < dt.Rows.Count; i++)
    //                //{
    //                //    if (dt.Rows[i]["price"].ToString() == dt.Rows[i]["Formul"].ToString())
    //                //    {
    //                //        rdbOrderFormPrice.SelectedValue = dt.Rows[i]["Id"].ToString();
    //                //        break;
    //                //    }
    //                //}
    //                //if (rdbOrderFormPrice.SelectedItem != null)
    //                //{
    //                //    txtPrice.Text = rdbOrderFormPrice.SelectedItem.Text;
    //                //    txtPrice.Visible = false;
    //                //}

    //            }
    //            else
    //            { 
                
                
    //            }
    //            DataTable dtPaymentType = Portal.TbPublic.SelectAll(null, null, null, null, "Payment", true);
    //            if (dtPaymentType.Rows.Count > 0)
    //            {
    //                rblPayment.DataSource = dtPaymentType;
    //                rblPayment.DataBind();
    //                rblPayment.SelectedIndex = 0;
    //                //if (dtPaymentType.Rows.Count == 1)
    //                //{
    //                rblPayment.Visible = false;
    //                //}
    //                BindInfoDetailPayment();
    //            }
    //        }
    //        else
    //        {
    //            plcsave.Visible = false;
    //            lblError.Visible = true;
    //            ErrorBox.Visible = true;
    //            lblError.Text = "صورت حسابی برای شما تعین نشده است";
    //        }

    //    }
        
    //}

    //public string TypePrice()
    //{
    //    return ViewState["priceType"].ToString();
    //}


    //#region splitMoney
    ///// <summary>
    ///// جدا کردن سه رقمی قیمت
    ///// </summary>
    ///// <param name="Money"></param>
    ///// <returns></returns>
    //public static string SplitMoney(string Money)
    //{
    //    string Value = "";
    //    while (Money.Length > 3)
    //    {
    //        Value = Money.Substring(Money.Length - 3, 3) + Value;
    //        Value = ',' + Value;

    //        Money = Money.Substring(0, Money.Length - 3);
    //    }
    //    if (Money.Length != 0)
    //        Value = Money + Value;
    //    return Value;

    //}
    //#endregion splitMoney

    //public void BindInfoDetailPayment()
    //{
    //    DataTable dt = TbPublic.SelectAll(Convert.ToInt32(rblPayment.SelectedValue), "Payment");
    //    lblDescPayment.Text = dt.Rows[0]["Description"].ToString();
    //    if (rblPayment.SelectedValue != "6")
    //    {
    //        rdBank.DataSource = Portal.Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
    //        rdBank.DataBind();
    //    }
    //    txtDate.Text = PublicMethod.getDate();
    //    //txtPrice.Text = SplitMoney(ViewState["Price"].ToString());


    //    txtNumber.Text = "";
   
    //    plcPayment.Visible = false;
    //    rdBank.Visible = false;
    //    switch (rblPayment.SelectedValue)
    //    {
    //        case "1"://پرداخت با انلاین
    //            plcPayment.Visible = false;
    //            rdBank.Visible = true;
    //            break;
    //        case "2"://پرداخت با فیش

    //            lblTextNumber.Text = "شماره فیش";
    //            lblDate.Text = "تاریخ پرداخت";
    //            plcPayment.Visible = true;
    //            rdBank.Visible = true;
    //            break;
    //        case "3"://پرداخت با چک
    //            lblTextNumber.Text = "شماره چک";
    //            lblDate.Text = "تاریخ وصول چک";
    //            plcPayment.Visible = true;
    //            break;

    //        case "4"://پرداخت در مکان
    //            rdBank.Visible = false;
    //            plcPayment.Visible = false;
    //            break;
    //        case "5"://پرداخت کارت به کارت
    //            lblTextNumber.Text = "شماره کارت";
    //            lblDate.Text = "تاریخ پرداخت";
    //            plcPayment.Visible = true;
    //            rdBank.Visible = true;

    //            break;
    //    }
    //}

    //#region ChangePayment
    //protected void rblPayment_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    BindInfoDetailPayment();
    //}
    //#endregion ChangePayment

 
    //    drPayment = Form_Payment.SelectRowOutput(Convert.ToInt32(Request.QueryString["Id"].ToString()));
    //    DataTable dt = Portal.Payment.SelectBank(1);
    //    int PaymentType = 1;
    //    //if (Convert.ToInt32(drPayment["TypeForm"]) == 3)
    //    //{
    //    dt = Portal.Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
    //    PaymentType = Convert.ToInt32(rblPayment.SelectedValue);
    //    DataRow Dr_Save;
    //    int PaymentId = Convert.ToInt32(dt.Rows[0]["Id"].ToString());
    //    //if (drPayment["PaymentId"].ToString() != string.Empty && Convert.ToInt32(drPayment["PayStatus"]) == 3 && Convert.ToInt32(drPayment["PaymentId"].ToString()) == PaymentId)
    //    //    Dr_Save = Form_Payment.InsertRow(Convert.ToInt32(drPayment["FKId"]), 2, Convert.ToInt32(drPayment["PaymentId"]), PaymentType, Convert.ToInt64(drPayment["Price"].ToString()), drPayment["Description"].ToString(), drPayment["Number"].ToString(), drPayment["TrackingBank"].ToString(), Convert.ToInt32(drPayment["TypeForm"]), drPayment["DescriptionPayment"].ToString());
    //    //else
    //        Dr_Save = Form_Payment.Update(Convert.ToInt32(Request.QueryString["Id"].ToString()), drPayment["DescriptionPayment"].ToString(), Convert.ToInt16(drPayment["PayStatus"]), Convert.ToInt64(drPayment["Price"]), PaymentId, PaymentType, null);

    //    if (Dr_Save != null)
    //    {
    //        if (Convert.ToBoolean(Dr_Save["Valid"]))
    //        {
    //            if (Convert.ToInt32(drPayment["TypeForm"]) == 3 && Convert.ToInt32(drPayment["PayStatus"]) != 1)
    //            {
    //                if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "4" || rblPayment.SelectedValue == "5" || rblPayment.SelectedValue == "6")
    //                {
    //                    Response.Redirect("BankOnline.aspx?Id=" + EncryptDecryptQueryString.Encrypt(Dr_Save["Id"].ToString()), false);
    //                }
    //                if (rblPayment.SelectedValue == "1")
    //                    OnlinePayment(Convert.ToInt32(Dr_Save["Id"]), Convert.ToInt32(drPayment["Price"]));
    //            }
    //            else
    //                OnlinePayment(Convert.ToInt32(Dr_Save["Id"]), Convert.ToInt32(drPayment["Price"]));
    //        }
    //        else
    //        {
    //            ErrorBox.Visible = true;
    //            lblError.Visible = true;
    //            lblError.Text = Dr_Save["Msg"].ToString();
    //        }
    //    }
    //    //}
    //    //OnlinePayment( Convert.ToInt32(Request.QueryString["Id"].ToString()), Convert.ToInt32(drPayment["Price"]));
    //}

    #region OnlinePayment
    public void OnlinePayment(int IdOrderPayment)
    {
        string domain = "BankForm.aspx";
        string callbackPage = "";
        DataTable dt = Form_Payment.SelectAll(IdOrderPayment);
        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + (HttpUtility.UrlEncode(Encrypt.EncryptString(IdOrderPayment.ToString(), true)));

        if (dt.Rows.Count > 0)
        {
            Int64 Price = Convert.ToInt32(dt.Rows[0]["Price"].ToString());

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
                    com.pec24.www.EShopService service = new com.pec24.www.EShopService();
                    #region InsertFish
                    long authority = 0;
                    byte status = 0;
                    service.PinPaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceRial), IdOrderPayment, callbackPage, ref authority, ref status);
                    if (status == 0)
                        Response.Redirect("https://pec.shaparak.ir/pecpaymentgateway/" + "?au=" + authority.ToString(), true);
                    ///ثبت فیش جهت شارژ پنل
                    #endregion InsertFish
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
                            lblmsg.Text = " خطا در اتصال کد   ";
                            ErrorBox.Visible = true;
                        }


                        String[] resultArray = result.Split(',');

                        if (resultArray[0] == "0")
                        {

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                        }
                        else
                        {
                            lblmsg.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            ErrorBox.Visible = true;
                        }

                    }
                    catch (Exception err)
                    {


                        ErrorBox.Visible = true;
                        lblmsg.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;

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
                            lblmsg.Text = " خطا در اتصال کد خطا " + Status;
                            ErrorBox.Visible = true;
                        }

                    }

                    catch (Exception err)
                    {

                        lblmsg.Text = " خطا در اتصال کد خطا " + err.Message;
                        ErrorBox.Visible = true;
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

                        lblmsg.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        ErrorBox.Visible = true;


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
                        lblmsg.Text = "خطا در برقراری ارتباط با بانک";
                        ErrorBox.Visible = true;

                    }


                    break;
                #endregion IranZamin

            }
        }

    }
    #endregion OnlinePayment
}