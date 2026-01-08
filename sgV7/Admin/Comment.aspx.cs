using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_CommentAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 21))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 21);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            Bindgrid();
            ddlType.DataSource = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumCommentUse));
            ddlType.DataValueField = "Id";
            ddlType.DataTextField = "Desc";
            ddlType.DataBind();
            ddlType.Items.Insert(0, new ListItem("همه نظرات", ""));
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
        Bindgrid();
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Comment.GetCount(new object[] { "IsShow", Function.GetBooleanValue((Int32.Parse(rbStatusComment.SelectedValue)==-1)?null:rbStatusComment.SelectedValue) ,"Type",Function.GetIntegerValue(ddlType.SelectedValue=="0"?null:ddlType.SelectedValue)});

        int Start = ((grdComment.PageIndex == 0 ? 1 : grdComment.PageIndex) * grdComment.PageSize) - grdComment.PageSize;
        int End = ((grdComment.PageIndex == 0 ? 1 : grdComment.PageIndex) * grdComment.PageSize);
        int Pages = totalPages % grdComment.PageSize == 0 ? totalPages / grdComment.PageSize : totalPages / grdComment.PageSize + 1;
        custPager.TotalPages = Pages;

        
        grdComment.DataSource = Comment.SelectAll(Start + 1, End, new object[] { "TableId", Request.QueryString["Id"],  "Type", Function.GetIntegerValue(ddlType.SelectedValue == "0" ? null : ddlType.SelectedValue), "IsShow", Function.GetBooleanValue((Int32.Parse(rbStatusComment.SelectedValue) == -1 )? null :  rbStatusComment.SelectedValue) });
        grdComment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");          
            p.BindPaging(Pages);
        }
        UpdatePanel.Update();
        
    }

    protected string GetPartDescription(string value)
    {
        string result = "";
        switch (value)
        {
           case "5":    result = "اخبار";
                        break;

            case "7":
                result = "پست مطالب";
                break;
            case "10":
                result = "محصولات";
                break;
            case "17":
                result = "گالری فیلم";
                break;
            case "24":
                result = "مشاورین";
                break;

        }
        return result;


    }

    protected void btnback_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["Type"] == ((Int16)EnumHelper.EnumTableType.News).ToString())
        {
            Response.Redirect("News.aspx");
            Response.End();
        }
        else if (Request.QueryString["Type"] == ((Int16)EnumHelper.EnumTableType.BlogPost).ToString())
        {
            Response.Redirect("BlogPosts.aspx");
            Response.End();
        }
        if (Request.QueryString["Type"] == ((Int16)EnumHelper.EnumTableType.Product).ToString())
        {
            Response.Redirect("products.aspx");
            Response.End();
        }
        if (Request.QueryString["Type"] == ((Int16)EnumHelper.EnumTableType.GalleryFilm).ToString())
        {
            Response.Redirect("Film.aspx");
            Response.End();
        }
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        ddlType.Items[0].Selected = true;
        ddlType.DataBind();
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
        //else if (e.CommandName == "Show")
        //{
        //    string[] info = e.CommandArgument.ToString().Split('~');
        //    int Id = Int32.Parse(info[0]);
        //    bool show = false, showInList = false;
        //    show = (bool.Parse(info[1]) ? true : false);
        //    showInList = !show;
        //    Comment.InsertRow();
        //    Bindgrid();

        //}
    }
    #endregion
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }

    protected void btnSubmitSearch_Click(object sender, EventArgs e)
    {
       
        Bindgrid();
        //ddlType.Items[0].Selected = true;
        //rbStatusComment.Items[0].Selected = true;
    }

    protected void btnResponse_Click(object sender, EventArgs e)
    {
        string[] commentId = btnResponse.CommandArgument.Split('~');
        Comment.InsertRow(txtResponse.Text, Int32.Parse(commentId[1]), Int32.Parse(commentId[2]), null, Int32.Parse(Session["Admin"].ToString()), Int32.Parse(commentId[0]), "مدیریت سایت", "", true);
        Bindgrid();
    }
}