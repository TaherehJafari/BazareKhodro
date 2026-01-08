<%@ WebHandler Language="C#" Class="FileUploaderHandler" %>
using System;
using System.Web;
using System.IO;
using System.Web.Script.Serialization;
using System.Collections.Generic;

public class FileUploaderHandler : IHttpHandler
{
    public class FileInfoItem
    {
        public string Key { get; set; }
        public string OriginalName { get; set; }
        public string SavedName { get; set; }
        public string Url { get; set; }
    }

    public class UploadResult
    {
        public bool Success { get; set; }
        public List<FileInfoItem> Files { get; set; }
        public string Error { get; set; }
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        try
        {
            string uploadDir = context.Server.MapPath("~/Upload/FileUpload/");
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            var savedFiles = new List<FileInfoItem>();

            foreach (string key in context.Request.Files)
            {
                HttpPostedFile file = context.Request.Files[key];
                if (file != null && file.ContentLength > 0)
                {
                    string originalName = Path.GetFileName(file.FileName);
                    string ext = Path.GetExtension(originalName);
                    string newFileName = "File_" + Guid.NewGuid().ToString("N") + ext;
                    string savePath = Path.Combine(uploadDir, newFileName);
                    file.SaveAs(savePath);

                    savedFiles.Add(new FileInfoItem
                    {
                        Key = key,
                        OriginalName = originalName,
                        SavedName = newFileName,
                        Url = VirtualPathUtility.ToAbsolute("~/Upload/FileUpload/" + newFileName)
                    });
                }
            }

            var result = new UploadResult { Success = true, Files = savedFiles };
            context.Response.Write(new JavaScriptSerializer().Serialize(result));
        }
        catch (Exception ex)
        {
            var result = new UploadResult { Success = false, Error = ex.Message };
            context.Response.Write(new JavaScriptSerializer().Serialize(result));
        }
    }

    public bool IsReusable { get { return false; } }
}





//using System;
//using System.Web;
//using System.IO;
//using System.Web.Script.Serialization;

//public class FileUploaderHandler : IHttpHandler
//{
//    public void ProcessRequest(HttpContext context)
//    {
//        context.Response.ContentType = "application/json";

//        try
//        {
//            string uploadDir = context.Server.MapPath("~/Upload/FileUpload/");
//            if (!Directory.Exists(uploadDir))
//                Directory.CreateDirectory(uploadDir);

//            var savedFiles = new System.Collections.Generic.List<string>();

//            foreach (string key in context.Request.Files)
//            {
//                HttpPostedFile file = context.Request.Files[key];
//                if (file != null && file.ContentLength > 0)
//                {
//                    string ext = Path.GetExtension(file.FileName);
//                    string newFileName = "File_" + Guid.NewGuid().ToString("N") + ext;
//                    string savePath = Path.Combine(uploadDir, newFileName);
//                    file.SaveAs(savePath);
//                    savedFiles.Add(newFileName);
//                }
//            }

//            بازگشت JSON شامل لیست فایل‌های ذخیره‌شده
//            context.Response.Write(new JavaScriptSerializer().Serialize(new { Success = true, Files = savedFiles }));
//        }
//        catch (Exception ex)
//        {
//            context.Response.Write(new JavaScriptSerializer().Serialize(new { Success = false, Error = ex.Message }));
//        }
//    }

//    public bool IsReusable
//    {
//        get { return false; }
//    }
//}
