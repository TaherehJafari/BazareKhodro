using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text;
using System.IO;

using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.ServiceModel;
using System.Xml;
using Concert.ShopingCart;
public partial class ListReserv : System.Web.UI.Page
{
    protected void btnReGenerate_Click(object sender, EventArgs e)
    {
        UpdateCaptchaText(); 
    }

    private void UpdateCaptchaText()
    {
        txtCaptchaText.Text = string.Empty;
       // lblStatus.Visible = false;
        //Store the captcha text in session to validate
        var GuID = Guid.NewGuid().ToString().Substring(0, 6);
        
        while(GuID == Guid.Empty.ToString())
          GuID = Guid.NewGuid().ToString().Substring(0, 6);

        hfCaptchaValue.Value = GuID;
        ImgCaptcha.ImageUrl = "Captcha.ashx?Captcha=" + GuID ;
    }

    protected void Page_Load(object sender, EventArgs e)
    {

       
        //if (Session["AdminReserv"] == null && Request["mod"] != null)
        //{
        //    Response.Redirect("~/Admin/Login.aspx", false);
        //}

        if (!IsPostBack)
        {
            UpdateCaptchaText();
            lblEventName.Text = "خرید اینترنتی بلیت " + Request.QueryString["eName"];
            MultiView1.SetActiveView(View1);
            //try
            //{
            //    if (Session["AdminReserv"] != null && Request["mod"] != null)
            //    {
            //        txtName.Text = Session["Name"].ToString();
            //        txtFamily.Text = Session["LastName"].ToString();
            //        txtMob.Text = Session["Mobile"].ToString();
            //        drpJender.SelectedValue = Session["Jender"].ToString();
            //        dvCaptcha.Visible = false;
            //    }
            //}
            //catch { }

            ////----------------------اگر در صفحه نمایش صندلی ها صندلی خاصی را رزرو کرده بود در اینجا نشان می دهد-----------
            ////-----------------------اول در دیتابیس چک می شود که هر صندلی هنوز رزرو است یا نه بعد از 10 دقیقه از رزرو در میآید---------------------
            //Concert.Reserve.ReserveCheak(Convert.ToInt32(Request.QueryString["Id"]));

            

            //double Price = 0;
            //if (Session["CurrentId"] != null)
            //{
            //    hfCurrentId.Value = Session["CurrentId"].ToString();
            //    Session.Remove("CurrentId");

            //    DataTable dtReserve = Concert.Reserve.SelectDetailRow(Convert.ToInt32(hfCurrentId.Value));
            //    dtReserve.Columns.Add("ItemRow", typeof(string));
            //    dtReserve.Columns.Add("ItemChairName", typeof(int));
            //    dtReserve.Columns.Add("ItemId", typeof(int));

            //    for (int i = 0; i < dtReserve.Rows.Count; i++)
            //    {
            //        dtReserve.Rows[i]["ItemId"] = i + 1;
            //        dtReserve.Rows[i]["ItemRow"] = dtReserve.Rows[i]["Id"].ToString().Split('.')[0];
            //        dtReserve.Rows[i]["ItemChairName"] = dtReserve.Rows[i]["Id"].ToString().Split('.')[1];
            //    }

            //    grdReserve.Visible = true;
            //    grdReserve.DataSource = dtReserve;
            //    grdReserve.DataBind();

            //    for (int i = 0; i < dtReserve.Rows.Count; i++)
            //    {
            //        Price = Price + Convert.ToDouble(dtReserve.Rows[i]["ItemPrice"].ToString());//محاسبه قیمت کل
            //    }
            //    lblSumPrice.Text = Price.ToString();

            //    DataView view = new DataView(dtReserve);
                
            //    dtReserve = view.ToTable("Selected", true, "concertNam", "concertDate", "concerttime", "halname");
            //    grdConcertDesc.Visible = true;
            //    grdConcertDesc.DataSource = dtReserve;
            //    grdConcertDesc.DataBind();


               
            //}

        }
    }
    protected void grdReserve_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (hfCurrentId.Value != "")
        //{
        //    DataTable dtReserve = Concert.Reserve.SelectDetailRow(Convert.ToInt32(hfCurrentId.Value));
        //    dtReserve.Columns.Add("ItemRow", typeof(string));
        //    dtReserve.Columns.Add("ItemChairName", typeof(int));
        //    dtReserve.Columns.Add("ItemId", typeof(int));

