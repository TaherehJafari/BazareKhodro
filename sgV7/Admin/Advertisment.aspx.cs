using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Advertisment : System.Web.UI.Page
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
                DataTable dtCategory = AdvCategory.SelectAll(null, null);
                drpCategory.DataSource = dtCategory;
                drpCategory.TextField = "Title";
                drpCategory.ValueField = "Id";
                drpCategory.DataBind();
            }
            catch { }
            BindgridCategories(false);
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
        DataTable dtCat = AdvCategory.SelectAllCategoryOfAdvertisment(null, null, new object[] { "UserId", Session["Admin"], "Childcount", 0, "Id", drpCategory.SelectedItem != null ? Function.GetIntegerValue(drpCategory.SelectedItem.Value) : Function.GetIntegerValue(Request.QueryString["Id"]), "Title", txtTitle.Text });
        rptCategories.DataSource = dtCat;
        rptCategories.DataBind();
        btnAdvertismentShowNumber.PostBackUrl = "~/Admin/Advertisment.aspx?Id=" + Function.GetNullString(drpCategory.SelectedItem != null ? drpCategory.SelectedItem.Value : Request.QueryString["Id"]);

        UpdatePanel.Update();
    }
    public void BindgridAdvertisment(Pager custPager, HiddenField hfPageIndex, GridView grdAdvertisment, int CategoryId, bool Paging = true)
    {
        int totalPages = Advertisment.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId", CategoryId, "UserName", txtUserName.Text });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdAdvertisment.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize) - grdAdvertisment.PageSize;
        int End = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize);
        int Pages = totalPages % grdAdvertisment.PageSize == 0 ? totalPages / grdAdvertisment.PageSize : totalPages / grdAdvertisment.PageSize + 1;

        DataTable dt = Advertisment.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text),
            "CategoryId", CategoryId, "UserName", txtUserName.Text });
        grdAdvertisment.DataSource = dt;
        grdAdvertisment.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        drpCategory.SelectedIndex = -1;
        BindgridCategories();
    }
    protected void grdAdvertisment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        BindgridCategories();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        Pager p = (Pager)sender;
        GridView grdAdvertisment = (GridView)p.Parent.NamingContainer.FindControl("grdAdvertisment");
        HiddenField hfPageIndex = (HiddenField)p.Parent.NamingContainer.FindControl("hfPageIndex");
        HiddenField hfCategoryId = (HiddenField)p.Parent.NamingContainer.FindControl("hfCategoryId");

        grdAdvertisment.PageSize = e.CurrentPageSize;
        grdAdvertisment.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdAdvertisment.PageIndex.ToString();
        BindgridAdvertisment((Pager)sender, hfPageIndex, grdAdvertisment, Convert.ToInt32(hfCategoryId.Value));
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
            HiddenField hfcategoryId = (HiddenField)e.Item.FindControl("hfcategoryId");
            ImageButton imgLoadAdvertisment = (ImageButton)e.Item.FindControl("imgLoadAdvertisment");
            ImageButton imgUnloadAdvertisment = (ImageButton)e.Item.FindControl("imgUnloadAdvertisment");
            GridView grdAdvertisment = (GridView)e.Item.FindControl("grdAdvertisment");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");
            Pager custPager = (Pager)e.Item.FindControl("custPager");

            BindgridAdvertisment(custPager, hfPageIndex, grdAdvertisment, Convert.ToInt32(hfcategoryId.Value));
            imgLoadAdvertisment.Visible = false; imgUnloadAdvertisment.Visible = true; custPager.Visible = true;
        }
    }

    #region Opretion
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        GridView grdAdvertisment = (GridView)e.Item.FindControl("grdAdvertisment");
        Pager custPager = (Pager)e.Item.FindControl("custPager");
        if (e.CommandName == "LoadAdvertisment")
        {
            ImageButton imgLoadAdvertisment = (ImageButton)e.Item.FindControl("imgLoadAdvertisment");
            ImageButton imgUnloadAdvertisment = (ImageButton)e.Item.FindControl("imgUnloadAdvertisment");
            HiddenField hfPageIndex = (HiddenField)e.Item.FindControl("hfPageIndex");

            DropDownList ddl = custPager.FindControl("ddlPageSize") as DropDownList;
            grdAdvertisment.PageSize = Convert.ToInt32(ddl.SelectedItem.Value);

            grdAdvertisment.PageIndex = custPager.CurrentPageNumber;
            hfPageIndex.Value = grdAdvertisment.PageIndex.ToString();

            BindgridAdvertisment(custPager, hfPageIndex, grdAdvertisment, Convert.ToInt32(e.CommandArgument));
            imgLoadAdvertisment.Visible = false; imgUnloadAdvertisment.Visible = true; custPager.Visible = true;
        }
        else if (e.CommandName == "UnLoadAdvertisment")
        {
            ImageButton imgLoadAdvertisment = (ImageButton)e.Item.FindControl("imgLoadAdvertisment");
            ImageButton imgUnloadAdvertisment = (ImageButton)e.Item.FindControl("imgUnloadAdvertisment");

            imgLoadAdvertisment.Visible = true;
            imgUnloadAdvertisment.Visible = false;
            custPager.Visible = false;
            grdAdvertisment.DataSource = null;
            grdAdvertisment.DataBind();
        }
        else if(e.CommandName == "ExelRpt")
        {

            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.ContentType = "application/vnd.ms-excel";
            Response.ContentEncoding = System.Text.Encoding.Unicode;
            Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);
            //grvReport.RenderControl(htmltextwrtter);


            Response.Write(strwritter.ToString());
            Response.End();
            //DataTable dtExel = new DataTable();

            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
            //Response.Charset = "";
            //Response.ContentType = "application/vnd.ms-excel";

            //StringWriter swr = new StringWriter();
            //HtmlTextWriter htmlwtr = new HtmlTextWriter(swr);
            ////dtExel.RenderControl(htmlwtr);
            //Response.Output.Write(swr.ToString());
            //Response.End();
        }
        UpdatePanel.Update();
    }

    protected void grdAdvertisment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView GridViewAdvertisment = (GridView)sender;
        int CategoriesId = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]);
        int Id = Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]);

        if (e.CommandName == "CustomizeInfoRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdvertisment('{0}','{1}','{2}')", Id, CategoriesId, "CustomizeAdvertismentInfo"), true);
        }
        if (e.CommandName == "Comment")
        {
            Response.Redirect("Comment.aspx?Id=" + Id + "&Type=" + (Int16)Portal.EnumHelper.EnumTableType.Advertisment);
            Response.End();
        }
        else if (e.CommandName == "RefreshRow")
        {
            bool isChanged = Advertisment.Refresh(Id);
            string Message = "";
            if (isChanged)
            {
                Message = "آگهی مورد نظز شما با موفقیت بروزرسانی شد";
            }
            else
                Message = "بروزرسانی آگهی با خطا مواجه شد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdvertisment('{0}','{1}','{2}')", Id, CategoriesId, "AdvertiseCheck"), true);
        }
        else if (e.CommandName == "CopyAdvertisment")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdvertisment('{0}','{1}','{2}', '{3}')", Id, CategoriesId, "AdvertiseCheck", "Copy"), true);
        }
        else if (e.CommandName == "RelRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdvertisment('{0}','{1}','{2}')", Id, CategoriesId, "RelatedAdvertisments"), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            DataRow Dr_Delete = Advertisment.DeleteRow(Convert.ToInt32(Id));
            string Message = "";

            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                    Portal.Keyword.DeleteRow(Convert.ToInt32(Id), (Int16)EnumHelper.EnumTableType.Advertisment);
                }
                Message = Dr_Delete[1].ToString();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }

        HiddenField hfPageIndex = (HiddenField)GridViewAdvertisment.NamingContainer.FindControl("hfPageIndex");
        Pager custPager = (Pager)GridViewAdvertisment.NamingContainer.FindControl("custPager");

        BindgridAdvertisment(custPager, hfPageIndex, GridViewAdvertisment, CategoriesId);
    }
    #endregion

    protected void chbSpecial_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdAdvertisment = (GridView)checkbox.Parent.Parent.NamingContainer;
        Repeater rptCategories = (Repeater)grdAdvertisment.Parent.NamingContainer;
        HiddenField hfCategoryId = (HiddenField)row.FindControl("hfCategoryId");
        HiddenField hfAdvertismentId = (HiddenField)row.FindControl("hfAdvertismentId");

        int CategoryId = Convert.ToInt32(hfCategoryId.Value);
        int AdvertismentId = Convert.ToInt32(hfAdvertismentId.Value);
        DataRow dr = Advertisment.UpdateStatus(AdvertismentId, checkbox.Checked, new object[] { });
    }

    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        //string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        //StringWriter strwritter = new StringWriter();
        //HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        //Response.ContentType = "application/vnd.ms-excel";
        //Response.ContentEncoding = System.Text.Encoding.Unicode;
        //Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
        //Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);
        //using (StringWriter sw = new StringWriter())
        //{
        //    HtmlTextWriter hw = new HtmlTextWriter(sw);

        //    foreach (RepeaterItem rItem in rptCategories.Items)
        //    {
        //        GridView grdAdvertisment = rItem.FindControl("grdAdvertisment") as GridView;
        //        grdAdvertisment.RenderControl(hw);
        //    }

        //    Response.Write(strwritter.ToString());
        //    Response.End();
        //}
    }
}