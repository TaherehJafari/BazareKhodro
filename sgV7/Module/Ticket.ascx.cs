using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_Ticket : System.Web.UI.UserControl
{
    public int? UserId { get; set; }
    public bool? IsPrivate { get; set; }
    public bool? IsShow { get; set; }
    public bool? IsFrequently { get; set; }
    public int TicketId { get; set; }
    public int ParentId { get; set; }
    protected void Page_Init(object sender, EventArgs e) 
    {
        BindInfo();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ucTicketAdd.ParentId = TicketId;
            ucTicketAdd.ReloadModule();
        }
    }
    public void BindInfo()
    {
        //ucTicketAdd.ParentId = TicketId;
        int? section = null;
        if (HttpContext.Current.Request.RequestContext.RouteData.Values["Type"] != null)
        {
            section = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["Type"]);
            DataTable dtSection = Section.SelectRow(Convert.ToInt32(section));
            lblSectionTitle.Visible = true;
            lblSectionTitle.Text = dtSection.Rows[0]["Title"].ToString();
        }
        else
            lblSectionTitle.Visible = false;

        DataTable dt = Ticket.SelectAll(null, null, new object[] { "Id", TicketId });
        if (dt != null && dt.Rows.Count > 0)
        {
            Page.Title = dt.Rows[0]["Title"].ToString();
            Page.MetaKeywords = dt.Rows[0]["MetaTag"].ToString();
            lblSection.Text = dt.Rows[0]["sectionNam"].ToString();
            lblSubject.Text = dt.Rows[0]["Subject"].ToString();
            lblDate.Text = dt.Rows[0]["CreateDate"].ToString();
            ucTicketAdd.TitleId = Convert.ToInt32(dt.Rows[0]["TitleId"].ToString());

            lblReceiverUserId.Text = dt.Rows[0]["ReceiverUserId"].ToString();
            hfId.Value = dt.Rows[0]["Id"].ToString();
            lblFullName.Text = dt.Rows[0]["TName"].ToString();
            txtTickContent.Text = dt.Rows[0]["TickContent"].ToString();
            divAudio.Visible = Convert.ToBoolean(dt.Rows[0]["HasFile"]);
            auVoice.Src = "../Upload/FileUpload/Ticket/" + dt.Rows[0]["AudioName"].ToString();
            if (dt.Rows[0]["FileName"] != null && dt.Rows[0]["FileName"].ToString() != string.Empty)
            {
                aDownload.Visible = true;
                aDownload.HRef = "~/Upload/FileUpload/Ticket/" + dt.Rows[0]["FileName"].ToString();
            }
            else
                aDownload.Visible = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (Session["UserId"] != null && dt.Rows[i]["ReceiverUserId"].ToString() == Session["UserId"].ToString().Split('~')[0])
                {
                    if (dt.Rows[i]["TickStatus"].ToString() != "1")
                        Portal.Ticket.UpdateStatus(TicketId, 1);
                }
            }

            RepeaterMaseter.DataSource = Ticket.SelectParentChild(TicketId, UserId, IsPrivate, IsShow, IsFrequently, new object[] { "OnlyChild", true });;
            RepeaterMaseter.DataBind();
            //RepeaterSlave.DataSource = Ticket.SelectParentChild(TicketId, UserId, IsPrivate, IsShow, IsFrequently,
            //    new object[] { "OnlyChild", true });
            //RepeaterSlave.DataBind();

            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            Label tb = (Label)like.FindControl("lblDown");
            like.TableId = TicketId;
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Ticket;
            like.CheckAddscript = true;
            //if (e.Item.ItemIndex == 0)
            //    
            //else
            //    like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);
        }
    }
    protected void RepeaterMaseter_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfReceiverUserId = (HiddenField)e.Item.FindControl("hfReceiverUserId");
            System.Web.UI.WebControls.Image imgUser = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgUser");
            System.Web.UI.WebControls.Image imgAdmin = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgAdmin");
            if (hfReceiverUserId.Value.ToString() != string.Empty && hfReceiverUserId.Value.ToString() != "0")
            {
                imgUser.Visible = false;
                imgAdmin.Visible = true;
                // HtmlGenericControl divHeader = (HtmlGenericControl)e.Item.FindControl("divHeader");
                //divHeader.Style.Remove(HtmlTextWriterStyle.BackgroundColor);
                // divHeader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "rgb(125 114 148)");
                // divHeader.Style.Add(HtmlTextWriterStyle.Color, "#000");
                // divHeader.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
                // HtmlGenericControl divBody = (HtmlGenericControl)e.Item.FindControl("divBody");
                // divBody.Style.Remove(HtmlTextWriterStyle.BackgroundColor);
                //  divBody.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8e8f91");
                // divBody.Style.Add(HtmlTextWriterStyle.FontSize, "medium");
            }
            else
            {
                imgUser.Visible = true;
                imgAdmin.Visible = false;
            }


            HiddenField hfId = (HiddenField)e.Item.FindControl("hfId");
            Repeater RepeaterSlave = (Repeater)e.Item.FindControl("RepeaterSlave");
            RepeaterSlave.DataSource = Ticket.SelectParentChild(Convert.ToInt32(hfId.Value), UserId, IsPrivate, IsShow, IsFrequently, new object[] { "OnlyChild", true });
            RepeaterSlave.DataBind();
            PlaceHolder plcLike = (PlaceHolder)e.Item.FindControl("plcLike");
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            Label tb = (Label)like.FindControl("lblDown");
            like.TableId = Int32.Parse(hfId.Value);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Ticket;
            if (e.Item.ItemIndex == 0)
                like.CheckAddscript = true;
            else
                like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);

            if (e.Item.FindControl("divPay").Visible)
            {
                DropDownList drpPayment = e.Item.FindControl("drpPayment") as DropDownList;
                drpPayment.DataSource = Payment.SelectBank(1);
                drpPayment.DataBind();
            }
        }
    }
    protected void btnSubmit2_Click(object sender, EventArgs e)
    {
        int userId = 0;
        string fileUploadname = null;
        string uploadId = null;
    }
    protected void btnPay_Click(object sender, EventArgs e)
    {
        Session["TicketBId"] = null;
        Button btnPay = sender as Button;
        int index = ((RepeaterItem)btnPay.NamingContainer).ItemIndex;
        Repeater RepeaterSlave = (Repeater)((RepeaterItem)btnPay.NamingContainer).NamingContainer;
        DropDownList drpPayment = RepeaterSlave.Items[index].FindControl("drpPayment") as DropDownList;
        HiddenField hfDId = RepeaterSlave.Items[index].FindControl("hfId") as HiddenField;
        if (hfDId == null)
            hfDId = RepeaterSlave.Items[index].FindControl("hfDId") as HiddenField;
        DataTable dtRet = Ticket.GenerateRandomId(Convert.ToInt32(hfDId.Value), Convert.ToInt32(drpPayment.SelectedItem.Value));
        Int64 randId = Convert.ToInt64(dtRet.Rows[0]["RandPayId"]);
        string callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/BankTicket.aspx?Id=" + randId;

        Label lblPrice = RepeaterSlave.Items[index].FindControl("lblPrice") as Label;
        int tPrice = Convert.ToInt32(lblPrice.Text.Replace(",", ""));

        HiddenField hfPTypeId = RepeaterSlave.Items[index].FindControl("hfPTypeId") as HiddenField;
        string pTypeId = hfPTypeId.Value;

        long PriceRial = 0;
        long PriceToman = 0;
        if (Convert.ToInt32(pTypeId) == 1)//واحد پولی سایت به ریال
        {
            PriceRial = tPrice;
            PriceToman = Convert.ToInt64(tPrice.ToString().Substring(0, tPrice.ToString().Length - 1));
        }
        if (Convert.ToInt32(pTypeId) == 2)//واحد پولی سایت به تومان
        {
            PriceToman = tPrice;
            PriceRial = Convert.ToInt64(tPrice.ToString() + "0");
        }
        DataTable dtBank = Payment.SelectBank(1, new object[] { "Id", Convert.ToInt32(drpPayment.SelectedItem.Value)});
        Session["TicketBId"] = dtBank.Rows[0]["BankId"];
        switch (Convert.ToInt32(dtBank.Rows[0]["BankId"]))
        {
            #region bank Parsian
            case 2://بانک پارسیان
                   ///گرفتن اطلاعات بانک پارسیان
                BankParisan.SaleService bParsian = new BankParisan.SaleService();
                BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                requestData.Amount = Convert.ToInt32(PriceRial);
                requestData.LoginAccount = dtBank.Rows[0]["PinCode"].ToString();
                requestData.OrderId = randId;
                requestData.CallBackUrl = callbackPage;
                BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                if (service.Status == 0 && service.Token > 0)
                {
                    Response.Redirect("https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString());
                }
                else
                    throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));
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
                        result = service1.bpPayRequest(Int64.Parse(dtBank.Rows[0]["Terminal"].ToString()),
                           dtBank.Rows[0]["PinCode"].ToString(),
                           dtBank.Rows[0]["Password"].ToString(),
                           Convert.ToInt64(randId.ToString()),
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

                    int Status = zp.PaymentRequest(dtBank.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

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

                string statusjaha = servicejahan.requestpayment(dtBank.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, randId.ToString(), "", "");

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
                    pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + randId + "&MID=" + dtBank.Rows[0]["PinCode"].ToString()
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
    protected void RepeaterSlave_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfReceiverUserId = (HiddenField)e.Item.FindControl("hfReceiverUserId");
            System.Web.UI.WebControls.Image imgUser = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgUser");
            System.Web.UI.WebControls.Image imgAdmin = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgAdmin");
            if (hfReceiverUserId.Value.ToString() != string.Empty && hfReceiverUserId.Value.ToString() != "0")
            {
                imgUser.Visible = false;
                imgAdmin.Visible = true;
                // HtmlGenericControl divHeader = (HtmlGenericControl)e.Item.FindControl("divHeader");
                //divHeader.Style.Remove(HtmlTextWriterStyle.BackgroundColor);
                // divHeader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "rgb(125 114 148)");
                // divHeader.Style.Add(HtmlTextWriterStyle.Color, "#000");
                // divHeader.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
                // HtmlGenericControl divBody = (HtmlGenericControl)e.Item.FindControl("divBody");
                // divBody.Style.Remove(HtmlTextWriterStyle.BackgroundColor);
                //  divBody.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8e8f91");
                // divBody.Style.Add(HtmlTextWriterStyle.FontSize, "medium");
            }
            else
            { 
                imgUser.Visible = true;
                imgAdmin.Visible = false;
            }

            HiddenField hfDId = (HiddenField)e.Item.FindControl("hfDId");
            PlaceHolder plcLike = (PlaceHolder)e.Item.FindControl("plcLike");
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            like.TableId = Int32.Parse(hfDId.Value);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Ticket;
            if (e.Item.ItemIndex == 0)
                like.CheckAddscript = true;
            else
                like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);

            if (e.Item.FindControl("divPay").Visible)
            {
                DropDownList drpPayment = e.Item.FindControl("drpPayment") as DropDownList;
                drpPayment.DataSource = Payment.SelectBank(1);
                drpPayment.DataBind();
            }
        }
    }
    protected void btnReply_Click(object sender, EventArgs e)
    {
        Button btnReply = sender as Button;
        int index = ((RepeaterItem)btnReply.NamingContainer).ItemIndex;
        Repeater RepeaterMaseter = (Repeater)((RepeaterItem)btnReply.NamingContainer).NamingContainer;
        HiddenField hfId = RepeaterMaseter.Items[index].FindControl("hfId") as HiddenField;
        ParentId = Convert.ToInt32(hfId.Value);
        ucTicketAdd.ParentId = Convert.ToInt32(hfId.Value);
        ucTicketAdd.ReloadModule();
        TextBox txtsubject = ucTicketAdd.FindControl("txtsubject") as TextBox;
        txtsubject.Focus();
        Module_Login mdlLogin = ucTicketAdd.FindControl("ucLogin") as Module_Login;
        try
        {
            if (((HtmlControl)mdlLogin.Parent).Style.Value.ToLower().Contains("display:inline"))
            {
                Module_Registration mdlRegistration = mdlLogin.FindControl("ucRegistration") as Module_Registration;
                TextBox txtRegUserName = mdlRegistration.FindControl("txtRegUserName") as TextBox;
                if (txtRegUserName != null)
                    txtRegUserName.Focus();
                else
                {
                    TextBox txtUserName = mdlLogin.FindControl("txtUserName") as TextBox;
                    txtRegUserName.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            TextBox txtUserName = mdlLogin.FindControl("txtUserName") as TextBox;
            txtUserName.Focus();
        }
        //divTicketAdd.Style.Remove(HtmlTextWriterStyle.Display);
        //divTicketAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
        //Module_TicketAdd ucTicketAdd = (Module_TicketAdd)Page.LoadControl("~/Module/TicketAdd.ascx");
        //ucTicketAdd.ParentId = Convert.ToInt32(hfId.Value);
        //ucTicketAdd.DataBind();
        //divTicketAdd.Controls.Add(ucTicketAdd);
    }
    protected void btnMainReply_Click(object sender, EventArgs e)
    {
        ucTicketAdd.ParentId = Convert.ToInt32(hfId.Value);
        ucTicketAdd.ReloadModule();
        TextBox txtsubject = ucTicketAdd.FindControl("txtsubject") as TextBox;
        txtsubject.Focus();
        Module_Login mdlLogin = ucTicketAdd.FindControl("ucLogin") as Module_Login;
        try
        {
            if (((HtmlControl)mdlLogin.Parent).Style.Value.ToLower().Contains("display:inline"))
            {
                Module_Registration mdlRegistration = mdlLogin.FindControl("ucRegistration") as Module_Registration;
                TextBox txtRegUserName = mdlRegistration.FindControl("txtRegUserName") as TextBox;
                if (txtRegUserName != null)
                    txtRegUserName.Focus();
                else
                {
                    TextBox txtUserName = mdlLogin.FindControl("txtUserName") as TextBox;
                    txtRegUserName.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            TextBox txtUserName = mdlLogin.FindControl("txtUserName") as TextBox;
            txtUserName.Focus();
        }
        //divTicketAdd.Style.Remove(HtmlTextWriterStyle.Display);
        //divTicketAdd.Style.Add(HtmlTextWriterStyle.Display, "inline");
    }

    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        if (Money.IndexOf("-") != -1)
        {
            Money = Money.Substring(Money.IndexOf("-") + 1, Money.Length - 1);
        }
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
}