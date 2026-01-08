using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_EventDayParent : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        
            Response.Redirect("~/Admin/Login.aspx", true);
         
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
      
        if (!IsPostBack)
        {
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEventDayParent.PageSize = e.CurrentPageSize;
        grdEventDayParent.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = EventDayParent.GetCount(new object[] {"EventId",Function.GetIntegerValue( Request.QueryString["EventId"]) });

        int Start = ((grdEventDayParent.PageIndex == 0 ? 1 : grdEventDayParent.PageIndex) * grdEventDayParent.PageSize) - grdEventDayParent.PageSize;
        int End = ((grdEventDayParent.PageIndex == 0 ? 1 : grdEventDayParent.PageIndex) * grdEventDayParent.PageSize);
        int Pages = totalPages % grdEventDayParent.PageSize == 0 ? totalPages / grdEventDayParent.PageSize : totalPages / grdEventDayParent.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdEventDayParent.DataSource = EventDayParent.SelectAll(Start + 1, End, new object[] { "EventId", Function.GetIntegerValue(Request.QueryString["EventId"]) });
        grdEventDayParent.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdEventDayParent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEventDayParent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdEventDayParent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdEventDayParent.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdEventDayParent.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
            if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\Event\" + grdEventDayParent.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\Event\" + grdEventDayParent.DataKeys[i].Values[1]));
                    }
                        EventDayParent.DeleteRow(Convert.ToInt32(grdEventDayParent.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddEventDayParent('{0}')", e.CommandArgument, "EventDayParentAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\Event\" + grdEventDayParent.DataKeys[row.RowIndex].Values[1])))
            {
                System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\Event\" + grdEventDayParent.DataKeys[row.RowIndex].Values[1]));
            }





           DataRow Dr_Delete = EventDayParent.DeleteRow(Convert.ToInt32(grdEventDayParent.DataKeys[row.RowIndex].Values[0]));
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

}