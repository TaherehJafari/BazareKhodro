<%@ WebHandler Language="C#" Class="PrintHtmlCardHandler" %>

using System;
using System.Web;
using Neodynamic.SDK.Web;

public class PrintHtmlCardHandler : IHttpHandler {

   
    public void ProcessRequest(HttpContext context) {

        if (WebClientPrint.ProcessPrintJob(context.Request.Url.Query))
        {
            string imageFileName= context.Server.UrlDecode(context.Request["imageFileName"]);
            bool useDefaultPrinter = (context.Request["useDefaultPrinter"] == "checked");
            string printerName = context.Server.UrlDecode(context.Request["printerName"]);

            // create a temp file name for our image file...

            //Because we know the Card size is 3.125in x 4.17in, we can specify 
            //it through a special format in the file name (see http://goo.gl/Owzr9o) so the
            //printing output size is honored; otherwise the output will be sized to Page Width & Height
            //specified by the printer driver default setting
            string fileName = imageFileName + "-PW=3.125-PH=4.17" + ".png";

            //Create a PrintFile object with the image file
            PrintFile file = new PrintFile(Convert.FromBase64String((string)context.Application[imageFileName]), fileName);
            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            cpj.PrintFile = file;


            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);

            //send it...
            context.Response.ContentType = "application/octet-stream";
            context.Response.BinaryWrite(cpj.GetContent());
            context.Response.End();

        }

    }

    public bool IsReusable {
        get {
            return false;
        }
    }
}
