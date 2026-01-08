using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_MalekProfile : System.Web.UI.Page
{
    //-----------------------------لیست اطلاعات مالک ها------------------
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
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMalekProfile.PageSize = e.CurrentPageSize;
        grdMalekProfile.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = MalekProfile.GetCount(new object[] {"Name", Function.GetNullString(txtName.Text) , "Family", Function.GetNullString(txtFamily.Text) , "Mobile", Function.GetNullString(txtMobile.Text) , });

        int Start = ((grdMalekProfile.PageIndex == 0 ? 1 : grdMalekProfile.PageIndex) * grdMalekProfile.PageSize) - grdMalekProfile.PageSize;
        int End = ((grdMalekProfile.PageIndex == 0 ? 1 : grdMalekProfile.PageIndex) * grdMalekProfile.PageSize);
        int Pages = totalPages % grdMalekProfile.PageSize == 0 ? totalPages / grdMalekProfile.PageSize : totalPages / grdMalekProfile.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdMalekProfile.DataSource = MalekProfile.SelectAll(Start + 1, End, new object[] {"Name", Function.GetNullString(txtName.Text) , "Family", Function.GetNullString(txtFamily.Text) , "Mobile", Function.GetNullString(txtMobile.Text) ,  });
        grdMalekProfile.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtName.Text = "";
   txtFamily.Text = "";
   txtMobile.Text = "";
        Bindgrid();
    }
    protected void grdMalekProfile_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMalekProfile.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdMalekProfile_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdMalekProfile.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdMalekProfile.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    MalekProfile.DeleteRow(Convert.ToInt32(grdMalekProfile.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "MalekProfileAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = MalekProfile.DeleteRow(Convert.ToInt32(grdMalekProfile.DataKeys[row.RowIndex].Values[0]));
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