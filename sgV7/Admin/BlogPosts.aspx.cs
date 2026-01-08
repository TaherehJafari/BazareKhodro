using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
public partial class Admin_BlogPostsAdd : System.Web.UI.Page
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
    public void bindPosition()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PostPosition"});
        rdPostPosition.DataSource = dtPosition;
        rdPostPosition.DataTextField = "Name";
        rdPostPosition.DataValueField = "Value";
        rdPostPosition.DataBind();
        rdPostPosition.SelectedIndex = 0;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 10))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 10);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
                         
            bindPosition();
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
        grdBlogPosts.PageSize = e.CurrentPageSize;
        grdBlogPosts.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging=true)
    {
        int totalPages = BlogPosts.GetCount(new object[] { "PositionId", Function.GetNullString(rdPostPosition.SelectedValue), "Title", Function.GetNullString(txtTitle.Text), "BlogPostCategoryId", Request.QueryString["Id"] });

        int Start = ((grdBlogPosts.PageIndex == 0 ? 1 : grdBlogPosts.PageIndex) * grdBlogPosts.PageSize) - grdBlogPosts.PageSize;
        int End = ((grdBlogPosts.PageIndex == 0 ? 1 : grdBlogPosts.PageIndex) * grdBlogPosts.PageSize);
        int Pages = totalPages % grdBlogPosts.PageSize == 0 ? totalPages / grdBlogPosts.PageSize : totalPages / grdBlogPosts.PageSize + 1;
        custPager.TotalPages = Pages;
        grdBlogPosts.DataSource = BlogPosts.SelectAll(Start + 1, End, new object[] { "PositionId", Function.GetNullString(rdPostPosition.SelectedValue), "Title", Function.GetNullString(txtTitle.Text), "BlogPostCategoryId", Request.QueryString["Id"] });
        grdBlogPosts.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdBlogPosts_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBlogPosts.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdBlogPosts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.BlogPosts.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }
        if (e.CommandName == "Comment")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("Comment.aspx?Id=" + grdBlogPosts.DataKeys[row.RowIndex].Values[0] + "&Type="+ (Int16)Portal.EnumHelper.EnumTableType.BlogPost);
            Response.End();
        }
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBlogPosts.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBlogPosts.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    BlogPosts.DeleteRow(Convert.ToInt32(grdBlogPosts.DataKeys[i].Values[0]));
                    Portal.Keyword.DeleteRow(Convert.ToInt32(grdBlogPosts.DataKeys[i].Values[0]), (Int16)Portal.EnumHelper.EnumTableType.BlogPost);
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "BlogPostsAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = BlogPosts.DeleteRow(Convert.ToInt32(grdBlogPosts.DataKeys[row.RowIndex].Values[0]));
            Portal.Keyword.DeleteRow(Convert.ToInt32(grdBlogPosts.DataKeys[row.RowIndex].Values[0]), (Int16)Portal.EnumHelper.EnumTableType.BlogPost);
            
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
    protected void rdPostPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
}