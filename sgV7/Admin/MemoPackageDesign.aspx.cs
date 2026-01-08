using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MemoPackageDesign : System.Web.UI.Page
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
        if (!IsPostBack)
            BindGrid();
    }
    private void BindGrid(bool Paging = true)
    {
        grdDesignList.DataSource = MemoPackageTemplate.SelectAll(null, null);
        grdDesignList.DataBind(); 
        UpdatePanel1.Update();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        BindGrid();
    }

    protected void grdDesignList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDesignList.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void grdDesignList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdDesignList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdDesignList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    MemoPackageTemplate.DeleteRow(Convert.ToInt32(grdDesignList.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            BindGrid();
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = MemoPackageTemplate.DeleteRow(Convert.ToInt32(grdDesignList.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    BindGrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}')", e.CommandArgument), true);
        }
    }
}