using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Favorites : System.Web.UI.UserControl
{

    protected void Page_Init(object sender, EventArgs e)//به خاطر مقدار دهی ماژول  اطلااعات به جای پیج لود در پیری لود ،لود می شوند
    {
        HiddenField1.Value = Session["UserId"] != null ? Session["UserId"].ToString().Split('~')[0] : "0";
        
       


    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (CheckAddscript)
            {
                ltScript.Visible = true;

                ltScript.Text = "<script src='/Themes/ModuleJs/FavoritesScript.js'></script>";
                ltScript.Text += " <link href='/Themes/ModuleCss/Favorites.css' rel='stylesheet'/>";
                CheckAddscript = false;
            }
           
        }

    }
   
    public Int16 TableType { get; set; }
    public int TableId { get; set; }
    public int UserId { get; set; }
    public bool CheckAddscript { get; set; }
}