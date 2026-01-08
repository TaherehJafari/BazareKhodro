using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Module_CountdownTimer : System.Web.UI.UserControl
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (CheckAddscript)
        {
            ltScript.Visible = true;

            ltScript.Text = " <script src='/Themes/ModuleJs/CountDownTimer.js'></script>";
            ltScript.Text += "<link href='/Themes/ModuleCss/CountDownTimer.css' rel='stylesheet' />";
            CheckAddscript = false;
        }



    }
     //public DateTime StartDate { get; set; }
    public string StartDate { get; set; }

    public bool CheckAddscript { get; set; }
    public int IdPrefix { get; set; }

}