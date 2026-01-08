<%@ WebHandler Language="C#" Class="HandlerCS" %>

using System;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

public class HandlerCS : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        // string ddd = "";
        //Check if Request is to Upload the File.
        if (context.Request.Files.Count > 0)
        {
            //Fetch the Uploaded File.
            HttpPostedFile postedFile = context.Request.Files[0];

            //Set the Folder Path.
            string folderPath = context.Server.MapPath("~/Upload/");

            //Set the File Name.
            string fileName = Path.GetFileName(postedFile.FileName);
            string ErrorMessage = "";
            int maxFileSize = 700;

            int fileSize = postedFile.ContentLength;
            if (fileSize > (maxFileSize * 1024))
            {

                ErrorMessage= "حجم فایل بیش از حد مجاز است.حجم فایل آپلودی باید " + maxFileSize + "KB";

            }

            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(fileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = new string[7];
            acceptedFileTypes[0] = ".pdf";
            acceptedFileTypes[1] = ".doc";
            acceptedFileTypes[2] = ".docx";
            acceptedFileTypes[3] = ".jpg";
            acceptedFileTypes[4] = ".jpeg";
            acceptedFileTypes[5] = ".gif";
            acceptedFileTypes[6] = ".png";

            bool acceptFile = false;

            //should we accept the file?
            for (int i = 0; i <= 6; i++)
            {
                if (fileExtension == acceptedFileTypes[i])
                {
                    //accept the file, yay!
                    acceptFile = true;
                }
            }

            if (!acceptFile)
            {
                if (ErrorMessage.Length > 0)
                    ErrorMessage += "\n\r";
                ErrorMessage+= "فرمت فایل آپلودی قابل قبول نمی باشد!";

            }

            if (ErrorMessage.Length == 0)
            {
                //Save the File in Folder.
                postedFile.SaveAs(folderPath + fileName);
            }

            //Send File details in a JSON Response.
            string json = new JavaScriptSerializer().Serialize(
                new
                {
                    name = fileName,
                    error=ErrorMessage
                });
            context.Response.StatusCode = (int)HttpStatusCode.OK;
            context.Response.ContentType = "text/json";
            context.Response.Write(json);
            context.Response.End();
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}