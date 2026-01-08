using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;

public partial class Module_Info : System.Web.UI.UserControl
{
    

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            LoadInfo();
        }
        catch
        {
            // لاگ خطا اگر خواستی اضافه بذار
        }
    }

    private void LoadInfo()
    {
        DataTable Dt_Info = Info.SelectRowClient(PublicId);

        if (Dt_Info.Rows.Count == 0)
        {
            this.Visible = false;
            return;
        }

        // اگر Session وجود نداشته باشد
        bool isLoggedIn = Session["UserId"] != null;

        // -------------------------
        // مدیریت نمایش قبل/بعد لاگین
        // -------------------------
        if (PublicId == 44 && !isLoggedIn)   // متن مخصوص بعد از ورود
        {
            this.Visible = false;
            return;
        }

        if (PublicId == 43 && isLoggedIn)    // متن مخصوص قبل از ورود
        {
            this.Visible = false;
            return;
        }

        // برای اطمینان کلاس خالی نماند
        if (string.IsNullOrEmpty(CssClass))
            CssClass = "info-txt Main";

        string text = Dt_Info.Rows[0]["Descroption"].ToString();

        // -------------------------
        // اگر لاگین هست: مقداریابی متن
        // -------------------------
        if (isLoggedIn)
        {
            string userIdValue = Session["UserId"].ToString();
            string userId = "";

            string type = ConfigurationManager.AppSettings["Type"] ?? "";

            // اگر نوع 4 باشد، Session شامل چند مقدار است
            if (type == "4")
            {
                string[] infoParts = userIdValue.Split('~');
                userId = infoParts.Length > 0 ? infoParts[0] : "";
            }
            else
            {
                userId = userIdValue;
            }

            DataTable dtUser = ShopUser.SelectAll(Convert.ToInt32(userId));

            if (dtUser.Rows.Count > 0)
            {
                var row = dtUser.Rows[0];

                text = text.Replace("{0}", row["Password"].ToString());
                text = text.Replace("{1}", row["UserName"].ToString());
                text = text.Replace("{2}", row["Credit"].ToString());
                text = text.Replace("{3}", row["Name"].ToString());
                text = text.Replace("{4}", row["LastName"].ToString());
                text = text.Replace("{5}", userIdValue);
            }
        }

        lblInfo.Text = text;

        // -------------------------
        // عنوان (Title)
        // -------------------------
        bool showTitle = Convert.ToBoolean(Dt_Info.Rows[0]["showTitle"]);

        Title.Visible = showTitle;
        if (showTitle)
        {
            lblTitle.Text = Dt_Info.Rows[0]["Title"].ToString();
        }
    
    //// if (!IsPostBack)
    // //{
    //     try
    //     {
    //        DataTable Dt_Info = Info.SelectRowClient(PublicId);
    //         if (CssClass == null || CssClass.Length == 0)
    //             CssClass = "info-txt Main";
    //         if (Dt_Info.Rows.Count > 0)
    //         {

    //         if ((PublicId == 44 && Session["UserId"] == null) || (PublicId == 43 && Session["UserId"] != null))
    //         {
    //             this.Visible = false; // بهتر از return
    //             //return;
    //         }
    //         string text=Function.GetNullString(Dt_Info.Rows[0]["Descroption"].ToString());
    //             if (Session["UserId"] != null)
    //             {

    //                 string UserId = "";
    //                 string Type = ConfigurationManager.AppSettings["Type"].ToString();
    //                 if (Type == "4")//کنسرت
    //                 {
    //                     string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
    //                     UserId = info[0];
    //                 }
    //                 else
    //                     UserId = Session["UserId"] != null ? Session["UserId"].ToString() : null;

    //                 DataTable dt = ShopUser.SelectAll(Convert.ToInt32(UserId));                    
    //                 text=text.Replace("{0}",dt.Rows[0]["Password"].ToString());
    //                 text=text.Replace("{1}",dt.Rows[0]["UserName"].ToString());
    //                 text=text.Replace("{2}",dt.Rows[0]["Credit"].ToString());
    //                 text = text.Replace("{3}", dt.Rows[0]["Name"].ToString());
    //                 text = text.Replace("{4}", dt.Rows[0]["LastName"].ToString());
    //                 text = text.Replace("{5}", Session["UserId"].ToString());
    //             }

    //             lblInfo.Text = text;

    //             if (Convert.ToBoolean(Dt_Info.Rows[0]["showTitle"].ToString()))
    //             {
    //                 lblTitle.Text = Function.GetNullString(Dt_Info.Rows[0]["Title"].ToString());
    //                 Title.Visible = true;
    //             }
    //             else
    //                 Title.Visible = false;
    //         }
    //     }
    //     catch
    //     {             
    //     }
    //// }
}
   
    public int PublicId { get; set; }
    public string CssClass { get; set; }
}