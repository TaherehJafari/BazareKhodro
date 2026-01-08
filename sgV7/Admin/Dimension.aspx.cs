using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Dimension : System.Web.UI.Page
{
    //------------------------------------لیست ابعاد سفارشات---------------------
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

        hfCartId.Value = Request["Id"];
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdDimension.PageSize = e.CurrentPageSize;
        grdDimension.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Portal.OrderDimension.GetCount(new object[] { "Dimensions", Function.GetNullString(txtDimension.Text), "Price", Function.GetNullString(txtPrice.Text), "DateDelivery", Function.GetNullString(txtTime.Text), "CartId", Function.GetNullString(Request.QueryString["Id"]) });

        int Start = ((grdDimension.PageIndex == 0 ? 1 : grdDimension.PageIndex) * grdDimension.PageSize) - grdDimension.PageSize;
        int End = ((grdDimension.PageIndex == 0 ? 1 : grdDimension.PageIndex) * grdDimension.PageSize);
        int Pages = totalPages % grdDimension.PageSize == 0 ? totalPages / grdDimension.PageSize : totalPages / grdDimension.PageSize + 1;
        custPager.TotalPages = Pages;
        grdDimension.DataSource = Portal.OrderDimension.SelectAll(Start + 1, End, new object[] { "Dimensions", Function.GetNullString(txtDimension.Text), "Price", Function.GetNullString(txtPrice.Text), "DateDelivery", Function.GetNullString(txtTime.Text), "CartId", Function.GetNullString(Request.QueryString["Id"]) });
        grdDimension.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtDimension.Text = "";
        txtPrice.Text = "";
        txtTime.Text = "";
      
        Bindgrid();
    }
    protected void grdDimension_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDimension.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdDimension_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdDimension.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdDimension.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Portal.OrderDimension.DeleteRow(Convert.ToInt32(grdDimension.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDimension('{0}')", e.CommandArgument), true);//Request.QueryString["Id"]
        }
       
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Portal.OrderDimension.DeleteRow(Convert.ToInt32(grdDimension.DataKeys[row.RowIndex].Values[0]));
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
}