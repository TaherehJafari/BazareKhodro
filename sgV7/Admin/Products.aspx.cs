using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Products : System.Web.UI.Page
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
        // ScriptManager.GetCurrent(this.Page).RegisterAsyncPostBackControl(this.btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 52))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectProviderPermission(Int32.Parse(Session["Admin"].ToString()), 52);
                    ViewState.Add("Permission", dtpermisson);
                    //btnAdd.Visible = Check(54);
                    //btnProductShowNumber.Visible = Check(25);
                }
            }
            try
            {
                DataTable Dt_Category = Category.SelectField();
                drpCategory.DataSource = Dt_Category;
                drpCategory.TextField = "Title";
                drpCategory.ValueField = "Id";
                drpCategory.DataBind();

                drpCahngeCategory.DataSource = Dt_Category;
                drpCahngeCategory.TextField = "Title";
                drpCahngeCategory.ValueField = "Id";
                drpCahngeCategory.DataBind();

                //if (Request.QueryString["Id"] != "")
                //    drpCategory.SelectedValue = Request.QueryString["Id"];
            }
            catch { }
            BindgridCategories(false);
            if (Request.UrlReferrer != null && Request.UrlReferrer.ToString() != string.Empty && 
                (Request.UrlReferrer.ToString().Contains("FileUpload.aspx") || 
                 Request.UrlReferrer.ToString().Contains("Image.aspx") || 
                 Request.UrlReferrer.ToString().Contains("Keyword.aspx")))
            {
                hfCInf.Value = Request["cId"] + "-" + Request["cIndex"] + "-" + Request["dIndex"] + "-" + Request["pIndex"];
                //GridView grdProduct = (GridView)rptCategories.Controls[Convert.ToInt32(Request["cIndex"]) - 1].FindControl("grdProduct");
                //HiddenField hfPageIndex = (HiddenField)rptCategories.Controls[Convert.ToInt32(Request["cIndex"]) - 1].FindControl("hfPageIndex");
                //hfPageIndex.Value = Request["pIndex"].ToString();
                btnReload_Click(null, null);
            }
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
    public void BindgridCategories(bool Paging = true)
    {
        DataTable dtCat = Category.SelectAllCategoryOfProduct(null, null, new object[] { "UserId", Session["Admin"], "Childcount", 0, "Id",
            drpCategory.SelectedItem != null ? Function.GetIntegerValue(drpCategory.SelectedItem.Value) : Function.GetIntegerValue(Request.QueryString["Id"]), "Title",
            txtTitle.Text });
        rptCategories.DataSource = dtCat;
        rptCategories.DataBind();
        btnProductShowNumber.PostBackUrl = "~/Admin/product.aspx?Id=" + Function.GetNullString(drpCategory.SelectedItem != null ? drpCategory.SelectedItem.Value : 
            Request.QueryString["Id"]);
        
        UpdatePanel.Update();
    }
    public void BindgridProduct(Pager custPager,HiddenField hfPageIndex, GridView grdProduct, int CategoryId, bool Paging = true, int selectedPageIndex = -1)
    {
        int totalPages = Product.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId",  CategoryId, "UserId", Session["Admin"] });

        if (hfPageIndex!=null)
            if (hfPageIndex.Value!="")
                grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

        DataTable dt = Product.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId",
            CategoryId });
        grdProduct.DataSource = dt;
        grdProduct.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
            if (selectedPageIndex > 0)
            {
                DropDownList ddlPN = custPager.FindControl("ddlPageNumber") as DropDownList;
                ddlPN.SelectedItem.Value = selectedPageIndex.ToString();
                ddlPN.SelectedValue = selectedPageIndex.ToString();
                ddlPN.Items[(selectedPageIndex - 1)].Selected = true;
                //custPager_PageChanged(custPager, null);
            }
        }
        
        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        drpCategory.SelectedIndex = -1;
        BindgridCategories();
    }
    protected void grdProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
      //  grdProduct.PageIndex = e.NewPageIndex;
        BindgridCategories();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        Pager p = (Pager)sender;
       GridView grdProduct = (GridView)p.Parent.NamingContainer.FindControl("grdproduct");
       HiddenField hfPageIndex = (HiddenField)p.Parent.NamingContainer.FindControl("hfPageIndex");
       HiddenField hfCategoryId = (HiddenField)p.Parent.NamingContainer.FindControl("hfCategoryId");
        
        grdProduct.PageSize = e.CurrentPageSize;
        grdProduct.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdProduct.PageIndex.ToString();
        BindgridProduct((Pager)sender, hfPageIndex, grdProduct,Convert.ToInt32(hfCategoryId.Value));
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridCategories();
    }
    protected void btnDeletCategories_Click(object sender, ImageClickEventArgs e)
    {
        string id = ((ImageButton)sender).CommandArgument;
        DataRow Dr_Delete = Category.DeleteRow(Convert.ToInt32(id));
       
        string Message = "";

        if (Dr_Delete != null)
        {
            if (Convert.ToBoolean(Dr_Delete[0]))
            {
                Portal.Keyword.DeleteRow(Convert.ToInt32(id), (Int16)EnumHelper.EnumTableType.Category);

                BindgridCategories();
                Message = " خذف با موفقیت انجام شد";
            }
            else

            Message = Dr_Delete[1].ToString();
        }
        else
            Message = "خطا : حذف انجام نشد";

        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
    }
    protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (Request.QueryString["Id"] != null || txtTitle.Text != "")//اگر جستجویی صورت گرفته یا از صفحه دسته بندی محصول آمده اولین گروه بصورت باز باشد
        {
            //if (e.Item.ItemType == ListItemType.Item && e.Item.ItemType == ListItemType.AlternatingItem)
            //{
                HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
                ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
                ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
                GridView grdProduct = (GridView)e.Item.FindControl("grdProduct");
                HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
                Pager custPager = (Pager)e.Item.FindControl("custPager");

                BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(hfcategoryId.Value));
                imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;

            //}
        }
    }
    
    #region Opretion
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        GridView grdProduct = (GridView)e.Item.FindControl("grdProduct");
        if (e.CommandName == "DesignerPercentageCategoty")
        {
            int CategoryId = Convert.ToInt32(e.CommandArgument.ToString());
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDesignerPercentage('{0}','{1}')", null, CategoryId), true);
        }
        else if (e.CommandName == "AddProduct")
        {
            string strScript = "OpenProduct(0," + e.CommandArgument.ToString().Split('-')[0] + ",0,-1," + e.CommandArgument.ToString().Split('-')[1] + "," + 
                grdProduct.PageSize + ")";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "newPro", strScript, true);
        }
        else if (e.CommandName == "LoadProduct")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            DropDownList ddl = custPager.FindControl("ddlPageSize") as DropDownList;
            grdProduct.PageSize = Convert.ToInt32(ddl.SelectedItem.Value);

            grdProduct.PageIndex = custPager.CurrentPageNumber;
            hfPageIndex.Value = grdProduct.PageIndex.ToString();

            BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(e.CommandArgument));
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
        }
        else if (e.CommandName == "UnLoadProduct")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            imgLoadProduct.Visible = true; imgUnloadProduct.Visible = false; custPager.Visible = false;
            grdProduct.DataSource = null;
            grdProduct.DataBind();
        }
        UpdatePanel.Update();
    }

    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView GridViewProduct = (GridView)sender;
        int CategoriesId = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]);
        int Id = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]);
        HiddenField hfPageIndex = (HiddenField)GridViewProduct.NamingContainer.FindControl("hfPageIndex");
        Pager custPager = (Pager)GridViewProduct.NamingContainer.FindControl("custPager");
        DropDownList ddl = custPager.FindControl("ddlPageNumber") as DropDownList;
        HiddenField hfCIndex = (HiddenField)GridViewProduct.NamingContainer.FindControl("hfCIndex");

        if (e.CommandName == "CustomizeInfoRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}')", Id, CategoriesId, "CustomizeProductInfo"), true);
        }
        if (e.CommandName == "Comment")
        {
            Response.Redirect("Comment.aspx?Id=" + Id + "&Type=" + (Int16)Portal.EnumHelper.EnumTableType.Product);
            //Response.Redirect("ProductComment.aspx?Id=" + grdProduct.DataKeys[row.RowIndex].Values[0]);
            Response.End();
        }
        else if (e.CommandName == "EditRow")
        {
            ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + GridViewProduct.PageSize + "-" + ddl.SelectedItem.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}')", Id, CategoriesId, "ProductAdd"), true);
        }
        else if (e.CommandName == "KeywordAdd")
        {
            Response.Redirect("~/Admin/Keyword.aspx?Id=" + Id + "&Categories=" + CategoriesId + e.CommandArgument.ToString().Split('-')[2] + "&cIndex=" +
                 hfCIndex.Value + "&pIndex=" + hfPageIndex.Value + "&dIndex=" + GridViewProduct.PageSize);
        }
        else if (e.CommandName == "ProImages")
        {
            Response.Redirect("~/Admin/Image.aspx?Product=" + Id + "&Categories=" + CategoriesId + e.CommandArgument.ToString().Split('-')[2] + "&cIndex=" +
                 hfCIndex.Value + "&pIndex=" + hfPageIndex.Value + "&dIndex=" + GridViewProduct.PageSize);
        }
        else if (e.CommandName == "FileDownload")
        {
            Response.Redirect("~/Admin/FileUpload.aspx?Product=" + Id + "&Categories=" + CategoriesId + e.CommandArgument.ToString().Split('-')[2] + "&cIndex=" +
                 hfCIndex.Value + "&pIndex=" + hfPageIndex.Value + "&dIndex=" + GridViewProduct.PageSize);
        }
        else if (e.CommandName == "Attachment")
        {
            Response.Redirect("~/Admin/FileUpload.aspx?Product=" + Id + "&Categories=" + CategoriesId + e.CommandArgument.ToString().Split('-')[2] + "&cIndex=" +
                 hfCIndex.Value + "&pIndex=" + hfPageIndex.Value + "&dIndex=" + GridViewProduct.PageSize);
        }
        else if (e.CommandName == "EditGroup")
        {
            ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + GridViewProduct.PageSize + "-" + ddl.SelectedItem.Value;
            drpCahngeCategory.Value = CategoriesId;
            hfProductId.Value = Id.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "ChangeCategory()", true);
        }
        else if (e.CommandName == "CopyProduct")
        {
            ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + GridViewProduct.PageSize + "-" + ddl.SelectedItem.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}', '{3}')", Id, CategoriesId, "ProductAdd", "Copy"), true);
        }
        else if (e.CommandName == "RelRow")
        {
            ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + GridViewProduct.PageSize + "-" + ddl.SelectedItem.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}','{2}')", Id, CategoriesId, "RelatedProducts"), true);
        }
        else if (e.CommandName == "DesignerPercentage")
        {
            ViewState["ReloadInfo"] = hfCIndex.Value + "-" + CategoriesId.ToString() + "-" + GridViewProduct.PageSize + "-" + ddl.SelectedItem.Value;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDesignerPercentage('{0}','{1}')", Id, CategoriesId), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = Product.DeleteRow(Convert.ToInt32(Id));
            string Message = "";

            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                    Portal.Keyword.DeleteRow(Convert.ToInt32(Id), (Int16)EnumHelper.EnumTableType.Product);

                Message = Dr_Delete[1].ToString();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }

        BindgridProduct(custPager, hfPageIndex, GridViewProduct, CategoriesId);
    }
    #endregion
       
    protected void chbSpecial_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdProduct = (GridView)checkbox.Parent.Parent.NamingContainer;
        Repeater rptCategories = (Repeater)grdProduct.Parent.NamingContainer;
        HiddenField hfCategoryId = (HiddenField)row.FindControl("hfCategoryId");
        HiddenField hfproductId = (HiddenField)row.FindControl("hfproductId");

        int CategoryId = Convert.ToInt32(hfCategoryId.Value);
        int productId = Convert.ToInt32(hfproductId.Value);
        DataRow dr = Product.UpdateStatus(productId, checkbox.Checked, 1, new object[] { });

        //HiddenField hfPageIndex = (HiddenField)rptCategories.FindControl("hfPageIndex");
        //Pager custPager = (Pager)rptCategories.FindControl("custPager");
        //BindgridProduct(custPager, hfPageIndex, grdProduct, CategoryId, false);
    }
    protected void chbServices_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdProduct = (GridView)checkbox.Parent.Parent.NamingContainer;
        Repeater rptCategories = (Repeater)grdProduct.Parent.NamingContainer;
        HiddenField hfCategoryId = (HiddenField)row.FindControl("hfCategoryId");
        HiddenField hfproductId = (HiddenField)row.FindControl("hfproductId");

        int CategoryId = Convert.ToInt32(hfCategoryId.Value);
        int productId = Convert.ToInt32(hfproductId.Value);
        DataRow dr = Product.UpdateStatus(productId, checkbox.Checked, 2, new object[] { });
    }
    protected void chbgild_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdProduct = (GridView)checkbox.Parent.Parent.NamingContainer;
        Repeater rptCategories = (Repeater)grdProduct.Parent.NamingContainer;
        HiddenField hfCategoryId = (HiddenField)row.FindControl("hfCategoryId");
        HiddenField hfproductId = (HiddenField)row.FindControl("hfproductId");

        int CategoryId = Convert.ToInt32(hfCategoryId.Value);
        int productId = Convert.ToInt32(hfproductId.Value);
        DataRow dr = Product.UpdateStatus(productId, checkbox.Checked, 3, new object[] { });
    }
    protected void BtnEditCategory_Click(object sender, EventArgs e)
    {
        if (drpCahngeCategory.SelectedItem != null)
        {
            Portal.Product.UpdateCategory(Convert.ToInt32(hfProductId.Value), Convert.ToInt32(drpCahngeCategory.SelectedItem.Value));
            btnReload_Click(null, null);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "CloseChange()", true);
        }
    }
    protected void btnReload_Click(object sender, EventArgs e)
    {
        try
        {
            string[] info = ViewState["ReloadInfo"].ToString().Split('-');
            GridView grdProduct = (GridView)rptCategories.Controls[Convert.ToInt32(info[0]) - 1].FindControl("grdProduct");
            HiddenField hfPageIndex = (HiddenField)rptCategories.Controls[Convert.ToInt32(info[0]) - 1].FindControl("hfPageIndex");
            Pager custPager = (Pager)rptCategories.Controls[Convert.ToInt32(info[0]) - 1].FindControl("custPager");

            DropDownList ddl = custPager.FindControl("ddlPageSize") as DropDownList;
            ddl.SelectedItem.Value = info[2];
            grdProduct.PageSize = Convert.ToInt32(info[2]);

            grdProduct.PageIndex = Convert.ToInt32(info[3]);
            hfPageIndex.Value = info[3].ToString();

            BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(info[1]),true,-1);
        }
        catch (Exception ex)
        {
            if (hfCInf.Value.Trim() != string.Empty)
            {
                string[] info2 = hfCInf.Value.ToString().Split('-');
                if (info2[1].ToString().Trim() != string.Empty)
                {
                    GridView grdProduct = (GridView)rptCategories.Controls[Convert.ToInt32(info2[1]) - 1].FindControl("grdProduct");
                    HiddenField hfPageIndex = (HiddenField)rptCategories.Controls[Convert.ToInt32(info2[1]) - 1].FindControl("hfPageIndex");
                    Pager custPager = (Pager)rptCategories.Controls[Convert.ToInt32(info2[1]) - 1].FindControl("custPager");
                    ImageButton imgLoadProduct = (ImageButton)rptCategories.Controls[Convert.ToInt32(info2[1]) - 1].FindControl("imgLoadProduct");
                    ImageButton imgUnloadProduct = (ImageButton)rptCategories.Controls[Convert.ToInt32(info2[1]) - 1].FindControl("imgUnloadProduct");

                    DropDownList ddl = custPager.FindControl("ddlPageSize") as DropDownList;
                    try
                    {
                        grdProduct.PageSize = Convert.ToInt32(info2[2]);
                        ddl.SelectedItem.Text = info2[2];
                        custPager.NewPageSize = Int32.Parse(info2[2]);
                        ddl.DataBind();
                    }
                    catch
                    {
                        grdProduct.PageSize = 10;
                        ddl.SelectedValue = "10";
                    }

                    int ddlPageNumber = -1;
                    try
                    {
                        grdProduct.PageIndex = Convert.ToInt32(info2[3]);
                        hfPageIndex.Value = info2[3].ToString();
                        ddlPageNumber = Convert.ToInt32(info2[3]);
                    }
                    catch
                    {
                        grdProduct.PageIndex = 0;
                        hfPageIndex.Value = "0";
                    }
                    BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(info2[0]), true, ddlPageNumber);

                    imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
                }
            }
            else
                btnRefresh_Click(null, null);
        }
    }
}