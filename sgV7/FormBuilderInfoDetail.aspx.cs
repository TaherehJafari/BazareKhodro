using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class FormBuilderInfoDetail : System.Web.UI.Page
{


    protected void Page_Init(object sender, EventArgs e)
    {

     
        try
        {
            if (!IsPostBack)
            {

                FBRender.IdForm = Convert.ToInt32(Request.QueryString["IdParent"]);
                FBRender.IdInfo = Convert.ToInt32(Request.QueryString["Id"]);
                FBRender.EditableTextbox = false;
                FBRender.CheckShowInBrief = null;
                FBRender.DataBind();

            
            }

        }
        catch
        {

        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Page.Header.DataBind();
        }
    }


    public bool GetLanguage()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        if (currentCulture.Name == "fa-IR")
            return true;
        else
            return false;
    }
}

