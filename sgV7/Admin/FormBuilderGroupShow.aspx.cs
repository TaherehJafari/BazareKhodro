using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderGroupShow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PageDrop();
            Bindgrid(false);
            if (Request.QueryString["FieldId"] != null)
                dvFields.Visible = true;
        }
    }

    public void PageDrop()
    {
        drpFileds.DataSource = FormBuilderFields.SelectAllDetailValues(Convert.ToInt32(Request.QueryString["Id"]));
        drpFileds.DataTextField = "Title";
        drpFileds.DataValueField = "Id";
        drpFileds.DataBind();
        drpFileds.SelectedIndex = 0;
    }

    protected void btnAddValue_Click(object sender, EventArgs e)
    {
        FormBuilderFields.GroupSHowStatus_Save(chShowStatus.Checked, Convert.ToInt32((Request.QueryString["Id"])), Function.GetIntegerValue(hfId.Value), (drpFileds.Visible) ? drpFileds.SelectedValue : null);
        Bindgrid(false);

        hfId.Value = "";
    }
    protected void imgBtnDelete_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["Id"]))
        {
            ImageButton btn = (ImageButton)sender;
            string delId = btn.CommandArgument;
            // RepeaterItem ritem = (RepeaterItem)btn.NamingContainer;
            FormBuilderFields.GroupStatus_delete(Convert.ToInt32(delId));
            // pageload(Convert.ToInt32((Request.QueryString["Id"])));
            Bindgrid(false);
        }
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = FormBuilderFields.GroupStatus_GetCount(Convert.ToInt32((Request.QueryString["Id"])), new object[] { });

        int Start = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize) - grdValue.PageSize;
        int End = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize);
        int Pages = totalPages % grdValue.PageSize == 0 ? totalPages / grdValue.PageSize : totalPages / grdValue.PageSize + 1;
        custPager.TotalPages = Pages;
        grdValue.DataSource = FormBuilderFields.GroupStatus_SelectAll(Start + 1, End, Convert.ToInt32((Request.QueryString["Id"])), new object[] { });
        grdValue.DataBind();

        if (Request.QueryString["FieldId"] == null)
            grdValue.Columns[2].Visible = false;
        //  if (Paging)
        //  {
        //   // Pager p = (Pager)Pg.FindControl("custPager");
        //     p.BindPaging(Pages);
        //}
        UpdatePanel.Update();
    }

    protected void grdValue_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdValue.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdValue.PageSize = e.CurrentPageSize;
        grdValue.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    #region Opretion

    protected void grdValue_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = FormBuilderFields.GroupStatus_delete(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]));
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
        //if (e.CommandName == "1" || e.CommandName == "0")
        //{
        //    GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
        //    FormBuilderFields.UpdateNumber(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]), Convert.ToInt16(e.CommandName), Convert.ToInt32((Request.QueryString["Id"])));
        //    Bindgrid();
        //}

        if (e.CommandName == "EditRow")
        {
            DataTable dt = FormBuilderFields.SelectGroupStatus(Convert.ToInt32(e.CommandArgument));
            chShowStatus.Checked = Convert.ToBoolean(dt.Rows[0]["ValueName"].ToString());

            if (Request.QueryString["FieldId"] != null)
                drpFileds.SelectedValue = dt.Rows[0]["DependenceId"].ToString();

            hfId.Value = e.CommandArgument.ToString();
        }
    }
    #endregion
}