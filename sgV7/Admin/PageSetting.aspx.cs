using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_PageSetting : System.Web.UI.Page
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



            if (Request.QueryString["Id"] != "")
            {
                DataTable dt = Portal.Keyword.SelectAllTitle(Convert.ToInt16(Request.QueryString["Type"]), Convert.ToInt16(Request.QueryString["FKId"]));
                if (dt.Rows.Count > 0)
                {
                   PlcMain.GroupingText = " کلمات کلیدی " + dt.Rows[0]["Title"].ToString();
                }
                drpPageType.SelectedValue = Request.QueryString["Type"];
                drpPageType.Enabled = false;
            }



            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPageSetting.PageSize = e.CurrentPageSize;
        grdPageSetting.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {

        drpPageType.SelectedValue = Request.QueryString["Type"];
        drpPageType.Enabled = false;

        int totalPages = PageSetting.GetCount(new object[] {"PageType", Function.GetNullString(drpPageType.SelectedValue) , "FkId",Function.GetNullString(Request.QueryString["Id"]) });

        int Start = ((grdPageSetting.PageIndex == 0 ? 1 : grdPageSetting.PageIndex) * grdPageSetting.PageSize) - grdPageSetting.PageSize;
        int End = ((grdPageSetting.PageIndex == 0 ? 1 : grdPageSetting.PageIndex) * grdPageSetting.PageSize);
        int Pages = totalPages % grdPageSetting.PageSize == 0 ? totalPages / grdPageSetting.PageSize : totalPages / grdPageSetting.PageSize + 1;
        custPager.TotalPages = Pages; 



        grdPageSetting.DataSource = PageSetting.SelectAll(Start + 1, End, new object[] {"PageType", Function.GetNullString(drpPageType.SelectedValue), "FkId", Function.GetNullString(Request.QueryString["Id"]) });
        grdPageSetting.DataBind();


        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
     drpPageType.SelectedValue = "";
        Bindgrid();
    }
    protected void grdPageSetting_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPageSetting.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdPageSetting_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPageSetting.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPageSetting.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    PageSetting.DeleteRow(Convert.ToInt32(grdPageSetting.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

           if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = PageSetting.DeleteRow(Convert.ToInt32(grdPageSetting.DataKeys[row.RowIndex].Values[0]));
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