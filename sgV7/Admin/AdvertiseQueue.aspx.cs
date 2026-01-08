using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvertiseQueue : System.Web.UI.Page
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

            BindgridAdvertisment();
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
        BindgridAdvertisment();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    { 
        HiddenField hfPageIndex = (HiddenField)grdAdvertisment.NamingContainer.FindControl("hfPageIndex");

        grdAdvertisment.PageSize = e.CurrentPageSize;
        grdAdvertisment.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdAdvertisment.PageIndex.ToString();
        BindgridAdvertisment();
    }       
    protected void chbSpecial_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox checkbox = (CheckBox)sender;
        GridViewRow row = (GridViewRow)checkbox.NamingContainer;
        GridView grdAdvertisment = (GridView)checkbox.Parent.Parent.NamingContainer;
        HiddenField hfAdvertismentId = (HiddenField)row.FindControl("hfAdvertismentId");
        
        int AdvertismentId = Convert.ToInt32(hfAdvertismentId.Value);
        DataRow dr = Advertisment.UpdateStatus(AdvertismentId, checkbox.Checked, new object[] { });
    }
    protected void grdAdvertisment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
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
        
        BindgridAdvertisment();
    }
    public void BindgridAdvertisment(bool Paging = true)
    {
        HiddenField hfPageIndex = (HiddenField)grdAdvertisment.NamingContainer.FindControl("hfPageIndex");
        int totalPages = Advertisment.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "IsActive", drpStatus.SelectedItem.Value ,
            "AllTime", false, "UserName", txtUserName.Text });

        if (hfPageIndex != null)
            if (hfPageIndex.Value != "")
                grdAdvertisment.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize) - grdAdvertisment.PageSize;
        int End = ((grdAdvertisment.PageIndex == 0 ? 1 : grdAdvertisment.PageIndex) * grdAdvertisment.PageSize);
        int Pages = totalPages % grdAdvertisment.PageSize == 0 ? totalPages / grdAdvertisment.PageSize : totalPages / grdAdvertisment.PageSize + 1;

        DataTable dt = Advertisment.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), 
            /*"AllTime", false,*/ "IsActive", drpStatus.SelectedItem.Value, "UserName", txtUserName.Text });
        grdAdvertisment.DataSource = dt;
        grdAdvertisment.DataBind();

        custPager.TotalPages = Pages;
        if (Paging)
        {
            custPager.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridAdvertisment();
    }

    protected void grdAdvertisment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }
}