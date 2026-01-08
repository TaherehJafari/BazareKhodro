<%@ WebHandler Language="C#" Class="Handler" %>

using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Drawing.Imaging;
using System;
using System.Runtime.InteropServices;
using System.Reflection;
public class Handler : IHttpHandler
{
    public class MimeTypeDetector
    {
        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static System.UInt32 FindMimeFromData(
            System.UInt32 pBC,
            [MarshalAs(UnmanagedType.LPStr)] System.String pwzUrl,
            [MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
            System.UInt32 cbSize,
            [MarshalAs(UnmanagedType.LPStr)] System.String pwzMimeProposed,
            System.UInt32 dwMimeFlags,
            out System.UInt32 ppwzMimeOut,
            System.UInt32 dwReserverd
        );

        public string GetMimeType(byte[] content)
        {
            var result = "unknown/unknown";

            try
            {
                byte[] buffer = new byte[256];
                var length = (content.Length > 256) ? 256 : content.Length;
                Array.Copy(content, buffer, length);

                System.UInt32 mimetype;
                FindMimeFromData(0, null, buffer, 256, null, 0, out mimetype, 0);
                System.IntPtr mimeTypePtr = new IntPtr(mimetype);
                result = Marshal.PtrToStringUni(mimeTypePtr);
                Marshal.FreeCoTaskMem(mimeTypePtr);
            }
            catch (Exception ex)
            {
                //Log.WriteError(MethodInfo.GetCurrentMethod(), ex);
            }


            return result;
        }

    }

    public void ProcessRequest(HttpContext context)
    {
        //Check if Request is to Upload the File.
        if (context.Request.Files.Count > 0)
        {
            //Fetch the Uploaded File.
            HttpPostedFile postedFile = context.Request.Files[0];

            //Set the Folder Path.
            string folderPath = context.Server.MapPath("~/Upload/");

            //Set the File Name.
            string fileName = Path.GetFileName(postedFile.FileName);
            if (postedFile.ContentLength > 0)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(fileName).ToLower();

                var data = new byte[256];
                postedFile.InputStream.Read(data, 0, 256);
                var detector = new MimeTypeDetector();
                var mimeType = detector.GetMimeType(data);

                if (postedFile.ContentLength > 1048576)//1002400
                {
                    fileName = "-1";
                }

                else if ((extension != ".pdf") && (extension != ".jpg") && (extension != ".gif") && (extension != ".png") && (extension != ".jpeg") && (extension != ".ico") && (extension != ".bmp") && (extension != ".svg"))
                {
                    fileName = "-2";
                }


                else if ((mimeType == "application/pdf" || mimeType == "image/png" || mimeType == "image/jpeg" || mimeType == "image/gif" || mimeType == "image/x-png" || mimeType == "image/pjpeg"))
                {
                    //Save the File in Folder.
                    postedFile.SaveAs(folderPath + fileName);
                }
                else
                {
                    fileName = "-2";
                }

            }
            //Send File details in a JSON Response.
            string json = new JavaScriptSerializer().Serialize(
                new
                {
                    name = fileName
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