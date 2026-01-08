using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_UserAmlak : System.Web.UI.Page
{
    //-----------------------لیست اعضا-----------------------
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
    protected void Page_Load(object sender, EventArgs e)
     {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdShopUser.PageSize = e.CurrentPageSize;
        grdShopUser.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = UserRegister.GetCount(new object[] { "Name", Function.GetNullString(txtName.Text), "Family", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Tell", Function.GetNullString(txtTell.Text), "Id", Function.GetNullString(Request.QueryString["Id"]) });

        int Start = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize) - grdShopUser.PageSize;
        int End = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize);
        int Pages = totalPages % grdShopUser.PageSize == 0 ? totalPages / grdShopUser.PageSize : totalPages / grdShopUser.PageSize + 1;
        custPager.TotalPages = Pages;
        grdShopUser.DataSource = UserRegister.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtName.Text), "Family", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Tell", Function.GetNullString(txtTell.Text), "Id", Function.GetNullString(Request.QueryString["Id"]) });
        grdShopUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtName.Text = "";
        txtLastName.Text = "";
        txtUserName.Text = "";
        txtTell.Text = "";
        Bindgrid();
    }
    protected void grdShopUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdShopUser.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdShopUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdShopUser.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdShopUser.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    UserRegister.DeleteRow(Convert.ToInt32(grdShopUser.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "UserAmlakAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = UserRegister.DeleteRow(Convert.ToInt32(grdShopUser.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (Dr_Delete["Valid"].ToString() != "0")
                {
                    if (!Convert.ToBoolean(Dr_Delete[0]))
                        Message = "خطا : برای کاربر اطلاعات ثبت شده شما قادر به حذف کاربر نمی باشیده";
                    else
                        Bindgrid();
                }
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
}