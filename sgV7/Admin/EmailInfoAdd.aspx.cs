using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_EmailInfoAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }

        if (!IsPostBack)
        {
            txtContent.SettingsHtmlEditing.AllowFormElements = true;
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "EmailReplaceVal" });
            if (dtSmsSeting.Rows.Count>0)
            dvSmsReplaceVal.InnerHtml = dtSmsSeting.Rows[0]["Description"].ToString();

            PageLoad();
            if (Request.QueryString["Id"] != "")
            {
                if (!bool.Parse(Session["IsSysAdmin"].ToString()))
                {
                    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 28))
                        Response.Redirect("NoAccess.aspx");
                    else
                    {
                        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 28);
                        ViewState.Add("Permission", dtpermisson);
                        if (!Check(3))
                            Response.Redirect("NoAccess.aspx");
                    }
                }
                BindData(Convert.ToInt32(Request.QueryString["Id"]), 1);
                drpType.Enabled = false;
            }
        }

        string[] arraystring = { "2", "3", "4","6","7" };
        if ((Array.IndexOf(arraystring, drpType.SelectedValue) > -1) && (Int32.Parse(drpType.SelectedValue) < 6))
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره فاکتور</div>
           <div>{3} به جای شناسه پرداخت</div> 
           <div>{4} به جای کد رهگیری بانک</div>
           <div>{5} به جای قیمت</div>
           <div>{6} به جای تاریخ تحویل</div>";
        }
        else if ( (Int32.Parse(drpType.SelectedValue) ==6))
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره فاکتور</div>
            <div>{3} به جای نام خریدار</div>
            <div>{4} به جای قیمت</div>
            <div>{5} به جای آدرس ایمیل</div>
            <div>{6} به جای عنوان برنامه</div>
            <div>{7} تعداد</div>
            <div>{8} تاریخ برنامه</div>
            ";
        }
        else if ( (Int32.Parse(drpType.SelectedValue) == 7))
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کالا</div>
            <div>{3} به جای نام خریدار</div>
            <div>{4} به جای قیمت</div>
            ";
        }
        else 
        {
            dvSmsReplaceVal.InnerHtml = @"<div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای شماره فاکتور</div>
            ";
        }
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
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "EmailInfo" });
        drpType.DataSource = dt;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
       // DivType.Visible = false;
    }
    public void BindData(int Id, short Type)
    {
        DataTable Dt_Info = SmsInfo.SelectRow(Id, Type);

        if (Dt_Info.Rows.Count > 0)
        {
            drpType.SelectedValue = Function.GetNullString(Dt_Info.Rows[0]["Type"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Info.Rows[0]["IsShow"]);
            txtTitle.Text = Function.GetNullString(Dt_Info.Rows[0]["Title"]);
            txtContent.Html = Function.GetNullString(Dt_Info.Rows[0]["MainContent"]);
        }
        else
        {
            txtTitle.Text = "";
            txtContent.Html = "";          
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = SmsInfo.InsertRow(txtTitle.Text, ChbIsShow.Checked, Convert.ToInt32(Session["Admin"]), DateTime.Now, Convert.ToInt16(drpType.SelectedValue), 
                txtContent.Html, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) , "IsEmail" , true });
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
        if (drpType.SelectedValue != "1")
            BindData(Convert.ToInt16(drpType.SelectedValue), 2);
    }   
}