using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_BoxSettingsAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 11))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 11);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);

                }
            }
            bindPosition();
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
    public void bindPosition()
    {


        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "BoxPlace" });
        rdPosition.DataSource = dtPosition;
        rdPosition.DataTextField = "Name";
        rdPosition.DataValueField = "Value";
        rdPosition.DataBind();
        rdPosition.SelectedIndex = 0;

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdBoxSettings.PageSize = e.CurrentPageSize;
        grdBoxSettings.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = BoxSettings.GetCount(new object[] { "PlaceId", rdPosition.SelectedValue });

        int Start = ((grdBoxSettings.PageIndex == 0 ? 1 : grdBoxSettings.PageIndex) * grdBoxSettings.PageSize) - grdBoxSettings.PageSize;
        int End = ((grdBoxSettings.PageIndex == 0 ? 1 : grdBoxSettings.PageIndex) * grdBoxSettings.PageSize);
        int Pages = totalPages % grdBoxSettings.PageSize == 0 ? totalPages / grdBoxSettings.PageSize : totalPages / grdBoxSettings.PageSize + 1;
        custPager.TotalPages = Pages;
        grdBoxSettings.DataSource = BoxSettings.SelectAll(Start + 1, End, new object[] { "PlaceId", rdPosition.SelectedValue, "Clinet",false });
        grdBoxSettings.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdBoxSettings_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBoxSettings.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdBoxSettings_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBoxSettings.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBoxSettings.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    BoxSettings.DeleteRow(Convert.ToInt32(grdBoxSettings.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.BoxSettings.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName), Convert.ToInt16(rdPosition.SelectedValue));
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenBoxSetting('{0}','{1}')", e.CommandArgument,grdBoxSettings.DataKeys[row.RowIndex].Values[1]), true);
        }

        if (e.CommandName == "ShowScript")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenShowScript('{0}','{1}')", e.CommandArgument, grdBoxSettings.DataKeys[row.RowIndex].Values[1]), true);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = BoxSettings.DeleteRow(Convert.ToInt32(grdBoxSettings.DataKeys[row.RowIndex].Values[0]));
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

    protected void rdPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
}