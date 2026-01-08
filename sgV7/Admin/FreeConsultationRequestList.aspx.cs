using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FreeConsultationRequestList : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 109))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 109);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            if (Request.QueryString["Id"] == null)
                btnBack.Visible = false;
            Bindgrid(false);
        }
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = FreeConsultation.GetCount(new object[] { "MobileNumber", Function.GetNullString(txtMobileNumber.Text) });

        int Start = ((grdConsultation.PageIndex == 0 ? 1 : grdConsultation.PageIndex) * grdConsultation.PageSize) - grdConsultation.PageSize;
        int End = ((grdConsultation.PageIndex == 0 ? 1 : grdConsultation.PageIndex) * grdConsultation.PageSize);
        int Pages = totalPages % grdConsultation.PageSize == 0 ? totalPages / grdConsultation.PageSize : totalPages / grdConsultation.PageSize + 1;
        custPager.TotalPages = Pages;
        grdConsultation.DataSource = FreeConsultation.SelectAll(Start + 1, End, new object[] { "MobileNumber", Function.GetNullString(txtMobileNumber.Text) });
        grdConsultation.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtMobileNumber.Text = "";
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdConsultation.PageSize = e.CurrentPageSize;
        grdConsultation.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        if (dtpermisson.Rows.Count > 0)
        {
            IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
            if (query.Any())
            {
                ret = true;
            }
        }
        return ret;
    }

    protected void grdConsultation_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdConsultation.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdConsultation.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    FreeConsultation.DeleteRow(Convert.ToInt32(grdConsultation.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "OKAllRow")
        {
            for (int i = 0; i < grdConsultation.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdConsultation.Rows[i].FindControl("chbCalled");
                if (ch.Checked)
                {
                    FreeConsultation.InsertRow(string.Empty, string.Empty, new object[] { "IsChecked", true, "Id", Convert.ToInt32(grdConsultation.DataKeys[i].Values[0])});
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "تایید با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "CallRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = FreeConsultation.InsertRow(string.Empty, string.Empty, new object[] { "IsChecked", true, "Id", Convert.ToInt32(grdConsultation.DataKeys[row.RowIndex].Values[0]) }); 
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    if (Dr_Delete["Msg"].ToString().Contains("UnhandelError"))
                        Message = "خطا : عملیات انجام نشد";
                    else
                        Message = Dr_Delete["Msg"].ToString();
                }
                else
                    Bindgrid();
            }
            else
                Message = "خطا : عملیات انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = FreeConsultation.DeleteRow(Convert.ToInt32(grdConsultation.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    if (Dr_Delete["Msg"].ToString().Contains("UnhandelError"))
                        Message = "خطا : حذف انجام نشد";
                    else
                        Message = Dr_Delete["Msg"].ToString();
                }
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }

    protected void grdConsultation_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdConsultation.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}