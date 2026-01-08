using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;

public partial class Admin_Section : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 6))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 6);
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
        grdBimeType.PageSize = e.CurrentPageSize;
        grdBimeType.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Section.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), });

        int Start = ((grdBimeType.PageIndex == 0 ? 1 : grdBimeType.PageIndex) * grdBimeType.PageSize) - grdBimeType.PageSize;
        int End = ((grdBimeType.PageIndex == 0 ? 1 : grdBimeType.PageIndex) * grdBimeType.PageSize);
        int Pages = totalPages % grdBimeType.PageSize == 0 ? totalPages / grdBimeType.PageSize : totalPages / grdBimeType.PageSize + 1;
        custPager.TotalPages = Pages;
        grdBimeType.DataSource = Section.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), });
        grdBimeType.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdBimeType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBimeType.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdBimeType_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBimeType.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBimeType.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Section.DeleteRow(Convert.ToInt32(grdBimeType.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SectionAdd.aspx"), true);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Section.DeleteRow(Convert.ToInt32(grdBimeType.DataKeys[row.RowIndex].Values[0]));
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


    protected void grdBimeType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");

            hf.Text = ((Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") || Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("https://")) ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/TicketList/" + grdBimeType.DataKeys[e.Row.RowIndex].Values[0]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/TicketList.aspx?TitleId=" + grdBimeType.DataKeys[e.Row.RowIndex].Values[0])).ToString().TrimEnd().TrimStart();
            hf.NavigateUrl = hf.Text;
        }
    }
}