        //    for (int i = 0; i < dtReserve.Rows.Count; i++)
        //    {
        //        dtReserve.Rows[i]["ItemId"] = i + 1;
        //        dtReserve.Rows[i]["ItemRow"] = dtReserve.Rows[i]["Id"].ToString().Split('.')[0];
        //        dtReserve.Rows[i]["ItemChairName"] = dtReserve.Rows[i]["Id"].ToString().Split('.')[1];
        //    }
            


        //    if (e.CommandName == "DeleteRow")
        //    {
        //        //----------------حذف صندلی انتخاب شده از لیست صندلی های رزرو شده-----------

        //        List<DataRow> rowsToDelete = new List<DataRow>();
        //        foreach (DataRow DR in dtReserve.Rows)
        //        {
        //            if (DR["ItemId"].ToString() == e.CommandArgument.ToString())
        //                rowsToDelete.Add(DR);
        //        }

        //        foreach (var r in rowsToDelete)
        //            dtReserve.Rows.Remove(r);

             

        //        string RowColumn = "";
        //        for (int i = 0; i < dtReserve.Rows.Count; i++)
        //        {
        //            RowColumn += dtReserve.Rows[i]["Id"].ToString() + ",";
        //        }

        //        if (!string.IsNullOrEmpty(RowColumn))
        //        {
        //            RowColumn = RowColumn.Substring(0, (RowColumn.Length - 1));
        //            //رزرو آبدیت میشود
        //            DataRow dr_Row = Concert.Reserve.InsertRow(Convert.ToInt32(Request.QueryString["Id"]), Convert.ToInt32(dtReserve.Rows[0]["PositionId"].ToString()), RowColumn, Convert.ToInt32(dtReserve.Rows[0]["ConcertTimeId"].ToString()), DateTime.Now, new object[] { "Id", Convert.ToInt32(hfCurrentId.Value) });
        //            if (dr_Row != null)
        //            {
                        
        //            }
        //        }
        //    }
           

        //    double Price = 0;

        //    for (int i = 0; i < dtReserve.Rows.Count; i++)
        //    {
        //        Price = Price + Convert.ToDouble(dtReserve.Rows[i]["ItemPrice"].ToString());//محاسبه قیمت کل
        //    }

