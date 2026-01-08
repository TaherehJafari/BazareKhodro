using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Module_ImageSmallTitl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Portal.HelperCode.AddCss("~/Themes/ModuleCss/ImageSmallTitl.css", this.Page, "ImageSmallTitl.css");

        if (!IsPostBack)
        {
            try
            {


                Int16 PublicIdBox = 0;
                DataTable dt = new DataTable();
                if (BoxId == null)
                    dt = Portal.Image.SelectAllClient(PublicId, null, Top);
                else
                    dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);

                if (dt.Rows.Count > 0)
                {
                    
                    rpImageSmall.DataSource = dt;
                    rpImageSmall.DataBind();
                }
                if (Mode == 2)
                {
                    string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
                    myScript += "  $(document).ready(function () { $('#MultiSlide" + BoxId != null ? BoxId.ToString() : (Type == null ? "" : Type.ToString()) + "').carousel({   interval: 5000, cycle: false});});";
                    myScript += "\n\n </script>";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey" + BoxId != null ? BoxId.ToString() : Type.ToString(), myScript, false);
                }

            }
            catch
            {
            }
        }
    }
    private Int16 mode = 1;//حالت  اول کل محصولات بدون اسلاید حالت دوم به صورت اسلایدی
    public Int16 Mode
    {
        get
        {
            return mode;
        }
        set
        {
            mode = value;
        }
    }
    public int? Top { get; set; }
    public int? Start { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
    public int? count { get; set; }

    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }

    private Int16 type = 4;
    public Int16 Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
        }
    }
}