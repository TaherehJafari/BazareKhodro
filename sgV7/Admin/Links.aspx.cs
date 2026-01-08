using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;



public partial class Admin_LinksAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 8))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 8);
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
        grdLinks.PageSize = e.CurrentPageSize;
        grdLinks.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Links.GetCount(new object[] {"Title", Function.GetNullString(txtTitle.Text) , });

        int Start = ((grdLinks.PageIndex == 0 ? 1 : grdLinks.PageIndex) * grdLinks.PageSize) - grdLinks.PageSize;
        int End = ((grdLinks.PageIndex == 0 ? 1 : grdLinks.PageIndex) * grdLinks.PageSize);
        int Pages = totalPages % grdLinks.PageSize == 0 ? totalPages / grdLinks.PageSize : totalPages / grdLinks.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdLinks.DataSource = Links.SelectAll(Start + 1, End, new object[] {"Title", Function.GetNullString(txtTitle.Text)});
        grdLinks.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdLinks_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdLinks.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdLinks_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdLinks.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdLinks.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\Small\\" + grdLinks.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\Small\\" + grdLinks.DataKeys[i].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\Large\\" + grdLinks.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\Large\\" + grdLinks.DataKeys[i].Values[1]));
                    }
                    Links.DeleteRow(Convert.ToInt32(grdLinks.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "LinksAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

        
            DataRow Dr_Delete = Links.DeleteRow(Convert.ToInt32(grdLinks.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\Small\\" + grdLinks.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\Small\\" + grdLinks.DataKeys[row.RowIndex].Values[1]));
                    }

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\Large\\" + grdLinks.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\Large\\" + grdLinks.DataKeys[row.RowIndex].Values[1]));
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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}