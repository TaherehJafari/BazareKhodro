using Portal;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_AddCategoryAccessToUser : System.Web.UI.Page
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
            Panel1.GroupingText = "  مدیریت گروه محصولات کاربر " + GetUserName();
            BindButtonAccess();
            hfMode.Value = "0";
            if (Request.QueryString["Id"] != "")
                Bindgrid();
        }
        if (Request.Form["__EVENTTARGET"] == "ddlCategory")
            hfMode.Value = "0";
    }

    private void BindButtonAccess()
    {
        dListButtonIds.DataSource = Category_User.GetButtonList(Convert.ToInt32(Session["Admin"]), Convert.ToInt32(ddlCategory.SelectedItem.Value), "/Admin/Products.aspx");
        dListButtonIds.DataBind();
    }
    public void BindDropDown()
    {
        DataTable dt = Category.SelectAllCategoryOfProduct(null, null, new object[] { "UserId", Session["Admin"], "Childcount", 0 });
        ddlCategory.DataSource = dt;
        ddlCategory.DataTextField = "CategoryTitle";
        ddlCategory.DataValueField = "Id";
        ddlCategory.DataBind();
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
    protected void grdCategory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCategory.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdCategory.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdCategory.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Category_User.DeleteRow(Convert.ToInt32(grdCategory.DataKeys[i].Values[0]), Convert.ToInt32(Request.QueryString["Id"].ToString()));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Category_User.DeleteRow(Convert.ToInt32(grdCategory.DataKeys[row.RowIndex].Values[0]), Convert.ToInt32(Request.QueryString["Id"].ToString()));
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
        grdCategory.PageSize = e.CurrentPageSize;
        grdCategory.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Category_User.GetCount(new object[] { "UserId", Function.GetNullString(Request.QueryString["Id"]), "Title", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdCategory.PageIndex == 0 ? 1 : grdCategory.PageIndex) * grdCategory.PageSize) - grdCategory.PageSize;
        int End = ((grdCategory.PageIndex == 0 ? 1 : grdCategory.PageIndex) * grdCategory.PageSize);
        int Pages = totalPages % grdCategory.PageSize == 0 ? totalPages / grdCategory.PageSize : totalPages / grdCategory.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dtAccess = Category_User.SelectAll(Start + 1, End, new object[] { "UserId", Function.GetNullString(Request.QueryString["Id"]) });
        int colLen = grdCategory.Columns.Count;
        for (int i = 0; i < colLen; i++)
        {
            if (grdCategory.Columns[i].HeaderText != string.Empty)
                grdCategory.Columns.RemoveAt(i);
        }
        if (dtAccess.Rows.Count > 0)
            for (int i = 0; i < dtAccess.Columns.Count; i++)
            {
                TemplateField tf = new TemplateField();
                tf.ItemTemplate = new GridViewLabelTemplate(DataControlRowType.DataRow, dtAccess.Columns[i].ColumnName.Trim(), dtAccess.Columns[i].DataType.Name);
                tf.HeaderTemplate = new GridViewLabelTemplate(DataControlRowType.Header, dtAccess.Columns[i].ColumnName.Trim(), dtAccess.Columns[i].DataType.Name);
                if (dtAccess.Columns[i].ColumnName.ToLower() == "categoryid")
                    tf.Visible = false;
                grdCategory.Columns.Add(tf);
            }
        grdCategory.DataSource = dtAccess;
        grdCategory.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
    }
    public string GetUserName()
    {
        DataTable Dt_UserInfo = Portal.User.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        return Function.GetNullString(Dt_UserInfo.Rows[0]["UserName"]);
    }
    protected void btnInsRole_Click(object sender, EventArgs e)
    {
        if (hfAccessIds.Value.Length > 0)
            hfAccessIds.Value = hfAccessIds.Value.Remove(hfAccessIds.Value.Length - 1, 1);
        DataRow Dr_Save = Category_User.InsertRow(Convert.ToInt32(Request.QueryString["Id"]), Convert.ToInt32(ddlCategory.SelectedValue),
            hfAccessIds.Value,52, Convert.ToBoolean(Convert.ToInt32(hfMode.Value)), new object[] { });

        string Message = "عملیات ثبت با موفقیت انجام شد";
        if (Dr_Save != null)
        {
            if (!Convert.ToBoolean(Dr_Save[0]))
                Message = "خطا : عملیات ثبت انجام نشد" + " " + Dr_Save[1];
            else
                hfMode.Value = "0";
        }
        else
            Message = "خطا : عملیات ثبت انجام نشد";

        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        Bindgrid();
    }
    protected void grdCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //e.Row.Cells[1].Visible = false;
            //e.Row.Cells[2].Visible = false;
            //e.Row.Cells[8].Visible = false;
        }
    }

    protected void grdCategory_RowCreated(object sender, GridViewRowEventArgs e)
    {
        //if(e.Row.RowType==DataControlRowType.Header)
        //{
        //    GridView grdCat = (GridView)sender;
        //    GridViewRow HeaderRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

        //    TableHeaderCell HeaderCell = new TableHeaderCell();
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
        //    HeaderCell.Text = "حذف";
        //    HeaderCell.RowSpan = 1;
        //    HeaderRow.Cells.Add(HeaderCell);

        //    HeaderCell = new TableHeaderCell();
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
        //    HeaderCell.Text = "ردیف";
        //    HeaderCell.RowSpan = 2;
        //    HeaderRow.Cells.Add(HeaderCell);

        //    HeaderCell = new TableHeaderCell();
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
        //    HeaderCell.Text = "عنوان";
        //    HeaderCell.RowSpan = 2;
        //    HeaderRow.Cells.Add(HeaderCell);

        //    HeaderCell = new TableHeaderCell();
        //    HeaderCell.Text = "حق دسترسی به";
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
        //    HeaderCell.ColumnSpan = 5;
        //    HeaderRow.Cells.Add(HeaderCell);

        //    HeaderCell = new TableHeaderCell();
        //    HeaderCell.Text = "";
        //    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
        //    HeaderCell.RowSpan = 2;
        //    HeaderRow.Cells.Add(HeaderCell);

        //    grdCat.Controls[0].Controls.AddAt(0, HeaderRow);
        //}
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindButtonAccess();
    }
}