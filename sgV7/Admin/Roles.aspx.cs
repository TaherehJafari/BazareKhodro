using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_Roles : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 56))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 56);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    

                }
            }
            if (Request.QueryString["Id"] == null)
                btnBack.Visible = false;
            Bindgrid(false);
        }
       

    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        if (dtpermisson.Rows.Count > 0)
        {
            IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
            if (query.Any())
            {
                ret = true;
            }

        }
       return ret;
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdRole.PageSize = e.CurrentPageSize;
        grdRole.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Roles.GetCount(new object[] { "RoleName", Function.GetNullString(txtTitle.Text)});

        int Start = ((grdRole.PageIndex == 0 ? 1 : grdRole.PageIndex) * grdRole.PageSize) - grdRole.PageSize;
        int End = ((grdRole.PageIndex == 0 ? 1 : grdRole.PageIndex) * grdRole.PageSize);
        int Pages = totalPages % grdRole.PageSize == 0 ? totalPages / grdRole.PageSize : totalPages / grdRole.PageSize + 1;
        custPager.TotalPages = Pages;
        grdRole.DataSource = Roles.SelectAll(Start + 1, End, new object[] { "RoleName", Function.GetNullString(txtTitle.Text)});
        grdRole.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    
   
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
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
                    Roles.DeleteRow(Convert.ToInt32(grdRole.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

       
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "RoleAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Roles.DeleteRow(Convert.ToInt32(grdRole.DataKeys[row.RowIndex].Values[0]));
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
    protected void grdRole_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRole.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    //protected void grdRole_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if(e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        HiddenField hfTId = e.Row.FindControl("hfThemeId") as HiddenField;
    //        Label lblTName = e.Row.FindControl("lblThemeName") as Label;

    //        lblTName.Text = EnumHelper.GetEnumDescription(typeof(EnumHelper.EnumThemes), ((EnumHelper.EnumThemes)Convert.ToInt16(hfTId.Value)).ToString());
    //    }
    //}
}