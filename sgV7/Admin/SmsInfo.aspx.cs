using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SmsInfo : System.Web.UI.Page
{ 
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    public void bindType()
    {       
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsInfo" });
        drpType.DataSource = dtPosition;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
        drpType.Items.Insert(0,new ListItem("انتخاب کنید",""));
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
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
                    btnAdd.Visible = Check(3); ;
                }
            }
            bindType();
            Bindgrid(false);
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSmsInfo.PageSize = e.CurrentPageSize;
        grdSmsInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SmsInfo.GetCount(new object[] { "Type", Function.GetNullString(drpType.SelectedValue) ,"IsEmail",false});

        int Start = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize) - grdSmsInfo.PageSize;
        int End = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize);
        int Pages = totalPages % grdSmsInfo.PageSize == 0 ? totalPages / grdSmsInfo.PageSize : totalPages / grdSmsInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSmsInfo.DataSource = SmsInfo.SelectAll(Start + 1, End, new object[] { "Type", Function.GetNullString(drpType.SelectedValue), "IsEmail", false });
        grdSmsInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
       drpType.SelectedValue = "";       
       Bindgrid();
    }
    protected void grdSmsInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSmsInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdSmsInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {        
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSmsInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSmsInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SmsInfo.DeleteRow(Convert.ToInt32(grdSmsInfo.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenSms('{0}')", e.CommandArgument), true);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = SmsInfo.DeleteRow(Convert.ToInt32(grdSmsInfo.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
   
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
         Bindgrid();
    }
  
    protected void grdSmsInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lb = (Label)e.Row.FindControl("lblMainContent");
            string text = StripHTML(lb.Text);
            if (text.Length > 20)
            {
                text = (StripHTML(lb.Text)).ToString().Substring(0, 20);
                lb.Text = text + " .... ";
            }
            else
                lb.Text = text;

        }
    }

    public static string StripHTML(string HTMLText)
    {
        Regex reg = new Regex("<[^>]+>", RegexOptions.IgnoreCase);
        return reg.Replace(HTMLText, "");
    }
  
}

