using Ionic.Zip;
using Portal;
using System;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml;


public partial class SenfBank : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int UserCode = -1;
        if (!IsPostBack)
        {
            int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"].ToString());
            //int discountId = Convert.ToInt32(Server.UrlDecode(Decrypt(Request.QueryString["di"].ToString(), true)));
            DataTable dt = null;
            string Description = ""; //توضیحات ثبت جهت  خرید 

            string FishId = "";
            int Price = 0;
            int UserId = 0;
            if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
            {
                UserCode = Convert.ToInt32(Request["ui"].ToString());
                Session["UserId"] = UserCode;
            }
            else
                UserCode = Convert.ToInt32(Session["UserId"]);

            try
            {
                bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است

                dt = SenfOrder.SelectRow(IdOrderPayment, UserCode);
                if (dt != null)
                {
                    Price = Convert.ToInt32(dt.Rows[0]["Price"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        #region OnlinePayment
                        if (Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString()) == 1)//پرداخت انلاین
                        {
                            #region  BankParsian
                            if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 2)//بانک پارسیان
                            {
                                try
                                {
                                    if (Request.Form["Token"] != "")
                                    {
                                        BankParsianConfirm.ClientConfirmRequestData data = new BankParsianConfirm.ClientConfirmRequestData();
                                        data.Token = Convert.ToInt64(Request.Form["Token"]);
                                        data.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                                        BankParsianConfirm.ConfirmService bParsian = new BankParsianConfirm.ConfirmService();

                                        BankParsianConfirm.ClientConfirmResponseData ConfirmPayment = bParsian.ConfirmPayment(data);

                                        if (ConfirmPayment.Status == 0 && ConfirmPayment.RRN > 0)
                                        {
                                            Payment = true;
                                            Description = "پرداخت از بانک پارسیان:";
                                            FishId = ConfirmPayment.RRN.ToString();
                                        }
                                        else
                                        {
                                            throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));
                                        }
                                    }
                                    else
                                        throw (new Exception("پرداخت از طرف بانک پارسیان با مشکل مواجه شده است"));
                                }
                                catch (Exception ex)
                                {

                                    throw (new Exception(ex.Message));
                                }
                            }
                            #endregion  BankParsian

                            #region  BankMellat
                            if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 1)
                            {
                                try
                                {
                                    if (Request.Params["ResCode"].ToString() == "0")
                                    {
                                        BankMelat.PaymentGatewayImplService MellatOnlinePay = new BankMelat.PaymentGatewayImplService();

                                        string verifyResult;
                                        string settleResult;
                                        string[] VerifyArray;
                                        string[] settleArray;

                                        verifyResult = MellatOnlinePay.bpVerifyRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                        VerifyArray = verifyResult.Split(',');

                                        settleResult = MellatOnlinePay.bpSettleRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                        settleArray = settleResult.Split(',');


                                        if (settleArray == null && settleArray == null)
                                            throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                                        else if (settleArray != null && settleArray[0] == "0")
                                        {
                                            Payment = true;
                                            Description = "پرداخت از بانک ملت:";
                                            FishId = Request.Params["SaleReferenceId"].ToString();
                                        }
                                        if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                        {
                                            MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                            throw (new Exception(settleArray[0].ToString() + "  پرداخت از درگاه بانک ملت با مشکل مواجه شده است با خطای شماره "));
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(Request.Params["ResCode"].ToString()) > 0)
                                        {
                                            if (Convert.ToInt32(Request.Params["ResCode"].ToString()) == 17)
                                                throw (new Exception("كاربر از انجام تراكنش منصرف شده است"));
                                            else
                                                throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است" + Request.Params["ResCode"].ToString()));
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {

                                    throw (new Exception(ex.Message));
                                }
                            }
                            #endregion  BankMellat

                            #region  ZarinPall
                            if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 9)
                            {
                                try
                                {
                                    if (Request.QueryString["Status"] != "" && Request.QueryString["Status"] != null &&
                                       Request.QueryString["Authority"] != "" && Request.QueryString["Authority"] != null)
                                    {
                                        if (Request.QueryString["Status"].ToString().Equals("OK"))
                                        {

                                            int PriceRial = 0;
                                            int PriceToman = 0;


                                            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
                                            {
                                                PriceRial = Price;
                                                PriceToman = Convert.ToInt32(Price.ToString().Substring(0, Price.ToString().Length - 1));

                                            }

                                            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
                                            {
                                                PriceToman = Price;
                                                PriceRial = Convert.ToInt32(Price.ToString() + "0");
                                            }

                                            System.Net.ServicePointManager.Expect100Continue = false;
                                            Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                            long RefID = 0;

                                            //    System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ok:" + Environment.NewLine);
                                            int Status = zp.PaymentVerification(dt.Rows[0]["PinCode"].ToString(), Request.QueryString["Authority"].ToString(),
                                                PriceToman, out RefID);

                                            //   System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "Status:" + Status + Environment.NewLine);
                                            if (Status == 100)
                                            {
                                                Payment = true;
                                                Description = "پرداخت اززرین پال:";

                                                FishId = RefID.ToString();

                                                //  Response.Write("Success!! RefId: " + RefID);
                                            }
                                            else
                                            {
                                                throw (new Exception(Status.ToString() + "  پرداخت از درگاه زرین پال با مشکل مواجه شده است با خطای شماره "));

                                            }
                                        }
                                        else
                                        {
                                            throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                        }
                                    }
                                    else
                                        throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                }
                                catch (Exception ex)
                                {

                                    throw (new Exception(ex.Message));
                                }
                            }
                            #endregion  ZarinPall

                            #region  JahanPay
                            if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 10)
                            {
                                try
                                {
                                    string JahanPayGetway = dt.Rows[0]["PinCode"].ToString().Remove(3, dt.Rows[0]["PinCode"].ToString().Length - 3);

                                    if (JahanPayGetway.ToLower() == "gtd")  //gtd pin for directGetway 
                                    {
                                        if (Request.Form["ResNum"] == null || Request.Form["RefNum"] == null || Request.Form["State"] == null)
                                            throw (new Exception("  پرداخت از درگاه سامان با مشکل مواجه شده است  "));
                                        string data = "<?xml version='1.0'?> " +
                                                        "<document>" +
                                                        "<api>" + dt.Rows[0]["PinCode"].ToString() + "</api>" +
                                                        "<price>" + dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1) + "</price>" +
                                                        "<au>" + IdOrderPayment.ToString() + "</au>" +
                                                        "<order_id>" + IdOrderPayment.ToString() + "</order_id>" +
                                                        "<bank_return>" +
                                                            "<ResNum>" + Request.Form["ResNum"].ToString() + "</ResNum>" +
                                                            "<RefNum>" + Request.Form["RefNum"].ToString() + "</RefNum>" +
                                                            "<State>" + Request.Form["State"].ToString() + "</State>" +
                                                        "</bank_return>" +
                                                        "</document>";

                                        using (var client = new WebClient())
                                        {
                                            var values = new NameValueCollection
                                                    {
                                                        { "data", data },
                                                    };

                                            byte[] result = client.UploadValues("http://jahanpay.com/directservicexml/verification", values);
                                            var postresult = Encoding.UTF8.GetString(result);

                                            XmlDocument xmlDoc = new XmlDocument();
                                            xmlDoc.Load(new StringReader(postresult));
                                            XmlNode resultNode = xmlDoc.SelectSingleNode("/document/result");
                                            XmlNode bank_auNode = xmlDoc.SelectSingleNode("/document/bank_au");

                                            if (resultNode.InnerText == "1")
                                            {
                                                Payment = true;
                                                Description = " پرداخت از درگاه اختصاصی سامان";
                                                FishId = bank_auNode.InnerText;
                                            }
                                            else if (resultNode.InnerText == "-31")
                                                throw (new Exception("  پرداخت از درگاه اختصاصی سامان تراکنش انجام نشد "));

                                            else
                                                throw (new Exception(resultNode.InnerText + "  پرداخت از درگاه اختصاصی سامان با مشکل مواجه شده است با خطای شماره "));
                                        }
                                    }
                                    else//gt pin for normalGetway
                                    {
                                        Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ JPService = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();
                                        string result = null;
                                        String[] resultArray = null;
                                        result = JPService.verification(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1)).ToString(),
                                                        Request.QueryString["au"].ToString());

                                        if (result == null)
                                            throw (new Exception(result.ToString() + "  پرداخت از درگاه جهان پی با مشکل مواجه شده است با خطای شماره "));

                                        resultArray = result.Split(',');

                                        if (result == "1")
                                        {
                                            Payment = true;
                                            Description = "افزایش موجودی به دلیل واریز از جهان پی:";
                                            FishId = Request.QueryString["au"].ToString();
                                        }
                                        else
                                            throw (new Exception(result.ToString() + "  پرداخت از درگاه جهان پی با مشکل مواجه شده است با خطای شماره "));
                                    }
                                }
                                catch (Exception ex)
                                {
                                    throw (new Exception(ex.Message));
                                }

                            }
                            #endregion  JahanPay

                            #region  IranZamin
                            if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 11)
                            {
                                if (!Request.Form["state"].Equals("OK"))
                                {
                                    throw (new Exception("  پرداخت از درگاه ایران زمین با مشکل مواجه شده است  "));
                                }
                                else
                                {
                                    if (Request.Form["RefNum"] != null)
                                    {
                                        IranZamin.PaymentIFBinding SamanService = new IranZamin.PaymentIFBinding();
                                        double resulted = SamanService.verifyTransaction(Request.QueryString["order_Id"].ToString(), Request.QueryString["PinCode"].ToString());
                                        if (resulted <= 0)
                                        {
                                            throw (new Exception(resulted.ToString() + "  پرداخت از درگاه ایران زمین با مشکل مواجه شده است با خطای شماره "));
                                        }
                                        else
                                        {
                                            Payment = true;
                                            Description = "افزایش موجودی به دلیل واریز ازایران زمین:";
                                            FishId = Request.Form["TRACENO"].ToString();
                                        }
                                    }
                                }
                            }
                            #endregion  IranZamin

                            #region Final Step Buy
                            if (Payment == true)
                            {
                                DataRow DtIbsert = null;
                                Description = Description + "شماره تراکنش بانک " + FishId;
                                DtIbsert = SenfOrder.Update(IdOrderPayment, 1, Description, null, FishId);
                                #region SendSms
                                if (DtIbsert != null)
                                {
                                    if (Convert.ToBoolean(DtIbsert["Valid"]))
                                    {
                                        if (FishId != "")
                                            lblMessage.Text = Description;
                                        try
                                        {
                                            int oId = Convert.ToInt32(dt.Rows[0]["ProductOrderId"].ToString());
                                            hfValues.Value = dt.Rows[0]["ProductOrderId"].ToString();
                                            DataTable dtD = SenfOrder.SelectOrderDetailByOrderId(oId, Convert.ToInt32(Session["UserId"]));
                                            if (dtD != null && dtD.Rows.Count > 0)
                                            {
                                                if (Convert.ToInt32(dtD.Rows[0]["Count"]) > 300000)
                                                {
                                                    lbdownload.Visible = false;
                                                    lblCallAdmin.Visible = true;
                                                }
                                                else
                                                {
                                                    lbdownload.Text += "دانلود" + dtD.Rows[0]["OrderText"];
                                                    lbdownload.Visible = true;
                                                    lblCallAdmin.Visible = false;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            throw (new Exception("در صورت مشاهده نکردن لینک دانلود در قسمت پنل مدیریت >لیست  خرید اصناف می توانید دانلود کنید"));
                                        }
                                    }
                                    else
                                        throw (new Exception(DtIbsert["Msg"] + "  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));
                                }
                                else
                                    throw (new Exception("  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));
                                #endregion SendSms
                            }
                            #endregion Final Step Buy
                        }
                        #endregion OnlinePayment
                    }
                    else
                        throw (new Exception("پارامتر های ارسالی صحیح نمی باشد"));
                }
                else
                    throw (new Exception("پارامتر های ارسالی صحیح نمی باشد"));
            }
            catch (Exception ex)
            {
                string MessageError = ex.Message;
                if (FishId != "")
                    MessageError = MessageError + "شماره تراکنش بانک " + FishId;
                SenfOrder.Update(IdOrderPayment, 3, MessageError, null);//عدم تائید
                lblMessage.Text = MessageError;
                lbdownload.Visible = false;
            }
        }
    }

    protected void lbdownload_Click(object sender, EventArgs e)
    {
        int strArguments = Convert.ToInt32(hfValues.Value);

        DataTable dt = SenfOrder.SelectOrderExport(strArguments, Convert.ToInt32(Session["UserId"]));
        if (dt != null && dt.Rows.Count > 0)
        {
            dt = dt.AsEnumerable().OrderByDescending(r => r["Type"]).CopyToDataTable();
            dt.Columns.Remove("Type");

            dt.Columns["Title"].ColumnName = "نام صنف";
            dt.Columns["Phone"].ColumnName = "تلفن";
            dt.Columns["Mobile"].ColumnName = "موبایل";
            dt.Columns["Manager"].ColumnName = "مدیریت";
            dt.Columns["Adress"].ColumnName = "آدرس";
            dt.Columns["EMail"].ColumnName = "ایمیل";
            dt.Columns["WebSite"].ColumnName = "وب سایت";
            dt.Columns["Province"].ColumnName = "استان";
            dt.Columns["City"].ColumnName = "شهر";
            dt.Columns["Group"].ColumnName = "گروه";
            dt.Columns["SubGroup"].ColumnName = "زیر گروه";
            dt.Columns["Description"].ColumnName = "درصد صحیح بودن اطلاعات";

            string filename = "bankAsnaf_" + strArguments.ToString() + ".xls";
            string directory = Server.MapPath(@"~\Upload\Excel\\") + strArguments.ToString() + ".xls";
            try
            {
                if (!System.IO.File.Exists(directory))
                {
                    System.IO.StringWriter tw = new System.IO.StringWriter();
                    System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
                    DataGrid dgGrid = new DataGrid();
                    dgGrid.CssClass = "";
                    dgGrid.BorderStyle = BorderStyle.None;
                    dgGrid.BorderWidth = 0;
                    dgGrid.BorderColor = Color.Transparent;
                    dgGrid.ItemStyle.BorderStyle = BorderStyle.None;
                    dgGrid.ItemStyle.BorderWidth = 0;
                    dgGrid.ItemStyle.BorderColor = Color.Transparent;
                    dgGrid.HeaderStyle.BorderStyle = BorderStyle.None;
                    dgGrid.HeaderStyle.BorderWidth = 0;
                    dgGrid.ItemStyle.BorderColor = Color.Transparent;
                    dgGrid.DataSource = dt;
                    dgGrid.DataBind();
                    dgGrid.RenderControl(hw);
                    string renderedGridView = tw.ToString();
                    System.IO.File.WriteAllText(directory, renderedGridView);
                }
                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    zip.AddDirectoryByName("asnaf");
                    zip.AddFile(directory, "asnaf");

                    Response.Clear();
                    Response.BufferOutput = false;
                    string zipName = String.Format("Zip_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                    zip.Save(Response.OutputStream);
                    Response.End();
                }
            }
            catch(Exception ex) { }
            finally
            {
                HttpContext.Current.Response.Flush(); // Sends all currently buffered output to the client.
                HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
    }
}