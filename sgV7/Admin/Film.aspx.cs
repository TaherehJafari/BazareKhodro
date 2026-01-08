using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Threading;
using System.Data;
using DevExpress.Web.ASPxTreeList;
using System.Web.UI.HtmlControls;

using System.Configuration;
using Portal;

public partial class Admin_FilmAdd : System.Web.UI.Page
{
    public void ChecKUser()
    {

        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (Request.QueryString["EventId"] != null)
            btnAdd.OnClientClick = "OpenMenu(0,0,0," + Request.QueryString["EventId"].ToString() + ");";
        else
            btnAdd.OnClientClick = "OpenMenu(0,0,0,0);";

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 19))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 19);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            Bindgrid();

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

        grdFilm.PageSize = e.CurrentPageSize;
        grdFilm.PageIndex = e.CurrentPageNumber;
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Film.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdFilm.PageIndex == 0 ? 1 : grdFilm.PageIndex) * grdFilm.PageSize) - grdFilm.PageSize;
        //int End = ((grdFilm.PageIndex == 0 ? 1 : grdFilm.PageIndex) * grdFilm.PageSize);
        int End = grdFilm.PageSize;
        int Pages = totalPages % grdFilm.PageSize == 0 ? totalPages / grdFilm.PageSize : totalPages / grdFilm.PageSize + 1;
        custPager.TotalPages = Pages;
        grdFilm.DataSource = Film.SelectAll(Start, End, new object[] { "Title", Function.GetNullString(txtTitle.Text) });
        grdFilm.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void grdFilm_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdFilm.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }





    #region Opretion
    protected void grdFilm_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdFilm.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdFilm.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\Small\\" + grdFilm.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\Small\\" + grdFilm.DataKeys[i].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\Large\\" + grdFilm.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\Large\\" + grdFilm.DataKeys[i].Values[1]));
                    }
                    Film.DeleteRow(Convert.ToInt32(grdFilm.DataKeys[i].Values[0]));
                    Portal.Keyword.DeleteRow(Convert.ToInt32(grdFilm.DataKeys[i].Values[0]), (Int16)EnumHelper.EnumTableType.GalleryFilm);



                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        else if (e.CommandName == "Comment")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("Comment.aspx?Id=" + grdFilm.DataKeys[row.RowIndex].Values[0] + "&Type=" + (Int16)EnumHelper.EnumTableType.GalleryFilm);
            Response.End();
        }

        else if (e.CommandName == "EditRow")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}','{2}','{3}')", info[0], "0","0",info[1]), true);
        }

        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Film.DeleteRow(Convert.ToInt32(grdFilm.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                Portal.Keyword.DeleteRow(Convert.ToInt32(grdFilm.DataKeys[row.RowIndex].Values[0]), (Int16)EnumHelper.EnumTableType.GalleryFilm);


                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\Small\\" + grdFilm.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\Small\\" + grdFilm.DataKeys[row.RowIndex].Values[1]));
                    }

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\Large\\" + grdFilm.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\Large\\" + grdFilm.DataKeys[row.RowIndex].Values[1]));
                    }
                    Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void grdFilm_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
        {

            HiddenField hfEventId = e.Row.FindControl("hfEventId") as HiddenField;
            ImageButton btnKeywordAdd = e.Row.FindControl("btnKeywordAdd") as ImageButton;
            ImageButton btnsetting = e.Row.FindControl("btnsetting") as ImageButton;
            ImageButton btnComment = e.Row.FindControl("btnComment") as ImageButton;
            ImageButton btnCodeForFilm = e.Row.FindControl("btnCodeForFilm") as ImageButton;
            if (hfEventId != null && hfEventId.Value != "0")
            {
                if (btnKeywordAdd != null)
                    btnKeywordAdd.Visible = btnsetting.Visible = btnCodeForFilm.Visible = btnComment.Visible = false;
            }

            e.Row.Cells[2].Visible = false;



        }

    }







    protected void grdFilm_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

    }
}
