using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.Services;

public partial class Module_Like : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
       // {
            DataTable dt = Likes.SelectRow(TableId, TableType);
        if (dt.Rows.Count == 0)
            lblDown.Text = lblUp.Text = "0";
            else
            {
                lblDown.Text = dt.Rows[0]["Down"].ToString();
                lblUp.Text = dt.Rows[0]["Up"].ToString();
            }
            
            if (CheckAddscript)
            {
                ltScript.Visible = true;

                ltScript.Text = " <script src='/Themes/Public/scripts-main/LikeFunction.js'></script>";
                ltScript.Text += "<link href='/Themes/ModuleCss/like.css' rel='stylesheet' />";
                CheckAddscript = false;
            }

       // }

    }

   


    public string Get_User_Ip()
    {
        string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipList))
        {
            return ipList.Split(',')[0];
        }

        return Request.ServerVariables["REMOTE_ADDR"];

       

    }
    
   
    public Int16 TableType { get; set; }
    public int TableId { get; set; }
    public bool CheckAddscript { get; set; }
}