using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SmsInfoAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) 
    {

        DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsReplaceVal" });
        dvSmsReplaceVal.InnerHtml = dtSmsSeting.Rows[0]["Description"].ToString();


        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 32))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 32);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            PageLoad();
            if (Request.QueryString["Id"] != "")
            {
                BindData(Convert.ToInt32(Request.QueryString["Id"]), 1);
                drpType.Enabled = false;
            }
        }

        if (drpType.SelectedValue == "42")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای کدپیگیری</div>";

        if (drpType.SelectedValue == "43")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کاربر</div>";

        if (drpType.SelectedValue == "22")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کاربر</div>
           <div>{3} به جای نام محصول</div>";

        if (drpType.SelectedValue == "39")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کاربر</div>
           <div>{9} به جای عنوان آگهی</div>";

        if (drpType.SelectedValue == "38")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کاربر</div>
           <div>{3} به جای نام مدیر</div>
           <div>{9} به جای عنوان آگهی</div>";

        if (drpType.SelectedValue == "50")
            dvSmsReplaceVal.InnerHtml = @"
                                            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div> 
                                             <div>{7} به جای شماره پیگیری</div> 
                                             <div>{3} عنوان مرکز</div> 
                                             <div>{2} به جای نام خریدار</div> ";

        if (drpType.SelectedValue == "51")
            dvSmsReplaceVal.InnerHtml = @"
                                            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div> 
                                            <div>{2} عنوان مرکز</div> 
                                             <div>{2} شماره مرکز</div> ";
        if (drpType.SelectedValue == "52")
            dvSmsReplaceVal.InnerHtml = @"
                                            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div> 
                                            <div>{2} نام مشاور</div> 
                                            <div>{3} نام مرکز</div>
                                            <div>{4} تاریخ</div>";
        if (drpType.SelectedValue == "53")
            dvSmsReplaceVal.InnerHtml = @"
                                            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div> 
                                            <div>{2} نام مدیر مرکز</div> 
                                            <div>{3} نام مشاور</div>
                                            <div>{4} نام مرکز</div>";
        if (drpType.SelectedValue == "54" || drpType.SelectedValue == "61" || drpType.SelectedValue == "65" || drpType.SelectedValue == "66")
            dvSmsReplaceVal.InnerHtml = @"
                                            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div> 
                                            <div>{2} به جای نام خریدار</div> 
                                            <div>{3} به جای عنوان مکان </div>
                                            <div>{4}به جای روز رزرو </div>
                                            <div>{5} به جای ساعت شروع و پایان سانس </div>
                                            <div>{6} به جای تاریخ رزرو </div>
                                            <div>{7} به جای شماره پیگیری </div>
                                            ";


        if ((drpType.SelectedValue == "29")||(drpType.SelectedValue == "49"))
        {
            dvSmsReplaceVal.InnerHtml = @"
            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره پیگیری</div>
           <div>{3} به جای کد رهگیری بانک</div>
           <div>{4} به جای قیمت</div>
           <div>{5} به جای نام کنسرت</div>
           <div>{6} تاریخ کنسرت</div>
           <div>{7} تعداد بلیت</div>
           <div>{8}نام خریدار</div>
           <div>{9}کد شناسایی بلیت</div>
           <div>{10}بلیت های خریداری شده</div>
           <div>{11}لینک دانلود مستقیم بلیت</div>
";
        }
        if (drpType.SelectedValue == "48")
        {
            dvSmsReplaceVal.InnerHtml = @"
            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره پیگیری</div>
           <div>{3} به جای مدت زمان اعتبار رزرو</div>
           <div>{4} به جای قیمت</div>
           <div>{5} به جای نام کنسرت</div>
           <div>{6} تاریخ کنسرت</div>
           <div>{7} تعداد بلیت</div>
           <div>{8}نام خریدار</div>
           <div>{9}کد شناسایی بلیت</div>
           <div>{10}واحد پول</div>
           <div>{11}اطلاعات حساب</div>
           

";
        }
        if (drpType.SelectedValue == "31")
        {
            dvSmsReplaceVal.InnerHtml = @"
<div>{0} به جای آدرس سایت</div>
<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
<div>{3} به جای شماره موبایل کاربر</div> 
<div>{4} به جای آدرس صفحه ثبت درخواست</div>
";
        }
        if (drpType.SelectedValue == "46")
        {
            dvSmsReplaceVal.InnerHtml = @"
<div>{0} به جای آدرس سایت</div>
<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>
<div>{2} به جای نام کاربر</div>
<div>{3} به جای عنوان آگهی</div>
<div>{4} به جای لینک کوتاه آگهی</div>  
";//<div>{4} به جای گروه آگهی</div>
        }
        if (drpType.SelectedValue == "30")
        {
            dvSmsReplaceVal.InnerHtml = @"
<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام و نام خانوادگی</div>
           <div>{3} به جای کد گارانتی</div>
          <div>{4} به جای تاریخ فعال سازی</div>
";
        }
        if (drpType.SelectedValue == "32")
        {
            dvSmsReplaceVal.InnerHtml = @"
            <div>{1} نام مدیر</div>  
            <div>{2} در تاریخ</div>  
            <div>{3}ساعت </div>  
           <div>{4}آدرس IP</div>
            <div>{5}آدرس سایت</div>
";
        }
        if (drpType.SelectedValue == "35" || drpType.SelectedValue == "47")
        {
            dvSmsReplaceVal.InnerHtml = @"
            <div>{0} به جای آدرس سایت</div>
            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
            <div>{2} کد تایید</div>
";
        }
        string[] advArray = { "36", "37", "44", "45" };
        if (Array.IndexOf(advArray, drpType.SelectedValue) > -1)
        {
            dvSmsReplaceVal.InnerHtml = @"
<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>
<div>{2} به جای نام کاربر</div>
<div>{4} کد پیگیری</div> 
<div>{6} قیمت</div>";
        }
        string[] arraystring = { "23", "24", "25", "26", "27" };
        if (Array.IndexOf(arraystring, drpType.SelectedValue) > -1)
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره فاکتور</div>
           <div>{3} به جای شناسه پرداخت</div> 
           <div>{4} به جای کد رهگیری بانک</div>
           <div>{5} به جای قیمت</div>
           <div>{6} به جای مدت زمان تحویل</div>";
        }

        string[] Shop = { "17", "20" };
        if (Array.IndexOf(Shop, drpType.SelectedValue) > -1)
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{0}ادرس سایت</div>
<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>
 <div>{4} کد پیگیری</div>              
