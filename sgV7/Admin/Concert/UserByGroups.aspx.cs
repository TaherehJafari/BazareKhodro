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

public partial class Admin_Concert_UserByGroups : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = "../" + Session["Theme"].ToString();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 138))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 138);
                    ViewState.Add("Permission", dtpermisson);
                 
                }
            }
            try
            {
                BindgridCategories(false);
                DataTable Dt_Category = UserGroups.SelectField();
                if (Request.QueryString["Id"] != null)
                {
                    DataRow[] rows;
                    if (Dt_Category != null)
                    {
                        rows = Dt_Category.Select("UserGroupId <>" + Request.QueryString["Id"]);
                        foreach (DataRow row in rows)
                            Dt_Category.Rows.Remove(row);
                        Panel3.GroupingText = "کاربران عضو " + Dt_Category.Rows[0]["Title"].ToString();
                    }
                }
                else
                    Panel3.GroupingText = "کاربران عضو در گروهای کاربری ";
                //drpCategory.DataSource = Dt_Category;
                //drpCategory.TextField = "Title";
                //drpCategory.ValueField = "UserGroupId";
                //drpCategory.DataBind();


                //drpCahngeCategory.DataSource = Dt_Category;
                //drpCahngeCategory.TextField = "Title";
                //drpCahngeCategory.ValueField = "UserGroupId";
                //drpCahngeCategory.DataBind();

             
            }
            catch { }
            
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    
    public void BindgridCategories(bool Paging = true)
    {
        
        DataTable dtCat = UserGroups.SelectAllCategoryOfProduct(null, null, new object[] { "Childcount", 0, "Id",Request.QueryString["Id"].ToString(),  "Title", txtTitle.Text });
        rptCategories.DataSource = dtCat;
        rptCategories.DataBind();
        UpdatePanel.Update();
    }
    public void BindgridUseInCategory(Pager custPager,HiddenField hfPageIndex, GridView grdUserInGroup, int CategoryId, bool Paging = true)
    {
        int totalPages = UserGroups.GetCount(new object[] { "NationCode", Function.GetNullString(txtTitle.Text), "UserGroupId",  CategoryId });

        if (hfPageIndex!=null)
            if (hfPageIndex.Value!="")
                grdUserInGroup.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdUserInGroup.PageIndex == 0 ? 1 : grdUserInGroup.PageIndex) * grdUserInGroup.PageSize) - grdUserInGroup.PageSize;
        int End = ((grdUserInGroup.PageIndex == 0 ? 1 : grdUserInGroup.PageIndex) * grdUserInGroup.PageSize);
        int Pages = totalPages % grdUserInGroup.PageSize == 0 ? totalPages / grdUserInGroup.PageSize : totalPages / grdUserInGroup.PageSize + 1;

        DataTable dt = UserGroups.SelectAllUsers(Start + 1, End, new object[] { "NationCode", Function.GetNullString(txtTitle.Text), "UserGroupId", CategoryId });
        grdUserInGroup.DataSource = dt;
        grdUserInGroup.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            //Pager p = (Pager)Pg.FindControl("custPager");
            custPager.BindPaging(Pages);
        }
        
        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        //drpCategory.SelectedIndex = -1;
        BindgridCategories();
    }
    protected void grdUserInGroup_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
      //  grdUserInGroup.PageIndex = e.NewPageIndex;
        BindgridCategories();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        Pager p = (Pager)sender;
       GridView grdUserInGroup = (GridView)p.Parent.NamingContainer.FindControl("grdUserInGroup");
       HiddenField hfPageIndex = (HiddenField)p.Parent.NamingContainer.FindControl("hfPageIndex");
       HiddenField hfCategoryId = (HiddenField)p.Parent.NamingContainer.FindControl("hfCategoryId");
        
        grdUserInGroup.PageSize = e.CurrentPageSize;
        grdUserInGroup.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdUserInGroup.PageIndex.ToString();
        BindgridUseInCategory((Pager)sender, hfPageIndex, grdUserInGroup,Convert.ToInt32(hfCategoryId.Value));
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridCategories();
        txtTitle.Text = "";
    }
    protected void btnDeletCategories_Click(object sender, ImageClickEventArgs e)
    {
        string id = ((ImageButton)sender).CommandArgument;
        DataRow Dr_Delete = UserGroups.DeleteRow(Convert.ToInt32(id));
       
        string Message = "";

        if (Dr_Delete != null)
        {
            if (Convert.ToBoolean(Dr_Delete[0]))
            {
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
                HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
                ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
                ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
                GridView grdUserInGroup = (GridView)e.Item.FindControl("grdUserInGroup");
                HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
                Pager custPager = (Pager)e.Item.FindControl("custPager");

                BindgridUseInCategory(custPager, hfPageIndex, grdUserInGroup, Convert.ToInt32(hfcategoryId.Value));
                imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;

        }
    }
    
    #region Opretion
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        
        if (e.CommandName == "LoadProduct")
        {
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            GridView grdUserInGroup = (GridView)e.Item.FindControl("grdUserInGroup");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            BindgridUseInCategory(custPager, hfPageIndex, grdUserInGroup, Convert.ToInt32(e.CommandArgument));
            imgLoadProduct.Visible = false; imgUnloadProduct.Visible = true; custPager.Visible = true;
        }
        else if (e.CommandName == "UnLoadProduct")
        {
            GridView grdUserInGroup = (GridView)e.Item.FindControl("grdUserInGroup");
            ImageButton imgLoadProduct = (ImageButton)e.Item.FindControl("imgLoadProduct");
            ImageButton imgUnloadProduct = (ImageButton)e.Item.FindControl("imgUnloadProduct");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            imgLoadProduct.Visible = true; imgUnloadProduct.Visible = false; custPager.Visible = false;
            grdUserInGroup.DataSource = null;
            grdUserInGroup.DataBind();
        }
       
          UpdatePanel.Update();
    }
          
    protected void grdUserInGroup_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView GridViewProduct = (GridView)sender;
        int CategoriesId = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]);
        int Id = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]);
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenUser('{0}','{1}','{2}')", Id, CategoriesId, "ProductAdd"), true);
        }
        else if (e.CommandName == "EditGroup")
        {
            //drpCahngeCategory.Value = CategoriesId;
            hfUserId.Value = Id.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "ChangeCategory()", true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = UserGroups.UserInGroupDeleteRow(Convert.ToInt32(Id));
            string Message = "";
            if (Dr_Delete != null)
            {
                 Message = Dr_Delete[1].ToString();

            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        HiddenField hfPageIndex = (HiddenField)GridViewProduct.NamingContainer.FindControl("hfPageIndex");
        Pager custPager = (Pager)GridViewProduct.NamingContainer.FindControl("custPager");
        BindgridUseInCategory(custPager, hfPageIndex, GridViewProduct, CategoriesId);
    }
    #endregion
      
    //protected void BtnEditCategory_Click(object sender, EventArgs e)
    //{
    //    if (drpCahngeCategory.SelectedItem != null)
    //    {
    //        Portal.UserGroups.UpdateGroup(Convert.ToInt32(hfUserId.Value), Convert.ToInt32(drpCahngeCategory.SelectedItem.Value));
    //        BindgridCategories(false);
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "CloseChange()", true);
    //    }
    //}
}