using ir.shaparak.pna;
using System;
using System.Collections.Specialized;

public partial class BankEghtesadNovinBack : System.Web.UI.Page
{
    TechnoPaymentWebServiceService ipgTest = new TechnoPaymentWebServiceService();
    string userName = ""; //نام کاربری اینترنتی که به پذیرنده اختصاص داده می شود
    string password = ""; //کلمه عبور مربوط به نام کاربری که به پذیرنده اختصاص داده می شود

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            ViewState["backform"] = Request.Form;
    }
    protected void VerifyTrans(object sender, EventArgs e)
    {

        var form = ViewState["backform"] as NameValueCollection;



        WSContext wsContext = new WSContext();

        wsContext.UserId = userName;
        wsContext.Password = password;

        VerifyMerchantTransParam verifyParam = new VerifyMerchantTransParam();
        verifyParam.WSContext = wsContext;
        verifyParam.Token = form["token"];
        verifyParam.RefNum = form["RefNum"];

        VerifyMerchantTransResult result = ipgTest.VerifyMerchantTrans(verifyParam);


        if (result.Result.Equals("erSucceed"))
        {
            Receipt.Visible = true;
            Receipt.Style.Remove("display");
            RefNum.Text = result.RefNum;
            Amount.Text = result.Amount.ToString();
            CustomerRefNum.Text = form["CustomerRefNum"];
            MID.Text = form["MID"];
            ResNum.Text = form["ResNum"];
            goodReferenceId.Text = form["goodReferenceId"];
        }
        else
        {
            Error.Visible = true;
            Error.Style.Remove("display");
            ErrorMsg.Text = Request.Form["State"] + "تراکنش مورد نظر انجام نشد!";
        }

    }

    protected void ReverseTrans(object sender, EventArgs e)
    {
        var form = ViewState["backform"] as NameValueCollection;
        WSContext wsContext = new WSContext();

        wsContext.UserId = userName;
        wsContext.Password = password;

        ReverseMerchantTransParam reverseParam = new ReverseMerchantTransParam();
        reverseParam.WSContext = wsContext;
        reverseParam.Token = form["token"];
        reverseParam.RefNum = form["RefNum"];

        ReverseMerchantTransResult result = ipgTest.ReverseMerchantTrans(reverseParam);

        if (result.Result.Equals("erSucceed"))
        {
            Reverse.Visible = true;
            Reverse.Style.Remove("display");
            ReverseMsg.Text = "تراکنش برگشت خورد!";
            revAmount.Text = result.Amount.ToString();
            revRefNum.Text = result.RefNum;

        }
        else
        {
            Error2.Attributes["display"] = "block";
            ErrorMsg2.Text = Request.Form["State"] + "تراکنش مورد نظر ریورس نشد!";
        }
    }
}