<div>{5} کدتخفیف</div>
               <div>{6} قیمت</div>   ";

        }

        if (drpType.SelectedValue == "63" || drpType.SelectedValue == "64") //مکان های تفریحی و باغ بانوان
        {
            dvSmsReplaceVal.InnerHtml = @"
            <div>{0} به جای آدرس سایت</div>
            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
            <div>{2} نام خریدار</div>
            <div>{3} عنوان مکان</div>
            <div>{4} کد رهگیری</div>


";
        }
        if (drpType.SelectedValue == "68")
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای کد رهگیری</div>
           ";
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsInfo" });
        drpType.DataSource = dt;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
        drpType.SelectedValue = "21";
    }

    public void BindData(int Id,short Type)   
    {
        DataTable Dt_Info = SmsInfo.SelectRow(Id, Type);

        if (Dt_Info.Rows.Count > 0)
        {
            drpType.SelectedValue = Function.GetNullString(Dt_Info.Rows[0]["Type"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Info.Rows[0]["IsShow"]);
            txtTitle.Text = Function.GetNullString(Dt_Info.Rows[0]["Title"]);
            txtContent.Text = Function.GetNullString(Dt_Info.Rows[0]["MainContent"]);
        }
        else
        {
            if (drpType.SelectedValue != "21")
            {
                txtTitle.Text = drpType.SelectedItem.Text;
                txtContent.Text = "";
            }
            else
            {
                txtTitle.Text = "" ;
                txtContent.Text = "" ;
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = SmsInfo.InsertRow(txtTitle.Text, ChbIsShow.Checked, Convert.ToInt32(Session["Admin"]), DateTime.Now, Convert.ToInt16(drpType.SelectedValue), txtContent.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsEmail", false });

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }

    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {        
        if(drpType.SelectedValue != "21")
            BindData(Convert.ToInt16(drpType.SelectedValue),2);
    }
}