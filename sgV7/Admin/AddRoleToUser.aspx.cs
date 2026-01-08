using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_AddRoleToUser : System.Web.UI.Page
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
            BindDropDown();
            Panel1.GroupingText ="  مدیریت نقش های کاربری " +GetUserName();
            if (Request.QueryString["Id"] != "")
               Bindgrid();
            
        }
    }
    public void BindDropDown()
    {
        DataTable dt = null;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            dt = Roles.SelectAll(null, null, new object[] { "UserId", Function.GetNullString(Request.QueryString["IdParent"]) });
        else
            dt = Roles.SelectAll(null, null);

       ddlRole.DataSource = dt;
        ddlRole.DataTextField = "RoleName";
        ddlRole.DataValueField = "RoleId";
        ddlRole.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdRole_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRole.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdRole_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdRole.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdRole.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                   
                    Role_User.DeleteRow(Convert.ToInt32(grdRole.DataKeys[i].Values[0]), Convert.ToInt32(grdRole.DataKeys[i].Values[1]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

             
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Role_User.DeleteRow(Convert.ToInt32(grdRole.DataKeys[row.RowIndex].Values[0]), Convert.ToInt32(grdRole.DataKeys[row.RowIndex].Values[1]));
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdRole.PageSize = e.CurrentPageSize;
        grdRole.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Role_User.GetCount(new object[] { "UserId", Function.GetNullString(Request.QueryString["Id"]), "RoleName", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdRole.PageIndex == 0 ? 1 : grdRole.PageIndex) * grdRole.PageSize) - grdRole.PageSize;
        int End = ((grdRole.PageIndex == 0 ? 1 : grdRole.PageIndex) * grdRole.PageSize);
        int Pages = totalPages % grdRole.PageSize == 0 ? totalPages / grdRole.PageSize : totalPages / grdRole.PageSize + 1;
        custPager.TotalPages = Pages;
        grdRole.DataSource = Role_User.SelectAll(Start + 1, End, new object[] { "UserId", Function.GetNullString(Request.QueryString["Id"]), "RoleName", Function.GetNullString(txtTitle.Text) });
        grdRole.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

     //   UpdatePanel.Update();
    }
    public string GetUserName()
    {
        DataTable Dt_UserInfo = Portal.User.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        return Function.GetNullString(Dt_UserInfo.Rows[0]["UserName"]);
    }
    protected void btnInsRole_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Role_User.InsertRow(Convert.ToInt32(Request.QueryString["Id"]),Convert.ToInt32(ddlRole.SelectedValue), new object[] { });

         string Message = "عملیات ثبت  با موفقیت انجام شد";
            if (Dr_Save != null)
            {
                if (!Convert.ToBoolean(Dr_Save[0]))
                    Message = "خطا : عملیات ثبت انجام نشد";
                else
                   Bindgrid();
            }
            else
                Message = "خطا : عملیات ثبت انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
    }
}