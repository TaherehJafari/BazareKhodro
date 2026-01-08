using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text.RegularExpressions;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_InfoAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 12))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 12);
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
    public static string StripHTML(string HTMLText)
    {
        Regex reg = new Regex("<[^>]+>", RegexOptions.IgnoreCase);
        return reg.Replace(HTMLText, "");
    }
    public static string HtmlSubstring(string html, int maxlength)
    {
        //initialize regular expressions
        string htmltag = "</?\\w+((\\s+\\w+(\\s*=\\s*(?:\".*?\"|'.*?'|[^'\">\\s]+))?)+\\s*|\\s*)/?>";
        string emptytags = "<(\\w+)((\\s+\\w+(\\s*=\\s*(?:\".*?\"|'.*?'|[^'\">\\s]+))?)+\\s*|\\s*)/?></\\1>";

        //match all html start and end tags, otherwise get each character one by one..
        var expression = new Regex(string.Format("({0})|(.?)", htmltag));
        MatchCollection matches = expression.Matches(html);

        int i = 0;
        StringBuilder content = new StringBuilder();
        foreach (Match match in matches)
        {
            if (match.Value.Length == 1
                && i < maxlength)
            {
                content.Append(match.Value);
                i++;
            }
            //the match contains a tag
            else if (match.Value.Length > 1)
                content.Append(match.Value);
        }

        return Regex.Replace(content.ToString(), emptytags, string.Empty);
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdInfo.PageSize = e.CurrentPageSize;
        grdInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Info.GetCount(new object[] {"Title", Function.GetNullString(txtTitle.Text) , });

        int Start = ((grdInfo.PageIndex == 0 ? 1 : grdInfo.PageIndex) * grdInfo.PageSize) - grdInfo.PageSize;
        int End = ((grdInfo.PageIndex == 0 ? 1 : grdInfo.PageIndex) * grdInfo.PageSize);
        int Pages = totalPages % grdInfo.PageSize == 0 ? totalPages / grdInfo.PageSize : totalPages / grdInfo.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdInfo.DataSource = Info.SelectAll(Start + 1, End, new object[] {"Title", Function.GetNullString(txtTitle.Text) ,  });
        grdInfo.DataBind();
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
        Bindgrid();
    }
    protected void grdInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Info.DeleteRow(Convert.ToInt32(grdInfo.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "InfoAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Info.DeleteRow(Convert.ToInt32(grdInfo.DataKeys[row.RowIndex].Values[0]));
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
    protected void grdInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lb = (Label)e.Row.FindControl("lbldescription");
                 string text=StripHTML(lb.Text) ;
            if(text.Length>20)
           text= (StripHTML(lb.Text) ).ToString().Substring(0,20);
            lb.Text =text+ " .... ";

        }
    }
}