using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_ListOrder : System.Web.UI.Page
{
    //---------------------------لیست سفارشات عمومی و امکان تغییر وضعیت و  دانلود سفارش توسط مدیر وجود دارد---------------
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
            drpBind();
            Bindgrid(false);
            
        }

    }
    public void drpBind()
    {

        //---------------------------------Method---------------------------------
        DataTable dtorderCart = Portal.OrderCart.SelectAll(null, null, new object[] { });
        drpOrderType.DataSource = dtorderCart;
        drpOrderType.DataTextField = "CartType";
        drpOrderType.DataValueField = "Id";
        drpOrderType.DataBind();
        drpOrderType.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------------status---------------

        DataTable dtStatus = Portal.TbPublic.SelectAllValue(null, null, new object[] { "KeyWord", "OrderStatus" });
        drpStatus.DataSource = dtStatus;
        drpStatus.DataTextField = "Name";
        drpStatus.DataValueField = "Value";
        drpStatus.DataBind();
        drpStatus.Items.Insert(0, new ListItem("انتخاب کنید", "0")); 
        drpStatus.SelectedValue = "0";
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdOrder.PageSize = e.CurrentPageSize;
        grdOrder.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Order.GetCount(new object[] { "Code", txtCode.Text == "" ? null : txtCode.Text, "TitleOrder", txtOrderTitle.Text == "" ? null : txtOrderTitle.Text, "CartId", drpOrderType.SelectedValue == "0" ? null : drpOrderType.SelectedValue, "OrderType",1, "Status", drpStatus.SelectedValue == "0" ? null : drpStatus.SelectedValue });

        int Start = ((grdOrder.PageIndex == 0 ? 1 : grdOrder.PageIndex) * grdOrder.PageSize) - grdOrder.PageSize;
        int End = ((grdOrder.PageIndex == 0 ? 1 : grdOrder.PageIndex) * grdOrder.PageSize);
        int Pages = totalPages % grdOrder.PageSize == 0 ? totalPages / grdOrder.PageSize : totalPages / grdOrder.PageSize + 1;
        custPager.TotalPages = Pages;
        grdOrder.DataSource = Order.SelectAll(Start + 1, End, new object[] { "Code", txtCode.Text == "" ? null : txtCode.Text, "TitleOrder", txtOrderTitle.Text == "" ? null : txtOrderTitle.Text, "CartId", drpOrderType.SelectedValue == "0" ? null : drpOrderType.SelectedValue, "OrderType", 1, "Status", drpStatus.SelectedValue == "0" ? null : drpStatus.SelectedValue });
        grdOrder.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        // UpdatePanel1.Update();
    }
    protected void grdOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOrder.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }


    #region Opretion
    protected void grdOrderCart_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOrder.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOrder.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    OrderCart.DeleteRow(Convert.ToInt32(grdOrder.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "ShowRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "OrderDetailPublic.aspx"), true);
        }

      
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = OrderCart.DeleteRow(Convert.ToInt32(grdOrder.DataKeys[row.RowIndex].Values[0]));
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