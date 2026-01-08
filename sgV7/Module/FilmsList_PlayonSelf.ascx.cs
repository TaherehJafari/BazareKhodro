using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.Services;

public partial class Module_FilmsList_PlayonSelf : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        Int16 PublicIdBox = 0;
        if (!IsPostBack)
        {
            if (BoxId == null)
                dt = Film.SelectAllClient(Top, Start, Param);
            else
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);

            dataList.DataSource = dt;
            dataList.DataBind();

            if (dt.Rows.Count > 0)
            {
                string strScript = "getData(" + dt.Rows[0]["Id"] + ")";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SetFirstFilm", strScript, true);
            }
        }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? BoxId { get; set; }
    public string Param { get; set; }
    public int? CategoryId { get; set; }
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
    
}