using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdvertiseListUser : System.Web.UI.Page
{
    public bool ChecKUser() 
    {
        if (Session["UserId"] == null)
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
        if (!IsPostBack)
        {
            try
            {
                DataTable dtCategory = AdvCategory.SelectAll(null, null);
                drpCategory.DataSource = dtCategory;
                drpCategory.DataTextField = "Title";
                drpCategory.DataValueField = "Id";
                drpCategory.DataBind();
                drpCategory.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            }
            catch { }

            BindgridAdvertisment();

            drpType.DataSource = AdvType.SelectAll(new object[] { "HasPrice", true });
            drpType.DataTextField = "TypeName";
            drpType.DataValueField = "Id";
            drpType.DataBind();
            drpType_SelectedIndexChanged(null, null);

            DataTable dtPaymentType = Portal.TbPublic.SelectAll("نلاین", null, null, null, "Payment", true);
            if (dtPaymentType.Rows.Count > 0)
            {
                hfPMethod.Value = dtPaymentType.Rows[0]["Value"].ToString();
                DataTable dtRet = TbPublic.SelectAll(Convert.ToInt32(dtPaymentType.Rows[0]["Value"]), "Payment");
                if (dtPaymentType.Rows[0]["Value"].ToString() != "6")
                {
                    drpPayment.DataSource = Payment.SelectBank(Convert.ToInt32(dtPaymentType.Rows[0]["Value"]));
                    drpPayment.DataTextField = "Text";
                    drpPayment.DataValueField = "Id";
                    drpPayment.DataBind();
                }
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridAdvertisment();
    }
    protected void grdAdvertisment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int CategoriesId = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]);
        int Id = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]);

        if (e.CommandName == "EditRow")
        {
            Response.Redirect("NewAdvertise.aspx?Id=" + Id + "&IdParent=" + CategoriesId);
        }
        else if (e.CommandName == "ExtendedRow")
        {
            hfAdvId.Value = Id.ToString();
        }
        else if (e.CommandName == "RefreshRow")
        {
            bool isChanged = Advertisment.Refresh(Convert.ToInt32(Id));
            string Message = "";
            if (isChanged)
            {
                BindgridAdvertisment();
                Message = "آگهی مورد نظر شما با موفقیت بروزرسانی شد";
            }
            else
                Message = "بروزرسانی آگهی با خطا مواجه شد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = Advertisment.DeleteRow(Convert.ToInt32(Id));
            string Message = "";

            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                    Portal.Keyword.DeleteRow(Convert.ToInt32(Id), (Int16)EnumHelper.EnumTableType.Advertisment);
                }
                Message = Dr_Delete[1].ToString();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            BindgridAdvertisment();
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        HiddenField hfPageIndex = (HiddenField)grdAdvertisment.NamingContainer.FindControl("hfPageIndex");
        grdAdvertisment.PageSize = e.CurrentPageSize;
        grdAdvertisment.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdAdvertisment.PageIndex.ToString();
        BindgridAdvertisment();
    }
    public void BindgridAdvertisment(bool Paging = true)
    {
        HiddenField hfPageIndex = (HiddenField)grdAdvertisment.NamingContainer.FindControl("hfPageIndex");
        int totalPages = Advertisment.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "UserId", Session["UserId"], "IsActive", 
            drpStatus.SelectedItem.Value, "IsAdmin", false, "CategoryId", drpCategory.SelectedItem.Value });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdAdvertisment.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize) - grdAdvertisment.PageSize;
        int End = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize);
        int Pages = totalPages % grdAdvertisment.PageSize == 0 ? totalPages / grdAdvertisment.PageSize : totalPages / grdAdvertisment.PageSize + 1;

        DataTable dt = Advertisment.SelectAll(Convert.ToInt32(Session["UserId"]), Start + 1, End, new object[] { "IsAdmin", false, "Title",
            Function.GetNullString(txtTitle.Text), "AllTime", true, "IsActive", drpStatus.SelectedItem.Value, "CategoryId", drpCategory.SelectedItem.Value,
            "MasterPage", ConfigurationManager.AppSettings["Master"].ToString() });
        grdAdvertisment.DataSource = dt;
        grdAdvertisment.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;
        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                BindgridAdvertisment();
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                BindgridAdvertisment();
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                BindgridAdvertisment();
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                BindgridAdvertisment();
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                BindgridAdvertisment();
            }
        }

        return base.OnBubbleEvent(source, e);
    }
    protected void grdAdvertisment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
    }
    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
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
            divBank.Style["display"] = "inline";
        }
        else
        {
            lblPrice.Text = "---";
            divBank.Style["display"] = "none";
        }
    }

    protected void btnExtended_Click(object sender, EventArgs e)
    {
        DataTable dtRet = Advertisment.Extended(Convert.ToInt32(hfAdvId.Value), Convert.ToInt32(drpType.SelectedItem.Value), Convert.ToInt32(drpTimeSpan.SelectedItem.Value),
           new object[] { "CreatBy", Session["UserId"], "PaymentMethod", hfPMethod.Value, "PaymentMethodId", drpPayment.SelectedItem != null ? drpPayment.SelectedItem.Value : null });
        if (dtRet != null && dtRet.Rows.Count > 0)
        {
            if (Convert.ToBoolean(dtRet.Rows[0]["Valid"]))
            {
                if (dtRet.Rows[0]["PaymentId"] != null && dtRet.Rows[0]["PaymentId"].ToString() != string.Empty && Convert.ToInt32(dtRet.Rows[0]["PaymentId"]) > 0)
                    OnlinePayment(Convert.ToInt32(drpPayment.SelectedItem.Value), Convert.ToInt32(dtRet.Rows[0]["PaymentId"]), Convert.ToInt64(dtRet.Rows[0]["Price"]));
                else
                {
                    BindgridAdvertisment();
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "Inserted", string.Format("CloseAdvExt('{0}')", "تمدید آگهی با موفقیت انجام شد"), true);
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  تمدید آگهی با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  تمدید آگهی با مشکل مواجه شده است"), true);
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
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " خطا در اتصال کد  خطا " ), true);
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
    #endregion OnlinePayment
}