using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
public partial class FileUpload : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Page_Init(object sender, EventArgs e)
    {
        string dir = "";
        string fileName = "";

        if (!string.IsNullOrEmpty(Request.Form["dir"]))
        {
            dir = Request.Form["dir"];
        }
        if (!string.IsNullOrEmpty(Request.Form["fileName"]))
        {
            fileName = Request.Form["fileName"];
        }

        string FilePath = Server.MapPath(dir + fileName);

        HttpFileCollection MyFileCollection = Request.Files;
        if (MyFileCollection.Count > 0)
        {
            MyFileCollection[0].SaveAs(FilePath);
            // type checking
            Response.Write("1");
        }
    }
    
}