<%@ WebHandler Language="C#" Class="StoreImageFileHandler" %>

using System;
using System.Web;

public class StoreImageFileHandler : IHttpHandler {
    
        public void ProcessRequest(HttpContext context) {

            //generate random file name
            string randFileName = "MyFile-" + Guid.NewGuid().ToString();
            //save image content to Application Cache
            System.Web.HttpContext.Current.Application[randFileName] = System.Web.HttpContext.Current.Request.Form["base64ImageContent"];
            //return file name back to client
            System.Web.HttpContext.Current.Response.ContentType = "text/plain";
            System.Web.HttpContext.Current.Response.Write(randFileName);
            System.Web.HttpContext.Current.Response.End();

        }
        
     
    public bool IsReusable {
        get {
            return false;
        }
    }

}