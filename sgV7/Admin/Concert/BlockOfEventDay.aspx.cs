using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_BlockOfEventDayaspx : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");
          
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }

        btnBack.PostBackUrl = "~/Admin/Concert/EventDayManage.aspx?EventId=" + Request.QueryString["EventId"] ;
      
        if (!IsPostBack)
        {
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 88))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 88);
            //        ViewState.Add("Permission", dtpermisson);
            //        if (!Check(3))
            //            Response.Redirect("NoAccess.aspx");
            //    }
            //}

            BindGridBlock();
        }
    }
    public void BindGridBlock()
    {
        string EventDayId = "";
        EventDayId = Request.QueryString["Id"];
        DataTable dt = Block.GetBlokForEventDay(Int32.Parse(EventDayId),false);
        grvSelectBlock.DataSource = dt;
        grvSelectBlock.DataBind();
        pnlShowBlock.GroupingText = "جایگاه های مورد استفاده در  " + dt.Rows[0]["EventDayName"].ToString();
    }
    protected void grvSelectBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "PriceManage")
        {
             //int allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]) });
             //if (allow > 0)
             //{
                 string[] info = e.CommandArgument.ToString().Split('~');
                 ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddParamNew('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", info[0], "EventDaySetPrice.aspx", info[2] , info[3] , info[4] ,info[5],info[1]), true);
             //}
             //else
             //{

             //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان قیمت گذاری و بلاک کردن صندلی ها برای برنامه فوق به دلیل شروع زمان بلیت فروشی وجود ندارد "), true);
             //}


        }
        else if (e.CommandName == "ShowInList")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int edbId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            EventDayBlock.updateStatusBlock(edbId, showInList);
            BindGridBlock();
        }
    }
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }
    protected string FindShowButtonText(object ShowInList)
    {
        string txt = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            txt = "فعال";
        }
        else
        {
            txt = "غیر فعال";
        }
        return txt;
    }
}