        //    lblSumPrice.Text = Price.ToString();
        //    grdReserve.DataSource = dtReserve;
        //    grdReserve.DataBind();

           
        //}
    }

    protected void btnPayment_Click(object sender, EventArgs e)
    {
        //btnPayment.Enabled = false;

        //try
        //{
        //    if (hfCurrentId.Value != "")
        //    {
        //        #region ثبت سفارش

        //        int userId = 0;
        //        string sumprice = null;
        //        int? payment = null;
        //        int? bank = null;
        //        string bankAccountnumber = null;
        //        try
        //        {
        //            //if (rblPayment.SelectedValue != "")
        //            //{
        //            //    payment = Convert.ToInt16(rblPayment.SelectedValue);
        //            //}

        //            if (drpPayment.SelectedValue != "")
        //            {
        //                bank = Convert.ToInt32(drpPayment.SelectedValue);
        //                bankAccountnumber = drpPayment.SelectedItem.ToString();
        //            }

        //            //if (drpPaymentCeack.SelectedValue != "")
        //            //{
        //            //    bank = Convert.ToInt32(drpPaymentCeack.SelectedValue);
        //            //    bankAccountnumber = drpPaymentCeack.SelectedItem.ToString();
        //            //}
        //            //DataRow Dr_Save = Payment.InsertRow(Convert.ToInt16(Request.QueryString["Payment"]), Function.GetInteger16Value(drpBank.SelectedValue), txtUserName.Text, txtPassword.Text, txtValue.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });



        //            //------در جدول رزرو بلیت اطلاعات ثبت میشه
        //            DataTable dtListReserv = Concert.Reserve.SelectRow(Convert.ToInt32(hfCurrentId.Value));


        //            //---------- برای ثبت در دیتابیس همه ردیف ها و صندلیهای انتخاب شده بصورت یک رشته در میایند 

        //            string RowColumn = "";
        //            string position = "";
        //            if (dtListReserv.Rows.Count > 0)
        //            {
        //                position = dtListReserv.Rows[0]["PositionId"].ToString();
        //                RowColumn = dtListReserv.Rows[0]["ReserveBelit"].ToString();
        //            }

        //            //for (int i = 0; i < dtListReserv.Rows.Count; i++)
        //            //{
        //            //    if (RowColumn == "")
        //            //        RowColumn =  dtListReserv.Rows[i]["ItemRowColumn"].ToString();
        //            //    else
        //            //        RowColumn += "," + dtListReserv.Rows[i]["ItemRowColumn"].ToString();
        //            //}

        //            //-----------------برای ثبت در بلیت باید صندلیهای هر ردیف جدا دسته بندی شود.

        //            //Dictionary<string, string> dicListReserv = new Dictionary<string, string>();

        //            if (RowColumn.Trim() == "" || lblSumPrice.Text == "0")//اگر در جدول رزرو صندلی وجود ندارد یعنی همه دیلیت شده
        //            {
        //                DataRow dtDeleteRow = Concert.Reserve.DeleteRow(Convert.ToInt32(hfCurrentId.Value), new object[] { });
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert(' موردی برای رزرو وجود ندارد ، لطفا مجددا سعی نمائید');", true);
        //                return;
        //            }

        //            //DataTable dtListReservBelit = new DataTable();
        //            //dtListReservBelit.Columns.Add("ItemId", typeof(int));
        //            //dtListReservBelit.Columns.Add("ItemRowColumn", typeof(string));
        //            //dtListReservBelit.Columns.Add("ItemRow", typeof(string));
        //            //dtListReservBelit.Columns.Add("ItemChairName", typeof(int));
        //            //dtListReservBelit.Columns.Add("ItemTime", typeof(int));
        //            //dtListReservBelit.Columns.Add("ItemPosition", typeof(string));


        //            //foreach (DataRow dr in dtListReserv.Rows)
        //            //{
        //            //    string key = dr["ItemRow"].ToString();//شماره ردیف

        //            //    for(int i=0 ; i< dicListReserv.Rows.Count ; i++)
        //            //    {
        //            //       if(dtListReserv.Rows[i]["ItemRow"].ToString() == dr["ItemRow"].ToString())

        //            //    }

        //            //    if (dicListReserv.ContainsKey(key))//اگر برای این ردیف قبلا ثبت شده صندلیها ب ردیف اضافه شود
        //            //    {
        //            //        dicListReserv[dr["ItemRow"].ToString()] = dicListReserv[dr["ItemRow"].ToString()].ToString() + "-" + dr["ItemChairName"].ToString();
        //            //    }
        //            //    else
        //            //    {
        //            //        dicListReserv.Add(dr["ItemRow"].ToString(),dr["ItemChairName"].ToString());
        //            //    }
        //            //}

        //            //----------------------------

        //            sumprice = lblSumPrice.Text;

        //            string SellerType = "2";
        //            string AdminId = null;

        //            if (Session["AdminReserv"] != null && Request["mod"] != null)
        //            {
        //                SellerType = "1";
        //                AdminId = Session["AdminReserv"].ToString();
        //            }

        //            //1.ثبت اطلاعات سفارش با وضعیت پرداخت نشده
        //            DataRow Dr_Save = Concert.Reserve.InsertCustomOrder(txtName.Text, txtFamily.Text, txtNationalCod.Text,"", txtMob.Text, txtEmail.Text,
        //            DateTime.Now, new object[] {"Position" , position , "ListReserve" , RowColumn ,"ConcertTimeId",Request["TId"],"ConcertId",Request["Id"],
        //            "paymentType", payment, "bankId", 
        //            bank, "accountnumber", bankAccountnumber,"price",sumprice,"SellerType", SellerType ,"AdminId",AdminId});


        //            if (Dr_Save != null && Session["AdminReserv"] != null && Request["mod"] != null)
        //            {
        //                DataRow dtDeleteRow = Concert.Reserve.DeleteRow(Convert.ToInt32(hfCurrentId.Value), new object[] { });//ادمین ب اینجا ک میرسه یعنی بلیت خریده شده و باید از رزرو پاک بشه
        //                Response.Redirect("GetFile.aspx?" + "CId=" + Request.QueryString["Id"] + "&HId=" + Request.QueryString["HId"] + "&TId=" + Request.QueryString["TId"] + "&Id=" + Request.QueryString["ctId"] + "&orId=" + SettingSite.Encrypt(Dr_Save["orderId"].ToString()));
        //            }


        //        #endregion


        //            //-------------------باید در جدول پرداختی ها ثبت شود-------------------
        //            //---------------در صفحه بانک بعد از پرداخت باید در جدول فروخته شده ها ثبت شود---------------

        //            if (Dr_Save != null ) //--------------------------------------برای ادمین رفتن ب صفحه پرداخت لازم نیست
        //            {
        //                //آی دی رزرو به بانک فرستاده میشه بعد از پرداخت در جدول پرداخت وضعیت پرداخت مربوط به این آی دی پرداخت شده میشه
        //                //در متد زیر ب صفحه پیگیری رزو بلیت هدایت میشه  و در آنجا اطلاعات پرداخت ثبت میشه

        //                OnlinePayment(Convert.ToInt32(Dr_Save["orderId"].ToString()), Convert.ToInt32(drpPayment.SelectedValue), sumprice);

        //                // SendSms();
        //                //-------------------------------------------------------اگر عملیات پرداخت موفقیت آمیز باشد اطلاعات پرداخت ثبت میشه و چاپ بلیت انجام میشه
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با مشکل مواجه شده است لطفا دوباره ثبت کنید');", true);
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert(' موردی برای رزرو وجود ندارد ، لطفا مجددا سعی نمائید');", true);
        //    }

        //    btnPayment.Enabled = true;

        //}
        //catch
        //{

        //    btnPayment.Enabled = true;

        //}
    }


    //public void CreateBelitPdf_Click()
    //{
    //    try
    //    {
    //        string attachment = "attachment; filename=Article.pdf;charset=UTF-8";

    //        Response.ClearContent();

    //        Response.AddHeader("content-disposition", attachment);
    //        Response.ContentType = "application/pdf;";

    //        //Response.Charset = Encoding.UTF8.ToString();
    //        //Response.ContentEncoding = Encoding.UTF8;
    //        //Response.Buffer = true;

    //        StringWriter stw = new StringWriter();

    //        HtmlTextWriter htextw = new HtmlTextWriter(stw);

    //        pnlContents.RenderControl(htextw);

    //        Document document = new Document();

    //        PdfWriter.GetInstance(document, Response.OutputStream);

    //        document.Open();

    //        StringReader str = new StringReader(stw.ToString());

    //        HTMLWorker htmlworker = new HTMLWorker(document);

    //        htmlworker.Parse(str);

    //        document.Close();

    //        Response.Write(document);

    //        Response.End();


    //        //Response.Write("<script>PrintPanel();</script>");
    //        //Response.ContentType = "application/pdf";
    //        //Response.AddHeader("content-disposition",
    //        //    "attachment;filename=Customers.pdf");
    //        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //        //StringWriter sw = new StringWriter();
    //        //HtmlTextWriter hw = new HtmlTextWriter(sw);

    //        ////this.Page.RenderControl(hw);            
    //        //this.repCustomers.RenderControl(hw);
    //        //StringReader sr = new StringReader
    //        //    (sw.ToString().Replace("\r", "")
    //        //    .Replace("\n", "").Replace("  ", ""));

    //        //Document pdfDoc =
    //        //    new Document(iTextSharp.text.PageSize.A4,
    //        //                 10f, 10f, 10f, 0.0f);

    //        ////HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
    //        //PdfWriter.getInstance(pdfDoc, Response.OutputStream);
    //        //pdfDoc.Open();
    //        //htmlparser.Parse(sr);
    //        //pdfDoc.Close();
    //        //Response.Write(pdfDoc);
    //        //Response.End();

    //      //  Document doc = new Document();
    //      //  PdfWriter writer = PdfWriter.getInstance(doc, new FileStream("sample.pdf", FileMode.Create));

    //      //  doc.Open();
    //      //  doc.Add(new Paragraph("Hello World"));
    //      //  doc.Close();
    //      // // FontFactory.RegisterDirectories();
    //      ////  Font fTahoma = FontFactory.getFont("Tahoma", BaseFont.IDENTITY_H, 12, Font.NORMAL, Color.black);
    //      //  ColumnText ct = new ColumnText(writer.DirectContent);
    //      //  ct.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //      ////  ct.setSimpleColumn(20, 20, 555, 800);

    //      //  //ct.addText(new Phrase(txt, fTahoma));

    //      //  ct.go();
    //      //  MemoryStream stream = new MemoryStream();
    //      //  PdfWriter writer1 = PdfWriter.getInstance(doc, stream);

    //      //  byte[] buffer = stream.GetBuffer();
    //      //  stream.Close();

    //      //  Response.ClearContent();
    //      //  Response.AddHeader("content-disposition", "attachment; filename=test.pdf");
    //      //  Response.ContentType = "application/pdf";
    //      //  Response.OutputStream.Write(buffer, 0, buffer.Length);
    //      //  Response.OutputStream.Flush();
    //      //  Response.OutputStream.Close();
    //      //  Response.End();

    //        //Response.ContentType = "application/pdf";
    //        //Response.AddHeader("content-disposition", "attachment;filename=thisPage.pdf");
    //        //var sb = new StringBuilder();
    //        //using (var sw = new StringWriter(sb))
    //        //{
    //        //    using (var htmlTextWriter = new HtmlTextWriter(sw))
    //        //    {
    //        //        base.Render(htmlTextWriter);
    //        //        using (var document = new Document())
    //        //        {
    //        //            var pdfWriter = PdfWriter.GetInstance(document, Response.OutputStream);
    //        //            document.Open();
    //        //            using (var stringReader = new StringReader(sb.ToString()))
    //        //            {
    //        //                XMLWorkerHelper.GetInstance().ParseXHtml(
    //        //                    pdfWriter, document, stringReader
    //        //                );
    //        //            }
    //        //        }
    //        //    }
    //        //}
    //        //Response.End(); 

    //        //Response.ContentType = "application/pdf";
    //        //Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");
    //        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //        //StringWriter sw = new StringWriter();
    //        //HtmlTextWriter hw = new HtmlTextWriter(sw);
    //        //pnlContents.RenderControl(hw);
    //        //StringReader sr = new StringReader(sw.ToString());
    //        //Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
    //        //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
    //        //PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
    //        //pdfDoc.Open();
    //        //htmlparser.Parse(sr);
    //        //pdfDoc.Close();
    //        //Response.Write(pdfDoc);
    //        //Response.End();


    //        //try
    //        //{
    //        //    Document pdfDoc = new Document(PageSize.A4, 25, 10, 25, 10);
    //        //    PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
    //        //    pdfDoc.Open();

    //        //    Paragraph Text = new Paragraph("This is test file");
    //        //    Html
    //        //    pdfDoc.Add(Text);
    //        //    pdfWriter.CloseStream = false;
    //        //    pdfDoc.Close();
    //        //    Response.Buffer = true;
    //        //    Response.ContentType = "application/pdf";
    //        //    Response.AddHeader("content-disposition", "attachment;filename=Example.pdf");
    //        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //        //    Response.Write(pdfDoc);
    //        //    Response.End();
    //        //}
    //        //catch (Exception ex)
    //        //{ Response.Write(ex.Message); }   

    //        //Response.ContentType = "application/pdf";
    //        //Response.AddHeader("content-disposition", "attachment;filename=TestPage.pdf");
    //        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
    //        //StringBuilder sb = new StringBuilder();
    //        //StringWriter sw = new StringWriter();
    //        //HtmlTextWriter hw = new HtmlTextWriter(sw);
    //        //Document pdfDoc = new Document(PageSize.A4, 60f, 80f, -2f, 35f);
    //        //pnlContents.RenderControl(hw);
    //        //StringReader sr = new StringReader(sw.ToString());
    //        //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
    //        //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
    //        //pdfDoc.Open();
    //        //// hw.Parse(new StringReader("thid is"));
    //        //htmlparser.Parse(sr);
    //        //pdfDoc.Close();
    //        //Response.Write(pdfDoc);
    //        //Response.End();
    //        //sw.Close();
    //        //sr.Close();
    //        //hw.Close();
    //    }
    //    catch (Exception ex)
    //    { 
    //        Response.Write(ex.Message);
    //    }   
    //}
    protected void btnsaveUserInfo_Click(object sender, EventArgs e)
    {
        MultiView1.SetActiveView(View2);
        //if (Session["AdminReserv"] != null && Request["mod"] != null) //--------------------------برای ادمین رفتن ب صفحه پرداخت لازم نیست
        //{
        //    btnPayment_Click(null, null);
        //}
        //else
        //{

        //    //-----CAPTCAHA
        //    bool success = false;
        //    if (hfCaptchaValue.Value != "")
        //    {
        //        //Match captcha text entered by user and the one stored in session
        //        if (Convert.ToString(hfCaptchaValue.Value) == txtCaptchaText.Text.Trim())
        //        {
        //            success = true;
        //        }
        //    }

            
        //    if (success)
        //    {                
        //        divRegister.Visible = false;
        //        divPayment.Visible = true;
        //        lblNam.Text = txtName.Text;
        //        lblFamily.Text = txtFamily.Text;
        //        lblEmail.Text = txtEmail.Text;
        //        lblmob.Text = txtMob.Text;
        //        lblNationalCod.Text = txtNationalCod.Text;
        //       // lblTell.Text = txtTell.Text;
        //        lblprice.Text = lblSumPrice.Text;
        //        lbljender.Text = drpJender.SelectedItem.Text;


        //        //#region چاپ بلیت

        //        //lblNamBilit.Text = txtName.Text;
        //        //lblFamilyBilit.Text = txtFamily.Text;        
        //        //lblNationalcodBilit.Text = txtNationalCod.Text;
        //        //lblPriceBilit.Text = lblSumPrice.Text;
        //        //lbljenderBilit.Text = (drpJender.SelectedValue == "1") ? "سرکار خانم " : "جناب آقای " ;

        //        //#endregion

        //        //-----------------بایند اطلاعات بانک
        //        DataTable dtbank = Payment.SelectBank(1);
        //        drpPayment.DataValueField = "bankid";
        //        drpPayment.DataTextField = "Text";

        //        drpPayment.DataSource = dtbank;
        //        drpPayment.DataBind();

        //    }
        //    else
        //    {
        //        lblStatus.Visible = true;
        //        lblStatus.Text = "کد امنیتی وارد شده صحیح نیست";
        //        UpdateCaptchaText();
        //    }
        //}
        //// ------------------
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
       
        MultiView1.SetActiveView(View1);
        
    }
    public string getText(string html)
    {
        //Regex r = new Regex(@"/<[^>]*>/g", RegexOptions.IgnoreCase); return r.Replace(html, " ");
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
        //[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]
    }
    
    public void OnlinePayment(int orderId, int Id, string price)
    {
        //long authority = 0;
        //byte status = 0;


        //string callbackPage = "";
        //try
        //{
        //    var bank = Portal.Payment.SelectOne(Id);

        //    ////////////ParsianPinPaymentRequest////////////
        //    if (Convert.ToInt32(bank.Rows[0]["BankId"].ToString()) == 2)
        //    {

        //        com.pec24.www.EShopService ParsianOnlinePay = new com.pec24.www.EShopService();

        //        if (bank.Rows.Count > 0)
        //        {
        //            string pgwPage = "https://www.pec24.com/pecpaymentgateway/";
        //            callbackPage = "http://" + Request.Url.Host + "/FollowTicket.aspx" + "?pr=" + price + "&OrderId=" + orderId + "&BankName=" + bank.Rows[0]["BankId"].ToString();
        //            ParsianOnlinePay.PinPaymentRequest(bank.Rows[0]["Terminal"].ToString(), Convert.ToInt32(price), orderId, callbackPage, ref authority, ref status);

        //            if (status == 0)
        //                Response.Redirect(pgwPage + "?au=" + authority.ToString(), true);

        //        }
        //    }

        //    ////////MellatbpPayRequest////////////
        //    if (Convert.ToInt32(bank.Rows[0]["BankId"].ToString()) == 1)
        //    {

        //        if (bank.Rows.Count > 0)
        //        {

        //            bankmelat.PaymentGatewayImplService MellatOnlinePay = new bankmelat.PaymentGatewayImplService();
        //            string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        //            string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
        //            callbackPage = "http://" + Request.Url.Host + "/FollowTicket.aspx" + "?pr=" + price + "&OrderId=" + orderId + "&BankName=" + bank.Rows[0]["BankId"].ToString();
        //            string result;
        //            result = MellatOnlinePay.bpPayRequest(Convert.ToInt64(bank.Rows[0]["Terminal"].ToString())
        //                                            , bank.Rows[0]["User"].ToString()
        //                                            , bank.Rows[0]["Pass"].ToString()
        //                                            , Convert.ToInt64(orderId)
        //                                            , Convert.ToInt64(price)
        //                                            , date
        //                                            , time
        //                                            , "Data"
        //                                            , callbackPage
        //                                            , 0);

        //            // System.IO.File.AppendAllText(HttpContext.Current.Server.MapPath("~/log.txt"), result);
        //            //   ex.Message + "------" + OrderId.ToString() + "------" + dvPanelFish.Count.ToString());

        //            String[] resultArray = result.Split(',');

        //            // aa.Text = resultArray[1].ToString();
        //            if (resultArray[0] == "0")
        //            {

        //                ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);

        //            }
        //        }

        //    }
        //    //================================bankTejarat======================================
        //    //if (Convert.ToInt32(bank.Rows[0]["BankId"].ToString()) == 3)
        //    //{
        //    //    var binding = new WSHttpBinding()
        //    //    {
        //    //        AllowCookies = true,
        //    //        MaxBufferPoolSize = 2147483647,
        //    //        MaxReceivedMessageSize = 2147483647,
        //    //        ReaderQuotas = new XmlDictionaryReaderQuotas()
        //    //        {
        //    //            MaxArrayLength = 2147483647,
        //    //            MaxBytesPerRead = 2147483647,
        //    //            MaxDepth = 32,
        //    //            MaxNameTableCharCount = 2147483647,
        //    //            MaxStringContentLength = 2147483647
        //    //        }
        //    //    };
        //    //     callbackPage = "http://" + Request.Url.Host + "/FollowTicket.aspx" + "?pr=" + price + "&OrderId=" + orderId + "&BankName=" + bank.Rows[0]["BankId"].ToString();

                
        //    //    GetToken.TokensClient tokenService = new TokensClient();
        //    //    //string orderId = "1";
        //    //    GetToken.tokenResponse tokenResp = tokenService.MakeToken(price, bank.Rows[0]["user"].ToString(), "8394758437", "8349758475", "837845437543876583465", callbackPage, "");
               
        //    //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postTejaratId('" + bank.Rows[0]["user"].ToString() + "','" + tokenResp.token + "');</script> ", false);
         
        //    ////    callbackPage = "http://" + Request.Url.Host + "/FollowTicket.aspx?BankName=4";
        //    ////    ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postTejId('" + orderId + "," + price + "," + Convert.ToInt64(bank.Rows[0]["Terminal"].ToString()) + "," + callbackPage + "');</script> ", false);
        //    //}


        //}
        //catch (Exception ex)
        //{
        //    //Response.Write(ex.Message);
        //    //aa.Text = ex.Message;
        //}
    }


    protected void btnReturn_Click(object sender, EventArgs e)
    {
        MultiView1.SetActiveView(View2);
    }
    protected void btnReturn_Click1(object sender, EventArgs e)
    {
        ShoppingCart.GetShoppingCart().Items.Clear();
      // btnReturn.OnClientClick = string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}')", Request.QueryString["bId"], Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["Hallid"],"");
       Response.Redirect("Reservebelit.aspx?edId=" + Request.QueryString["edId"] + "&Hallid=" + Request.QueryString["Hallid"] + "&eId=" + Request.QueryString["eId"] + "&eId2=" + Request.QueryString["bId"]);
        

    }
}