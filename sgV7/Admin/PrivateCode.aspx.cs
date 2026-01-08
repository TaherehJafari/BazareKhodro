using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_PrivateCode : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 51))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 51);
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
        grdPrivate.PageSize = e.CurrentPageSize;
        grdPrivate.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
       
        int totalPages = PrivateCode.GetCount(new object[] { "Code", Function.GetNullString(txtCode.Text), "UseCode", RdUse.SelectedValue=="1"?null:Function.GetBooleanValue(RdUse.SelectedValue) });

        int Start = ((grdPrivate.PageIndex == 0 ? 1 : grdPrivate.PageIndex) * grdPrivate.PageSize) - grdPrivate.PageSize;
        int End = ((grdPrivate.PageIndex == 0 ? 1 : grdPrivate.PageIndex) * grdPrivate.PageSize);
        int Pages = totalPages % grdPrivate.PageSize == 0 ? totalPages / grdPrivate.PageSize : totalPages / grdPrivate.PageSize + 1;
        custPager.TotalPages = Pages;
        grdPrivate.DataSource = PrivateCode.SelectAll(Start + 1, End, new object[] { "Code", Function.GetNullString(txtCode.Text), "UseCode", RdUse.SelectedValue == "1" ? null : Function.GetBooleanValue(RdUse.SelectedValue) });
        grdPrivate.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtCode.Text = "";
   RdUse.SelectedValue = "1";
        Bindgrid();
    }
    protected void grdPrivate_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPrivate.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdPrivate_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPrivate.Rows.Count; i++)
            {
        
                    PrivateCode.DeleteRow(Convert.ToInt32(grdPrivate.DataKeys[i].Values[0]));
                }
            

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }


        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

        
            DataRow Dr_Delete = PrivateCode.DeleteRow(Convert.ToInt32(grdPrivate.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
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