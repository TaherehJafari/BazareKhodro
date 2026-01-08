using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text;

public partial class Admin_ProductComment : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 22))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 22);
                    ViewState.Add("Permission", dtpermisson);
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
        grdComment.PageSize = e.CurrentPageSize;
        grdComment.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void btnSubmitSearch_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Comment.GetCount(new object[] { "Type", (Int16)Portal.EnumHelper.EnumTableType.Product,
            "IsShow", Function.GetBooleanValue((Int32.Parse(rbStatusComment.SelectedValue)==-1)?null:rbStatusComment.SelectedValue) });

        int Start = ((grdComment.PageIndex == 0 ? 1 : grdComment.PageIndex) * grdComment.PageSize) - grdComment.PageSize;
        int End = ((grdComment.PageIndex == 0 ? 1 : grdComment.PageIndex) * grdComment.PageSize);
        int Pages = totalPages % grdComment.PageSize == 0 ? totalPages / grdComment.PageSize : totalPages / grdComment.PageSize + 1;
        custPager.TotalPages = Pages;


        grdComment.DataSource = Comment.SelectAll(Start + 1, End, new object[] { "Type", (Int16)Portal.EnumHelper.EnumTableType.Product ,
            "IsShow", Function.GetBooleanValue((Int32.Parse(rbStatusComment.SelectedValue)==-1)?null:rbStatusComment.SelectedValue) });
        grdComment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
        UpdatePanel.Update();

    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        rbStatusComment.SelectedIndex = 0;
        rbStatusComment.DataBind();

        Bindgrid();
    }
    protected void grdComment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdComment.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdComment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdComment.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdComment.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Comment.DeleteRow(Convert.ToInt32(grdComment.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "CommentAdd.aspx"), true);
        }

        else if (e.CommandName == "EditShow")
        {
            StringBuilder Xml = new StringBuilder("<root>");
            for (int i = 0; i < grdComment.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdComment.Rows[i].FindControl("chbShow");
                Xml.Append("<Item><Id>" + grdComment.DataKeys[i].Values[0] + "</Id>");
                Xml.Append("<S>" + ch.Checked + "</S></Item>");
            }
            Xml.Append("</root>");
            DataRow Dr_Delete = Comment.EditShow(Xml.ToString());
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "ثبت با موفقیت انجام شد"), true);

        }


        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Comment.DeleteRow(Convert.ToInt32(grdComment.DataKeys[row.RowIndex].Values[0]));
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
        else if (e.CommandName == "ResponseRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "ResponseComment()", true);
            btnResponse.CommandArgument = e.CommandArgument.ToString();
        }
    }
    #endregion
    protected void btnResponse_Click(object sender, EventArgs e)
    {
        string[] commentId = btnResponse.CommandArgument.Split('~');
        Comment.InsertRow(txtResponse.Text, Int32.Parse(commentId[1]), Int32.Parse(commentId[2]), null, Int32.Parse(Session["Admin"].ToString()), Int32.Parse(commentId[0]), "مدیریت سایت", "", true);
        Bindgrid();
    }
}