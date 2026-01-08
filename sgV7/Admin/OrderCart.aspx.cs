using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_OrderCart : System.Web.UI.Page
{
    //------------------------------برای همه ی سفارش اطلاعات مخصوصی مثل تعریف فرم یا کارت،ابعاد،سرویس های خدماتی نیاز است که توسط دکمه های موجود در این صفحه این امکان فراهم می شود---------------------------- 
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
        grdOrderCart.PageSize = e.CurrentPageSize;
        grdOrderCart.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = OrderCart.GetCount(new object[] { });

        int Start = ((grdOrderCart.PageIndex == 0 ? 1 : grdOrderCart.PageIndex) * grdOrderCart.PageSize) - grdOrderCart.PageSize;
        int End = ((grdOrderCart.PageIndex == 0 ? 1 : grdOrderCart.PageIndex) * grdOrderCart.PageSize);
        int Pages = totalPages % grdOrderCart.PageSize == 0 ? totalPages / grdOrderCart.PageSize : totalPages / grdOrderCart.PageSize + 1;
        custPager.TotalPages = Pages;

        grdOrderCart.DataSource = OrderCart.SelectAll(Start + 1, End, new object[] {});
        grdOrderCart.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }



    protected void btnback_Click(object sender, ImageClickEventArgs e)
    {
        if (Convert.ToInt16(Request.QueryString["Type"]) == 1)
        {
            Response.Redirect("News.aspx");
            Response.End();
        }

        if (Convert.ToInt16(Request.QueryString["Type"]) == 2)
        {
            Response.Redirect("BlogPosts.aspx");
            Response.End();
        }
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdOrderCart_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOrderCart.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdOrderCart_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOrderCart.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOrderCart.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    OrderCart.DeleteRow(Convert.ToInt32(grdOrderCart.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "DimensionsRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("Dimension.aspx?Id="+grdOrderCart.DataKeys[row.RowIndex].Values[0] );
           // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "DimensionsAdd.aspx"), true);
        }
        
            if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "CartAdd.aspx"), true);
     
        }
        if (e.CommandName == "ServiceRow")
        {
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ServiceAdd.aspx"), true);
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("Service.aspx?Id=" + grdOrderCart.DataKeys[row.RowIndex].Values[0]);
        }


        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = OrderCart.DeleteRow(Convert.ToInt32(grdOrderCart.DataKeys[row.RowIndex].Values[0]));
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

}