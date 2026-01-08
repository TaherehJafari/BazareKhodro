using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Globalization;

public partial class ApiTest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

       
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //sendMessage
        //WebClient client = new WebClient();
        //NameValueCollection n = new NameValueCollection();
        //n.Add("chat_id", "7571927"); //برای درگاه آقای پرداخت باید روی pricetoman باشد و برای بقیه روی priceriyal
        //n.Add("text", "testtesttestets");
        //client.Headers["User-Agent"] = "Mozilla/5.0 (Windows; U; Windows NT 6.0; en-US; rv:1.9.2.6) Gecko/20100625 Firefox/3.6.6 (.NET CLR 3.5.30729)";
        //client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
        //client.Headers["Accept-Language"] = "en-us,en;q=0.5";
        //byte[] responseArray = client.UploadValues("https://eitaayar.ir/api/bot18144:a5cd673b-8d7a-4e70-b7f5-47b843110b40/sendMessage", n);
        //string result = System.Text.Encoding.UTF8.GetString(responseArray);

        //send file

        

        WebClient client = new WebClient();
        string myFile = @"D:\kiyan2.jpg";

        client.Credentials = CredentialCache.DefaultCredentials;
        client.UploadFile(@"https://eitaayar.ir/api/bot18144:a5cd673b-8d7a-4e70-b7f5-47b843110b40/sendFile?chat_id=7571927", "POST", myFile);
        client.Dispose();


        //int fileLen;
        //fileLen = FileUpload1.PostedFile.ContentLength;

        //byte[] input = new byte[fileLen - 1];
        //input = FileUpload1.FileBytes;

        //NameValueCollection n2 = new NameValueCollection();
        //n2.Add("chat_id", "7571927");
        //n2.Add("file", input.ToString());

        // byte[] responseArray2 = client.UploadValues("https://eitaayar.ir/api/bot18144:a5cd673b-8d7a-4e70-b7f5-47b843110b40/sendFile", n2);
        // string result2 = System.Text.Encoding.UTF8.GetString(responseArray2);

    }

    
    }