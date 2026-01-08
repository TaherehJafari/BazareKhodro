using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class SenfListProduct : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["UserId"] == null)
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
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable Dt_Category = Portal.Category.SelectField();
            drpCategory.DataSource = Dt_Category;
            drpCategory.DataTextField = "Title";
            drpCategory.DataValueField = "Id";
            drpCategory.DataBind();
            drpCategory.Items.Insert(0, new ListItem("انتخاب کنید", "-1"));

            BindGrid();
        }
    }
    private void BindGrid(bool Paging = true)
    {
        HiddenField hfPageIndex = (HiddenField)grdSenfProduct.NamingContainer.FindControl("hfPageIndex");
        int totalPages = Product.GetCount(new object[] { "InsertedUserId", Session["UserId"], "CheckAccess", 0, "Status", drpStatus.SelectedItem.Value, "Title", txtTitle.Text, "CategoryId", drpCategory.SelectedItem.Value });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdSenfProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdSenfProduct.PageIndex == 0 ? 1 : grdSenfProduct.PageIndex) * grdSenfProduct.PageSize) - grdSenfProduct.PageSize;
        int End = ((grdSenfProduct.PageIndex == 0 ? 1 : grdSenfProduct.PageIndex) * grdSenfProduct.PageSize);
        int Pages = totalPages % grdSenfProduct.PageSize == 0 ? totalPages / grdSenfProduct.PageSize : totalPages / grdSenfProduct.PageSize + 1;

        DataTable dtPro = Product.SelectAll(-1, Start + 1, End, new object[] {  "InsertedUserId", Session["UserId"], "CheckAccess", 0, "Status", drpStatus.SelectedItem.Value, "Title", txtTitle.Text, "CategoryId", drpCategory.SelectedItem.Value });
        grdSenfProduct.DataSource = dtPro;
        grdSenfProduct.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindGrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        HiddenField hfPageIndex = (HiddenField)grdSenfProduct.NamingContainer.FindControl("hfPageIndex");
        grdSenfProduct.PageSize = e.CurrentPageSize;
        grdSenfProduct.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdSenfProduct.PageIndex.ToString();
        BindGrid();
    }

    protected void grdSenfProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        int Id = Convert.ToInt32(e.CommandArgument.ToString());

        if (e.CommandName == "EditRow")
        {
            Response.Redirect("SenfNewProduct.aspx?ProId=" + Id);
        }
        else if (e.CommandName == "CancelRow")
        {
            DataRow dr = SenfProducerProduct.SetActive(Id, false);
            if (dr != null)
            {
                if (!Convert.ToBoolean(dr["Valid"]))
                    Message = dr["Msg"].ToString();
                else
                    Message = "شما از لیست تامین کنندگان کالا خارج شدید";
            }
            else
                Message = "خطا : غیرفعال کردن تامین کنندگی کالا انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            BindGrid();
        }
        else if (e.CommandName == "ActiveRow")
        {
            DataRow dr = SenfProducerProduct.SetActive(Id, true);
            if (dr != null)
            {
                if (!Convert.ToBoolean(dr["Valid"]))
                    Message = dr["Msg"].ToString();
                else
                    Message = "شما به لیست تامین کنندگان کالا اضافه شدید";
            }
            else
                Message = "خطا : فعال کردن تامین کنندگی کالا انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            BindGrid();
        }
        else if (e.CommandName == "RefreshRow")
        {
            bool isChanged = SenfProducerProduct.Refresh(Convert.ToInt32(Id));
            if (isChanged)
            {
                BindGrid();
                Message = "بروزرسانی با موفقیت انجام شد";
            }
            else
                Message = "بروزرسانی محصول با خطا مواجه شد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
}