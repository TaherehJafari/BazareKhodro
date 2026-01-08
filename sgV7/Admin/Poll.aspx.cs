using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_PollAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 3))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 3);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
            Bindgrid(false);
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPoll.PageSize = e.CurrentPageSize;
        grdPoll.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Poll.GetCount(new object[] { });

        int Start = ((grdPoll.PageIndex == 0 ? 1 : grdPoll.PageIndex) * grdPoll.PageSize) - grdPoll.PageSize;
        int End = ((grdPoll.PageIndex == 0 ? 1 : grdPoll.PageIndex) * grdPoll.PageSize);
        int Pages = totalPages % grdPoll.PageSize == 0 ? totalPages / grdPoll.PageSize : totalPages / grdPoll.PageSize + 1;
        custPager.TotalPages = Pages;
        grdPoll.DataSource = Poll.SelectAll(Start + 1, End, new object[] { });
        grdPoll.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdPoll_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPoll.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdPoll_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPoll.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPoll.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Poll\Small\\" + grdPoll.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Poll\Small\\" + grdPoll.DataKeys[i].Values[1]));
                    }
                    Poll.DeleteRow(Convert.ToInt32(grdPoll.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "PollDetailRow")
        {
            Response.Redirect("PollDetail.aspx?Id=" + e.CommandArgument, true);
            Response.End();
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "PollAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Poll\Small\\" + grdPoll.DataKeys[row.RowIndex].Values[1])))
            {
                System.IO.File.Delete(Server.MapPath(@"~\Upload\Poll\Small\\" + grdPoll.DataKeys[row.RowIndex].Values[1]));
            }
            DataRow Dr_Delete = Poll.DeleteRow(Convert.ToInt32(grdPoll.DataKeys[row.RowIndex].Values[0]));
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