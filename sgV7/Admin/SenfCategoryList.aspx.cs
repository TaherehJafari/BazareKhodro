using System;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfCategoryList : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            Bindgrid();
        }
    }

    protected void grdSenfList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSenfList.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    private void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfCategory.GetCount();

        int Start = ((grdSenfList.PageIndex == 0 ? 1 : grdSenfList.PageIndex) * grdSenfList.PageSize) - grdSenfList.PageSize;
        int End = ((grdSenfList.PageIndex == 0 ? 1 : grdSenfList.PageIndex) * grdSenfList.PageSize);
        int Pages = totalPages % grdSenfList.PageSize == 0 ? totalPages / grdSenfList.PageSize : totalPages / grdSenfList.PageSize +1;
        custPager.TotalPages = Pages;

        grdSenfList.DataSource = SenfCategory.SelectAll(Start, End);
        grdSenfList.DataBind(); ;
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
        UpdatePanel1.Update();
    }

    protected void grdSenfList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSenfList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSenfList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfCategory.DeleteRow(Convert.ToInt32(grdSenfList.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = SenfCategory.DeleteRow(Convert.ToInt32(grdSenfList.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}')", e.CommandArgument, "SenfSettingAdd.aspx"), true);
        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSenfList.PageSize = e.CurrentPageSize;
        grdSenfList.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
    }
    protected void btnAddToList_Click(object sender, EventArgs e)
    {
        DataRow dr = SenfCategory.InsertRow(Convert.ToInt32(txtSubGroupId.Text));
        try
        {
            if (Convert.ToBoolean(dr["Valid"]))
                Bindgrid();
            else
            {
                string strScript = "ShowMsg('" + dr["Msg"].ToString() + "')";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "msgShow", strScript, true);
            }
        }catch(Exception ex)
        {
            string strScript = "ShowMsg('کد مورد نظر یافت نشد')";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "msgShow", strScript, true);
        }
    }

    protected void grdSenfList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");

            hf.Text = ((Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") || 
                Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("https://")) ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/SenfGroupInfo.aspx?SId=" + 
                grdSenfList.DataKeys[e.Row.RowIndex].Values[0]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/SenfGroupInfo.aspx?SId=" + 
                grdSenfList.DataKeys[e.Row.RowIndex].Values[0])).ToString().TrimEnd().TrimStart();
            hf.NavigateUrl = hf.Text;
        }
    }
}