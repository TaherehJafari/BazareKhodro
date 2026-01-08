using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ImageSepahan : System.Web.UI.Page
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
            Bindgrid(false);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdImage.PageSize = e.CurrentPageSize;
        grdImage.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        
        int totalPages = Portal.ImageSepahan.GetCount(new object[] {  });

        int Start = ((grdImage.PageIndex == 0 ? 1 : grdImage.PageIndex) * grdImage.PageSize) - grdImage.PageSize;
        int End = ((grdImage.PageIndex == 0 ? 1 : grdImage.PageIndex) * grdImage.PageSize);
        int Pages = totalPages % grdImage.PageSize == 0 ? totalPages / grdImage.PageSize : totalPages / grdImage.PageSize + 1;
        custPager.TotalPages = Pages;
        grdImage.DataSource = Portal.ImageSepahan.SelectAll(Start + 1, End, new object[] { });
        
        grdImage.DataBind();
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
    protected void grdImage_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdImage.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdImage_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdImage.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdImage.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\Small\\" + grdImage.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\Small\\" + grdImage.DataKeys[i].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\Large\\" + grdImage.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\Large\\" + grdImage.DataKeys[i].Values[1]));
                    }
                    Portal.ImageSepahan.DeleteRow(Convert.ToInt32(grdImage.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.ImageSepahan.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }


        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenImage('{0}','{1}')", e.CommandArgument, "ImageAddSepahan.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;


            DataRow Dr_Delete = Portal.ImageSepahan.DeleteRow(Convert.ToInt32(grdImage.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\Small\\" + grdImage.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\Small\\" + grdImage.DataKeys[row.RowIndex].Values[1]));
                    }

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\Large\\" + grdImage.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\Large\\" + grdImage.DataKeys[row.RowIndex].Values[1]));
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
}