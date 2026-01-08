using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ProductQueue : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 131))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 131);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            try
            {
                DataTable dtCategory = Category.SelectAll(null, null);
                drpCategory.DataSource = dtCategory;
                drpCategory.TextField = "Title";
                drpCategory.ValueField = "Id";
                drpCategory.DataBind();
            }
            catch { }

            BindGrid();
        }
    }
    protected bool Check(int ButtonId, int CategoryID, int? CreateBY = null)
    {
        if (ButtonId == 81)
        {
            if (CreateBY == Int32.Parse(Session["Admin"].ToString()))
                return false;
        }
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;

        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString() && ((Int32)x["CategoryId"]).ToString() == CategoryID.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        drpCategory.SelectedIndex = -1;
        BindGrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        HiddenField hfPageIndex = (HiddenField)grdProduct.NamingContainer.FindControl("hfPageIndex");

        grdProduct.PageSize = e.CurrentPageSize;
        grdProduct.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdProduct.PageIndex.ToString();
        BindGrid();
    }
    protected void chbSpecial_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdProduct = (GridView)checkbox.Parent.Parent.NamingContainer;
        HiddenField hfProductId = (HiddenField)row.FindControl("hfProductId");

        int ProductId = Convert.ToInt32(hfProductId.Value);
        DataRow dr = Product.UpdateStatus(ProductId, checkbox.Checked, 4, new object[] { });
    }
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int CategoriesId = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]);
        int Id = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]);
        
        if (e.CommandName == "Comment")
        {
            Response.Redirect("Comment.aspx?Id=" + Id + "&Type=" + (Int16)Portal.EnumHelper.EnumTableType.Product);
            Response.End();
        }
        else if (e.CommandName == "EditRow")
        {
            //ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + grdProduct.PageSize + "-" + ddl.SelectedItem.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}')", Id, CategoriesId, "ProductAdd"), true);
        }
        else if (e.CommandName == "CopyProduct")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}', '{3}')", Id, CategoriesId, "AdvertiseCheck", "Copy"), true);
        }
        else if (e.CommandName == "RelRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}')", Id, CategoriesId, "RelatedProducts"), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = Product.DeleteRow(Convert.ToInt32(Id));
            string Message = "";

            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                    Portal.Keyword.DeleteRow(Convert.ToInt32(Id), (Int16)EnumHelper.EnumTableType.Product);
                }
                Message = Dr_Delete[1].ToString();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }

        BindGrid();
    }
    public void BindGrid(bool Paging = true)
    {
        int? category = null;
        if (drpCategory.SelectedItem != null)
            category = Convert.ToInt32(drpCategory.SelectedItem.Value);
        HiddenField hfPageIndex = (HiddenField)grdProduct.NamingContainer.FindControl("hfPageIndex");
        int totalPages = Product.GetCount(new object[] { "UserId", Session["Admin"], "Status", drpStatus.SelectedItem.Value, "Title", Function.GetNullString(txtTitle.Text), "CategoryId", category, "UserName", txtUserName.Text });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

        DataTable dt = Product.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "Status", drpStatus.SelectedItem.Value, "CategoryId", category, "UserName", txtUserName.Text });
        grdProduct.DataSource = dt;
        grdProduct.DataBind();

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
}