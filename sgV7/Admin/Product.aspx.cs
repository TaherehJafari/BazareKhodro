using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_ProductAdd : System.Web.UI.Page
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
            try
            {

                DataTable Dt_Category = Category.SelectField();
                drpCategory.DataSource = Dt_Category;
                drpCategory.DataTextField = "Title";
                drpCategory.DataValueField = "Id";
                drpCategory.DataBind();  
                    drpCategory.Items.Insert(0, new ListItem("انتخاب ", ""));

                    if (Request.QueryString["Id"]!="")
                        drpCategory.SelectedValue = Request.QueryString["Id"];
            }
            catch { }     
                Bindgrid(false);
        }
       int s= grdProduct.PageIndex;
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdProduct.PageSize = e.CurrentPageSize;
        grdProduct.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdProduct.PageIndex.ToString();
        Bindgrid(true);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Product.GetCount(new object[] { "UserId", Session["Admin"], "Title", Function.GetNullString(txtTitle.Text), "CategoryId", drpCategory.SelectedValue != "" ? Function.GetIntegerValue(drpCategory.SelectedValue) : Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (!string.IsNullOrEmpty(hfPageIndex.Value))
            grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

       // hfPageIndex.Value = grdProduct.PageIndex.ToString();
        custPager.TotalPages = Pages;
        grdProduct.DataSource = Product.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] {"Title", Function.GetNullString(txtTitle.Text), "CategoryId", drpCategory.SelectedValue != "" ? Function.GetIntegerValue(drpCategory.SelectedValue) : Function.GetIntegerValue(Request.QueryString["Id"]) });
        grdProduct.DataBind();
       
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);            
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        drpCategory.SelectedIndex = 0;
        Bindgrid(true);
    }
    protected void grdProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProduct.PageIndex = e.NewPageIndex;
        Bindgrid();
    }   

    #region Opretion
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdProduct.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdProduct.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Product.DeleteRow(Convert.ToInt32(grdProduct.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "Comment")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("Comment.aspx?Id=" + grdProduct.DataKeys[row.RowIndex].Values[0] + "&Type="+ (Int16)Portal.EnumHelper.EnumTableType.Product);
            //Response.Redirect("ProductComment.aspx?Id=" + grdProduct.DataKeys[row.RowIndex].Values[0]);
            Response.End();
        }

        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenProduct('{0}','{1}')", e.CommandArgument, grdProduct.DataKeys[row.RowIndex].Values[1]), true);
        }

        if (e.CommandName == "RelRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenRelated('{0}','{1}')", e.CommandArgument, grdProduct.DataKeys[row.RowIndex].Values[1]), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Product.DeleteRow(Convert.ToInt32(grdProduct.DataKeys[row.RowIndex].Values[0]));
            string Message="";
           
            //else
            //    if (Dr_Delete["countproduct"].ToString() == "1")
            //    Message = "برای محصول مورد نظر سفارش ثبت شده و شما قادر به حذف محصول نمی باشید";
            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                   // Message = "عملیات با موفقیت انجام شد";
                    Bindgrid();
                   
                }
                //else
                //    Message = "خطا : حذف انجام نشد";
                //else if (!Convert.ToBoolean(Dr_Delete[0]))
                //{
                //    //Message = "خطا : حذف انجام نشد";
                //    Message = Dr_Delete[1].ToString();
                //}
                Message = Dr_Delete[1].ToString();
                    
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.Product.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}