using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerInfo : System.Web.UI.Page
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
            DataTable Dt_Category = Category.SelectField();
            drpCategory.DataSource = Dt_Category;
            drpCategory.TextField = "Title";
            drpCategory.ValueField = "Id";
            drpCategory.DataBind();

            BindgridCategories(false);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridCategories();
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        BindgridCategories();
    }
    public void BindgridCategories(bool Paging = true)
    {
        DataTable dtCat = Category.SelectAllCategoryOfProduct(null, null, new object[] { "UserId", Session["Admin"], "Childcount", 0, "Id", drpCategory.SelectedItem != null ? Function.GetIntegerValue(drpCategory.SelectedItem.Value) : Function.GetIntegerValue(Request.QueryString["Id"]), "Title", txtTitle.Text });
        //null, null, new object[] { "UserId", Session["Admin"], "Id",
        //drpCategory.SelectedItem != null ? Function.GetIntegerValue(drpCategory.SelectedItem.Value) : Function.GetIntegerValue(Request.QueryString["Id"]),
        //"Title", txtTitle.Text, "IdParent", 0 });
        datalChilds.DataSource = dtCat;
        datalChilds.DataBind();
        //rptCategories.DataSource = dtCat;
        //rptCategories.DataBind();

        UpdatePanel.Update();
    }
    protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (Request.QueryString["Id"] != null || txtTitle.Text != "")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            DataList dlChild = e.Item.FindControl("datalChilds") as DataList;
            BindChilds(dlChild, Convert.ToInt32(hfId.Value));
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true;
        }
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
            //GridView grdMarketer = e.Item.FindControl("grdMarketer") as GridView;
            //grdMarketer.DataSource = Marketer.MarketerGetAllInfo(new object[] { "CategoryId", Convert.ToInt32(hfcategoryId.Value) });
            //grdMarketer.DataBind();
        }
    }
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DesignerPercentageCategoty")
        {
            int CategoryId = Convert.ToInt32(e.CommandArgument.ToString());
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDesignerPercentage('{0}','{1}')", null, CategoryId), true);
        }
        if (e.CommandName == "LoadChild")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            DataList dlChild = e.Item.FindControl("datalChilds") as DataList;
            BindChilds(dlChild, Convert.ToInt32(e.CommandArgument), e);
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true;
        }
        else if (e.CommandName == "UnLoadProduct")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            imgLoadProduct.Visible = true; imgUnloadProduct.Visible = false;
            DataList dlChild = e.Item.FindControl("datalChilds") as DataList;
            dlChild.DataSource = null;
            dlChild.DataBind();
        }
        UpdatePanel.Update();
    }
    protected void BindChilds(DataList dl, int CatId, RepeaterCommandEventArgs e = null)
    {
        DataTable dtCat = Category.SelectAllCategoryOfProduct(null, null, new object[] { "UserId", Session["Admin"], "Id",
            drpCategory.SelectedItem != null ? Function.GetIntegerValue(drpCategory.SelectedItem.Value) : Function.GetIntegerValue(Request.QueryString["Id"]),
            "Title", txtTitle.Text, "IdParent", CatId });
        dl.DataSource = dtCat;
        dl.DataBind();

        //if (dtCat.Rows.Count == 0)
        //{
        //    DataList dlC = (DataList)e.Item.FindControl("datalChilds");


        //    ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
        //    ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
        //    GridView grdProduct = (GridView)dlC.FindControl("grdProduct");
        //    HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
        //    Pager custPager = (Pager)e.Item.FindControl("custPager");

        //    BindgridProduct(custPager, hfPageIndex, grdProduct, CatId);
        //    imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
        //}

        UpdatePanel.Update();
    }
    public void BindgridProduct(Pager custPager, HiddenField hfPageIndex, GridView grdProduct, int CategoryId, bool Paging = true)
    {
        int totalPages = Product.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId", CategoryId });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

        DataTable dt = Product.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId", CategoryId });
        grdProduct.DataSource = dt;
        grdProduct.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void datalChilds_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "DesignerPercentageCategoty")
        {
            int CategoryId = Convert.ToInt32(e.CommandArgument.ToString());
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenDesignerPercentage('{0}','{1}')", null, CategoryId), true);
        }
        if (e.CommandName == "LoadProduct")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            GridView grdProduct = (GridView)e.Item.FindControl("grdProduct");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(e.CommandArgument));
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
        }
        else if (e.CommandName == "UnLoadProduct")
        {
            GridView grdProduct = (GridView)e.Item.FindControl("grdProduct");
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            imgLoadProduct.Visible = true; imgUnloadProduct.Visible = false; custPager.Visible = false;
            grdProduct.DataSource = null;
            grdProduct.DataBind();
        }
        UpdatePanel.Update();
    }
    protected void datalChilds_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (Request.QueryString["Id"] != null || txtTitle.Text != "")//اگر جستجویی صورت گرفته یا از صفحه دسته بندی محصول آمده اولین گروه بصورت باز باشد
        {
            HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            GridView grdProduct = (GridView)e.Item.FindControl("grdProduct");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            BindgridProduct(custPager, hfPageIndex, grdProduct, Convert.ToInt32(hfcategoryId.Value));
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
        }
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
            GridView grdMarketer = e.Item.FindControl("grdMarketer2") as GridView;
            grdMarketer.DataSource = Marketer.MarketerGetAllInfo(new object[] { "CategoryId", Convert.ToInt32(hfcategoryId.Value) });
            grdMarketer.DataBind();
        }
    }
    protected void grdProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        (sender as GridView).PageIndex = e.NewPageIndex;

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        (sender as GridView).PageSize = e.CurrentPageSize;
        (sender as GridView).PageIndex = e.CurrentPageNumber;
        // hfPageIndex.Value = (sender as GridView).PageIndex.ToString();
        // Bindgrid(true);
    }
    protected void grdProduct_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView grdMarketer = e.Row.FindControl("grdProductMarketer") as GridView;
            grdMarketer.DataSource = Marketer.MarketerGetAllInfo(new object[] { "ProductId", Convert.ToInt32((sender as GridView).DataKeys[e.Row.RowIndex].Values[0].ToString()) });
            grdMarketer.DataBind();
        }
    }
    protected void grdMarketer2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            string[] strIds = e.CommandArgument.ToString().Split('-');
            Marketer.DeleteRow(Convert.ToInt32(strIds[0]));
            (sender as GridView).DataSource = Marketer.MarketerGetAllInfo(new object[] { "CategoryId", Convert.ToInt32(strIds[1]) });
            (sender as GridView).DataBind();
        }
    }
    protected void grdProductMarketer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            Marketer.DeleteRow(Convert.ToInt32(e.CommandArgument));
            HiddenField hfProductId = ((sender as GridView).Parent.FindControl("hfProductId")) as HiddenField;
            (sender as GridView).DataSource = Marketer.MarketerGetAllInfo(new object[] { "ProductId", Convert.ToInt32(hfProductId.Value) });
            (sender as GridView).DataBind();
        }
    }
}